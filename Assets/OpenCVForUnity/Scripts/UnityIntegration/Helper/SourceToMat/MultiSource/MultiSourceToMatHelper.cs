using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat;
using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Secondary facade that switches the active <see cref="SourceToMatHelperBase"/> kind on this GameObject.
    /// Primary Unity entry remains a concrete <c>*ToMatHelper</c>; use <see cref="ActiveHelper"/> and its <see cref="SourceToMatHelperBase.MatSource"/> (and capability interfaces) for advanced access.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Does not implement <see cref="IMatSource"/>. Prefer the active helper's
    /// <see cref="MatSource"/> for advanced use and capability interfaces
    /// (for example <see cref="ICameraFacingControllable"/>).
    /// </para>
    /// <para>
    /// <b>Source naming:</b> Unity object references use <c>Source*</c>; file paths and similar request strings use <c>Requested*</c>.
    /// </para>
    /// <para>
    /// Source-specific inspector fields live on the child helper (and in
    /// <see cref="MultiSourcePerKindSettings"/> caches). Common transform / output / tick settings,
    /// shared derived-frame settings, and shared UnityEvents are owned by this component and applied via
    /// <see cref="ApplyCommonSettingsToActiveHelper"/>.
    /// </para>
    /// <para>
    /// Runtime kind switches use <see cref="SwitchHelperAsync"/>: pull per-kind cache, release, replace the
    /// child helper, push cache, apply common settings, then initialize. Overlapping switch or initialize
    /// calls are ignored while a switch is in progress. Child inspector edits are pulled into the matching
    /// cache from <see cref="OnValidate"/> (not every Play-mode frame). Custom uses
    /// <see cref="CustomHelperComponent"/> only and is excluded from per-kind Pull/Push.
    /// </para>
    /// <para>
    /// On single-threaded hosts (for example browser/WebAssembly targets), product teardown must call
    /// <see cref="DisposeAsync"/>; do not use <see cref="Dispose"/>.
    /// </para>
    /// </remarks>
    [DisallowMultipleComponent]
    public class MultiSourceToMatHelper : MonoBehaviour
    {
        // Private Fields
        private SourceToMatHelperBase _activeHelper;
        private bool _isSwitching;
        private bool _isDisposed;

        [SerializeField]
        [Tooltip("Built-in helper kind attached as the single active SourceToMatHelperBase on this GameObject.")]
        private MultiSourceHelperKind _helperKind = MultiSourceHelperKind.WebCamTexture;

        [SerializeField]
        [Tooltip("User-supplied helper used when Helper Kind is Custom. Must derive from SourceToMatHelperBase.")]
        private SourceToMatHelperBase _customHelperComponent;

        [SerializeField]
        [Tooltip("Shared settings applied to the active helper after kind switches and before initialization.")]
        private SourceToMatCommonInspectorSettings _commonSettings = new SourceToMatCommonInspectorSettings();

        [SerializeField]
        [Tooltip("Per-kind inspector setting cache used when swapping the active child helper.")]
        private MultiSourcePerKindSettings _perKindSettings = new MultiSourcePerKindSettings();

        [SerializeField]
        [Tooltip("Initialization, release, and disposal callbacks shared with the active helper.")]
        private LifecycleEventsInspectorGroup _lifecycleEvents = new LifecycleEventsInspectorGroup();

        [SerializeField]
        [Tooltip("FrameMat update and layout-change callbacks shared with the active helper.")]
        private FrameEventsInspectorGroup _frameEvents = new FrameEventsInspectorGroup();

        [SerializeField]
        [Tooltip("Expected failures reported with SourceToMatErrorCode, shared with the active helper.")]
        private ErrorEventsInspectorGroup _errorEvents = new ErrorEventsInspectorGroup();

        [SerializeField]
        [Tooltip("Shared derived-frame settings and layout-change callbacks applied to the active helper.")]
        private DerivedFrameInspectorGroup _derivedFrames = new DerivedFrameInspectorGroup();

        // Public Properties
        /// <summary>
        /// Gets the currently active child <see cref="SourceToMatHelperBase"/> on this GameObject.
        /// </summary>
        public SourceToMatHelperBase ActiveHelper => _activeHelper;

        /// <summary>
        /// Gets the wrapped <see cref="IMatSource"/> from <see cref="ActiveHelper"/>.
        /// Returns <see langword="null"/> when no active helper is set or its source is not wired.
        /// </summary>
        public IMatSource MatSource => _activeHelper != null ? _activeHelper.MatSource : null;

        /// <summary>
        /// Gets or sets the requested built-in helper kind.
        /// During Play mode, changing this value starts <see cref="SwitchHelperAsync"/>.
        /// </summary>
        /// <remarks>
        /// In Play mode the serialized kind is updated inside <see cref="SwitchHelperAsync"/> after
        /// per-kind Pull, so Pull still sees the outgoing helper kind and does not emit a false mismatch warning.
        /// </remarks>
        public MultiSourceHelperKind RequestedHelperKind
        {
            get => _helperKind;
            set
            {
                if (_helperKind == value)
                {
                    return;
                }

                if (Application.isPlaying && !_isDisposed)
                {
                    // Do not assign _helperKind here — SwitchHelperAsync pulls the outgoing helper first,
                    // then assigns kind before replace/push.
                    _ = SwitchHelperAsync(value);
                    return;
                }

                _helperKind = value;
            }
        }

        /// <summary>
        /// Gets or sets the user-supplied helper used when <see cref="RequestedHelperKind"/> is
        /// <see cref="MultiSourceHelperKind.Custom"/>.
        /// </summary>
        /// <remarks>
        /// Custom has no per-kind cache DTO; only this reference is retained across kind switches.
        /// Built-in helpers attached for other kinds are destroyed on replace; this component is not.
        /// </remarks>
        public SourceToMatHelperBase CustomHelperComponent
        {
            get => _customHelperComponent;
            set
            {
                if (_customHelperComponent == value)
                {
                    return;
                }

                _customHelperComponent = value;

                if (_helperKind == MultiSourceHelperKind.Custom && !_isDisposed)
                {
                    _activeHelper = value;
                    if (value != null)
                    {
                        ApplyCommonSettingsToActiveHelper();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the per-kind inspector setting cache.
        /// </summary>
        public MultiSourcePerKindSettings PerKindSettings
        {
            get
            {
                EnsurePerKindSettings();
                return _perKindSettings;
            }
        }

        /// <summary>
        /// Gets or sets whether to rotate the output image 90 degrees clockwise on the active helper.
        /// </summary>
        public bool Rotate90Degree
        {
            get
            {
                EnsureCommonSettings();
                return _commonSettings.Rotate90Degree;
            }
            set
            {
                EnsureCommonSettings();
                if (_commonSettings.Rotate90Degree == value)
                {
                    return;
                }

                _commonSettings.Rotate90Degree = value;
                ApplyCommonSettingsToActiveHelper();
            }
        }

        /// <summary>
        /// Gets or sets whether to flip the output image vertically on the active helper.
        /// </summary>
        public bool FlipVertical
        {
            get
            {
                EnsureCommonSettings();
                return _commonSettings.FlipVertical;
            }
            set
            {
                EnsureCommonSettings();
                if (_commonSettings.FlipVertical == value)
                {
                    return;
                }

                _commonSettings.FlipVertical = value;
                ApplyCommonSettingsToActiveHelper();
            }
        }

        /// <summary>
        /// Gets or sets whether to flip the output image horizontally on the active helper.
        /// </summary>
        public bool FlipHorizontal
        {
            get
            {
                EnsureCommonSettings();
                return _commonSettings.FlipHorizontal;
            }
            set
            {
                EnsureCommonSettings();
                if (_commonSettings.FlipHorizontal == value)
                {
                    return;
                }

                _commonSettings.FlipHorizontal = value;
                ApplyCommonSettingsToActiveHelper();
            }
        }

        /// <summary>
        /// Gets or sets the shared output color format applied to the active helper.
        /// </summary>
        public SourceToMatColorFormat OutputColorFormat
        {
            get
            {
                EnsureCommonSettings();
                return _commonSettings.OutputColorFormat;
            }
            set
            {
                EnsureCommonSettings();
                if (_commonSettings.OutputColorFormat == value)
                {
                    return;
                }

                _commonSettings.OutputColorFormat = value;
                ApplyCommonSettingsToActiveHelper();
            }
        }

        /// <summary>
        /// Gets or sets the shared initialization timeout in milliseconds applied to the active helper.
        /// </summary>
        public int InitTimeoutMs
        {
            get
            {
                EnsureCommonSettings();
                return _commonSettings.InitTimeoutMs;
            }
            set
            {
                EnsureCommonSettings();
                int clampedValue = Mathf.Max(0, value);
                if (_commonSettings.InitTimeoutMs == clampedValue)
                {
                    return;
                }

                _commonSettings.InitTimeoutMs = clampedValue;
                ApplyCommonSettingsToActiveHelper();
            }
        }

        /// <summary>
        /// Gets or sets whether <see cref="SourceToMatHelperBase.Update"/> advances the active helper each frame.
        /// When <see langword="false"/>, call <see cref="SourceToMatHelperBase.Tick()"/> or
        /// <see cref="SourceToMatHelperBase.Tick(float)"/> on the active helper manually.
        /// </summary>
        public bool AutoTick
        {
            get
            {
                EnsureCommonSettings();
                return _commonSettings.AutoTick;
            }
            set
            {
                EnsureCommonSettings();
                if (_commonSettings.AutoTick == value)
                {
                    return;
                }

                _commonSettings.AutoTick = value;
                ApplyCommonSettingsToActiveHelper();
            }
        }

        /// <summary>
        /// Gets or sets the event invoked when initialization completes successfully on the Unity main thread.
        /// </summary>
        public UnityEvent OnInitialized
        {
            get
            {
                EnsureLifecycleEvents();
                if (_lifecycleEvents.OnInitialized == null)
                {
                    _lifecycleEvents.OnInitialized = new UnityEvent();
                }

                return _lifecycleEvents.OnInitialized;
            }
            set
            {
                EnsureLifecycleEvents();
                _lifecycleEvents.OnInitialized = value;
                WireSharedUnityEvents(_activeHelper);
            }
        }

        /// <summary>
        /// Gets or sets the event invoked when the output <see cref="FrameMat"/> layout changes after initialization
        /// without a full release cycle, on the Unity main thread.
        /// </summary>
        public UnityEvent OnFrameMatLayoutChanged
        {
            get
            {
                EnsureFrameEvents();
                if (_frameEvents.OnFrameMatLayoutChanged == null)
                {
                    _frameEvents.OnFrameMatLayoutChanged = new UnityEvent();
                }

                return _frameEvents.OnFrameMatLayoutChanged;
            }
            set
            {
                EnsureFrameEvents();
                _frameEvents.OnFrameMatLayoutChanged = value;
                WireSharedUnityEvents(_activeHelper);
            }
        }

        /// <summary>
        /// Gets or sets the event invoked at the end of each tick when <see cref="DidUpdateThisFrame"/> is
        /// <see langword="true"/>, on the Unity main thread.
        /// </summary>
        public UnityEvent OnFrameMatUpdated
        {
            get
            {
                EnsureFrameEvents();
                if (_frameEvents.OnFrameMatUpdated == null)
                {
                    _frameEvents.OnFrameMatUpdated = new UnityEvent();
                }

                return _frameEvents.OnFrameMatUpdated;
            }
            set
            {
                EnsureFrameEvents();
                _frameEvents.OnFrameMatUpdated = value;
                WireSharedUnityEvents(_activeHelper);
            }
        }

        /// <summary>
        /// Gets or sets the event invoked when the wrapped source has been released on the Unity main thread.
        /// </summary>
        public UnityEvent OnReleased
        {
            get
            {
                EnsureLifecycleEvents();
                if (_lifecycleEvents.OnReleased == null)
                {
                    _lifecycleEvents.OnReleased = new UnityEvent();
                }

                return _lifecycleEvents.OnReleased;
            }
            set
            {
                EnsureLifecycleEvents();
                _lifecycleEvents.OnReleased = value;
                WireSharedUnityEvents(_activeHelper);
            }
        }

        /// <summary>
        /// Gets or sets the event invoked when the wrapped source has been disposed on the Unity main thread.
        /// </summary>
        public UnityEvent OnDisposed
        {
            get
            {
                EnsureLifecycleEvents();
                if (_lifecycleEvents.OnDisposed == null)
                {
                    _lifecycleEvents.OnDisposed = new UnityEvent();
                }

                return _lifecycleEvents.OnDisposed;
            }
            set
            {
                EnsureLifecycleEvents();
                _lifecycleEvents.OnDisposed = value;
                WireSharedUnityEvents(_activeHelper);
            }
        }

        /// <summary>
        /// Gets or sets the event invoked for expected runtime failures reported by the wrapped source.
        /// </summary>
        public SourceToMatErrorUnityEvent OnErrorOccurred
        {
            get
            {
                EnsureErrorEvents();
                if (_errorEvents.OnErrorOccurred == null)
                {
                    _errorEvents.OnErrorOccurred = new SourceToMatErrorUnityEvent();
                }

                return _errorEvents.OnErrorOccurred;
            }
            set
            {
                EnsureErrorEvents();
                _errorEvents.OnErrorOccurred = value;
                WireSharedUnityEvents(_activeHelper);
            }
        }

        /// <summary>
        /// Gets or sets the shared derived frame settings applied to <see cref="ActiveHelper"/>.
        /// An empty array leaves only the source layer <see cref="FrameMat"/> active on the child helper.
        /// </summary>
        public DerivedFrameInspectorSettings[] DerivedFrameSettings
        {
            get
            {
                EnsureDerivedFrames();
                return _derivedFrames.Settings ?? Array.Empty<DerivedFrameInspectorSettings>();
            }
            set
            {
                EnsureDerivedFrames();
                _derivedFrames.Settings = value ?? Array.Empty<DerivedFrameInspectorSettings>();
                ApplyCommonSettingsToActiveHelper();
            }
        }

        /// <summary>
        /// Gets or sets the event invoked when a registered derived frame layout changes after initialization
        /// without a full release cycle, on the Unity main thread.
        /// </summary>
        public DerivedFrameLayoutChangedUnityEvent OnDerivedFrameLayoutChanged
        {
            get
            {
                EnsureDerivedFrames();
                if (_derivedFrames.OnDerivedFrameLayoutChanged == null)
                {
                    _derivedFrames.OnDerivedFrameLayoutChanged = new DerivedFrameLayoutChangedUnityEvent();
                }

                return _derivedFrames.OnDerivedFrameLayoutChanged;
            }
            set
            {
                EnsureDerivedFrames();
                _derivedFrames.OnDerivedFrameLayoutChanged = value;
                WireSharedUnityEvents(_activeHelper);
            }
        }

        /// <summary>
        /// Gets the owned reusable output buffer from <see cref="MatSource"/>. Do not dispose this <see cref="Mat"/>.
        /// </summary>
        /// <remarks>
        /// The returned <see cref="Mat"/> is reused every frame. Disposing it is unsupported.
        /// Implementations may log a warning and recreate the buffer on the next update when it was disposed accidentally.
        /// While <see cref="MatSourceState.Initializing"/>, uninitialized, or released, returns <see langword="null"/>.
        /// Returns <see langword="null"/> when <see cref="MatSource"/> is not set.
        /// </remarks>
        public Mat FrameMat => MatSource != null ? MatSource.FrameMat : null;

        /// <summary>
        /// Gets a value indicating whether <see cref="FrameMat"/> was updated during the most recent tick.
        /// Returns <see langword="false"/> when <see cref="MatSource"/> is not set.
        /// </summary>
        public bool DidUpdateThisFrame => MatSource != null && MatSource.DidUpdateThisFrame;

        /// <summary>
        /// Gets a value indicating whether the wrapped source is initialized.
        /// Does not include <see cref="MatSourceState.Initializing"/>.
        /// Returns <see langword="false"/> when <see cref="MatSource"/> is not set.
        /// </summary>
        public bool IsInitialized => MatSource != null && MatSource.IsInitialized;

        /// <summary>
        /// Gets a value indicating whether frame acquisition is active.
        /// Returns <see langword="false"/> when <see cref="MatSource"/> is not set.
        /// </summary>
        public bool IsPlaying => MatSource != null && MatSource.IsPlaying;

        /// <summary>
        /// Gets a value indicating whether frame acquisition is paused.
        /// Returns <see langword="false"/> when <see cref="MatSource"/> is not set.
        /// </summary>
        public bool IsPaused => MatSource != null && MatSource.IsPaused;

        /// <summary>
        /// Gets the current frame width in pixels.
        /// Returns <c>0</c> when <see cref="MatSource"/> is not set.
        /// </summary>
        public int Width => MatSource != null ? MatSource.Width : 0;

        /// <summary>
        /// Gets the current frame height in pixels.
        /// Returns <c>0</c> when <see cref="MatSource"/> is not set.
        /// </summary>
        public int Height => MatSource != null ? MatSource.Height : 0;

        // Unity Lifecycle Methods
        private void Awake()
        {
            EnsureActiveHelperResolved();
            // Sync Multi's per-kind cache from an Edit-time child before Apply; do not Push defaults over it.
            PullPerKindSettingsFromActiveHelper();
            ApplyCommonSettingsToActiveHelper();
        }

        private void OnValidate()
        {
            EnsureCommonSettings();
            EnsurePerKindSettings();
            EnsureDerivedFrames();
            _commonSettings.ClampInitTimeoutMs();
            ValidateDerivedFrameInspectorFields();

            // Child inspector edits are pulled into the matching per-kind cache when this component validates.
            // No per-frame Pull during Play — SwitchHelperAsync Pulls immediately before replace.
            if (_activeHelper == null)
            {
                SourceToMatHelperBase existing = FindPreferredExistingHelper();
                if (existing != null)
                {
                    _activeHelper = existing;
                }
            }

            if (_activeHelper != null)
            {
                PullPerKindSettingsFromActiveHelper();
            }

            if (Application.isPlaying && !_isDisposed && _activeHelper != null)
            {
                ApplyCommonSettingsToActiveHelper();
            }
        }

        /// <summary>
        /// Disposes the active helper when the component is destroyed.
        /// </summary>
        /// <remarks>
        /// Calls <see cref="Dispose"/>. On single-threaded hosts (for example browser/WebAssembly targets),
        /// product teardown must <see langword="await"/> <see cref="DisposeAsync"/> before this callback;
        /// a completed <see cref="DisposeAsync"/> makes this call a no-op.
        /// </remarks>
        private void OnDestroy()
        {
            Dispose();
        }

        // Public Methods
        /// <summary>
        /// Initializes the active helper without awaiting completion.
        /// Playback remains in the ready state until <see cref="Play"/> or <see cref="PlayAsync"/> is called.
        /// </summary>
        public void Initialize()
        {
            if (_isDisposed)
            {
                return;
            }

            _ = InitializeAsync();
        }

        /// <summary>
        /// Initializes the active helper asynchronously.
        /// When a kind switch is in progress, the call is ignored.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when initialization finishes, or immediately when ignored.</returns>
        public async Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (_isDisposed || _isSwitching)
            {
                return;
            }

            EnsureActiveHelperResolved();
            PushPerKindSettingsToActiveHelper();
            ApplyCommonSettingsToActiveHelper();
            await InitializeActiveHelperAsync(cancellationToken);
        }

        /// <summary>
        /// Starts or resumes playback without awaiting completion.
        /// </summary>
        public void Play()
        {
            if (_isDisposed)
            {
                return;
            }

            _ = PlayAsync();
        }

        /// <summary>
        /// Starts or resumes playback asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when playback has started.</returns>
        public Task PlayAsync(CancellationToken cancellationToken = default)
        {
            if (_isDisposed)
            {
                return Task.CompletedTask;
            }

            return RequireActiveHelper().PlayAsync(cancellationToken);
        }

        /// <summary>
        /// Pauses playback without awaiting completion.
        /// </summary>
        public void Pause()
        {
            if (_isDisposed)
            {
                return;
            }

            _ = PauseAsync();
        }

        /// <summary>
        /// Pauses playback asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when playback has been paused.</returns>
        public Task PauseAsync(CancellationToken cancellationToken = default)
        {
            if (_isDisposed)
            {
                return Task.CompletedTask;
            }

            return RequireActiveHelper().PauseAsync(cancellationToken);
        }

        /// <summary>
        /// Stops playback without awaiting completion.
        /// </summary>
        public void Stop()
        {
            if (_isDisposed)
            {
                return;
            }

            _ = StopAsync();
        }

        /// <summary>
        /// Stops playback asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when playback has stopped.</returns>
        public Task StopAsync(CancellationToken cancellationToken = default)
        {
            if (_isDisposed)
            {
                return Task.CompletedTask;
            }

            return RequireActiveHelper().StopAsync(cancellationToken);
        }

        /// <summary>
        /// Releases the active helper without awaiting completion.
        /// </summary>
        public void Release()
        {
            if (_isDisposed)
            {
                return;
            }

            _ = ReleaseAsync();
        }

        /// <summary>
        /// Releases the active helper asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when resources have been released.</returns>
        public Task ReleaseAsync(CancellationToken cancellationToken = default)
        {
            if (_isDisposed || _activeHelper == null)
            {
                return Task.CompletedTask;
            }

            return _activeHelper.ReleaseAsync(cancellationToken);
        }

        /// <summary>
        /// Disposes the active helper synchronously.
        /// </summary>
        /// <remarks>
        /// On single-threaded hosts (for example browser/WebAssembly targets), product teardown must call
        /// <see cref="DisposeAsync"/>; do not use this method.
        /// There is no safe way to wait for incomplete async work on a single-threaded host from
        /// <see cref="IDisposable.Dispose"/>.
        /// </remarks>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            if (_activeHelper != null)
            {
                _activeHelper.Dispose();
            }
        }

        /// <summary>
        /// Disposes the active helper asynchronously. Required on single-threaded hosts (for example
        /// browser/WebAssembly targets); do not use <see cref="Dispose"/> on those hosts.
        /// </summary>
        /// <remarks>
        /// Product teardown on those hosts must <see langword="await"/> this method before
        /// <see cref="OnDestroy"/>; a completed call makes <see cref="OnDestroy"/> a no-op.
        /// </remarks>
        /// <returns>A value task that completes when disposal finishes.</returns>
        public async ValueTask DisposeAsync()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            if (_activeHelper != null)
            {
                await _activeHelper.DisposeAsync();
            }
        }

        /// <summary>
        /// Switches the active child helper kind at runtime.
        /// Overlapping calls while a switch is already in progress are ignored.
        /// </summary>
        /// <param name="kind">The helper kind to attach.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when the switch and initialization finish, or immediately when ignored.</returns>
        public async Task SwitchHelperAsync(MultiSourceHelperKind kind, CancellationToken cancellationToken = default)
        {
            if (_isDisposed || _isSwitching)
            {
                return;
            }

            _isSwitching = true;
            try
            {
                // Pull from the current active helper before updating kind so WebCam→Custom
                // still caches the outgoing built-in inspector fields.
                PullPerKindSettingsFromActiveHelper();
                _helperKind = kind;

                if (_activeHelper != null)
                {
                    await _activeHelper.ReleaseAsync(cancellationToken);
                }

                ReplaceActiveHelperComponent(kind);
                PushPerKindSettingsToActiveHelper();
                ApplyCommonSettingsToActiveHelper();

                if (_activeHelper != null)
                {
                    await InitializeActiveHelperAsync(cancellationToken);
                }
            }
            finally
            {
                _isSwitching = false;
            }
        }

        /// <summary>
        /// Applies common settings, shared derived-frame settings, and shared UnityEvent references to
        /// <see cref="ActiveHelper"/>.
        /// </summary>
        public void ApplyCommonSettingsToActiveHelper()
        {
            SourceToMatHelperBase activeHelper = _activeHelper;
            if (activeHelper == null)
            {
                return;
            }

            EnsureCommonSettings();
            EnsureDerivedFrames();

            activeHelper.CopyCommonInspectorSettingsFrom(_commonSettings);
            activeHelper.DerivedFrameSettings = DerivedFrameSettings;

            WireSharedUnityEvents(activeHelper);
        }

        /// <summary>
        /// Edit-mode only: pulls per-kind cache, replaces the active child helper for <paramref name="kind"/>,
        /// pushes cache, and applies common settings (including shared UnityEvent references).
        /// </summary>
        /// <remarks>
        /// No-op while playing — use <see cref="SwitchHelperAsync"/> (or <see cref="RequestedHelperKind"/>) at runtime
        /// so Edit-time <c>DestroyImmediate</c> does not race with a Play-mode switch.
        /// When <paramref name="kind"/> is <see cref="MultiSourceHelperKind.Custom"/> and
        /// <see cref="CustomHelperComponent"/> is unset, built-in helpers are removed and <see cref="ActiveHelper"/>
        /// becomes <see langword="null"/> without throwing.
        /// </remarks>
        /// <param name="kind">The helper kind to attach.</param>
        public void ApplyHelperKindInEditMode(MultiSourceHelperKind kind)
        {
            if (Application.isPlaying || _isDisposed)
            {
                return;
            }

            if (_activeHelper == null)
            {
                SourceToMatHelperBase existing = FindPreferredExistingHelper();
                if (existing != null)
                {
                    _activeHelper = existing;
                }
            }

            if (IsActiveHelperAlreadyMatchingKind(kind))
            {
                _helperKind = kind;
                // Child inspector is source of truth when the kind already matches — Pull into cache, do not Push defaults over it.
                if (kind != MultiSourceHelperKind.Custom)
                {
                    PullPerKindSettingsFromActiveHelper();
                }

                ApplyCommonSettingsToActiveHelper();
                return;
            }

            // Pull before updating kind so switching to Custom still caches the outgoing built-in fields.
            PullPerKindSettingsFromActiveHelper();

            if (kind == MultiSourceHelperKind.Custom && _customHelperComponent == null)
            {
                DestroyActiveBuiltInHelper();
                _helperKind = kind;
                _activeHelper = null;
                return;
            }

            ReplaceActiveHelperComponent(kind);
            PushPerKindSettingsToActiveHelper();
            ApplyCommonSettingsToActiveHelper();
        }

        /// <summary>
        /// Copies inspector settings from <see cref="ActiveHelper"/> into the matching per-kind cache.
        /// </summary>
        /// <remarks>
        /// Uses the active helper's concrete type to select the cache bucket so WebCam ↔ ImageFile round-trips
        /// keep each kind's settings. Custom helpers are skipped (component reference only).
        /// Common settings are not copied. VideoCapture <c>ApiPreference</c> is options-only and is not cached.
        /// Kind mismatch against <see cref="RequestedHelperKind"/> logs a warning and still pulls by helper type.
        /// </remarks>
        public void PullPerKindSettingsFromActiveHelper()
        {
            SourceToMatHelperBase activeHelper = _activeHelper;
            // Custom: component reference only — no per-kind DTO. Callers that switch away from a
            // built-in must Pull before assigning MultiSourceHelperKind.Custom (SwitchHelperAsync does).
            if (activeHelper == null
                || _helperKind == MultiSourceHelperKind.Custom
                || IsCustomHelperReference(activeHelper))
            {
                return;
            }

            EnsurePerKindSettings();
            WarnIfActiveHelperKindMismatch(activeHelper);

            if (!TryGetHelperKind(activeHelper, out MultiSourceHelperKind detectedKind)
                || detectedKind == MultiSourceHelperKind.Custom)
            {
                return;
            }

            switch (detectedKind)
            {
#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
                case MultiSourceHelperKind.WebCamTexture:
                    if (activeHelper is WebCamTextureToMatHelper webCamHelper)
                    {
                        _perKindSettings.WebCamTexture.CopyFrom(webCamHelper.GetSourceInspectorSettings());
                    }
                    break;
#endif
                case MultiSourceHelperKind.VideoCapture:
                    if (activeHelper is VideoCaptureToMatHelper videoCaptureHelper)
                    {
                        _perKindSettings.VideoCapture.CopyFrom(videoCaptureHelper.GetSourceInspectorSettings());
                    }
                    break;
                case MultiSourceHelperKind.UnityVideoPlayer:
                    if (activeHelper is UnityVideoPlayerToMatHelper videoPlayerHelper)
                    {
                        _perKindSettings.UnityVideoPlayer.CopyFrom(videoPlayerHelper.GetSourceInspectorSettings());
                    }
                    break;
                case MultiSourceHelperKind.ImageFile:
                    if (activeHelper is ImageFileToMatHelper imageFileHelper)
                    {
                        _perKindSettings.ImageFile.CopyFrom(imageFileHelper.GetSourceInspectorSettings());
                    }
                    break;
                case MultiSourceHelperKind.AsyncGPUReadback:
                    if (activeHelper is AsyncGPUReadbackToMatHelper asyncGpuHelper)
                    {
                        _perKindSettings.AsyncGPUReadback.CopyFrom(asyncGpuHelper.GetSourceInspectorSettings());
                    }
                    break;
            }
        }

        /// <summary>
        /// Copies the matching per-kind cache onto <see cref="ActiveHelper"/> inspector fields.
        /// </summary>
        /// <remarks>
        /// Uses the active helper's concrete type to select the cache bucket.
        /// Custom helpers are skipped (component reference only). Common settings are not copied.
        /// VideoCapture <c>ApiPreference</c> is options-only and is not written.
        /// Kind mismatch against <see cref="RequestedHelperKind"/> logs a warning and still pushes by helper type.
        /// </remarks>
        public void PushPerKindSettingsToActiveHelper()
        {
            SourceToMatHelperBase activeHelper = _activeHelper;
            if (activeHelper == null
                || _helperKind == MultiSourceHelperKind.Custom
                || IsCustomHelperReference(activeHelper))
            {
                return;
            }

            EnsurePerKindSettings();
            WarnIfActiveHelperKindMismatch(activeHelper);

            if (!TryGetHelperKind(activeHelper, out MultiSourceHelperKind detectedKind)
                || detectedKind == MultiSourceHelperKind.Custom)
            {
                return;
            }

            switch (detectedKind)
            {
#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
                case MultiSourceHelperKind.WebCamTexture:
                    if (activeHelper is WebCamTextureToMatHelper webCamHelper)
                    {
                        webCamHelper.GetSourceInspectorSettings().CopyFrom(_perKindSettings.WebCamTexture);
                    }
                    break;
#endif
                case MultiSourceHelperKind.VideoCapture:
                    if (activeHelper is VideoCaptureToMatHelper videoCaptureHelper)
                    {
                        videoCaptureHelper.GetSourceInspectorSettings().CopyFrom(_perKindSettings.VideoCapture);
                    }
                    break;
                case MultiSourceHelperKind.UnityVideoPlayer:
                    if (activeHelper is UnityVideoPlayerToMatHelper videoPlayerHelper)
                    {
                        videoPlayerHelper.GetSourceInspectorSettings().CopyFrom(_perKindSettings.UnityVideoPlayer);
                    }
                    break;
                case MultiSourceHelperKind.ImageFile:
                    if (activeHelper is ImageFileToMatHelper imageFileHelper)
                    {
                        imageFileHelper.GetSourceInspectorSettings().CopyFrom(_perKindSettings.ImageFile);
                    }
                    break;
                case MultiSourceHelperKind.AsyncGPUReadback:
                    if (activeHelper is AsyncGPUReadbackToMatHelper asyncGpuHelper)
                    {
                        asyncGpuHelper.GetSourceInspectorSettings().CopyFrom(_perKindSettings.AsyncGPUReadback);
                    }
                    break;
            }
        }

        // Protected Methods
        /// <summary>
        /// Assigns this component's UnityEvent instances to <paramref name="helper"/> so listeners stay on Multi.
        /// </summary>
        /// <param name="helper">The helper that should share Multi's UnityEvent instances.</param>
        protected void WireSharedUnityEvents(SourceToMatHelperBase helper)
        {
            if (helper == null)
            {
                return;
            }

            helper.OnInitialized = OnInitialized;
            helper.OnFrameMatLayoutChanged = OnFrameMatLayoutChanged;
            helper.OnFrameMatUpdated = OnFrameMatUpdated;
            helper.OnReleased = OnReleased;
            helper.OnDisposed = OnDisposed;
            helper.OnErrorOccurred = OnErrorOccurred;
            helper.OnDerivedFrameLayoutChanged = OnDerivedFrameLayoutChanged;
        }

        /// <summary>
        /// Detaches shared UnityEvent references from <paramref name="helper"/> so a delayed Play-mode
        /// <c>Destroy</c> / <see cref="SourceToMatHelperBase.Dispose"/> cannot invoke Multi's listeners
        /// after a newer helper has already raised <see cref="OnInitialized"/>.
        /// </summary>
        /// <param name="helper">The helper that previously shared Multi's UnityEvent instances.</param>
        protected void UnwireSharedUnityEvents(SourceToMatHelperBase helper)
        {
            if (helper == null)
            {
                return;
            }

            helper.OnInitialized = null;
            helper.OnFrameMatLayoutChanged = null;
            helper.OnFrameMatUpdated = null;
            helper.OnReleased = null;
            helper.OnDisposed = null;
            helper.OnErrorOccurred = null;
            helper.OnDerivedFrameLayoutChanged = null;
        }

        /// <summary>
        /// Destroys the current built-in active helper (if any) and attaches the helper for <paramref name="kind"/>.
        /// Custom helpers are referenced, not destroyed, when leaving or entering <see cref="MultiSourceHelperKind.Custom"/>.
        /// </summary>
        /// <param name="kind">The helper kind to attach.</param>
        protected void ReplaceActiveHelperComponent(MultiSourceHelperKind kind)
        {
            DestroyActiveBuiltInHelper();
            _helperKind = kind;
            _activeHelper = CreateHelperComponent(kind);
            MoveHelperImmediatelyBelowThis(_activeHelper);
        }

        // Private Methods
        private void EnsureActiveHelperResolved()
        {
            if (_activeHelper != null)
            {
                return;
            }

            SourceToMatHelperBase existing = FindPreferredExistingHelper();
            if (existing != null)
            {
                _activeHelper = existing;
                if (TryGetHelperKind(existing, out MultiSourceHelperKind detectedKind)
                    && detectedKind != MultiSourceHelperKind.Custom)
                {
                    _helperKind = detectedKind;
                }

                MoveHelperImmediatelyBelowThis(_activeHelper);
                return;
            }

            _activeHelper = CreateHelperComponent(_helperKind);
        }

        private SourceToMatHelperBase FindPreferredExistingHelper()
        {
            if (_helperKind == MultiSourceHelperKind.Custom && _customHelperComponent != null)
            {
                return _customHelperComponent;
            }

            SourceToMatHelperBase[] helpers = GetComponents<SourceToMatHelperBase>();
            if (helpers == null || helpers.Length == 0)
            {
                return null;
            }

            for (int i = 0; i < helpers.Length; i++)
            {
                SourceToMatHelperBase helper = helpers[i];
                if (helper == null)
                {
                    continue;
                }

                if (TryGetHelperKind(helper, out MultiSourceHelperKind detectedKind) && detectedKind == _helperKind)
                {
                    return helper;
                }
            }

            for (int i = 0; i < helpers.Length; i++)
            {
                if (helpers[i] != null)
                {
                    return helpers[i];
                }
            }

            return null;
        }

        private SourceToMatHelperBase CreateHelperComponent(MultiSourceHelperKind kind)
        {
            switch (kind)
            {
#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
                case MultiSourceHelperKind.WebCamTexture:
                    return AddHelperComponent<WebCamTextureToMatHelper>();
#else
                case MultiSourceHelperKind.WebCamTexture:
                    throw new SourceToMatException(
                        "WebCamTextureToMatHelper is unavailable because OPENCV_DONT_USE_WEBCAMTEXTURE_API is defined.");
#endif
                case MultiSourceHelperKind.VideoCapture:
                    return AddHelperComponent<VideoCaptureToMatHelper>();
                case MultiSourceHelperKind.UnityVideoPlayer:
                    return AddHelperComponent<UnityVideoPlayerToMatHelper>();
                case MultiSourceHelperKind.ImageFile:
                    return AddHelperComponent<ImageFileToMatHelper>();
                case MultiSourceHelperKind.AsyncGPUReadback:
                    return AddHelperComponent<AsyncGPUReadbackToMatHelper>();
                case MultiSourceHelperKind.Custom:
                    if (_customHelperComponent == null)
                    {
                        throw new SourceToMatException(
                            "CustomHelperComponent is not set. Assign a SourceToMatHelperBase when using MultiSourceHelperKind.Custom.");
                    }

                    return _customHelperComponent;
                default:
                    throw new SourceToMatException("Unsupported MultiSourceHelperKind: {0}.", kind);
            }
        }

        private T AddHelperComponent<T>() where T : SourceToMatHelperBase
        {
            T helper;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                helper = Undo.AddComponent<T>(gameObject);
            }
            else
            {
                helper = gameObject.AddComponent<T>();
            }
#else
            helper = gameObject.AddComponent<T>();
#endif
            MoveHelperImmediatelyBelowThis(helper);
            return helper;
        }

        /// <summary>
        /// Places <paramref name="helper"/> immediately below this Multi component in the Inspector order.
        /// Editor-only; player builds keep the default AddComponent append order.
        /// </summary>
        /// <param name="helper">The helper component just added on this GameObject.</param>
        private void MoveHelperImmediatelyBelowThis(Component helper)
        {
            if (helper == null || helper.gameObject != gameObject)
            {
                return;
            }

#if UNITY_EDITOR
            const int MAX_MOVES = 64;
            for (int move = 0; move < MAX_MOVES; move++)
            {
                Component[] components = gameObject.GetComponents<Component>();
                int multiIndex = -1;
                int helperIndex = -1;
                for (int i = 0; i < components.Length; i++)
                {
                    if (components[i] == this)
                    {
                        multiIndex = i;
                    }
                    else if (components[i] == helper)
                    {
                        helperIndex = i;
                    }
                }

                if (multiIndex < 0 || helperIndex < 0 || helperIndex == multiIndex + 1)
                {
                    return;
                }

                if (helperIndex > multiIndex + 1)
                {
                    UnityEditorInternal.ComponentUtility.MoveComponentUp(helper);
                }
                else
                {
                    UnityEditorInternal.ComponentUtility.MoveComponentDown(helper);
                }
            }
#endif
        }

        private void DestroyActiveBuiltInHelper()
        {
            SourceToMatHelperBase activeHelper = _activeHelper;
            _activeHelper = null;
            if (activeHelper == null)
            {
                return;
            }

            if (IsCustomHelperReference(activeHelper))
            {
                return;
            }

            // ReleaseAsync already raised OnReleased. Clear shared event refs before Destroy so a
            // deferred Play-mode OnDestroy → Dispose cannot raise Multi's OnDisposed after the
            // replacement helper has initialized.
            UnwireSharedUnityEvents(activeHelper);

            if (Application.isPlaying)
            {
                Destroy(activeHelper);
            }
            else
            {
#if UNITY_EDITOR
                Undo.DestroyObjectImmediate(activeHelper);
#else
                DestroyImmediate(activeHelper);
#endif
            }
        }

        private bool IsActiveHelperAlreadyMatchingKind(MultiSourceHelperKind kind)
        {
            if (_activeHelper == null)
            {
                return false;
            }

            if (kind == MultiSourceHelperKind.Custom)
            {
                return _customHelperComponent != null && _activeHelper == _customHelperComponent;
            }

            return TryGetHelperKind(_activeHelper, out MultiSourceHelperKind detectedKind) && detectedKind == kind;
        }

        private bool IsCustomHelperReference(SourceToMatHelperBase helper)
        {
            return _customHelperComponent != null && helper == _customHelperComponent;
        }

        private static bool TryGetHelperKind(SourceToMatHelperBase helper, out MultiSourceHelperKind kind)
        {
            if (helper == null)
            {
                kind = MultiSourceHelperKind.Custom;
                return false;
            }

#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
            if (helper is WebCamTextureToMatHelper)
            {
                kind = MultiSourceHelperKind.WebCamTexture;
                return true;
            }
#endif
            if (helper is VideoCaptureToMatHelper)
            {
                kind = MultiSourceHelperKind.VideoCapture;
                return true;
            }

            if (helper is UnityVideoPlayerToMatHelper)
            {
                kind = MultiSourceHelperKind.UnityVideoPlayer;
                return true;
            }

            if (helper is ImageFileToMatHelper)
            {
                kind = MultiSourceHelperKind.ImageFile;
                return true;
            }

            if (helper is AsyncGPUReadbackToMatHelper)
            {
                kind = MultiSourceHelperKind.AsyncGPUReadback;
                return true;
            }

            kind = MultiSourceHelperKind.Custom;
            return true;
        }

        private SourceToMatHelperBase RequireActiveHelper()
        {
            EnsureActiveHelperResolved();
            if (_activeHelper == null)
            {
                throw new SourceToMatException("ActiveHelper is not set.");
            }

            return _activeHelper;
        }

        /// <summary>
        /// Calls the concrete helper's <c>InitializeAsync</c> (<c>new</c> on built-in helpers) so path wiring runs.
        /// </summary>
        private Task InitializeActiveHelperAsync(CancellationToken cancellationToken)
        {
            SourceToMatHelperBase helper = RequireActiveHelper();

#if !OPENCV_DONT_USE_WEBCAMTEXTURE_API
            if (helper is WebCamTextureToMatHelper webCamHelper)
            {
                return webCamHelper.InitializeAsync(cancellationToken);
            }
#endif
            if (helper is VideoCaptureToMatHelper videoCaptureHelper)
            {
                return videoCaptureHelper.InitializeAsync(cancellationToken);
            }

            if (helper is UnityVideoPlayerToMatHelper videoPlayerHelper)
            {
                return videoPlayerHelper.InitializeAsync(cancellationToken);
            }

            if (helper is ImageFileToMatHelper imageFileHelper)
            {
                return imageFileHelper.InitializeAsync(cancellationToken);
            }

            if (helper is AsyncGPUReadbackToMatHelper asyncGpuHelper)
            {
                return asyncGpuHelper.InitializeAsync(cancellationToken);
            }

            return helper.InitializeAsync(cancellationToken);
        }

        private void EnsureCommonSettings()
        {
            if (_commonSettings == null)
            {
                _commonSettings = new SourceToMatCommonInspectorSettings();
            }
        }

        private void EnsurePerKindSettings()
        {
            if (_perKindSettings == null)
            {
                _perKindSettings = new MultiSourcePerKindSettings();
            }

            _perKindSettings.EnsureCaches();
        }

        /// <summary>
        /// Logs a warning when the active helper type does not match <see cref="RequestedHelperKind"/>.
        /// Mismatch is treated as a recoverable inspector/runtime drift (warning), not an exception:
        /// Pull/Push still use the active helper's concrete type so caches stay coherent.
        /// Missing CustomHelperComponent at create time remains a <see cref="SourceToMatException"/>.
        /// </summary>
        private void WarnIfActiveHelperKindMismatch(SourceToMatHelperBase helper)
        {
            if (helper == null || _isSwitching)
            {
                return;
            }

            if (_helperKind == MultiSourceHelperKind.Custom)
            {
                if (_customHelperComponent != null && helper != _customHelperComponent)
                {
                    Debug.LogWarning(
                        "MultiSourceToMatHelper: ActiveHelper does not match CustomHelperComponent. " +
                        "Assign CustomHelperComponent or switch kind via SwitchHelperAsync.",
                        this);
                }

                return;
            }

            if (!TryGetHelperKind(helper, out MultiSourceHelperKind detectedKind))
            {
                return;
            }

            if (detectedKind != _helperKind)
            {
                Debug.LogWarning(
                    string.Format(
                        "MultiSourceToMatHelper: ActiveHelper kind ({0}) does not match RequestedHelperKind ({1}). " +
                        "Per-kind Pull/Push uses the active helper type. Call SwitchHelperAsync to align them.",
                        detectedKind,
                        _helperKind),
                    this);
            }
        }

        private void EnsureLifecycleEvents()
        {
            if (_lifecycleEvents == null)
            {
                _lifecycleEvents = new LifecycleEventsInspectorGroup();
            }
        }

        private void EnsureFrameEvents()
        {
            if (_frameEvents == null)
            {
                _frameEvents = new FrameEventsInspectorGroup();
            }
        }

        private void EnsureErrorEvents()
        {
            if (_errorEvents == null)
            {
                _errorEvents = new ErrorEventsInspectorGroup();
            }
        }

        private void EnsureDerivedFrames()
        {
            if (_derivedFrames == null)
            {
                _derivedFrames = new DerivedFrameInspectorGroup();
            }
        }

        private void ValidateDerivedFrameInspectorFields()
        {
            EnsureDerivedFrames();
            DerivedFrameInspectorSettings[] settingsArray = _derivedFrames.Settings;
            if (settingsArray == null)
            {
                return;
            }

            for (int i = 0; i < settingsArray.Length; i++)
            {
                settingsArray[i]?.NormalizeInspectorValues();
            }
        }
    }
}
