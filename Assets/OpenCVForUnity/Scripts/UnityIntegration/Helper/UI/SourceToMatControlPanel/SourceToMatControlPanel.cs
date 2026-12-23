using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.UnityIntegration.Helper.SourceToMat;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace OpenCVForUnity.UnityIntegration.Helper.UI
{
    /// <summary>
    /// Runtime control panel for SourceToMat helpers.
    /// Loads UI from a Canvas prefab under Resources, wires transport, transform, and capability controls
    /// through <see cref="SourceToMatControlTarget"/>, and exposes UnityEvent hooks after helper updates.
    /// </summary>
    /// <remarks>
    /// Prefab resource name: <c>SourceToMatControlPanelCanvas_OpenCV</c>
    /// (path: <c>SourceToMatControlPanel/Resources/</c>).
    /// Expected hierarchy (child names):
    /// <list type="bullet">
    /// <item><c>Tab</c> — top tab button that expands or collapses the drawer</item>
    /// <item><c>Drawer</c> — scrollable drawer root (collapsed by default; Viewport/Content inside)</item>
    /// <item><c>Drawer/Viewport/Content/TransportSection/Body</c> — Play / Pause / Stop; Initialize / Release (optional; visibility from Inspector)</item>
    /// <item><c>Drawer/Viewport/Content/TransformSection/Body</c> — Rotate90 / FlipVertical / FlipHorizontal</item>
    /// <item><c>Drawer/Viewport/Content/CapabilitySection/MultiSection/Body</c> — HelperKindDropdown (first when Multi)</item>
    /// <item><c>Drawer/Viewport/Content/CapabilitySection/ImageSection/Body</c> — ImagePathDropdown, RepeatToggle</item>
    /// <item><c>Drawer/Viewport/Content/CapabilitySection/VideoSection/Body</c> — VideoPathDropdown, LoopToggle, FramePosRatioSlider</item>
    /// <item><c>Drawer/Viewport/Content/CapabilitySection/CameraSection/Body</c> — DeviceDropdown (leading <c>Auto</c> sets empty <c>RequestedDeviceName</c>), ResolutionDropdown, FrontFacingToggle</item>
    /// <item><c>Drawer/Viewport/Content/CapabilitySection/TextureSection/Body</c> — SourceTextureDropdown</item>
    /// <item><c>Drawer/Viewport/Content/CapabilitySection/MatUpdateFPSSection/Body</c> — MatUpdateFPSDropdown</item>
    /// </list>
    /// Font on UI Text elements must be <c>LegacyRuntime.ttf</c> (not <c>Arial.ttf</c>).
    /// Canvas sortingOrder defaults above <see cref="FpsMonitor"/> and below example documentation so overlays coexist.
    /// Capability sections rebuild after helper-kind switches (by requested kind),
    /// <see cref="SourceToMatHelperBase.OnInitialized"/>, and <see cref="SourceToMatHelperBase.OnErrorOccurred"/>.
    /// <para>
    /// <b>Section visibility:</b> Image, video, camera, texture, and mat-update FPS sections follow helper
    /// capability (or requested helper kind on multi targets). Texture does not require
    /// <see cref="SourceToMatControlPresets.SourceTexturePresets"/>; a capability-only helper still shows
    /// <c>SourceTextureDropdown</c> with a <c>Default:</c> entry when applicable.
    /// </para>
    /// <para>
    /// <b>Default dropdown entries:</b> Inspector defaults are snapshotted when the panel first binds a target
    /// (see <see cref="SourceToMatControlPanelDefaults"/>) and exposed as permanent leading <c>Default:</c>
    /// items (including empty paths and null textures). Presets from <see cref="Presets"/> are optional shortcuts
    /// listed after the default row; a preset may reference the same value as the default and both rows remain visible.
    /// Camera device defaults that are empty (auto selection) do not add a separate <c>Default:</c> row because
    /// the leading <c>Auto</c> option already represents that request.
    /// Snapshots are re-captured only when the resolved target identity changes
    /// (<see cref="SourceToMatControlTarget.GetCaptureIdentity"/>), not on every initialize or capability edit.
    /// </para>
    /// Per-kind capability edits pull into <see cref="MultiSourceToMatHelper.PerKindSettings"/> so Initialize Push stays consistent.
    /// Heavy capability edits (paths, texture, camera device/resolution/facing) call <see cref="InitializeAsync"/>
    /// when the helper is not yet initialized.
    /// Helper-kind dropdown order follows <see cref="ConfiguredHelperKindsFirst"/>; unconfigured kinds are
    /// listed after configured ones with a <c>(Not configured)</c> suffix when that option is enabled.
    /// </remarks>
    [DisallowMultipleComponent]
    public class SourceToMatControlPanel : MonoBehaviour
    {
        // Nested Types
        /// <summary>
        /// Serializes a <see cref="UnityEvent{T0}"/> of <see cref="bool"/> for the Inspector.
        /// </summary>
        [Serializable]
        public sealed class BoolUnityEvent : UnityEvent<bool>
        {
        }

        /// <summary>
        /// Serializes a <see cref="UnityEvent{T0}"/> of <see cref="string"/> for the Inspector.
        /// </summary>
        [Serializable]
        public sealed class StringUnityEvent : UnityEvent<string>
        {
        }

        /// <summary>
        /// Serializes a <see cref="UnityEvent{T0}"/> of <see cref="Texture"/> for the Inspector.
        /// </summary>
        [Serializable]
        public sealed class TextureUnityEvent : UnityEvent<Texture>
        {
        }

        /// <summary>
        /// Serializes a <see cref="UnityEvent{T0}"/> of <see cref="int"/> (helper kind) for the Inspector.
        /// </summary>
        [Serializable]
        public sealed class IntUnityEvent : UnityEvent<int>
        {
        }

        /// <summary>
        /// Serializes a <see cref="UnityEvent{T0}"/> of <see cref="float"/> for the Inspector.
        /// </summary>
        [Serializable]
        public sealed class FloatUnityEvent : UnityEvent<float>
        {
        }

        /// <summary>
        /// Transport UnityEvent hooks (Play / Pause / Stop / Initialize / Release).
        /// Nested for Inspector foldout grouping.
        /// </summary>
        [Serializable]
        public sealed class TransportHooks
        {
            [Tooltip("Invoked after Play completes on the helper (awaited).")]
            public UnityEvent OnAfterPlay = new UnityEvent();

            [Tooltip("Invoked after Pause completes on the helper (awaited).")]
            public UnityEvent OnAfterPause = new UnityEvent();

            [Tooltip("Invoked after Stop completes on the helper (awaited).")]
            public UnityEvent OnAfterStop = new UnityEvent();

            [Tooltip("Invoked after Initialize completes on the helper (awaited).")]
            public UnityEvent OnAfterInitialize = new UnityEvent();

            [Tooltip("Invoked after Release completes on the helper (awaited).")]
            public UnityEvent OnAfterRelease = new UnityEvent();
        }

        /// <summary>
        /// Transform UnityEvent hooks (Rotate90 / FlipVertical / FlipHorizontal).
        /// Nested for Inspector foldout grouping.
        /// </summary>
        [Serializable]
        public sealed class TransformHooks
        {
            [Tooltip("Invoked after Rotate90Degree is applied to the helper.")]
            public BoolUnityEvent OnRotate90Changed = new BoolUnityEvent();

            [Tooltip("Invoked after FlipVertical is applied to the helper.")]
            public BoolUnityEvent OnFlipVerticalChanged = new BoolUnityEvent();

            [Tooltip("Invoked after FlipHorizontal is applied to the helper.")]
            public BoolUnityEvent OnFlipHorizontalChanged = new BoolUnityEvent();
        }

        /// <summary>
        /// Capability UnityEvent hooks (paths, camera, texture, kind, mat-update FPS, seek).
        /// Nested for Inspector foldout grouping.
        /// </summary>
        [Serializable]
        public sealed class CapabilityHooks
        {
            [Tooltip("Invoked after the image file path is applied to the helper.")]
            public StringUnityEvent OnImagePathChanged = new StringUnityEvent();

            [Tooltip("Invoked after Repeat is applied to the image helper.")]
            public BoolUnityEvent OnRepeatChanged = new BoolUnityEvent();

            [Tooltip("Invoked after the video file path is applied to the helper.")]
            public StringUnityEvent OnVideoPathChanged = new StringUnityEvent();

            [Tooltip("Invoked after Loop is applied to the video helper.")]
            public BoolUnityEvent OnLoopChanged = new BoolUnityEvent();

            [Tooltip("Invoked after the camera device name is applied to the helper.")]
            public StringUnityEvent OnDeviceChanged = new StringUnityEvent();

            [Tooltip("Invoked after camera resolution request values are applied to the helper.")]
            public UnityEvent OnResolutionChanged = new UnityEvent();

            [Tooltip("Invoked after RequestedIsFrontFacing is applied to the camera helper.")]
            public BoolUnityEvent OnFrontFacingChanged = new BoolUnityEvent();

            [Tooltip("Invoked after SourceTexture is applied to the helper.")]
            public TextureUnityEvent OnSourceTextureChanged = new TextureUnityEvent();

            [Tooltip("Invoked after RequestedMatUpdateFPS is applied to the helper.")]
            public FloatUnityEvent OnMatUpdateFPSChanged = new FloatUnityEvent();

            [Tooltip("Invoked after FramePosRatio is applied to the helper (including scrubbing).")]
            public FloatUnityEvent OnFramePosRatioChanged = new FloatUnityEvent();

            [Tooltip("Invoked after RequestedHelperKind is applied (int value of MultiSourceHelperKind).")]
            public IntUnityEvent OnHelperKindChanged = new IntUnityEvent();
        }

        private sealed class ResolutionOption
        {
            public int Width;
            public int Height;
            public float Fps;
        }

        // Constants
        /// <summary>
        /// Resources.Load path for the control panel Canvas prefab (no extension).
        /// </summary>
        public const string CANVAS_PREFAB_RESOURCE_PATH = "SourceToMatControlPanelCanvas_OpenCV";

        private const string CANVAS_OBJECT_NAME = "SourceToMatControlPanelCanvas";
        private const string BUILTIN_FONT_RESOURCE = "LegacyRuntime.ttf";
        private const int CANVAS_SORTING_ORDER = 32755;

        private const string PATH_TAB = "Tab";
        private const string PATH_DRAWER = "Drawer";

        private const string TAB_LABEL_COLLAPSED = "▼ SourceToMatControlPanel";
        private const string TAB_LABEL_EXPANDED = "▲ SourceToMatControlPanel";
        private const string RESOLUTION_UNKNOWN_FPS_LABEL = "(Unknown)";
        private const string DEFAULT_PATH_ELLIPSIS = "...";
        private const int MAX_DEFAULT_PATH_FILE_NAME_LENGTH = 25;
        private const int DEFAULT_PATH_TAIL_LENGTH = 5;
        private const string DEFAULT_NONE_LABEL = "(None)";
        private const string PATH_PLAY = "Drawer/Viewport/Content/TransportSection/Body/PlayButton";
        private const string PATH_PAUSE = "Drawer/Viewport/Content/TransportSection/Body/PauseButton";
        private const string PATH_STOP = "Drawer/Viewport/Content/TransportSection/Body/StopButton";
        private const string PATH_INITIALIZE = "Drawer/Viewport/Content/TransportSection/Body/InitializeButton";
        private const string PATH_RELEASE = "Drawer/Viewport/Content/TransportSection/Body/ReleaseButton";
        private const string PATH_ROTATE90 = "Drawer/Viewport/Content/TransformSection/Body/Rotate90Toggle";
        private const string PATH_FLIP_VERTICAL = "Drawer/Viewport/Content/TransformSection/Body/FlipVerticalToggle";
        private const string PATH_FLIP_HORIZONTAL = "Drawer/Viewport/Content/TransformSection/Body/FlipHorizontalToggle";
        private const string PATH_CAPABILITY = "Drawer/Viewport/Content/CapabilitySection";
        private const string PATH_IMAGE_SECTION = "Drawer/Viewport/Content/CapabilitySection/ImageSection";
        private const string PATH_IMAGE_PATH =
            "Drawer/Viewport/Content/CapabilitySection/ImageSection/Body/ImagePathDropdownRow/ImagePathDropdown";
        private const string PATH_REPEAT = "Drawer/Viewport/Content/CapabilitySection/ImageSection/Body/RepeatToggle";
        private const string PATH_VIDEO_SECTION = "Drawer/Viewport/Content/CapabilitySection/VideoSection";
        private const string PATH_VIDEO_PATH =
            "Drawer/Viewport/Content/CapabilitySection/VideoSection/Body/VideoPathDropdownRow/VideoPathDropdown";
        private const string PATH_LOOP = "Drawer/Viewport/Content/CapabilitySection/VideoSection/Body/LoopToggle";
        private const string PATH_FRAME_POS_RATIO =
            "Drawer/Viewport/Content/CapabilitySection/VideoSection/Body/FramePosRatioSliderRow/FramePosRatioSlider";
        private const string PATH_CAMERA_SECTION = "Drawer/Viewport/Content/CapabilitySection/CameraSection";
        private const string PATH_DEVICE =
            "Drawer/Viewport/Content/CapabilitySection/CameraSection/Body/DeviceDropdownRow/DeviceDropdown";
        private const string PATH_RESOLUTION =
            "Drawer/Viewport/Content/CapabilitySection/CameraSection/Body/ResolutionDropdownRow/ResolutionDropdown";
        private const string PATH_FRONT_FACING =
            "Drawer/Viewport/Content/CapabilitySection/CameraSection/Body/FrontFacingToggle";

        /// <summary>
        /// Dropdown label for an empty <c>RequestedDeviceName</c> (auto device selection by facing/kind).
        /// </summary>
        private const string DEVICE_AUTO_LABEL = "Auto";
        private const string HELPER_KIND_NOT_CONFIGURED_SUFFIX = " (Not configured)";
        private const float SCRUB_PREVIEW_INTERVAL_SECONDS = 0.25f;
        private const float SCRUB_MIN_RATIO_DELTA = 0.01f;
        private const float SEEK_SETTLE_TIMEOUT_SECONDS = 0.5f;
        private const string PATH_TEXTURE_SECTION = "Drawer/Viewport/Content/CapabilitySection/TextureSection";
        private const string PATH_SOURCE_TEXTURE =
            "Drawer/Viewport/Content/CapabilitySection/TextureSection/Body/SourceTextureDropdownRow/SourceTextureDropdown";
        private const string PATH_MAT_UPDATE_FPS_SECTION =
            "Drawer/Viewport/Content/CapabilitySection/MatUpdateFPSSection";
        private const string PATH_MAT_UPDATE_FPS_DROPDOWN =
            "Drawer/Viewport/Content/CapabilitySection/MatUpdateFPSSection/Body/MatUpdateFPSDropdownRow/MatUpdateFPSDropdown";
        private const string PATH_MULTI_SECTION = "Drawer/Viewport/Content/CapabilitySection/MultiSection";
        private const string PATH_HELPER_KIND =
            "Drawer/Viewport/Content/CapabilitySection/MultiSection/Body/HelperKindDropdownRow/HelperKindDropdown";

        // Public Fields
        [Header("Target")]
        [Tooltip("Optional multi helper, concrete helper, or sibling component. When unset, resolves from this GameObject.")]
        [SerializeField]
        private Component _preferredTarget;

        [Header("Options")]
        [Tooltip("When enabled, Initialize and Release buttons are shown in the transport section.")]
        [SerializeField]
        private bool _showInitializeReleaseButtons = false;

        [Tooltip("When enabled, the drawer starts expanded.")]
        [SerializeField]
        private bool _startExpanded = false;

        [Tooltip(
            "When enabled, configured helper kinds appear first in the helper-kind dropdown; " +
            "unconfigured kinds follow with a (Not configured) suffix. " +
            "When disabled, kinds follow enum order and Custom is omitted when unset.")]
        [SerializeField]
        private bool _configuredHelperKindsFirst = true;

        [Header("Presets (capability UI)")]
        [Tooltip("Inspector presets for image/video paths, camera device/resolution, and source textures. Used by capability sections.")]
        [SerializeField]
        private SourceToMatControlPresets _presets = new SourceToMatControlPresets();

        [Header("Hooks")]
        [Tooltip("Transport hooks (Play / Pause / Stop / Initialize / Release).")]
        [SerializeField]
        private TransportHooks _transportHooks = new TransportHooks();

        [Tooltip("Transform hooks (Rotate90 / FlipVertical / FlipHorizontal).")]
        [SerializeField]
        private TransformHooks _transformHooks = new TransformHooks();

        [Tooltip("Capability hooks (paths, camera, texture, kind, mat-update FPS, seek).")]
        [SerializeField]
        private CapabilityHooks _capabilityHooks = new CapabilityHooks();

        // Private Fields
        private SourceToMatControlTarget _target;
        private Canvas _canvas;
        private GameObject _drawer;
        private RectMask2D _drawerViewportMask;
        private Button _tabButton;
        private Text _tabLabel;
        private Button _playButton;
        private Button _pauseButton;
        private Button _stopButton;
        private Button _initializeButton;
        private Button _releaseButton;
        private Toggle _rotate90Toggle;
        private Toggle _flipVerticalToggle;
        private Toggle _flipHorizontalToggle;
        private GameObject _capabilitySection;
        private GameObject _imageSection;
        private Dropdown _imagePathDropdown;
        private Toggle _repeatToggle;
        private GameObject _videoSection;
        private Dropdown _videoPathDropdown;
        private Toggle _loopToggle;
        private Slider _framePosRatioSlider;
        private GameObject _cameraSection;
        private Dropdown _deviceDropdown;
        private Dropdown _resolutionDropdown;
        private Toggle _frontFacingToggle;
        private GameObject _textureSection;
        private Dropdown _sourceTextureDropdown;
        private GameObject _matUpdateFPSSection;
        private Dropdown _matUpdateFPSDropdown;
        private GameObject _multiSection;
        private Dropdown _helperKindDropdown;
        private readonly List<string> _imagePathValues = new List<string>();
        private readonly List<string> _videoPathValues = new List<string>();
        private readonly List<string> _deviceNameValues = new List<string>();
        private readonly List<ResolutionOption> _resolutionValues = new List<ResolutionOption>();
        private readonly List<Texture> _sourceTextureValues = new List<Texture>();
        private readonly List<float> _matUpdateFPSValues = new List<float>();
        private readonly List<MultiSourceHelperKind> _helperKindValues = new List<MultiSourceHelperKind>();
        private bool _isDrawerExpanded;
        private bool _isSyncing;
        private bool _transportOperationInProgress;
        private bool _areLifecycleEventsWired;
        private bool _areCapabilityCallbacksWired;
        private bool _areFramePosRatioInteractionEventsWired;
        private bool _isFramePosRatioSliderInteracting;
        private bool _hasPendingFramePosRatio;
        private float _pendingFramePosRatio;
        private float _lastAppliedFramePosRatio = -1f;
        private float _scrubApplyTimer;
        private bool _isAwaitingSeekSettle;
        private float _seekSettleTargetRatio;
        private float _seekSettleUntilRealtime;
        private UnityAction _onInitializedHandler;
        private UnityAction<SourceToMatErrorCode, string> _onErrorOccurredHandler;
        private readonly SourceToMatControlPanelDefaults _capabilityDefaults = new SourceToMatControlPanelDefaults();
#if UNITY_6000_5_OR_NEWER
        private EntityId _capabilityDefaultsCaptureTargetId;
#else
        private int _capabilityDefaultsCaptureTargetId;
#endif

        // Public Properties
        /// <summary>
        /// Gets the resolved control target facade, or <see langword="null"/> when unresolved.
        /// </summary>
        public SourceToMatControlTarget Target => _target;

        /// <summary>
        /// Gets the Inspector presets used by capability sections as optional shortcuts after each <c>Default:</c> row.
        /// </summary>
        public SourceToMatControlPresets Presets => _presets;

        /// <summary>
        /// Gets whether the drawer is currently expanded.
        /// </summary>
        public bool IsDrawerExpanded => _isDrawerExpanded;

        /// <summary>
        /// Gets or sets whether configured helper kinds are listed first in the helper-kind dropdown.
        /// </summary>
        public bool ConfiguredHelperKindsFirst
        {
            get => _configuredHelperKindsFirst;
            set => _configuredHelperKindsFirst = value;
        }

        /// <summary>
        /// Gets the capability section root, or <see langword="null"/> when missing from the prefab.
        /// </summary>
        public GameObject CapabilitySection => _capabilitySection;

        /// <summary>
        /// Invoked after Play completes on the helper (awaited).
        /// </summary>
        public UnityEvent OnAfterPlay => EnsureTransportHooks().OnAfterPlay;

        /// <summary>
        /// Invoked after Pause completes on the helper (awaited).
        /// </summary>
        public UnityEvent OnAfterPause => EnsureTransportHooks().OnAfterPause;

        /// <summary>
        /// Invoked after Stop completes on the helper (awaited).
        /// </summary>
        public UnityEvent OnAfterStop => EnsureTransportHooks().OnAfterStop;

        /// <summary>
        /// Invoked after Initialize completes on the helper (awaited).
        /// </summary>
        public UnityEvent OnAfterInitialize => EnsureTransportHooks().OnAfterInitialize;

        /// <summary>
        /// Invoked after Release completes on the helper (awaited).
        /// </summary>
        public UnityEvent OnAfterRelease => EnsureTransportHooks().OnAfterRelease;

        /// <summary>
        /// Invoked after Rotate90Degree is applied to the helper.
        /// </summary>
        public BoolUnityEvent OnRotate90Changed => EnsureTransformHooks().OnRotate90Changed;

        /// <summary>
        /// Invoked after FlipVertical is applied to the helper.
        /// </summary>
        public BoolUnityEvent OnFlipVerticalChanged => EnsureTransformHooks().OnFlipVerticalChanged;

        /// <summary>
        /// Invoked after FlipHorizontal is applied to the helper.
        /// </summary>
        public BoolUnityEvent OnFlipHorizontalChanged => EnsureTransformHooks().OnFlipHorizontalChanged;

        /// <summary>
        /// Invoked after the image file path is applied to the helper.
        /// </summary>
        public StringUnityEvent OnImagePathChanged => EnsureCapabilityHooks().OnImagePathChanged;

        /// <summary>
        /// Invoked after Repeat is applied to the image helper.
        /// </summary>
        public BoolUnityEvent OnRepeatChanged => EnsureCapabilityHooks().OnRepeatChanged;

        /// <summary>
        /// Invoked after the video file path is applied to the helper.
        /// </summary>
        public StringUnityEvent OnVideoPathChanged => EnsureCapabilityHooks().OnVideoPathChanged;

        /// <summary>
        /// Invoked after Loop is applied to the video helper.
        /// </summary>
        public BoolUnityEvent OnLoopChanged => EnsureCapabilityHooks().OnLoopChanged;

        /// <summary>
        /// Invoked after the camera device name is applied to the helper.
        /// </summary>
        public StringUnityEvent OnDeviceChanged => EnsureCapabilityHooks().OnDeviceChanged;

        /// <summary>
        /// Invoked after camera resolution request values are applied to the helper.
        /// </summary>
        public UnityEvent OnResolutionChanged => EnsureCapabilityHooks().OnResolutionChanged;

        /// <summary>
        /// Invoked after RequestedIsFrontFacing is applied to the camera helper.
        /// </summary>
        public BoolUnityEvent OnFrontFacingChanged => EnsureCapabilityHooks().OnFrontFacingChanged;

        /// <summary>
        /// Invoked after SourceTexture is applied to the helper.
        /// </summary>
        public TextureUnityEvent OnSourceTextureChanged => EnsureCapabilityHooks().OnSourceTextureChanged;

        /// <summary>
        /// Invoked after RequestedMatUpdateFPS is applied to the helper.
        /// </summary>
        public FloatUnityEvent OnMatUpdateFPSChanged => EnsureCapabilityHooks().OnMatUpdateFPSChanged;

        /// <summary>
        /// Invoked after FramePosRatio is applied to the helper (including scrubbing).
        /// </summary>
        public FloatUnityEvent OnFramePosRatioChanged => EnsureCapabilityHooks().OnFramePosRatioChanged;

        /// <summary>
        /// Invoked after RequestedHelperKind is applied (int value of MultiSourceHelperKind).
        /// </summary>
        public IntUnityEvent OnHelperKindChanged => EnsureCapabilityHooks().OnHelperKindChanged;

        // Unity Lifecycle Methods
        private void Awake()
        {
            ResolveTarget();
            LoadCanvasFromPrefab();
            WireUiCallbacks();
            ApplyInitializeReleaseVisibility();
            ApplyBuiltinFont();
            SetDrawerExpanded(_startExpanded);
            WireLifecycleEvents();
            RebuildCapabilityUi();
            SyncFromTarget();
        }

        private void Update()
        {
            ProcessPendingFramePosRatioScrub();
            UpdateSeekSettle();
            SyncFramePosRatioSliderFromPlayback();
            SyncDrawerViewportMaskForOpenDropdown();
        }

        private void OnDestroy()
        {
            UnwireLifecycleEvents();
            UnwireUiCallbacks();

            if (_canvas != null)
            {
                Destroy(_canvas.gameObject);
                _canvas = null;
            }
        }

        // Public Methods
        /// <summary>
        /// Re-resolves the helper target from the preferred component or this GameObject.
        /// </summary>
        /// <remarks>
        /// When the resolved target identity changes, inspector-default capability snapshots are captured for
        /// <c>Default:</c> dropdown rows (see <see cref="SourceToMatControlPanelDefaults"/>).
        /// </remarks>
        public void ResolveTarget()
        {
            UnwireLifecycleEvents();
            _target = SourceToMatControlTarget.Resolve(_preferredTarget, this);
            WireLifecycleEvents();
            EnsureCapabilityDefaultsCaptured();
        }

        /// <summary>
        /// Rebuilds capability section visibility and dropdown options from the active helper / MatSource.
        /// For multi targets, section visibility follows <see cref="SourceToMatControlTarget.RequestedHelperKind"/>
        /// so the panel updates even when initialization fails.
        /// </summary>
        /// <remarks>
        /// Ensures inspector-default snapshots are available, then rebuilds each visible dropdown with a leading
        /// <c>Default:</c> row (when applicable) followed by <see cref="Presets"/> and runtime-supported values.
        /// </remarks>
        public void RebuildCapabilityUi()
        {
            if (_capabilitySection == null)
            {
                return;
            }

            EnsureCapabilityDefaultsCaptured();

            bool wasSyncing = _isSyncing;
            _isSyncing = true;
            try
            {
                if (_target == null || !_target.IsValid)
                {
                    SetCapabilityRootVisible(false);
                    return;
                }

                bool showImage;
                bool showVideo;
                bool showCamera;
                bool showTexture;
                bool showMatUpdateFPS;
                bool showMulti = _target.HasRequestedHelperKind;

                if (showMulti)
                {
                    ResolveMultiCapabilityVisibility(
                        _target.RequestedHelperKind,
                        out showImage,
                        out showVideo,
                        out showCamera,
                        out showTexture,
                        out showMatUpdateFPS);
                }
                else
                {
                    showImage = _target.HasImageFileCapability;
                    showVideo = _target.HasVideoFileCapability;
                    showCamera = _target.HasCameraCapability;
                    showTexture = _target.HasTextureCapability;
                    showMatUpdateFPS = _target.HasMatUpdateFPSCapability;
                }

                SetSectionActive(_imageSection, showImage);
                SetSectionActive(_videoSection, showVideo);
                SetSectionActive(_cameraSection, showCamera);
                SetSectionActive(_textureSection, showTexture);
                SetSectionActive(_matUpdateFPSSection, showMatUpdateFPS);
                SetSectionActive(_multiSection, showMulti);
                if (_frontFacingToggle != null)
                {
                    bool showFacing = showCamera
                        && (_target.HasCameraFacingCapability
                            || (showMulti
                                && _target.RequestedHelperKind == MultiSourceHelperKind.WebCamTexture));
                    _frontFacingToggle.gameObject.SetActive(showFacing);
                }

                if (showMulti && _multiSection != null)
                {
                    _multiSection.transform.SetAsFirstSibling();
                }

                SetCapabilityRootVisible(
                    showImage || showVideo || showCamera || showTexture || showMatUpdateFPS || showMulti);

                if (showImage)
                {
                    RebuildImagePathOptions();
                }

                if (showVideo)
                {
                    RebuildVideoPathOptions();
                }

                if (showCamera)
                {
                    RebuildDeviceOptions();
                    RebuildResolutionOptions();
                }

                if (showTexture)
                {
                    RebuildSourceTextureOptions();
                }

                if (showMatUpdateFPS)
                {
                    RebuildMatUpdateFPSOptions();
                }

                if (showMulti)
                {
                    RebuildHelperKindOptions();
                }
            }
            finally
            {
                _isSyncing = wasSyncing;
            }
        }

        private void ResolveMultiCapabilityVisibility(
            MultiSourceHelperKind kind,
            out bool showImage,
            out bool showVideo,
            out bool showCamera,
            out bool showTexture,
            out bool showMatUpdateFPS)
        {
            showImage = false;
            showVideo = false;
            showCamera = false;
            showTexture = false;
            showMatUpdateFPS = false;

            switch (kind)
            {
                case MultiSourceHelperKind.WebCamTexture:
                    showCamera = true;
                    break;
                case MultiSourceHelperKind.VideoCapture:
                case MultiSourceHelperKind.UnityVideoPlayer:
                    showVideo = true;
                    break;
                case MultiSourceHelperKind.ImageFile:
                    showImage = true;
                    showMatUpdateFPS = true;
                    break;
                case MultiSourceHelperKind.AsyncGPUReadback:
                    showTexture = true;
                    showMatUpdateFPS = true;
                    break;
                case MultiSourceHelperKind.Custom:
                    showImage = _target.HasImageFileCapability;
                    showVideo = _target.HasVideoFileCapability;
                    showCamera = _target.HasCameraCapability;
                    showTexture = _target.HasTextureCapability;
                    showMatUpdateFPS = _target.HasMatUpdateFPSCapability;
                    break;
            }
        }

        /// <summary>
        /// Copies transport, transform, and capability state from the helper into the UI without writing back.
        /// </summary>
        public void SyncFromTarget()
        {
            if (_target == null || !_target.IsValid)
            {
                return;
            }

            _isSyncing = true;
            try
            {
                if (_rotate90Toggle != null)
                {
                    _rotate90Toggle.isOn = _target.Rotate90Degree;
                }

                if (_flipVerticalToggle != null)
                {
                    _flipVerticalToggle.isOn = _target.FlipVertical;
                }

                if (_flipHorizontalToggle != null)
                {
                    _flipHorizontalToggle.isOn = _target.FlipHorizontal;
                }

                SyncCapabilityFromTarget();
            }
            finally
            {
                _isSyncing = false;
            }
        }

        /// <summary>
        /// Expands or collapses the drawer.
        /// </summary>
        /// <param name="expanded">Whether the drawer should be visible.</param>
        public void SetDrawerExpanded(bool expanded)
        {
            _isDrawerExpanded = expanded;
            if (_drawer != null)
            {
                _drawer.SetActive(expanded);
            }

            RefreshTabLabel();
        }

        /// <summary>
        /// Toggles drawer expanded state.
        /// </summary>
        public void ToggleDrawer()
        {
            SetDrawerExpanded(!_isDrawerExpanded);
        }

        // Private Methods
        private void LoadCanvasFromPrefab()
        {
            GameObject prefab = Resources.Load<GameObject>(CANVAS_PREFAB_RESOURCE_PATH);
            if (prefab == null)
            {
                Debug.LogError(
                    $"{nameof(SourceToMatControlPanel)}: Failed to load '{CANVAS_PREFAB_RESOURCE_PATH}' from Resources.",
                    this);
                return;
            }

            GameObject canvasObj = Instantiate(prefab);
            canvasObj.name = CANVAS_OBJECT_NAME;

            _canvas = canvasObj.GetComponent<Canvas>();
            if (_canvas == null)
            {
                Debug.LogError(
                    $"{nameof(SourceToMatControlPanel)}: Prefab '{CANVAS_PREFAB_RESOURCE_PATH}' has no Canvas component.",
                    this);
                Destroy(canvasObj);
                return;
            }

            _canvas.overrideSorting = true;
            _canvas.sortingOrder = CANVAS_SORTING_ORDER;

            CacheUiReferences(canvasObj.transform);
            EnsureAllDropdownTemplateSorting();
        }

        private void CacheUiReferences(Transform root)
        {
            _tabButton = FindComponent<Button>(root, PATH_TAB);
            _tabLabel = _tabButton != null ? _tabButton.GetComponentInChildren<Text>(true) : null;
            _drawer = FindGameObject(root, PATH_DRAWER);
            _drawerViewportMask = FindComponent<RectMask2D>(root, "Drawer/Viewport");
            _playButton = FindComponent<Button>(root, PATH_PLAY);
            _pauseButton = FindComponent<Button>(root, PATH_PAUSE);
            _stopButton = FindComponent<Button>(root, PATH_STOP);
            _initializeButton = FindComponent<Button>(root, PATH_INITIALIZE);
            _releaseButton = FindComponent<Button>(root, PATH_RELEASE);
            _rotate90Toggle = FindComponent<Toggle>(root, PATH_ROTATE90);
            _flipVerticalToggle = FindComponent<Toggle>(root, PATH_FLIP_VERTICAL);
            _flipHorizontalToggle = FindComponent<Toggle>(root, PATH_FLIP_HORIZONTAL);
            _capabilitySection = FindGameObject(root, PATH_CAPABILITY);
            _imageSection = FindGameObject(root, PATH_IMAGE_SECTION);
            _imagePathDropdown = FindComponent<Dropdown>(root, PATH_IMAGE_PATH);
            _repeatToggle = FindComponent<Toggle>(root, PATH_REPEAT);
            _videoSection = FindGameObject(root, PATH_VIDEO_SECTION);
            _videoPathDropdown = FindComponent<Dropdown>(root, PATH_VIDEO_PATH);
            _loopToggle = FindComponent<Toggle>(root, PATH_LOOP);
            _framePosRatioSlider = FindComponent<Slider>(root, PATH_FRAME_POS_RATIO);
            _cameraSection = FindGameObject(root, PATH_CAMERA_SECTION);
            _deviceDropdown = FindComponent<Dropdown>(root, PATH_DEVICE);
            _resolutionDropdown = FindComponent<Dropdown>(root, PATH_RESOLUTION);
            _frontFacingToggle = FindComponent<Toggle>(root, PATH_FRONT_FACING);
            _textureSection = FindGameObject(root, PATH_TEXTURE_SECTION);
            _sourceTextureDropdown = FindComponent<Dropdown>(root, PATH_SOURCE_TEXTURE);
            _matUpdateFPSSection = FindGameObject(root, PATH_MAT_UPDATE_FPS_SECTION);
            _matUpdateFPSDropdown = FindComponent<Dropdown>(root, PATH_MAT_UPDATE_FPS_DROPDOWN);
            _multiSection = FindGameObject(root, PATH_MULTI_SECTION);
            _helperKindDropdown = FindComponent<Dropdown>(root, PATH_HELPER_KIND);

            if (_tabButton == null || _drawer == null)
            {
                Debug.LogWarning(
                    $"{nameof(SourceToMatControlPanel)}: Prefab is missing Tab and/or Drawer. " +
                    "Expected child names match the hierarchy documented on this component.",
                    this);
            }

            if (_playButton == null || _pauseButton == null || _stopButton == null)
            {
                Debug.LogWarning(
                    $"{nameof(SourceToMatControlPanel)}: Prefab is missing one or more transport buttons (Play/Pause/Stop).",
                    this);
            }

            if (_rotate90Toggle == null || _flipVerticalToggle == null || _flipHorizontalToggle == null)
            {
                Debug.LogWarning(
                    $"{nameof(SourceToMatControlPanel)}: Prefab is missing one or more transform toggles (Rotate90/FlipVertical/FlipHorizontal).",
                    this);
            }

            if (_capabilitySection == null)
            {
                Debug.LogWarning(
                    $"{nameof(SourceToMatControlPanel)}: Prefab is missing CapabilitySection. " +
                    "Expected child names match the hierarchy documented on this component.",
                    this);
            }
            else if (_framePosRatioSlider == null || _matUpdateFPSSection == null || _matUpdateFPSDropdown == null)
            {
                Debug.LogWarning(
                    $"{nameof(SourceToMatControlPanel)}: Prefab is missing FramePosRatioSlider and/or MatUpdateFPSSection.",
                    this);
            }
        }

        private void EnsureAllDropdownTemplateSorting()
        {
            if (_canvas == null)
            {
                return;
            }

            int templateSortingOrder = CANVAS_SORTING_ORDER + 10;
            Dropdown[] dropdowns = _canvas.GetComponentsInChildren<Dropdown>(true);
            for (int i = 0; i < dropdowns.Length; i++)
            {
                EnsureDropdownTemplateSorting(dropdowns[i], templateSortingOrder);
            }
        }

        private static void EnsureDropdownTemplateSorting(Dropdown dropdown, int sortingOrder)
        {
            if (dropdown == null || dropdown.template == null)
            {
                return;
            }

            GameObject template = dropdown.template.gameObject;
            Canvas canvas = template.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = template.AddComponent<Canvas>();
            }

            // Prefab serialization may drop overrideSorting on inactive Templates; force at runtime.
            canvas.overrideSorting = true;
            canvas.sortingOrder = sortingOrder;

            if (template.GetComponent<GraphicRaycaster>() == null)
            {
                template.AddComponent<GraphicRaycaster>();
            }
        }

        private void WireUiCallbacks()
        {
            if (_tabButton != null)
            {
                _tabButton.onClick.AddListener(OnTabClicked);
            }

            if (_playButton != null)
            {
                _playButton.onClick.AddListener(OnPlayClicked);
            }

            if (_pauseButton != null)
            {
                _pauseButton.onClick.AddListener(OnPauseClicked);
            }

            if (_stopButton != null)
            {
                _stopButton.onClick.AddListener(OnStopClicked);
            }

            if (_initializeButton != null)
            {
                _initializeButton.onClick.AddListener(OnInitializeClicked);
            }

            if (_releaseButton != null)
            {
                _releaseButton.onClick.AddListener(OnReleaseClicked);
            }

            if (_rotate90Toggle != null)
            {
                _rotate90Toggle.onValueChanged.AddListener(OnRotate90ToggleChanged);
            }

            if (_flipVerticalToggle != null)
            {
                _flipVerticalToggle.onValueChanged.AddListener(OnFlipVerticalToggleChanged);
            }

            if (_flipHorizontalToggle != null)
            {
                _flipHorizontalToggle.onValueChanged.AddListener(OnFlipHorizontalToggleChanged);
            }

            WireCapabilityCallbacks();
        }

        private void UnwireUiCallbacks()
        {
            if (_tabButton != null)
            {
                _tabButton.onClick.RemoveListener(OnTabClicked);
            }

            if (_playButton != null)
            {
                _playButton.onClick.RemoveListener(OnPlayClicked);
            }

            if (_pauseButton != null)
            {
                _pauseButton.onClick.RemoveListener(OnPauseClicked);
            }

            if (_stopButton != null)
            {
                _stopButton.onClick.RemoveListener(OnStopClicked);
            }

            if (_initializeButton != null)
            {
                _initializeButton.onClick.RemoveListener(OnInitializeClicked);
            }

            if (_releaseButton != null)
            {
                _releaseButton.onClick.RemoveListener(OnReleaseClicked);
            }

            if (_rotate90Toggle != null)
            {
                _rotate90Toggle.onValueChanged.RemoveListener(OnRotate90ToggleChanged);
            }

            if (_flipVerticalToggle != null)
            {
                _flipVerticalToggle.onValueChanged.RemoveListener(OnFlipVerticalToggleChanged);
            }

            if (_flipHorizontalToggle != null)
            {
                _flipHorizontalToggle.onValueChanged.RemoveListener(OnFlipHorizontalToggleChanged);
            }

            UnwireCapabilityCallbacks();
        }

        private void WireCapabilityCallbacks()
        {
            if (_areCapabilityCallbacksWired)
            {
                return;
            }

            if (_imagePathDropdown != null)
            {
                _imagePathDropdown.onValueChanged.AddListener(OnImagePathDropdownChanged);
            }

            if (_repeatToggle != null)
            {
                _repeatToggle.onValueChanged.AddListener(OnRepeatToggleChanged);
            }

            if (_videoPathDropdown != null)
            {
                _videoPathDropdown.onValueChanged.AddListener(OnVideoPathDropdownChanged);
            }

            if (_loopToggle != null)
            {
                _loopToggle.onValueChanged.AddListener(OnLoopToggleChanged);
            }

            if (_framePosRatioSlider != null)
            {
                _framePosRatioSlider.minValue = 0f;
                _framePosRatioSlider.maxValue = 1f;
                _framePosRatioSlider.wholeNumbers = false;
                _framePosRatioSlider.onValueChanged.AddListener(OnFramePosRatioSliderChanged);
                WireFramePosRatioSliderInteractionEvents();
            }

            if (_deviceDropdown != null)
            {
                _deviceDropdown.onValueChanged.AddListener(OnDeviceDropdownChanged);
            }

            if (_resolutionDropdown != null)
            {
                _resolutionDropdown.onValueChanged.AddListener(OnResolutionDropdownChanged);
            }

            if (_frontFacingToggle != null)
            {
                _frontFacingToggle.onValueChanged.AddListener(OnFrontFacingToggleChanged);
            }

            if (_sourceTextureDropdown != null)
            {
                _sourceTextureDropdown.onValueChanged.AddListener(OnSourceTextureDropdownChanged);
            }

            if (_matUpdateFPSDropdown != null)
            {
                _matUpdateFPSDropdown.onValueChanged.AddListener(OnMatUpdateFPSDropdownChanged);
            }

            if (_helperKindDropdown != null)
            {
                _helperKindDropdown.onValueChanged.AddListener(OnHelperKindDropdownChanged);
            }

            _areCapabilityCallbacksWired = true;
        }

        private void UnwireCapabilityCallbacks()
        {
            if (!_areCapabilityCallbacksWired)
            {
                return;
            }

            if (_imagePathDropdown != null)
            {
                _imagePathDropdown.onValueChanged.RemoveListener(OnImagePathDropdownChanged);
            }

            if (_repeatToggle != null)
            {
                _repeatToggle.onValueChanged.RemoveListener(OnRepeatToggleChanged);
            }

            if (_videoPathDropdown != null)
            {
                _videoPathDropdown.onValueChanged.RemoveListener(OnVideoPathDropdownChanged);
            }

            if (_loopToggle != null)
            {
                _loopToggle.onValueChanged.RemoveListener(OnLoopToggleChanged);
            }

            if (_framePosRatioSlider != null)
            {
                _framePosRatioSlider.onValueChanged.RemoveListener(OnFramePosRatioSliderChanged);
            }

            if (_deviceDropdown != null)
            {
                _deviceDropdown.onValueChanged.RemoveListener(OnDeviceDropdownChanged);
            }

            if (_resolutionDropdown != null)
            {
                _resolutionDropdown.onValueChanged.RemoveListener(OnResolutionDropdownChanged);
            }

            if (_frontFacingToggle != null)
            {
                _frontFacingToggle.onValueChanged.RemoveListener(OnFrontFacingToggleChanged);
            }

            if (_sourceTextureDropdown != null)
            {
                _sourceTextureDropdown.onValueChanged.RemoveListener(OnSourceTextureDropdownChanged);
            }

            if (_matUpdateFPSDropdown != null)
            {
                _matUpdateFPSDropdown.onValueChanged.RemoveListener(OnMatUpdateFPSDropdownChanged);
            }

            if (_helperKindDropdown != null)
            {
                _helperKindDropdown.onValueChanged.RemoveListener(OnHelperKindDropdownChanged);
            }

            _areCapabilityCallbacksWired = false;
        }

        private void ApplyInitializeReleaseVisibility()
        {
            if (_initializeButton != null)
            {
                _initializeButton.gameObject.SetActive(_showInitializeReleaseButtons);
            }

            if (_releaseButton != null)
            {
                _releaseButton.gameObject.SetActive(_showInitializeReleaseButtons);
            }

            RebuildTransportLayoutAfterVisibilityChange();
        }

        private void RebuildTransportLayoutAfterVisibilityChange()
        {
            if (_playButton == null)
            {
                return;
            }

            RectTransform transportBody = _playButton.transform.parent as RectTransform;
            if (transportBody == null)
            {
                return;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(transportBody);

            RectTransform transportSection = transportBody.parent as RectTransform;
            if (transportSection != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(transportSection);
            }

            if (_drawer == null)
            {
                return;
            }

            Transform content = _drawer.transform.Find("Viewport/Content");
            RectTransform contentRect = content as RectTransform;
            if (contentRect != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);
            }
        }

        private void ApplyBuiltinFont()
        {
            if (_canvas == null)
            {
                return;
            }

            Font font = Resources.GetBuiltinResource<Font>(BUILTIN_FONT_RESOURCE);
            if (font == null)
            {
                Debug.LogWarning(
                    $"{nameof(SourceToMatControlPanel)}: Failed to load builtin font '{BUILTIN_FONT_RESOURCE}'.",
                    this);
                return;
            }

            Text[] texts = _canvas.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < texts.Length; i++)
            {
                texts[i].font = font;
            }
        }

        private void WireLifecycleEvents()
        {
            if (_areLifecycleEventsWired || _target == null)
            {
                return;
            }

            if (_onInitializedHandler == null)
            {
                _onInitializedHandler = OnTargetCapabilityNeedsRefresh;
            }

            if (_onErrorOccurredHandler == null)
            {
                _onErrorOccurredHandler = OnTargetErrorOccurred;
            }

            UnityEvent onInitialized = _target.OnInitialized;
            if (onInitialized != null)
            {
                onInitialized.AddListener(_onInitializedHandler);
            }

            SourceToMatErrorUnityEvent onErrorOccurred = _target.OnErrorOccurred;
            if (onErrorOccurred != null)
            {
                onErrorOccurred.AddListener(_onErrorOccurredHandler);
            }

            _areLifecycleEventsWired = true;
        }

        private void UnwireLifecycleEvents()
        {
            if (!_areLifecycleEventsWired || _target == null)
            {
                _areLifecycleEventsWired = false;
                return;
            }

            UnityEvent onInitialized = _target.OnInitialized;
            if (onInitialized != null && _onInitializedHandler != null)
            {
                onInitialized.RemoveListener(_onInitializedHandler);
            }

            SourceToMatErrorUnityEvent onErrorOccurred = _target.OnErrorOccurred;
            if (onErrorOccurred != null && _onErrorOccurredHandler != null)
            {
                onErrorOccurred.RemoveListener(_onErrorOccurredHandler);
            }

            _areLifecycleEventsWired = false;
        }

        private void OnTargetCapabilityNeedsRefresh()
        {
            RebuildCapabilityUi();
            SyncFromTarget();
        }

        private void OnTargetErrorOccurred(SourceToMatErrorCode errorCode, string message)
        {
            OnTargetCapabilityNeedsRefresh();
        }

        private void SyncCapabilityFromTarget()
        {
            if (_target == null || !_target.IsValid)
            {
                return;
            }

            if (_imageSection != null && _imageSection.activeSelf)
            {
                if (_target.TryGetRequestedImageFilePath(out string imagePath))
                {
                    SetDropdownIndex(_imagePathDropdown, FindStringIndex(_imagePathValues, imagePath));
                }

                if (_repeatToggle != null && _target.TryGetRepeat(out bool repeat))
                {
                    _repeatToggle.isOn = repeat;
                }
            }

            if (_videoSection != null && _videoSection.activeSelf)
            {
                if (_target.TryGetRequestedVideoFilePath(out string videoPath))
                {
                    SetDropdownIndex(_videoPathDropdown, FindStringIndex(_videoPathValues, videoPath));
                }

                if (_loopToggle != null && _target.TryGetLoop(out bool loop))
                {
                    _loopToggle.isOn = loop;
                }

                if (_framePosRatioSlider != null && _target.TryGetFramePosRatio(out float ratio))
                {
                    _framePosRatioSlider.SetValueWithoutNotify(Mathf.Clamp01(ratio));
                }
            }

            if (_cameraSection != null && _cameraSection.activeSelf)
            {
                if (_target.TryGetCameraRequest(out string deviceName, out int width, out int height, out float fps))
                {
                    SetDropdownIndex(_deviceDropdown, FindStringIndex(_deviceNameValues, deviceName));
                    SetDropdownIndex(_resolutionDropdown, FindExactResolutionIndex(width, height, fps));
                }

                if (_frontFacingToggle != null
                    && _frontFacingToggle.gameObject.activeSelf
                    && _target.TryGetRequestedIsFrontFacing(out bool isFrontFacing))
                {
                    _frontFacingToggle.isOn = isFrontFacing;
                }
            }

            if (_textureSection != null && _textureSection.activeSelf
                && _target.TryGetSourceTexture(out Texture texture))
            {
                SetDropdownIndex(_sourceTextureDropdown, FindTextureIndex(texture));
            }

            if (_matUpdateFPSSection != null && _matUpdateFPSSection.activeSelf
                && _target.TryGetRequestedMatUpdateFPS(out float matUpdateFps))
            {
                SetDropdownIndex(_matUpdateFPSDropdown, FindMatUpdateFPSIndex(matUpdateFps));
            }

            if (_multiSection != null && _multiSection.activeSelf && _target.HasRequestedHelperKind)
            {
                SetDropdownIndex(_helperKindDropdown, FindHelperKindIndex(_target.RequestedHelperKind));
            }
        }

        private void RebuildImagePathOptions()
        {
            _imagePathValues.Clear();
            List<string> labels = new List<string>();

            SourceToMatControlPresets.PathPreset[] presets =
                _presets != null ? _presets.ImagePathPresets : null;
            AppendPathPresets(presets, _imagePathValues, labels);
            PrependDefaultImagePathOption(labels);

            ApplyDropdownOptions(_imagePathDropdown, labels);
        }

        private void RebuildVideoPathOptions()
        {
            _videoPathValues.Clear();
            List<string> labels = new List<string>();

            SourceToMatControlPresets.PathPreset[] presets =
                _presets != null ? _presets.VideoPathPresets : null;
            AppendPathPresets(presets, _videoPathValues, labels);
            PrependDefaultVideoPathOption(labels);

            ApplyDropdownOptions(_videoPathDropdown, labels);
        }

        private void RebuildDeviceOptions()
        {
            _deviceNameValues.Clear();
            List<string> labels = new List<string>();

            // Always first: empty RequestedDeviceName means auto device selection (facing/kind).
            _deviceNameValues.Add(string.Empty);
            labels.Add(DEVICE_AUTO_LABEL);

            bool usedSupported = false;
            if (_presets == null || _presets.PreferSupportedDevices)
            {
                IReadOnlyList<UnityCameraDeviceInfo> unityDevices = _target.GetSupportedUnityDevices();
                if (unityDevices != null && unityDevices.Count > 0)
                {
                    for (int i = 0; i < unityDevices.Count; i++)
                    {
                        UnityCameraDeviceInfo device = unityDevices[i];
                        string name = device.Name ?? string.Empty;
                        if (string.IsNullOrEmpty(name))
                        {
                            continue;
                        }

                        _deviceNameValues.Add(name);
                        string facing = device.IsFrontFacing ? "Front" : "Back";
                        labels.Add($"{device.Index}: {name} ({facing}, {device.Kind})");
                    }

                    usedSupported = true;
                }
                else
                {
                    IReadOnlyList<CameraDeviceInfo> devices = _target.GetSupportedDevices();
                    if (devices != null && devices.Count > 0)
                    {
                        for (int i = 0; i < devices.Count; i++)
                        {
                            CameraDeviceInfo device = devices[i];
                            string name = device.Name ?? string.Empty;
                            if (string.IsNullOrEmpty(name))
                            {
                                continue;
                            }

                            _deviceNameValues.Add(name);
                            labels.Add($"{device.Index}: {name}");
                        }

                        usedSupported = true;
                    }
                }
            }

            if (!usedSupported && _presets != null && _presets.CameraDevicePresets != null)
            {
                for (int i = 0; i < _presets.CameraDevicePresets.Length; i++)
                {
                    SourceToMatControlPresets.DevicePreset preset = _presets.CameraDevicePresets[i];
                    if (preset == null || string.IsNullOrEmpty(preset.DeviceNameOrIndex))
                    {
                        continue;
                    }

                    _deviceNameValues.Add(preset.DeviceNameOrIndex);
                    labels.Add(string.IsNullOrEmpty(preset.Label) ? preset.DeviceNameOrIndex : preset.Label);
                }
            }

            PrependDefaultDeviceOption(labels);

            ApplyDropdownOptions(_deviceDropdown, labels);
        }

        private void RebuildResolutionOptions()
        {
            _resolutionValues.Clear();
            List<string> labels = new List<string>();

            bool usedSupported = false;
            if (_presets == null || _presets.PreferSupportedResolutions)
            {
                IReadOnlyList<CameraResolution> resolutions =
                    CameraResolutionUtils.NormalizeDistinctSorted(_target.GetSupportedResolutions());
                if (resolutions.Count > 0)
                {
                    for (int i = 0; i < resolutions.Count; i++)
                    {
                        CameraResolution resolution = resolutions[i];
                        AppendResolutionOption(
                            labels,
                            resolution.Width,
                            resolution.Height,
                            resolution.FPS,
                            FormatResolutionLabel(resolution.Width, resolution.Height, resolution.FPS));
                    }

                    usedSupported = true;
                }
            }

            if (!usedSupported)
            {
                SourceToMatControlPresets.ResolutionPreset[] userPresets =
                    _presets != null ? _presets.CameraResolutionPresets : null;
                if (!TryAppendResolutionPresets(userPresets, labels))
                {
                    TryAppendResolutionPresets(SourceToMatControlPresets.BUILT_IN_CAMERA_RESOLUTION_PRESETS, labels);
                }
            }

            PrependDefaultResolutionOption(labels);

            ApplyDropdownOptions(_resolutionDropdown, labels);
        }

        private bool TryAppendResolutionPresets(
            SourceToMatControlPresets.ResolutionPreset[] presets,
            List<string> labels)
        {
            if (presets == null || presets.Length == 0)
            {
                return false;
            }

            var rawResolutions = new List<CameraResolution>(presets.Length);
            for (int i = 0; i < presets.Length; i++)
            {
                SourceToMatControlPresets.ResolutionPreset preset = presets[i];
                if (preset == null || preset.Width <= 0 || preset.Height <= 0)
                {
                    continue;
                }

                rawResolutions.Add(new CameraResolution(preset.Width, preset.Height, preset.Fps));
            }

            if (rawResolutions.Count == 0)
            {
                return false;
            }

            IReadOnlyList<CameraResolution> resolutions =
                CameraResolutionUtils.NormalizeDistinctSorted(rawResolutions);
            for (int i = 0; i < resolutions.Count; i++)
            {
                CameraResolution resolution = resolutions[i];
                string label = ResolveResolutionPresetLabel(presets, resolution);
                AppendResolutionOption(labels, resolution.Width, resolution.Height, resolution.FPS, label);
            }

            return true;
        }

        private static string ResolveResolutionPresetLabel(
            SourceToMatControlPresets.ResolutionPreset[] presets,
            CameraResolution resolution)
        {
            for (int i = 0; i < presets.Length; i++)
            {
                SourceToMatControlPresets.ResolutionPreset preset = presets[i];
                if (preset == null || preset.Width <= 0 || preset.Height <= 0)
                {
                    continue;
                }

                if (!CameraResolutionUtils.AreModesEquivalent(
                        preset.Width,
                        preset.Height,
                        preset.Fps,
                        resolution))
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(preset.Label))
                {
                    return preset.Label;
                }

                break;
            }

            return FormatResolutionLabel(resolution.Width, resolution.Height, resolution.FPS);
        }

        private void AppendResolutionOption(List<string> labels, int width, int height, float fps, string label)
        {
            _resolutionValues.Add(new ResolutionOption
            {
                Width = width,
                Height = height,
                Fps = fps,
            });
            labels.Add(label);
        }

        private void RebuildSourceTextureOptions()
        {
            _sourceTextureValues.Clear();
            List<string> labels = new List<string>();

            SourceToMatControlPresets.TexturePreset[] presets =
                _presets != null ? _presets.SourceTexturePresets : null;
            if (presets != null)
            {
                for (int i = 0; i < presets.Length; i++)
                {
                    SourceToMatControlPresets.TexturePreset preset = presets[i];
                    if (preset == null || preset.Texture == null)
                    {
                        continue;
                    }

                    _sourceTextureValues.Add(preset.Texture);
                    labels.Add(string.IsNullOrEmpty(preset.Label) ? preset.Texture.name : preset.Label);
                }
            }

            PrependDefaultSourceTextureOption(labels);

            ApplyDropdownOptions(_sourceTextureDropdown, labels);
        }

        private void RebuildMatUpdateFPSOptions()
        {
            _matUpdateFPSValues.Clear();
            List<string> labels = new List<string>();

            SourceToMatControlPresets.MatUpdateFPSPreset[] userPresets =
                _presets != null ? _presets.MatUpdateFPSPresets : null;
            if (!TryAppendMatUpdateFPSPresets(userPresets, labels))
            {
                TryAppendMatUpdateFPSPresets(SourceToMatControlPresets.BUILT_IN_MAT_UPDATE_FPS_PRESETS, labels);
            }

            PrependDefaultMatUpdateFPSOption(labels);

            ApplyDropdownOptions(_matUpdateFPSDropdown, labels);
        }

        private bool TryAppendMatUpdateFPSPresets(
            SourceToMatControlPresets.MatUpdateFPSPreset[] presets,
            List<string> labels)
        {
            if (presets == null || presets.Length == 0)
            {
                return false;
            }

            bool appended = false;
            for (int i = 0; i < presets.Length; i++)
            {
                SourceToMatControlPresets.MatUpdateFPSPreset preset = presets[i];
                if (preset == null)
                {
                    continue;
                }

                _matUpdateFPSValues.Add(preset.Fps);
                labels.Add(string.IsNullOrEmpty(preset.Label)
                    ? FormatMatUpdateFPSLabel(preset.Fps)
                    : preset.Label);
                appended = true;
            }

            return appended;
        }

        private void RebuildHelperKindOptions()
        {
            _helperKindValues.Clear();
            List<string> labels = new List<string>();

            if (_target == null || !_target.IsValid || !_target.IsMulti)
            {
                ApplyDropdownOptions(_helperKindDropdown, labels);
                return;
            }

            if (_configuredHelperKindsFirst)
            {
                List<MultiSourceHelperKind> configuredKinds = new List<MultiSourceHelperKind>();
                List<MultiSourceHelperKind> unconfiguredKinds = new List<MultiSourceHelperKind>();

                foreach (MultiSourceHelperKind kind in Enum.GetValues(typeof(MultiSourceHelperKind)))
                {
                    if (!_target.ShouldShowHelperKindInDropdown(kind))
                    {
                        continue;
                    }

                    if (_target.IsHelperKindConfigured(kind))
                    {
                        configuredKinds.Add(kind);
                    }
                    else
                    {
                        unconfiguredKinds.Add(kind);
                    }
                }

                AppendHelperKindDropdownEntries(configuredKinds, labels, appendNotConfiguredSuffix: false);
                AppendHelperKindDropdownEntries(unconfiguredKinds, labels, appendNotConfiguredSuffix: true);
            }
            else
            {
                foreach (MultiSourceHelperKind kind in Enum.GetValues(typeof(MultiSourceHelperKind)))
                {
                    if (!_target.ShouldShowHelperKindInDropdown(kind))
                    {
                        continue;
                    }

                    _helperKindValues.Add(kind);
                    labels.Add(kind.ToString());
                }
            }

            ApplyDropdownOptions(_helperKindDropdown, labels);
        }

        private void AppendHelperKindDropdownEntries(
            List<MultiSourceHelperKind> kinds,
            List<string> labels,
            bool appendNotConfiguredSuffix)
        {
            for (int i = 0; i < kinds.Count; i++)
            {
                MultiSourceHelperKind kind = kinds[i];
                _helperKindValues.Add(kind);
                labels.Add(appendNotConfiguredSuffix
                    ? kind + HELPER_KIND_NOT_CONFIGURED_SUFFIX
                    : kind.ToString());
            }
        }

        private void OnTabClicked()
        {
            ToggleDrawer();
        }

        private void RefreshTabLabel()
        {
            if (_tabLabel == null)
            {
                return;
            }

            _tabLabel.text = _isDrawerExpanded ? TAB_LABEL_EXPANDED : TAB_LABEL_COLLAPSED;
        }

        private async void OnPlayClicked()
        {
            await RunTransportOperationAsync(
                target => target.PlayAsync(),
                OnAfterPlay);
        }

        private async void OnPauseClicked()
        {
            await RunTransportOperationAsync(
                target => target.PauseAsync(),
                OnAfterPause);
        }

        private async void OnStopClicked()
        {
            await RunTransportOperationAsync(
                target => target.StopAsync(),
                OnAfterStop);
        }

        private async void OnInitializeClicked()
        {
            await RunTransportOperationAsync(
                target => target.InitializeAsync(),
                OnAfterInitialize);
        }

        private async void OnReleaseClicked()
        {
            await RunTransportOperationAsync(
                target => target.ReleaseAsync(),
                OnAfterRelease);
        }

        private async Task RunTransportOperationAsync(
            Func<SourceToMatControlTarget, Task> operation,
            UnityEvent afterEvent)
        {
            if (_transportOperationInProgress)
            {
                return;
            }

            if (!TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            _transportOperationInProgress = true;
            SetTransportButtonsInteractable(false);
            try
            {
                await operation(target);
                afterEvent.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogException(ex, this);
            }
            finally
            {
                _transportOperationInProgress = false;
                SetTransportButtonsInteractable(true);
            }
        }

        private void SetTransportButtonsInteractable(bool interactable)
        {
            if (_playButton != null)
            {
                _playButton.interactable = interactable;
            }

            if (_pauseButton != null)
            {
                _pauseButton.interactable = interactable;
            }

            if (_stopButton != null)
            {
                _stopButton.interactable = interactable;
            }

            if (_initializeButton != null)
            {
                _initializeButton.interactable = interactable;
            }

            if (_releaseButton != null)
            {
                _releaseButton.interactable = interactable;
            }
        }

        private void OnRotate90ToggleChanged(bool isOn)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (target.Rotate90Degree == isOn)
            {
                return;
            }

            target.Rotate90Degree = isOn;
            OnRotate90Changed.Invoke(isOn);
        }

        private void OnFlipVerticalToggleChanged(bool isOn)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (target.FlipVertical == isOn)
            {
                return;
            }

            target.FlipVertical = isOn;
            OnFlipVerticalChanged.Invoke(isOn);
        }

        private void OnFlipHorizontalToggleChanged(bool isOn)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (target.FlipHorizontal == isOn)
            {
                return;
            }

            target.FlipHorizontal = isOn;
            OnFlipHorizontalChanged.Invoke(isOn);
        }

        private void OnImagePathDropdownChanged(int index)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (index < 0 || index >= _imagePathValues.Count)
            {
                return;
            }

            string path = _imagePathValues[index];
            if (target.TryGetRequestedImageFilePath(out string current) && current == path)
            {
                return;
            }

            if (!target.TrySetRequestedImageFilePath(path))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            TryInitializeAfterHeavyCapabilityChangeAsync(target);
            OnImagePathChanged.Invoke(path);
        }

        private void OnRepeatToggleChanged(bool isOn)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (target.TryGetRepeat(out bool current) && current == isOn)
            {
                return;
            }

            if (!target.TrySetRepeat(isOn))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            OnRepeatChanged.Invoke(isOn);
        }

        private void OnVideoPathDropdownChanged(int index)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (index < 0 || index >= _videoPathValues.Count)
            {
                return;
            }

            string path = _videoPathValues[index];
            if (target.TryGetRequestedVideoFilePath(out string current) && current == path)
            {
                return;
            }

            if (!target.TrySetRequestedVideoFilePath(path))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            TryInitializeAfterHeavyCapabilityChangeAsync(target);
            OnVideoPathChanged.Invoke(path);
        }

        private void OnLoopToggleChanged(bool isOn)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (target.TryGetLoop(out bool current) && current == isOn)
            {
                return;
            }

            if (!target.TrySetLoop(isOn))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            OnLoopChanged.Invoke(isOn);
        }

        private void OnFramePosRatioSliderChanged(float value)
        {
            if (_isSyncing || !TryGetValidTarget(out _))
            {
                return;
            }

            float clamped = Mathf.Clamp01(value);
            if (_isFramePosRatioSliderInteracting)
            {
                bool isFirstPendingSample = !_hasPendingFramePosRatio;
                _pendingFramePosRatio = clamped;
                _hasPendingFramePosRatio = true;

                if (isFirstPendingSample)
                {
                    ApplyFramePosRatioToHelper(clamped);
                    _scrubApplyTimer = 0f;
                }

                return;
            }

            ApplyFramePosRatioToHelper(clamped);
        }

        private void OnFramePosRatioSliderInteractionBegan()
        {
            _isFramePosRatioSliderInteracting = true;
            _scrubApplyTimer = 0f;
            _hasPendingFramePosRatio = false;

            if (TryGetValidTarget(out SourceToMatControlTarget target)
                && target.TryGetFramePosRatio(out float current))
            {
                _lastAppliedFramePosRatio = current;
            }
            else
            {
                _lastAppliedFramePosRatio = -1f;
            }
        }

        private void OnFramePosRatioSliderInteractionEnded()
        {
            _isFramePosRatioSliderInteracting = false;
            FlushPendingFramePosRatio();
            _hasPendingFramePosRatio = false;
            _scrubApplyTimer = 0f;
        }

        private void ProcessPendingFramePosRatioScrub()
        {
            if (!_hasPendingFramePosRatio
                || !_isFramePosRatioSliderInteracting
                || _isSyncing
                || !TryGetValidTarget(out _))
            {
                return;
            }

            _scrubApplyTimer += Time.unscaledDeltaTime;
            if (!ShouldApplyScrubPreview(_pendingFramePosRatio))
            {
                return;
            }

            ApplyFramePosRatioToHelper(_pendingFramePosRatio);
            _scrubApplyTimer = 0f;
        }

        private void FlushPendingFramePosRatio()
        {
            if (!_hasPendingFramePosRatio || !TryGetValidTarget(out _))
            {
                return;
            }

            ApplyFramePosRatioToHelper(_pendingFramePosRatio);
        }

        private bool ShouldApplyScrubPreview(float pendingRatio)
        {
            if (_scrubApplyTimer < SCRUB_PREVIEW_INTERVAL_SECONDS)
            {
                return false;
            }

            if (_lastAppliedFramePosRatio >= 0f
                && Mathf.Abs(pendingRatio - _lastAppliedFramePosRatio) < SCRUB_MIN_RATIO_DELTA)
            {
                return false;
            }

            return true;
        }

        private void ApplyFramePosRatioToHelper(float ratio)
        {
            if (!TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            float clamped = Mathf.Clamp01(ratio);

            // Already applied this scrub target. Do not re-seek on pointer-up after a hold:
            // playback may have advanced while the slider stayed put, and comparing to the live
            // VideoPlayer position would incorrectly force another (often backward) seek.
            if (_lastAppliedFramePosRatio >= 0f
                && Mathf.Abs(clamped - _lastAppliedFramePosRatio) < SCRUB_MIN_RATIO_DELTA)
            {
                return;
            }

            if (!target.TrySetFramePosRatio(clamped))
            {
                return;
            }

            _lastAppliedFramePosRatio = clamped;
            BeginSeekSettle(clamped);
            OnFramePosRatioChanged.Invoke(clamped);
        }

        private void BeginSeekSettle(float targetRatio)
        {
            _seekSettleTargetRatio = Mathf.Clamp01(targetRatio);
            _isAwaitingSeekSettle = true;
            _seekSettleUntilRealtime = Time.unscaledTime + SEEK_SETTLE_TIMEOUT_SECONDS;
        }

        private void UpdateSeekSettle()
        {
            if (!_isAwaitingSeekSettle)
            {
                return;
            }

            if (_target != null
                && _target.IsValid
                && _target.TryGetFramePosRatio(out float current)
                && Mathf.Abs(current - _seekSettleTargetRatio) < SCRUB_MIN_RATIO_DELTA)
            {
                _isAwaitingSeekSettle = false;
                return;
            }

            if (Time.unscaledTime >= _seekSettleUntilRealtime)
            {
                _isAwaitingSeekSettle = false;
            }
        }

        private void WireFramePosRatioSliderInteractionEvents()
        {
            if (_framePosRatioSlider == null || _areFramePosRatioInteractionEventsWired)
            {
                return;
            }

            EventTrigger trigger = _framePosRatioSlider.gameObject.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = _framePosRatioSlider.gameObject.AddComponent<EventTrigger>();
            }

            AddFramePosRatioSliderEventTriggerEntry(trigger, EventTriggerType.PointerDown, OnFramePosRatioSliderInteractionBegan);
            AddFramePosRatioSliderEventTriggerEntry(trigger, EventTriggerType.PointerUp, OnFramePosRatioSliderInteractionEnded);
            AddFramePosRatioSliderEventTriggerEntry(trigger, EventTriggerType.BeginDrag, OnFramePosRatioSliderInteractionBegan);
            AddFramePosRatioSliderEventTriggerEntry(trigger, EventTriggerType.EndDrag, OnFramePosRatioSliderInteractionEnded);
            _areFramePosRatioInteractionEventsWired = true;
        }

        private static void AddFramePosRatioSliderEventTriggerEntry(
            EventTrigger trigger,
            EventTriggerType eventType,
            UnityAction callback)
        {
            EventTrigger.Entry entry = new EventTrigger.Entry
            {
                eventID = eventType,
            };
            entry.callback.AddListener((data) => callback());
            trigger.triggers.Add(entry);
        }

        private void OnMatUpdateFPSDropdownChanged(int index)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (index < 0 || index >= _matUpdateFPSValues.Count)
            {
                return;
            }

            float fps = _matUpdateFPSValues[index];
            if (target.TryGetRequestedMatUpdateFPS(out float current) && Mathf.Approximately(current, fps))
            {
                return;
            }

            if (!target.TrySetRequestedMatUpdateFPS(fps))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            OnMatUpdateFPSChanged.Invoke(fps);
        }

        private void OnDeviceDropdownChanged(int index)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (index < 0 || index >= _deviceNameValues.Count)
            {
                return;
            }

            string deviceName = _deviceNameValues[index];
            if (target.TryGetCameraRequest(out string current, out _, out _, out _) && current == deviceName)
            {
                return;
            }

            if (!target.TrySetRequestedDeviceName(deviceName))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            OnDeviceChanged.Invoke(deviceName);

            // Device change can alter SupportedResolutions; refresh options then re-sync selection.
            _isSyncing = true;
            try
            {
                RebuildResolutionOptions();
                SyncCapabilityFromTarget();
            }
            finally
            {
                _isSyncing = false;
            }

            TryInitializeAfterHeavyCapabilityChangeAsync(target);
        }

        private void OnResolutionDropdownChanged(int index)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (index < 0 || index >= _resolutionValues.Count)
            {
                return;
            }

            ResolutionOption option = _resolutionValues[index];
            if (target.TryGetCameraRequest(out _, out int width, out int height, out float fps)
                && width == option.Width
                && height == option.Height
                && (option.Fps <= 0f || Mathf.Approximately(fps, option.Fps)))
            {
                return;
            }

            if (!target.TrySetRequestedCameraResolution(option.Width, option.Height, option.Fps))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            TryInitializeAfterHeavyCapabilityChangeAsync(target);
            OnResolutionChanged.Invoke();
        }

        private void OnFrontFacingToggleChanged(bool isOn)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (target.TryGetRequestedIsFrontFacing(out bool current) && current == isOn)
            {
                return;
            }

            if (!target.TrySetRequestedIsFrontFacing(isOn))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            TryInitializeAfterHeavyCapabilityChangeAsync(target);
            OnFrontFacingChanged.Invoke(isOn);
        }

        private void OnSourceTextureDropdownChanged(int index)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (index < 0 || index >= _sourceTextureValues.Count)
            {
                return;
            }

            Texture texture = _sourceTextureValues[index];
            if (target.TryGetSourceTexture(out Texture current) && current == texture)
            {
                return;
            }

            if (!target.TrySetSourceTexture(texture))
            {
                return;
            }

            PullPerKindSettingsAfterCapabilityChange(target);
            TryInitializeAfterHeavyCapabilityChangeAsync(target);
            OnSourceTextureChanged.Invoke(texture);
        }

        private void OnHelperKindDropdownChanged(int index)
        {
            if (_isSyncing || !TryGetValidTarget(out SourceToMatControlTarget target))
            {
                return;
            }

            if (!target.HasRequestedHelperKind || index < 0 || index >= _helperKindValues.Count)
            {
                return;
            }

            MultiSourceHelperKind kind = _helperKindValues[index];
            if (target.RequestedHelperKind == kind)
            {
                return;
            }

            target.RequestedHelperKind = kind;
            OnHelperKindChanged.Invoke((int)kind);

            // Update sections from RequestedHelperKind immediately (do not wait for OnInitialized).
            RebuildCapabilityUi();
            if (target.IsActiveHelperMatchingRequestedKind)
            {
                SyncFromTarget();
            }
        }

        private void SyncFramePosRatioSliderFromPlayback()
        {
            if (_isSyncing
                || _isFramePosRatioSliderInteracting
                || _framePosRatioSlider == null
                || _videoSection == null
                || !_videoSection.activeInHierarchy
                || _target == null
                || !_target.IsValid
                || !_target.IsPlaying)
            {
                return;
            }

            if (_isAwaitingSeekSettle)
            {
                float settledTarget = Mathf.Clamp01(_seekSettleTargetRatio);
                if (!Mathf.Approximately(_framePosRatioSlider.value, settledTarget))
                {
                    // Keep the requested scrub position until VideoPlayer.frame catches up.
                    _framePosRatioSlider.SetValueWithoutNotify(settledTarget);
                }

                return;
            }

            if (!_target.TryGetFramePosRatio(out float ratio))
            {
                return;
            }

            float clamped = Mathf.Clamp01(ratio);
            if (!Mathf.Approximately(_framePosRatioSlider.value, clamped))
            {
                // Playback follow must not fire OnFramePosRatioChanged.
                _framePosRatioSlider.SetValueWithoutNotify(clamped);
            }
        }

        private void SyncDrawerViewportMaskForOpenDropdown()
        {
            if (_drawerViewportMask == null)
            {
                return;
            }

            int templateSortingOrder = CANVAS_SORTING_ORDER + 10;
            bool dropdownListOpen =
                FixOpenDropdownListSorting(_imagePathDropdown, templateSortingOrder)
                || FixOpenDropdownListSorting(_videoPathDropdown, templateSortingOrder)
                || FixOpenDropdownListSorting(_deviceDropdown, templateSortingOrder)
                || FixOpenDropdownListSorting(_resolutionDropdown, templateSortingOrder)
                || FixOpenDropdownListSorting(_sourceTextureDropdown, templateSortingOrder)
                || FixOpenDropdownListSorting(_matUpdateFPSDropdown, templateSortingOrder)
                || FixOpenDropdownListSorting(_helperKindDropdown, templateSortingOrder);

            // RectMask2D clips nested dropdown lists and blocks item clicks; disable while a list is open.
            if (_drawerViewportMask.enabled == dropdownListOpen)
            {
                _drawerViewportMask.enabled = !dropdownListOpen;
            }
        }

        private static bool FixOpenDropdownListSorting(Dropdown dropdown, int sortingOrder)
        {
            if (dropdown == null)
            {
                return false;
            }

            Transform root = dropdown.transform;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                // Active list instance (Template stays inactive; runtime list is active).
                if (child == dropdown.template || !child.gameObject.activeSelf)
                {
                    continue;
                }

                string childName = child.name;
                if (childName != "Dropdown List"
                    && !childName.StartsWith("Template", StringComparison.Ordinal))
                {
                    continue;
                }

                Canvas canvas = child.GetComponent<Canvas>();
                if (canvas == null)
                {
                    canvas = child.gameObject.AddComponent<Canvas>();
                }

                canvas.overrideSorting = true;
                canvas.sortingOrder = sortingOrder;

                if (child.GetComponent<GraphicRaycaster>() == null)
                {
                    child.gameObject.AddComponent<GraphicRaycaster>();
                }

                return true;
            }

            return false;
        }

        private TransportHooks EnsureTransportHooks()
        {
            if (_transportHooks == null)
            {
                _transportHooks = new TransportHooks();
            }

            return _transportHooks;
        }

        private TransformHooks EnsureTransformHooks()
        {
            if (_transformHooks == null)
            {
                _transformHooks = new TransformHooks();
            }

            return _transformHooks;
        }

        private CapabilityHooks EnsureCapabilityHooks()
        {
            if (_capabilityHooks == null)
            {
                _capabilityHooks = new CapabilityHooks();
            }

            return _capabilityHooks;
        }

        private static void PullPerKindSettingsAfterCapabilityChange(SourceToMatControlTarget target)
        {
            if (target == null || !target.IsValid)
            {
                return;
            }

            target.PullPerKindSettingsFromActiveHelper();
        }

        private async void TryInitializeAfterHeavyCapabilityChangeAsync(SourceToMatControlTarget target)
        {
            if (target == null || !target.IsValid || target.IsInitialized)
            {
                return;
            }

            await RunTransportOperationAsync(
                t => t.InitializeAsync(),
                OnAfterInitialize);
        }

        private bool TryGetValidTarget(out SourceToMatControlTarget target)
        {
            if (_target == null || !_target.IsValid)
            {
                ResolveTarget();
            }

            target = _target;
            if (target == null || !target.IsValid)
            {
                Debug.LogWarning(
                    $"{nameof(SourceToMatControlPanel)}: No MultiSourceToMatHelper or SourceToMatHelperBase resolved. " +
                    "Assign Preferred Target or place the panel on the same GameObject as the helper.",
                    this);
                return false;
            }

            return true;
        }

        private void SetCapabilityRootVisible(bool visible)
        {
            if (_capabilitySection != null)
            {
                _capabilitySection.SetActive(visible);
            }
        }

        private static void SetSectionActive(GameObject section, bool active)
        {
            if (section != null)
            {
                section.SetActive(active);
            }
        }

        private void EnsureCapabilityDefaultsCaptured()
        {
            if (_target == null || !_target.IsValid)
            {
#if UNITY_6000_5_OR_NEWER
                _capabilityDefaultsCaptureTargetId = default;
#else
                _capabilityDefaultsCaptureTargetId = 0;
#endif
                return;
            }

#if UNITY_6000_5_OR_NEWER
            EntityId targetId = _target.GetCaptureIdentity();
#else
            int targetId = _target.GetCaptureIdentity();
#endif
            if (targetId == _capabilityDefaultsCaptureTargetId && _capabilityDefaults.IsCaptured)
            {
                return;
            }

            _capabilityDefaultsCaptureTargetId = targetId;
            _capabilityDefaults.CaptureFrom(_target);
        }

        private void PrependDefaultImagePathOption(List<string> labels)
        {
            if (_capabilityDefaults.TryGetDefaultImagePath(_target, out string path))
            {
                string normalizedPath = path ?? string.Empty;
                _imagePathValues.Insert(0, normalizedPath);
                labels.Insert(0, FormatDefaultPathLabel(normalizedPath));
            }
        }

        private void PrependDefaultVideoPathOption(List<string> labels)
        {
            if (_capabilityDefaults.TryGetDefaultVideoPath(_target, out string path))
            {
                string normalizedPath = path ?? string.Empty;
                _videoPathValues.Insert(0, normalizedPath);
                labels.Insert(0, FormatDefaultPathLabel(normalizedPath));
            }
        }

        private void PrependDefaultDeviceOption(List<string> labels)
        {
            if (_capabilityDefaults.TryGetDefaultDeviceName(_target, out string deviceName)
                && !string.IsNullOrEmpty(deviceName))
            {
                // Keep Auto at index 0; empty default device names use Auto instead of a separate entry.
                _deviceNameValues.Insert(1, deviceName);
                labels.Insert(1, FormatDefaultDeviceLabel(deviceName));
            }
        }

        private void PrependDefaultResolutionOption(List<string> labels)
        {
            if (_capabilityDefaults.TryGetDefaultResolution(
                    _target,
                    out int width,
                    out int height,
                    out float fps))
            {
                _resolutionValues.Insert(0, new ResolutionOption
                {
                    Width = width,
                    Height = height,
                    Fps = fps,
                });
                labels.Insert(0, FormatDefaultResolutionLabel(width, height, fps));
            }
        }

        private void PrependDefaultSourceTextureOption(List<string> labels)
        {
            if (_capabilityDefaults.TryGetDefaultSourceTexture(_target, out Texture texture))
            {
                _sourceTextureValues.Insert(0, texture);
                labels.Insert(0, FormatDefaultTextureLabel(texture));
            }
        }

        private void PrependDefaultMatUpdateFPSOption(List<string> labels)
        {
            if (_capabilityDefaults.TryGetDefaultMatUpdateFPS(_target, out float fps))
            {
                _matUpdateFPSValues.Insert(0, fps);
                labels.Insert(0, FormatDefaultMatUpdateFPSLabel(fps));
            }
        }

        private static void AppendPathPresets(
            SourceToMatControlPresets.PathPreset[] presets,
            List<string> values,
            List<string> labels)
        {
            if (presets == null)
            {
                return;
            }

            for (int i = 0; i < presets.Length; i++)
            {
                SourceToMatControlPresets.PathPreset preset = presets[i];
                if (preset == null || string.IsNullOrEmpty(preset.Path))
                {
                    continue;
                }

                values.Add(preset.Path);
                labels.Add(string.IsNullOrEmpty(preset.Label) ? preset.Path : preset.Label);
            }
        }

        private static void ApplyDropdownOptions(Dropdown dropdown, List<string> labels)
        {
            if (dropdown == null)
            {
                return;
            }

            dropdown.ClearOptions();
            if (labels != null && labels.Count > 0)
            {
                dropdown.AddOptions(labels);
            }

            dropdown.RefreshShownValue();
        }

        private static void SetDropdownIndex(Dropdown dropdown, int index)
        {
            if (dropdown == null)
            {
                return;
            }

            if (dropdown.options == null || dropdown.options.Count == 0)
            {
                return;
            }

            if (index < 0 || index >= dropdown.options.Count)
            {
                index = 0;
            }

            dropdown.SetValueWithoutNotify(index);
            dropdown.RefreshShownValue();
        }

        private static int FindStringIndex(List<string> values, string value)
        {
            if (values == null || values.Count == 0)
            {
                return -1;
            }

            string normalized = value ?? string.Empty;
            for (int i = 0; i < values.Count; i++)
            {
                if (string.Equals(values[i] ?? string.Empty, normalized, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        private int FindExactResolutionIndex(int width, int height, float fps)
        {
            for (int i = 0; i < _resolutionValues.Count; i++)
            {
                ResolutionOption option = _resolutionValues[i];
                if (option.Width != width || option.Height != height)
                {
                    continue;
                }

                if (Mathf.Approximately(option.Fps, fps))
                {
                    return i;
                }
            }

            return -1;
        }

        private int FindMatUpdateFPSIndex(float fps)
        {
            for (int i = 0; i < _matUpdateFPSValues.Count; i++)
            {
                if (Mathf.Approximately(_matUpdateFPSValues[i], fps))
                {
                    return i;
                }
            }

            return -1;
        }

        private static string FormatMatUpdateFPSLabel(float fps)
        {
            if (fps <= 0f)
            {
                return "Every Tick";
            }

            return fps.ToString("0.###");
        }

        private static string FormatDefaultMatUpdateFPSLabel(float fps)
        {
            return $"Default: {FormatMatUpdateFPSLabel(fps)}";
        }

        private static string FormatDefaultResolutionLabel(int width, int height, float fps)
        {
            return $"Default: {FormatResolutionLabel(width, height, fps)}";
        }

        private static string FormatDefaultTextureLabel(Texture texture)
        {
            if (texture == null)
            {
                return $"Default: {DEFAULT_NONE_LABEL}";
            }

            string name = texture.name;
            return string.IsNullOrEmpty(name) ? "Default: (Texture)" : $"Default: {name}";
        }

        private static string FormatDefaultDeviceLabel(string deviceName)
        {
            return $"Default: {deviceName}";
        }

        private int FindTextureIndex(Texture texture)
        {
            for (int i = 0; i < _sourceTextureValues.Count; i++)
            {
                if (_sourceTextureValues[i] == texture)
                {
                    return i;
                }
            }

            return -1;
        }

        private int FindHelperKindIndex(MultiSourceHelperKind kind)
        {
            for (int i = 0; i < _helperKindValues.Count; i++)
            {
                if (_helperKindValues[i] == kind)
                {
                    return i;
                }
            }

            return -1;
        }

        private static string FormatDefaultPathLabel(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return $"Default: {DEFAULT_NONE_LABEL}";
            }

            string fileName = ExtractFileName(path);
            return $"Default: {TruncateDefaultPathFileName(fileName)}";
        }

        private static string ExtractFileName(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            int separatorIndex = Math.Max(path.LastIndexOf('/'), path.LastIndexOf('\\'));
            string fileName = separatorIndex >= 0 ? path.Substring(separatorIndex + 1) : path;

            int queryIndex = fileName.IndexOf('?');
            int fragmentIndex = fileName.IndexOf('#');
            int suffixIndex = queryIndex >= 0 && fragmentIndex >= 0
                ? Math.Min(queryIndex, fragmentIndex)
                : Math.Max(queryIndex, fragmentIndex);

            return suffixIndex >= 0 ? fileName.Substring(0, suffixIndex) : fileName;
        }

        private static string TruncateDefaultPathFileName(string fileName)
        {
            if (fileName.Length <= MAX_DEFAULT_PATH_FILE_NAME_LENGTH)
            {
                return fileName;
            }

            int extensionIndex = fileName.LastIndexOf('.');
            if (extensionIndex <= 0)
            {
                extensionIndex = fileName.Length;
            }

            string nameWithoutExtension = fileName.Substring(0, extensionIndex);
            string extension = fileName.Substring(extensionIndex);
            int availableNameLength = MAX_DEFAULT_PATH_FILE_NAME_LENGTH
                - DEFAULT_PATH_ELLIPSIS.Length
                - extension.Length;

            if (availableNameLength <= 0)
            {
                return fileName.Substring(0, MAX_DEFAULT_PATH_FILE_NAME_LENGTH - DEFAULT_PATH_ELLIPSIS.Length)
                    + DEFAULT_PATH_ELLIPSIS;
            }

            int tailLength = Math.Min(DEFAULT_PATH_TAIL_LENGTH, availableNameLength);
            int headLength = availableNameLength - tailLength;

            return nameWithoutExtension.Substring(0, headLength)
                + DEFAULT_PATH_ELLIPSIS
                + nameWithoutExtension.Substring(nameWithoutExtension.Length - tailLength)
                + extension;
        }

        private static string FormatResolutionLabel(int width, int height, float fps)
        {
            if (fps > 0f)
            {
                return $"{width}x{height} @ {fps:0.###}";
            }

            return $"{width}x{height} @ {RESOLUTION_UNKNOWN_FPS_LABEL}";
        }

        private static GameObject FindGameObject(Transform root, string relativePath)
        {
            Transform found = root.Find(relativePath);
            return found != null ? found.gameObject : null;
        }

        private static T FindComponent<T>(Transform root, string relativePath) where T : Component
        {
            Transform found = root.Find(relativePath);
            if (found == null)
            {
                return null;
            }

            return found.GetComponent<T>();
        }
    }
}
