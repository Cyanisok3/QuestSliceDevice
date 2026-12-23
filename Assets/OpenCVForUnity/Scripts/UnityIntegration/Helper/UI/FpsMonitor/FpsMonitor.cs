using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OpenCVForUnity.UnityIntegration.Helper.UI
{
    /// <summary>
    /// FpsMonitor
    /// Displays FPS and optional key-value diagnostics in a screen overlay, plus a bottom console bar for status messages.
    /// UI is created at runtime from a Canvas prefab and scales with screen resolution via Canvas Scaler.
    ///
    /// Layout limits (canvas coordinates):
    /// - FPS panel width: up to one third of the canvas width
    /// - FPS panel height: up to the canvas height minus vertical screen margins
    /// - Console panel height: up to one third of the canvas height
    ///
    /// The FPS panel uses a fixed font size (<see cref="FPS_DEFAULT_FONT_SIZE"/>).
    /// Overflowing text can be viewed by dragging vertically (no scrollbar).
    /// The console panel reduces font size automatically when possible to fit its content,
    /// then enables vertical drag scrolling when text still overflows at the minimum font size.
    /// When content fits without scrolling, panel raycasts are disabled so touches pass through to UI behind the overlay.
    ///
    /// The FPS panel grows with content but does not shrink until <see cref="Clear"/> is called or the screen/canvas size changes.
    /// </summary>
    public class FpsMonitor : MonoBehaviour
    {
        // Enums
        /// <summary>
        /// Corner alignment of the FPS panel on the screen.
        /// </summary>
        public enum Alignment
        {
            LeftTop,
            RightTop,
            LeftBottom,
            RightBottom,
        }

        // Nested Types
        private sealed class PanelScrollRefs
        {
            public ScrollRect ScrollRect;
            public RectTransform Content;
            public CanvasGroup CanvasGroup;
        }

        // Constants
        /// <summary>
        /// Resources.Load path for the FpsMonitor Canvas prefab (no extension).
        /// </summary>
        public const string CANVAS_PREFAB_RESOURCE_PATH = "FpsMonitorCanvas_OpenCV";

        private const string CANVAS_OBJECT_NAME = "FpsMonitorCanvas";
        private const string PATH_MASK_BACKGROUND = "Mask/Background";
        private const string PATH_MASK_SCROLL_VIEW = "Mask/ScrollView";
        private const string PATH_FPS_TEXT = "Mask/ScrollView/Viewport/Content/FpsText";
        private const string PATH_CONSOLE_TEXT = "Mask/ScrollView/Viewport/Content/ConsoleText";
        private const float MARGIN_X = 10f;
        private const float MARGIN_Y = 10f;
        private const float INNER_X = 10f;
        private const float INNER_Y = 10f;
        private const float FPS_DEFAULT_FONT_SIZE = 12f;
        private const float CONSOLE_DEFAULT_FONT_SIZE = 32f;
        private const float CONSOLE_MIN_FONT_SIZE = 10f;
        private const float FPS_PANEL_MAX_WIDTH_FRACTION = 1f / 3f;
        private const float CONSOLE_PANEL_MAX_HEIGHT_FRACTION = 1f / 3f;
        private const int CANVAS_SORTING_ORDER = 32750;
        private const float PANEL_BACKGROUND_ALPHA = 0.9f;

        // Public Fields
        /// <summary>
        /// Corner alignment of the FPS panel.
        /// </summary>
        public Alignment AlignmentSetting = Alignment.RightTop;

        /// <summary>
        /// Whether the semi-transparent background behind FPS and console text is visible.
        /// </summary>
        public bool BoxVisible = true;

        // Private Fields
        private int _tick = 0;
        private float _elapsed = 0;
        private float _fps = 0;
        private Text _fpsTextComponent;
        private Text _consoleTextComponent;
        private GameObject _fpsPanel;
        private GameObject _consolePanel;
        private Canvas _canvas;
        private Dictionary<string, string> _outputDict = new Dictionary<string, string>();
        protected string _consoleText = null;
        private float _toastTime = -1;
        private GameObject _fpsBackgroundObj;
        private GameObject _consoleBackgroundObj;
        private PanelScrollRefs _fpsScroll;
        private PanelScrollRefs _consoleScroll;
        private bool _needsUpdate = false;
        private bool _isInitialized = false;
        private RectTransform _canvasRectTransform;
        private Vector2 _fpsPanelSize;
        private Vector2 _fpsPanelMaxSize;
        private float _consolePanelHeight;
        private float _pendingConsoleContentWidth;
        private float _pendingConsoleContentHeight;
        private bool _pendingConsoleScrollReset;
        private float _pendingFpsContentWidth;
        private float _pendingFpsContentHeight;
        private bool _pendingFpsScrollReset;
        private Vector2 _lastCanvasSize;
        private int _lastScreenWidth;
        private int _lastScreenHeight;
        private int _fpsScrollResetLineCount = -1;
        private string _lastConsoleScrollText;

        // Public Properties
        /// <summary>
        /// Persistent message shown in the bottom console bar until cleared.
        /// Assign an empty string to hide the console bar.
        /// Unlike <see cref="Toast"/>, this message does not expire automatically.
        /// </summary>
        public virtual string ConsoleText
        {
            get { return _consoleText; }
            set
            {
                _consoleText = value;
                _toastTime = -1;
                UpdateConsoleText();
            }
        }

        // Unity Lifecycle Methods
        private void Awake()
        {
            LoadCanvasFromPrefab();
            _isInitialized = true;
            MarkLayoutDirty();
        }

        private void OnDestroy()
        {
            if (_canvas != null)
            {
                Destroy(_canvas.gameObject);
            }
        }

        private void Update()
        {
            _tick++;
            _elapsed += Time.deltaTime;
            if (_elapsed >= 1f)
            {
                _fps = _tick / _elapsed;
                _tick = 0;
                _elapsed = 0;
                MarkLayoutDirty();
            }

            if (_toastTime > 0)
            {
                _toastTime -= Time.deltaTime * 1000; // Decrement in milliseconds
                if (_toastTime <= 0)
                {
                    _consoleText = "";
                    UpdateConsoleText();
                }
            }

            if (HasScreenOrCanvasSizeChanged())
            {
                MarkLayoutDirty();
            }

            if (_needsUpdate)
            {
                _needsUpdate = false;
                UpdateUI();
            }
        }

        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                MarkLayoutDirty();
            }
        }

        // Public Methods
        /// <summary>
        /// Adds or updates a key-value line displayed below the FPS value in the FPS panel.
        /// </summary>
        /// <param name="key">Label shown on the left side of the line.</param>
        /// <param name="value">Value shown on the right side of the line.</param>
        public void Add(string key, string value)
        {
            if (_outputDict.ContainsKey(key))
            {
                _outputDict[key] = value;
            }
            else
            {
                _outputDict.Add(key, value);
            }
            MarkLayoutDirty();
        }

        /// <summary>
        /// Removes a key-value line from the FPS panel.
        /// </summary>
        /// <param name="key">Label of the line to remove.</param>
        public void Remove(string key)
        {
            _outputDict.Remove(key);
            MarkLayoutDirty();
        }

        /// <summary>
        /// Clears overlay diagnostics: removes all key-value lines from the FPS panel, hides the console bar,
        /// and cancels any active <see cref="Toast"/>. The FPS value itself remains visible.
        /// Also resets the FPS panel to its minimum size.
        /// </summary>
        public void Clear()
        {
            _outputDict.Clear();
            ResetFpsPanelMaxSize();
            ClearConsole();
            MarkLayoutDirty();
        }

        /// <summary>
        /// Requests a layout refresh on the next update.
        /// Call this after external screen-size or orientation changes if automatic detection is insufficient.
        /// </summary>
        public void LocateGUI()
        {
            MarkLayoutDirty();
        }

        /// <summary>
        /// Shows a temporary message in the bottom console bar.
        /// The message is cleared automatically after the specified duration.
        /// </summary>
        /// <param name="message">Message text to display. Line breaks are supported.</param>
        /// <param name="timeMs">Display duration in milliseconds. Minimum is 1000 ms. Default is 2000 ms.</param>
        public void Toast(string message, float timeMs = 2000f)
        {
            _consoleText = message;
            _toastTime = Mathf.Max(timeMs, 1000f);  // Minimum 1 second

            if (!_isInitialized)
            {
                Debug.LogError("Toast: FpsMonitor is not initialized. Make sure FpsMonitor is properly set up in the scene.", this);
                return;
            }

            UpdateConsoleText();
        }

        // Private Methods
        private void ClearConsole()
        {
            _consoleText = string.Empty;
            _toastTime = -1;
            _lastConsoleScrollText = null;
        }

        private void MarkLayoutDirty()
        {
            _needsUpdate = true;
        }

        private void ResetFpsPanelMaxSize()
        {
            _fpsPanelMaxSize = Vector2.zero;
            _fpsScrollResetLineCount = -1;
        }

        private bool HasScreenOrCanvasSizeChanged()
        {
            if (Screen.width != _lastScreenWidth || Screen.height != _lastScreenHeight)
            {
                return true;
            }

            if (_canvasRectTransform == null)
            {
                return false;
            }

            Vector2 canvasSize = _canvasRectTransform.rect.size;
            return canvasSize != _lastCanvasSize;
        }

        private void CacheScreenAndCanvasSize()
        {
            _lastScreenWidth = Screen.width;
            _lastScreenHeight = Screen.height;

            if (_canvasRectTransform != null)
            {
                _lastCanvasSize = _canvasRectTransform.rect.size;
            }
        }

        private bool TryGetCanvasSize(out Vector2 canvasSize)
        {
            canvasSize = Vector2.zero;
            if (_canvasRectTransform == null)
            {
                return false;
            }

            canvasSize = _canvasRectTransform.rect.size;
            return canvasSize.x > 0f && canvasSize.y > 0f;
        }

        private void LoadCanvasFromPrefab()
        {
            // Load Canvas from Prefab
            GameObject prefab = Resources.Load<GameObject>(CANVAS_PREFAB_RESOURCE_PATH);
            if (prefab == null)
            {
                Debug.LogError(
                    $"{nameof(FpsMonitor)}: Failed to load '{CANVAS_PREFAB_RESOURCE_PATH}' from Resources.",
                    this);
                return;
            }

            // Instantiate Canvas
            GameObject canvasObj = Instantiate(prefab);
            canvasObj.name = CANVAS_OBJECT_NAME;

            _canvas = canvasObj.GetComponent<Canvas>();
            if (_canvas == null)
            {
                Debug.LogError($"{CANVAS_PREFAB_RESOURCE_PATH} prefab does not have a Canvas component", this);
                return;
            }

            _canvas.overrideSorting = true;
            _canvas.sortingOrder = CANVAS_SORTING_ORDER;

            _canvasRectTransform = canvasObj.GetComponent<RectTransform>();

            // Get references to required components
            Transform fpsPanelTransform = canvasObj.transform.Find("FpsPanel");
            _fpsPanel = fpsPanelTransform != null ? fpsPanelTransform.gameObject : null;
            Transform consolePanelTransform = canvasObj.transform.Find("ConsolePanel");
            _consolePanel = consolePanelTransform != null ? consolePanelTransform.gameObject : null;

            if (_fpsPanel != null)
            {
                TryResolvePanel(
                    _fpsPanel.transform,
                    PATH_FPS_TEXT,
                    out _fpsBackgroundObj,
                    out _fpsScroll,
                    out _fpsTextComponent);
            }

            if (_consolePanel != null)
            {
                TryResolvePanel(
                    _consolePanel.transform,
                    PATH_CONSOLE_TEXT,
                    out _consoleBackgroundObj,
                    out _consoleScroll,
                    out _consoleTextComponent);
            }

            // Initial display settings
            if (_fpsPanel != null)
            {
                _fpsPanel.SetActive(true);
            }

            if (_consolePanel != null)
            {
                _consolePanel.SetActive(false);
            }

            ApplyBackgroundVisibility();
            ApplyPanelBackgroundAlpha();
            CacheScreenAndCanvasSize();
        }

        private void TryResolvePanel(
            Transform panelTransform,
            string textPath,
            out GameObject backgroundObj,
            out PanelScrollRefs scrollRefs,
            out Text textComponent)
        {
            backgroundObj = null;
            scrollRefs = null;
            textComponent = null;

            if (panelTransform == null)
            {
                return;
            }

            Transform backgroundTransform = panelTransform.Find(PATH_MASK_BACKGROUND);
            if (backgroundTransform != null)
            {
                backgroundObj = backgroundTransform.gameObject;
            }

            Transform textTransform = panelTransform.Find(textPath);
            if (textTransform != null)
            {
                textComponent = textTransform.GetComponent<Text>();
            }

            Transform scrollViewTransform = panelTransform.Find(PATH_MASK_SCROLL_VIEW);
            scrollRefs = TryResolvePanelScrollRefs(scrollViewTransform, panelTransform.gameObject);

            if (scrollRefs == null || textComponent == null)
            {
                Debug.LogError(
                    $"{nameof(FpsMonitor)}: Prefab panel '{panelTransform.name}' is missing required scroll UI references.",
                    this);
            }
        }

        private static PanelScrollRefs TryResolvePanelScrollRefs(Transform scrollViewTransform, GameObject panelObject)
        {
            if (scrollViewTransform == null || panelObject == null)
            {
                return null;
            }

            ScrollRect scrollRect = scrollViewTransform.GetComponent<ScrollRect>();
            if (scrollRect == null || scrollRect.content == null || scrollRect.viewport == null)
            {
                return null;
            }

            return new PanelScrollRefs
            {
                ScrollRect = scrollRect,
                Content = scrollRect.content,
                CanvasGroup = GetOrAddCanvasGroup(panelObject),
            };
        }

        private static CanvasGroup GetOrAddCanvasGroup(GameObject panelObject)
        {
            CanvasGroup canvasGroup = panelObject.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = panelObject.AddComponent<CanvasGroup>();
            }

            return canvasGroup;
        }

        private void ApplyPanelBackgroundAlpha()
        {
            ApplyBackgroundAlpha(_fpsBackgroundObj);
            ApplyBackgroundAlpha(_consoleBackgroundObj);
        }

        private static void ApplyBackgroundAlpha(GameObject backgroundObj)
        {
            if (backgroundObj == null)
            {
                return;
            }

            Image backgroundImage = backgroundObj.GetComponent<Image>();
            if (backgroundImage == null)
            {
                return;
            }

            Color color = backgroundImage.color;
            backgroundImage.color = new Color(color.r, color.g, color.b, PANEL_BACKGROUND_ALPHA);
        }

        private void ApplyBackgroundVisibility()
        {
            if (_fpsBackgroundObj != null)
            {
                _fpsBackgroundObj.SetActive(BoxVisible);
            }

            if (_consoleBackgroundObj != null)
            {
                _consoleBackgroundObj.SetActive(BoxVisible);
            }
        }

        private static void ApplyTextLayout(RectTransform textRectTransform, float textHeight)
        {
            if (textRectTransform == null)
            {
                return;
            }

            textRectTransform.offsetMin = new Vector2(INNER_X, -(textHeight + INNER_Y));
            textRectTransform.offsetMax = new Vector2(-INNER_X, -INNER_Y);
        }

        private string BuildFpsDisplayText()
        {
            string text = $"fps : {_fps:F1}";

            if (_outputDict.Count > 0)
            {
                foreach (KeyValuePair<string, string> pair in _outputDict)
                {
                    text += $"\n{pair.Key} : {pair.Value}";
                }
            }

            return text;
        }

        private int GetFpsDisplayLineCount(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            int lineCount = 1;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '\n')
                {
                    lineCount++;
                }
            }

            return lineCount;
        }

        private bool ShouldResetFpsScroll(string text)
        {
            int lineCount = GetFpsDisplayLineCount(text);
            if (_fpsScrollResetLineCount != lineCount)
            {
                _fpsScrollResetLineCount = lineCount;
                return true;
            }

            return false;
        }

        private bool ShouldResetConsoleScroll(string text)
        {
            if (_lastConsoleScrollText == text)
            {
                return false;
            }

            _lastConsoleScrollText = text;
            return true;
        }

        private bool IsConsoleVisible()
        {
            return !string.IsNullOrEmpty(_consoleText) && _toastTime != 0;
        }

        private static float FindBestFontSize(Text textComponent, string text, float maxContentWidth, float maxContentHeight, float defaultFontSize, float minFontSize)
        {
            if (textComponent == null || string.IsNullOrEmpty(text))
            {
                return defaultFontSize;
            }

            int low = Mathf.CeilToInt(minFontSize);
            int high = Mathf.FloorToInt(defaultFontSize);
            int best = low;

            while (low <= high)
            {
                int mid = (low + high) / 2;
                MeasureText(textComponent, text, mid, maxContentWidth, out float width, out float height, VerticalWrapMode.Truncate);

                if (width <= maxContentWidth && height <= maxContentHeight)
                {
                    best = mid;
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return best;
        }

        private static void MeasureText(
            Text textComponent,
            string text,
            float fontSize,
            float maxWidth,
            out float width,
            out float height,
            VerticalWrapMode verticalOverflow)
        {
            TextGenerationSettings settings = textComponent.GetGenerationSettings(new Vector2(maxWidth, 0f));
            settings.fontSize = Mathf.RoundToInt(fontSize);
            settings.horizontalOverflow = HorizontalWrapMode.Wrap;
            settings.verticalOverflow = verticalOverflow;
            settings.updateBounds = false;

            TextGenerator generator = textComponent.cachedTextGeneratorForLayout;
            float pixelsPerUnit = textComponent.pixelsPerUnit;
            width = generator.GetPreferredWidth(text, settings) / pixelsPerUnit;
            height = generator.GetPreferredHeight(text, settings) / pixelsPerUnit;
        }

        private static void ApplyScrollContentLayout(
            PanelScrollRefs scrollRefs,
            Text textComponent,
            float contentWidth,
            float contentHeight,
            bool resetScrollPosition)
        {
            if (scrollRefs == null || scrollRefs.ScrollRect == null || scrollRefs.Content == null || textComponent == null)
            {
                return;
            }

            float paddedContentWidth = Mathf.Max(1f, contentWidth);
            float paddedContentHeight = Mathf.Max(1f, contentHeight + INNER_Y * 2f);
            float textHeight = Mathf.Max(1f, contentHeight);

            scrollRefs.Content.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, paddedContentWidth);
            scrollRefs.Content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, paddedContentHeight);

            ApplyTextLayout(textComponent.rectTransform, textHeight);

            ScrollRect scrollRect = scrollRefs.ScrollRect;
            float viewportHeight = scrollRect.viewport.rect.height;
            bool canScroll = paddedContentHeight > viewportHeight + 0.5f;
            scrollRect.enabled = canScroll;

            if (scrollRefs.CanvasGroup != null)
            {
                scrollRefs.CanvasGroup.blocksRaycasts = canScroll;
            }

            if (resetScrollPosition || !canScroll)
            {
                scrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void RecalculateFpsPanelLayout(Vector2 canvasSize)
        {
            if (_fpsPanel == null || _fpsTextComponent == null)
            {
                return;
            }

            string text = BuildFpsDisplayText();
            float maxPanelWidth = canvasSize.x * FPS_PANEL_MAX_WIDTH_FRACTION;
            float maxPanelHeight = Mathf.Max(1f, canvasSize.y - MARGIN_Y * 2f);
            float maxContentWidth = Mathf.Max(1f, maxPanelWidth - INNER_X * 2f);

            float fontSize = FPS_DEFAULT_FONT_SIZE;
            _fpsTextComponent.fontSize = Mathf.RoundToInt(fontSize);
            _fpsTextComponent.text = text;
            _fpsTextComponent.enabled = true;
            _fpsTextComponent.gameObject.SetActive(true);

            MeasureText(
                _fpsTextComponent,
                text,
                fontSize,
                maxContentWidth,
                out float contentWidth,
                out float contentHeight,
                VerticalWrapMode.Overflow);
            Vector2 desiredPanelSize = new Vector2(
                Mathf.Min(contentWidth + INNER_X * 2f, maxPanelWidth),
                Mathf.Min(contentHeight + INNER_Y * 2f, maxPanelHeight));
            _fpsPanelSize = new Vector2(
                Mathf.Min(Mathf.Max(desiredPanelSize.x, _fpsPanelMaxSize.x), maxPanelWidth),
                Mathf.Min(Mathf.Max(desiredPanelSize.y, _fpsPanelMaxSize.y), maxPanelHeight));
            _fpsPanelMaxSize = _fpsPanelSize;

            RectTransform fpsPanelRect = _fpsPanel.GetComponent<RectTransform>();
            fpsPanelRect.sizeDelta = _fpsPanelSize;

            _pendingFpsContentWidth = _fpsPanelSize.x;
            _pendingFpsContentHeight = contentHeight;
            _pendingFpsScrollReset = ShouldResetFpsScroll(text);
        }

        private void RecalculateConsolePanelLayout(Vector2 canvasSize)
        {
            if (_consolePanel == null || _consoleTextComponent == null)
            {
                return;
            }

            if (!IsConsoleVisible())
            {
                _consolePanelHeight = 0f;
                _lastConsoleScrollText = null;
                return;
            }

            string text = _consoleText;
            float maxPanelHeight = canvasSize.y * CONSOLE_PANEL_MAX_HEIGHT_FRACTION;
            float maxContentWidth = Mathf.Max(1f, canvasSize.x - MARGIN_X * 2f - INNER_X * 2f);
            float maxContentHeight = Mathf.Max(1f, maxPanelHeight - INNER_Y * 2f);

            float fontSize = FindBestFontSize(
                _consoleTextComponent,
                text,
                maxContentWidth,
                maxContentHeight,
                CONSOLE_DEFAULT_FONT_SIZE,
                CONSOLE_MIN_FONT_SIZE);

            _consoleTextComponent.fontSize = Mathf.RoundToInt(fontSize);
            _consoleTextComponent.text = text;
            _consoleTextComponent.enabled = true;
            _consoleTextComponent.gameObject.SetActive(true);

            MeasureText(
                _consoleTextComponent,
                text,
                fontSize,
                maxContentWidth,
                out _,
                out float contentHeight,
                VerticalWrapMode.Overflow);

            bool needsScroll = contentHeight > maxContentHeight + 0.5f;
            if (needsScroll)
            {
                _consolePanelHeight = maxPanelHeight;
            }
            else
            {
                _consolePanelHeight = Mathf.Min(contentHeight + INNER_Y * 2f, maxPanelHeight);
            }

            _pendingConsoleContentWidth = canvasSize.x - MARGIN_X * 2f;
            _pendingConsoleContentHeight = contentHeight;
            _pendingConsoleScrollReset = ShouldResetConsoleScroll(text);
        }

        private void LocateUI()
        {
            if (_fpsPanel == null || _consolePanel == null)
            {
                return;
            }

            // Set FPS panel position
            RectTransform fpsRect = _fpsPanel.GetComponent<RectTransform>();
            switch (AlignmentSetting)
            {
                case Alignment.LeftTop:
                    fpsRect.anchorMin = new Vector2(0, 1);
                    fpsRect.anchorMax = new Vector2(0, 1);
                    fpsRect.pivot = new Vector2(0, 1);
                    fpsRect.anchoredPosition = new Vector2(MARGIN_X, -MARGIN_Y);
                    break;
                case Alignment.RightTop:
                    fpsRect.anchorMin = new Vector2(1, 1);
                    fpsRect.anchorMax = new Vector2(1, 1);
                    fpsRect.pivot = new Vector2(1, 1);
                    fpsRect.anchoredPosition = new Vector2(-MARGIN_X, -MARGIN_Y);
                    break;
                case Alignment.LeftBottom:
                    fpsRect.anchorMin = new Vector2(0, 0);
                    fpsRect.anchorMax = new Vector2(0, 0);
                    fpsRect.pivot = new Vector2(0, 0);
                    fpsRect.anchoredPosition = new Vector2(MARGIN_X, MARGIN_Y);
                    break;
                case Alignment.RightBottom:
                    fpsRect.anchorMin = new Vector2(1, 0);
                    fpsRect.anchorMax = new Vector2(1, 0);
                    fpsRect.pivot = new Vector2(1, 0);
                    fpsRect.anchoredPosition = new Vector2(-MARGIN_X, MARGIN_Y);
                    break;
            }

            fpsRect.sizeDelta = _fpsPanelSize;

            // Set console panel position
            RectTransform consoleRect = _consolePanel.GetComponent<RectTransform>();
            consoleRect.anchorMin = new Vector2(0, 0);
            consoleRect.anchorMax = new Vector2(1, 0);
            consoleRect.pivot = new Vector2(0.5f, 0);
            consoleRect.offsetMin = new Vector2(MARGIN_X, MARGIN_Y);
            consoleRect.offsetMax = new Vector2(-MARGIN_X, MARGIN_Y + _consolePanelHeight);

            ApplyBackgroundVisibility();
        }

        private void UpdateUI()
        {
            if (!TryGetCanvasSize(out Vector2 canvasSize))
            {
                return;
            }

            if (HasScreenOrCanvasSizeChanged())
            {
                ResetFpsPanelMaxSize();
            }

            RecalculateFpsPanelLayout(canvasSize);
            RecalculateConsolePanelLayout(canvasSize);
            LocateUI();
            Canvas.ForceUpdateCanvases();
            ApplyScrollContentLayout(
                _fpsScroll,
                _fpsTextComponent,
                _pendingFpsContentWidth,
                _pendingFpsContentHeight,
                _pendingFpsScrollReset);
            if (IsConsoleVisible())
            {
                ApplyScrollContentLayout(
                    _consoleScroll,
                    _consoleTextComponent,
                    _pendingConsoleContentWidth,
                    _pendingConsoleContentHeight,
                    _pendingConsoleScrollReset);
            }
            UpdateConsolePanelVisibility();
            CacheScreenAndCanvasSize();
        }

        private void UpdateConsoleText()
        {
            if (_consoleTextComponent == null || _consolePanel == null)
            {
                Debug.LogWarning("UpdateConsoleText: consoleTextComponent or consolePanel is null", this);
                return;
            }

            MarkLayoutDirty();
        }

        private void UpdateConsolePanelVisibility()
        {
            if (_consolePanel == null || _consoleTextComponent == null)
            {
                return;
            }

            if (IsConsoleVisible())
            {
                _consolePanel.SetActive(true);
                _consoleTextComponent.gameObject.SetActive(true);
            }
            else
            {
                _consoleTextComponent.text = "";
                _consolePanel.SetActive(false);
                _consoleTextComponent.gameObject.SetActive(false);
                _lastConsoleScrollText = null;
            }
        }
    }
}
