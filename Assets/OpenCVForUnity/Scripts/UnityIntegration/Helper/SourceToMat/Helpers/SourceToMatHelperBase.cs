using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.Extensions.SourceToMat;
using OpenCVForUnity.Extensions.SourceToMat.DerivedFrame;
using UnityEngine;
using UnityEngine.Events;

namespace OpenCVForUnity.UnityIntegration.Helper.SourceToMat
{
    /// <summary>
    /// Abstract base for Unity <see cref="MonoBehaviour"/> helpers that expose a wrapped <see cref="IMatSource"/>.
    /// Primary Unity entry is a concrete <c>*ToMatHelper</c>; use <see cref="MatSource"/> (and capability interfaces) for advanced access; use <see cref="MultiSourceToMatHelper"/> to switch helper kinds.
    /// Does not implement <see cref="IMatSource"/>; derived helpers own inspector fields and wire a concrete source.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Source naming:</b> Unity object references use <c>Source*</c> (for example <c>SourceTexture</c>); file paths and similar request strings use <c>Requested*</c> (for example <c>RequestedImageFilePath</c>).
    /// </para>
    /// <para>
    /// <b>Wrapped source contract:</b> <see cref="MatSource"/> must implement
    /// <see cref="IMatSourceEvents"/>, <see cref="IMatSourceTickable"/>,
    /// <see cref="IMatSourceReinitializable"/>, and <see cref="IMatTransformable"/>.
    /// For derived frames, also implement <see cref="IMatSourceDerivedFrames"/>.
    /// <see cref="MatSourceBase"/> is the supported concrete implementation; custom sources
    /// should derive from it rather than implementing <see cref="IMatSource"/> alone.
    /// </para>
    /// <para>
    /// Inspector UnityEvents are grouped under Lifecycle Events, Frame Events, Error Events, and Derived Frames foldouts.
    /// Public properties (<see cref="OnInitialized"/>, <see cref="OnFrameMatLayoutChanged"/>, etc.) delegate to those groups.
    /// </para>
    /// <para>
    /// <see cref="OnInitialized"/>, <see cref="OnFrameMatLayoutChanged"/>, <see cref="OnFrameMatUpdated"/>,
    /// <see cref="OnDerivedFrameLayoutChanged"/>, <see cref="OnReleased"/>, <see cref="OnDisposed"/>, and <see cref="OnErrorOccurred"/> are always invoked on the Unity main thread, even when the wrapped
    /// <see cref="IMatSourceEvents"/> raises its C# events from a background continuation.
    /// Property assignments in an <see cref="OnInitialized"/> listener are copied to <see cref="MatSource"/>
    /// before applied inspector snapshots are recorded: in-place settings apply immediately, and fields that
    /// require a new initialize are applied after the in-progress initialize finishes.
    /// When the wrapped source raises <see cref="OnInitialized"/> off the main thread, that flush runs on the
    /// next Unity player loop tick with the listener.
    /// </para>
    /// <para>Frame consumption patterns (choose one):</para>
    /// <list type="table">
    /// <listheader><term>Priority</term><description>Pattern and use case</description></listheader>
    /// <item><term>Recommended</term><description><see cref="OnFrameMatUpdated"/> — normal frame processing and Inspector wiring. Invoked synchronously after each tick when <see cref="DidUpdateThisFrame"/> is <see langword="true"/>.</description></item>
    /// <item><term>Alternative</term><description><c>LateUpdate</c> + <see cref="DidUpdateThisFrame"/> polling — stabilizes execution order when keeping polling. Polling in <c>Update</c> is not recommended because helper ticking and consumer polling order is undefined at the same execution order.</description></item>
    /// <item><term>Advanced</term><description><see cref="AutoTick"/> = <see langword="false"/> + <see cref="Tick()"/> or <see cref="Tick(float)"/> — custom timing such as <c>FixedUpdate</c> or a custom player loop. Set <see cref="AutoTick"/> to <see langword="false"/> first; calling public <see cref="Tick()"/> while <see cref="AutoTick"/> is <see langword="true"/> is a no-op (Unity Editor logs a one-time warning). Calling <see cref="IMatSourceTickable.Tick(float)"/> on <see cref="MatSource"/> directly bypasses this guard and is for advanced use only.</description></item>
    /// </list>
    /// <para>
    /// When coordinating derived frames, cache <see cref="IDerivedFrame"/> instances from
    /// <see cref="DerivedFrames"/> in an <see cref="OnInitialized"/> handler.
    /// When <see cref="DerivedFrameSettings.ProcessEveryNFrames"/> is greater than <c>1</c>, check each derived frame's
    /// <see cref="IDerivedFrame.DidUpdateThisFrame"/> in the <see cref="OnFrameMatUpdated"/> handler because the primary
    /// <see cref="DidUpdateThisFrame"/> can be <see langword="true"/> while a derived frame skipped recomputation.
    /// Derived <see cref="DerivedFrameInspectorSettings.ScaleRatio"/> / output color changes are layout-affecting:
    /// assigning <see cref="DerivedFrameSettings"/> syncs immediately when <see cref="MatSource"/> is set,
    /// including while initialization is in progress, and raises <see cref="OnDerivedFrameLayoutChanged"/>
    /// when the derived output layout changes, without waiting for the next source-frame tick and without a full release/re-initialize.
    /// Inspector edits still apply after a short delay via <see cref="OnValidate"/>.
    /// <see cref="DerivedFrameInspectorSettings.ProcessEveryNFrames"/> updates in place and does not raise layout events.
    /// </para>
    /// <para>
    /// Optional runtime meta properties (for example WebCam autofocus) are available through
    /// <see cref="TryGetMeta(string, out object)"/> and <see cref="TrySetMeta(string, object)"/>.
    /// Supported keys depend on the wrapped source; see <see cref="SourceToMatMetaKeys"/> and
    /// <see cref="SourceToMatUnityMetaKeys"/>.
    /// </para>
    /// </remarks>
    public abstract class SourceToMatHelperBase : MonoBehaviour
    {
        // Constants
        private const float APPLY_DEBOUNCE_SECONDS = 0.1f;

#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static readonly TimeSpan MAT_SOURCE_LIFECYCLE_WAIT_TIMEOUT = TimeSpan.FromMilliseconds(500);

#if UNITY_EDITOR
#if UNITY_6000_5_OR_NEWER
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
        private static bool _manualTickIgnoredWarningLogged;
#endif

        // Private Fields
        private readonly Queue<Action> _pendingMainThreadActions = new Queue<Action>();
        private readonly object _pendingMainThreadActionsLock = new object();
        private int _mainThreadId;
        private SynchronizationContext _mainThreadSynchronizationContext;
        private IMatSourceEvents _subscribedMatSourceEvents;
        private IMatSourceTickable _subscribedMatSourceTickable;
        private IMatTransformable _subscribedMatSourceTransformable;
        private IMatSourceReinitializable _subscribedMatSourceReinitializable;
        private IMatSourceDerivedFrames _subscribedMatSourceDerivedFrames;
        private bool _applyPending;
        private float _applyDebounceTimer;
        private bool _isDisposed;
        private Task _matSourceReleaseTask;
        private bool _appliedRotate90Degree;
        private bool _appliedFlipVertical;
        private bool _appliedFlipHorizontal;
        private SourceToMatColorFormat _appliedOutputColorFormat;
        private int _appliedInitTimeoutMs;
        private DerivedFrameInspectorSettings[] _appliedDerivedFrameSettings = Array.Empty<DerivedFrameInspectorSettings>();

        // Protected Fields
        protected bool _isReapplying;
        protected bool _isInitializing;

        /// <summary>
        /// Whether this helper has completed at least one successful initialize since construction
        /// or the last <see cref="Dispose"/> / <see cref="DisposeAsync"/>.
        /// Heavy Apply uses this to recover after a failed re-init without auto-starting a cold initialize.
        /// </summary>
        protected bool _hasCompletedInitialize;

        // Public Fields
        [SerializeField]
        [Tooltip("Transform, output, and tick settings applied to the wrapped source.")]
        private SourceToMatCommonInspectorSettings _commonSettings = new SourceToMatCommonInspectorSettings();

        [Header("Events")]

        [SerializeField]
        [Tooltip("Initialization, release, and disposal callbacks.")]
        private LifecycleEventsInspectorGroup _lifecycleEvents = new LifecycleEventsInspectorGroup();

        [SerializeField]
        [Tooltip("FrameMat update and layout-change callbacks.")]
        private FrameEventsInspectorGroup _frameEvents = new FrameEventsInspectorGroup();

        [SerializeField]
        [Tooltip("Expected failures reported with SourceToMatErrorCode.")]
        private ErrorEventsInspectorGroup _errorEvents = new ErrorEventsInspectorGroup();

        [Header("Derived Frames [Optional]")]

        [SerializeField]
        [Tooltip("Optional derived outputs and layout-change callbacks.")]
        private DerivedFrameInspectorGroup _derivedFrames = new DerivedFrameInspectorGroup();

        // Public Properties
        /// <summary>
        /// Gets the wrapped source. This is the primary contract for advanced use and tests.
        /// When <see langword="null"/>, forwarding members return safe defaults and lifecycle calls throw <see cref="SourceToMatException"/>.
        /// </summary>
        public IMatSource MatSource { get; protected set; }

        /// <summary>
        /// Gets the event invoked when initialization completes successfully on the Unity main thread.
        /// </summary>
        /// <remarks>
        /// Assignments in a listener to <see cref="FlipHorizontal"/>, <see cref="FlipVertical"/>,
        /// <see cref="Rotate90Degree"/>, <see cref="OutputColorFormat"/>, <see cref="InitTimeoutMs"/>,
        /// and <see cref="DerivedFrameSettings"/> are copied to <see cref="MatSource"/> immediately,
        /// including while initialization is still in progress, without waiting for the next <c>Update</c>
        /// or the inspector apply delay.
        /// Helper fields that require a new initialize are applied after the in-progress initialize finishes,
        /// before applied inspector snapshots are recorded.
        /// When the wrapped source raises this event off the main thread, listeners and that flush run on the
        /// next Unity player loop tick.
        /// </remarks>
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
            }
        }

        /// <summary>
        /// Gets the event invoked when the output <see cref="FrameMat"/> layout changes after initialization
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
            }
        }

        /// <summary>
        /// Gets the event invoked at the end of each tick when <see cref="DidUpdateThisFrame"/> is
        /// <see langword="true"/>, after any registered derived frames are evaluated, on the Unity main thread.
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
            }
        }

        /// <summary>
        /// Gets the event invoked when the wrapped source has been released on the Unity main thread.
        /// </summary>
        /// <remarks>
        /// Raised when <see cref="ReleaseAsync"/> completes, including when the wrapped source was still initializing
        /// (<see cref="MatSourceState.Initializing"/>) and before <see cref="OnInitialized"/>.
        /// Not raised by <see cref="Dispose"/> or <see cref="DisposeAsync"/>.
        /// </remarks>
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
            }
        }

        /// <summary>
        /// Gets the event invoked when the wrapped source has been disposed on the Unity main thread.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Not raised by <see cref="Release"/> or <see cref="ReleaseAsync"/>. When the source is initialized and disposed
        /// without a prior release, <see cref="OnReleased"/> is not raised.
        /// </para>
        /// <para>
        /// On single-threaded hosts (for example browser/WebAssembly targets), product teardown must call
        /// <see cref="DisposeAsync"/>; do not use <see cref="Dispose"/>.
        /// </para>
        /// </remarks>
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
            }
        }

        /// <summary>
        /// Gets the event invoked for expected runtime failures reported by the wrapped source on the Unity main thread.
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
            }
        }

        /// <summary>
        /// Gets the event invoked when a registered derived frame's <see cref="IDerivedFrame.FrameMat"/>
        /// layout changes after initialization without a full release cycle, on the Unity main thread.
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
        /// Gets or sets whether <see cref="Update"/> advances the wrapped <see cref="IMatSourceTickable"/> each frame.
        /// When <see langword="false"/>, call <see cref="Tick"/> or <see cref="Tick(float)"/> manually.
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
                _commonSettings.AutoTick = value;
            }
        }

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

        /// <summary>
        /// Gets or sets whether to rotate the output image 90 degrees clockwise.
        /// After initialization, changing this value re-establishes the output layout and raises <see cref="OnFrameMatLayoutChanged"/>.
        /// </summary>
        /// <remarks>
        /// When <see cref="MatSource"/> is set, this assignment is copied to the wrapped
        /// <see cref="IMatTransformable"/> immediately, including while initialization is in progress.
        /// It does not wait for the next <c>Update</c> or the inspector apply delay.
        /// Inspector edits still apply after that delay via <see cref="OnValidate"/>.
        /// </remarks>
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
                if (_commonSettings.Rotate90Degree != value)
                {
                    _commonSettings.Rotate90Degree = value;
                    ApplyCommonLayoutSettingsImmediatelyIfWired();
                }
            }
        }

        /// <summary>
        /// Gets or sets whether to flip the output image vertically.
        /// </summary>
        /// <remarks>
        /// When <see cref="MatSource"/> is set, this assignment is copied to the wrapped
        /// <see cref="IMatTransformable"/> immediately, including while initialization is in progress.
        /// It does not wait for the next <c>Update</c> or the inspector apply delay.
        /// Inspector edits still apply after that delay via <see cref="OnValidate"/>.
        /// </remarks>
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
                if (_commonSettings.FlipVertical != value)
                {
                    _commonSettings.FlipVertical = value;
                    ApplyCommonCheapSettingsImmediatelyIfWired();
                }
            }
        }

        /// <summary>
        /// Gets or sets whether to flip the output image horizontally.
        /// </summary>
        /// <remarks>
        /// When <see cref="MatSource"/> is set, this assignment is copied to the wrapped
        /// <see cref="IMatTransformable"/> immediately, including while initialization is in progress.
        /// It does not wait for the next <c>Update</c> or the inspector apply delay.
        /// Inspector edits still apply after that delay via <see cref="OnValidate"/>.
        /// </remarks>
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
                if (_commonSettings.FlipHorizontal != value)
                {
                    _commonSettings.FlipHorizontal = value;
                    ApplyCommonCheapSettingsImmediatelyIfWired();
                }
            }
        }

        /// <summary>
        /// Gets or sets the output color format for <see cref="FrameMat"/>.
        /// After initialization, changing this value re-establishes the output layout and raises <see cref="OnFrameMatLayoutChanged"/>.
        /// </summary>
        /// <remarks>
        /// When <see cref="MatSource"/> is set, this assignment is copied to the wrapped source immediately,
        /// including while initialization is in progress.
        /// It does not wait for the next <c>Update</c> or the inspector apply delay.
        /// Inspector edits still apply after that delay via <see cref="OnValidate"/>.
        /// </remarks>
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
                if (_commonSettings.OutputColorFormat != value)
                {
                    _commonSettings.OutputColorFormat = value;
                    ApplyCommonLayoutSettingsImmediatelyIfWired();
                }
            }
        }

        /// <summary>
        /// Gets the native color format produced by the underlying grabber.
        /// Returns <see cref="SourceToMatColorFormat.BGR"/> when <see cref="MatSource"/> is not set.
        /// </summary>
        public SourceToMatColorFormat BaseColorFormat =>
            MatSource != null ? MatSource.BaseColorFormat : SourceToMatColorFormat.BGR;

        /// <summary>
        /// Gets or sets the initialization wait timeout in milliseconds.
        /// </summary>
        /// <remarks>
        /// When <see cref="MatSource"/> is set, this assignment is copied to the wrapped source immediately,
        /// including while initialization is in progress.
        /// It does not wait for the next <c>Update</c> or the inspector apply delay.
        /// Inspector edits still apply after that delay via <see cref="OnValidate"/>.
        /// </remarks>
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
                if (_commonSettings.InitTimeoutMs != clampedValue)
                {
                    _commonSettings.InitTimeoutMs = clampedValue;
                    ApplyCommonCheapSettingsImmediatelyIfWired();
                }
            }
        }

        /// <summary>
        /// Gets or sets the derived frame settings synchronized to the wrapped source.
        /// An empty array leaves only the source layer <see cref="FrameMat"/> active.
        /// </summary>
        /// <remarks>
        /// When the wrapped source implements <see cref="IMatSourceDerivedFrames"/>, this assignment
        /// is copied immediately, including while initialization is in progress.
        /// It does not wait for the next <c>Update</c> or the inspector apply delay.
        /// Inspector edits still apply after that delay via <see cref="OnValidate"/>.
        /// </remarks>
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
                ApplyDerivedFrameSettingsImmediatelyIfWired();
            }
        }

        /// <summary>
        /// Gets the derived frame collection on the wrapped <see cref="IMatSourceDerivedFrames"/>.
        /// Returns <see langword="null"/> when <see cref="MatSource"/> is not set or does not implement
        /// <see cref="IMatSourceDerivedFrames"/>.
        /// </summary>
        /// <remarks>
        /// Forwards to <see cref="IMatSourceDerivedFrames.DerivedFrames"/>.
        /// Use <see cref="DerivedFrameCollection.Get(string)"/> for the output view, or
        /// <see cref="DerivedFrameCollection.GetProcessor(string)"/> when you need <see cref="DerivedFrameSettings"/>.
        /// </remarks>
        public DerivedFrameCollection DerivedFrames =>
            _subscribedMatSourceDerivedFrames != null ? _subscribedMatSourceDerivedFrames.DerivedFrames : null;

        // Unity Lifecycle Methods
        protected virtual void OnEnable()
        {
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
            _mainThreadSynchronizationContext = SynchronizationContext.Current;
        }

        protected virtual void Update()
        {
            FlushPendingMainThreadActions();
            ProcessApplyDebounce();
            EnsureCommonSettings();
            if (_commonSettings.AutoTick)
            {
                TickMatSource(Time.deltaTime);
            }
        }

        protected virtual void OnValidate()
        {
            EnsureCommonSettings();
            _commonSettings.ClampInitTimeoutMs();
            ValidateDerivedFrameInspectorFields();
            if (Application.isPlaying)
            {
                RequestApplyChanges();
            }
        }

        /// <summary>
        /// Disposes the wrapped source when the component is destroyed.
        /// </summary>
        /// <remarks>
        /// Calls <see cref="Dispose"/>. On single-threaded hosts (for example browser/WebAssembly targets),
        /// product teardown must <see langword="await"/> <see cref="DisposeAsync"/> before this callback;
        /// a completed <see cref="DisposeAsync"/> makes this call a no-op.
        /// </remarks>
        protected virtual void OnDestroy()
        {
            Dispose();
        }

        // Public Methods
        /// <summary>
        /// Attempts to get an optional meta property value from the wrapped <see cref="MatSource"/>.
        /// </summary>
        /// <param name="key">The meta key. See <see cref="SourceToMatMetaKeys"/> and <see cref="SourceToMatUnityMetaKeys"/>.</param>
        /// <param name="value">When this method returns <see langword="true"/>, the retrieved value; otherwise the default value.</param>
        /// <returns>
        /// <see langword="true"/> when the key is supported and a value is available;
        /// otherwise <see langword="false"/> (including when <see cref="MatSource"/> is not set).
        /// </returns>
        public bool TryGetMeta(string key, out object value)
        {
            if (MatSource == null)
            {
                value = null;
                return false;
            }

            return MatSource.TryGetMeta(key, out value);
        }

        /// <summary>
        /// Attempts to set an optional meta property value on the wrapped <see cref="MatSource"/>.
        /// </summary>
        /// <param name="key">The meta key. See <see cref="SourceToMatMetaKeys"/> and <see cref="SourceToMatUnityMetaKeys"/>.</param>
        /// <param name="value">The value to set.</param>
        /// <returns>
        /// <see langword="true"/> when the key is supported and the value was applied;
        /// otherwise <see langword="false"/> (including when <see cref="MatSource"/> is not set).
        /// </returns>
        public bool TrySetMeta(string key, object value)
        {
            if (MatSource == null)
            {
                return false;
            }

            return MatSource.TrySetMeta(key, value);
        }

        /// <summary>
        /// Initializes the wrapped source without awaiting completion.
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
        /// Initializes the wrapped source asynchronously.
        /// Playback remains in the ready state until <see cref="PlayAsync"/> is called.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// A task that completes when initialization finishes, or immediately when initialization is already in progress.
        /// When <see cref="OnInitialized"/> ran on the same call stack, pending heavy inspector changes from that
        /// listener are applied before the task completes.
        /// </returns>
        public Task InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (_isDisposed)
            {
                return Task.CompletedTask;
            }

            return RunInitializeAsync(PlaybackRestoreMode.Ready, cancellationToken);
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

            return RequireMatSource().PlayAsync(cancellationToken);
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

            return RequireMatSource().PauseAsync(cancellationToken);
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

            return RequireMatSource().StopAsync(cancellationToken);
        }

        /// <summary>
        /// Releases the wrapped source without awaiting completion.
        /// </summary>
        /// <remarks>
        /// <see cref="Dispose"/>, <see cref="DisposeAsync"/>, and <see cref="OnDestroy"/> wait for in-flight
        /// lifecycle operations on the wrapped <see cref="MatSourceBase"/> (including initialize and release)
        /// before closing the wrapped source.
        /// </remarks>
        public void Release()
        {
            if (_isDisposed)
            {
                return;
            }

            _ = BeginMatSourceReleaseAsync();
        }

        /// <summary>
        /// Releases the wrapped source asynchronously.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when resources have been released.</returns>
        public Task ReleaseAsync(CancellationToken cancellationToken = default)
        {
            if (_isDisposed || MatSource == null)
            {
                return Task.CompletedTask;
            }

            return BeginMatSourceReleaseAsync(cancellationToken);
        }

        /// <summary>
        /// Disposes the wrapped source synchronously.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Does not call <see cref="Release"/> or <see cref="ReleaseAsync"/> first. When the source is initialized,
        /// only <see cref="OnDisposed"/> is raised, not <see cref="OnReleased"/>.
        /// </para>
        /// <para>
        /// On single-threaded hosts (for example browser/WebAssembly targets), product teardown must call
        /// <see cref="DisposeAsync"/>; do not use this method.
        /// There is no safe way to wait for incomplete async work on a single-threaded host from
        /// <see cref="IDisposable.Dispose"/>.
        /// </para>
        /// </remarks>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            CancelApplyDebounce();
            WaitForMatSourceLifecycleBeforeDispose();
            MatSource?.Dispose();
            CompleteDisposeCleanup();
        }

        /// <summary>
        /// Disposes the wrapped source asynchronously. Required on single-threaded hosts (for example
        /// browser/WebAssembly targets); do not use <see cref="Dispose"/> on those hosts.
        /// </summary>
        /// <remarks>
        /// Does not call <see cref="Release"/> or <see cref="ReleaseAsync"/> first. When the source is initialized,
        /// only <see cref="OnDisposed"/> is raised, not <see cref="OnReleased"/>.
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

            CancelApplyDebounce();
            await WaitForMatSourceLifecycleBeforeDisposeAsync();
            if (MatSource != null)
            {
                // Do not ConfigureAwait(false): keep caller SyncContext for CompleteDisposeCleanup (main-thread flush).
                await MatSource.DisposeAsync();
            }

            CompleteDisposeCleanup();
        }

        /// <summary>
        /// Advances the wrapped <see cref="IMatSourceTickable"/> by <see cref="Time.deltaTime"/>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// When <see cref="AutoTick"/> is <see langword="true"/>, this method is a no-op because
        /// <see cref="Update"/> already drives ticking. In the Unity Editor, calling it while
        /// <see cref="AutoTick"/> is enabled logs a one-time warning.
        /// </para>
        /// <para>
        /// For manual driving, set <see cref="AutoTick"/> to <see langword="false"/> first.
        /// Calling <see cref="IMatSourceTickable.Tick(float)"/> on <see cref="MatSource"/> directly bypasses this guard and is intended for advanced use only.
        /// </para>
        /// </remarks>
        public void Tick()
        {
            Tick(Time.deltaTime);
        }

        /// <summary>
        /// Advances the wrapped <see cref="IMatSourceTickable"/> by the specified elapsed time.
        /// </summary>
        /// <param name="deltaTime">Elapsed time in seconds since the previous tick.</param>
        /// <remarks>
        /// <inheritdoc cref="Tick()" path="/remarks/*"/>
        /// </remarks>
        public void Tick(float deltaTime)
        {
            EnsureCommonSettings();
            if (_commonSettings.AutoTick)
            {
#if UNITY_EDITOR
                LogManualTickIgnoredWarningOnce();
#endif
                return;
            }

            FlushPendingMainThreadActions();
            ProcessApplyDebounce();
            TickMatSource(deltaTime);
        }

        // Protected Methods
        /// <summary>
        /// Returns <see langword="true"/> when derived frame inspector settings differ from the last applied snapshot.
        /// </summary>
        /// <returns><see langword="true"/> when derived frame settings changed; otherwise <see langword="false"/>.</returns>
        protected bool HasDerivedFrameSettingsRequestedChanges()
        {
            return HasDerivedFrameLayoutCheapRequestedChanges()
                || HasDerivedFrameCheapRequestedChanges();
        }

        /// <summary>
        /// Returns <see langword="true"/> when derived frame layout-affecting inspector fields differ from the applied snapshot
        /// (enabled / name / scale / output color). Array length changes are treated as layout-affecting.
        /// </summary>
        /// <returns><see langword="true"/> when derived layout cheap changes are pending; otherwise <see langword="false"/>.</returns>
        protected bool HasDerivedFrameLayoutCheapRequestedChanges()
        {
            EnsureDerivedFrames();
            DerivedFrameInspectorSettings[] requestedSettings = _derivedFrames.Settings ?? Array.Empty<DerivedFrameInspectorSettings>();
            DerivedFrameInspectorSettings[] appliedSettings = _appliedDerivedFrameSettings ?? Array.Empty<DerivedFrameInspectorSettings>();
            if (requestedSettings.Length != appliedSettings.Length)
            {
                return true;
            }

            for (int i = 0; i < requestedSettings.Length; i++)
            {
                DerivedFrameInspectorSettings requestedSetting = requestedSettings[i];
                DerivedFrameInspectorSettings appliedSetting = appliedSettings[i];
                if (requestedSetting == null && appliedSetting == null)
                {
                    continue;
                }

                if (requestedSetting == null || appliedSetting == null || !requestedSetting.LayoutContentEquals(appliedSetting))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns <see langword="true"/> when only non-layout derived frame fields differ
        /// (<see cref="DerivedFrameInspectorSettings.ProcessEveryNFrames"/>).
        /// </summary>
        /// <returns><see langword="true"/> when derived cheap changes are pending; otherwise <see langword="false"/>.</returns>
        protected bool HasDerivedFrameCheapRequestedChanges()
        {
            EnsureDerivedFrames();
            DerivedFrameInspectorSettings[] requestedSettings = _derivedFrames.Settings ?? Array.Empty<DerivedFrameInspectorSettings>();
            DerivedFrameInspectorSettings[] appliedSettings = _appliedDerivedFrameSettings ?? Array.Empty<DerivedFrameInspectorSettings>();
            if (requestedSettings.Length != appliedSettings.Length)
            {
                return false;
            }

            for (int i = 0; i < requestedSettings.Length; i++)
            {
                DerivedFrameInspectorSettings requestedSetting = requestedSettings[i];
                DerivedFrameInspectorSettings appliedSetting = appliedSettings[i];
                if (requestedSetting == null && appliedSetting == null)
                {
                    continue;
                }

                if (requestedSetting == null || appliedSetting == null)
                {
                    return false;
                }

                if (requestedSetting.LayoutContentEquals(appliedSetting)
                    && requestedSetting.ProcessEveryNFrames != appliedSetting.ProcessEveryNFrames)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Synchronizes <see cref="DerivedFrameSettings"/> to the wrapped <see cref="IMatSourceDerivedFrames"/>.
        /// Disabled entries and empty names are skipped. Removed array entries are unregistered.
        /// Existing processors with the same name are updated in place so <see cref="IDerivedFrame"/> references stay valid.
        /// Layout-affecting updates trigger an immediate derived buffer sync on <see cref="MatSourceBase"/> so
        /// <see cref="OnDerivedFrameLayoutChanged"/> can fire without waiting for the next source-frame tick.
        /// No-op when <see cref="MatSource"/> does not implement <see cref="IMatSourceDerivedFrames"/>.
        /// </summary>
        protected void SyncDerivedFramesToMatSource()
        {
            DerivedFrameCollection derivedFrames = DerivedFrames;
            if (derivedFrames == null)
            {
                return;
            }

            EnsureDerivedFrames();
            DerivedFrameInspectorSettings[] settingsArray = _derivedFrames.Settings;

            var desiredNames = new HashSet<string>(StringComparer.Ordinal);
            if (settingsArray != null)
            {
                for (int i = 0; i < settingsArray.Length; i++)
                {
                    DerivedFrameInspectorSettings inspectorSettings = settingsArray[i];
                    if (inspectorSettings == null || !inspectorSettings.Enabled)
                    {
                        continue;
                    }

                    DerivedFrameSettings runtimeSettings = inspectorSettings.ToSettings();
                    desiredNames.Add(runtimeSettings.Name);
                    derivedFrames.AddOrUpdateSettings(runtimeSettings);
                }
            }

            var namesToRemove = new List<string>();
            foreach (IDerivedFrame item in derivedFrames.Items)
            {
                if (!desiredNames.Contains(item.Name))
                {
                    namesToRemove.Add(item.Name);
                }
            }

            for (int i = 0; i < namesToRemove.Count; i++)
            {
                derivedFrames.RemoveSettings(namesToRemove[i]);
            }
        }

        /// <summary>
        /// Stores the current <see cref="DerivedFrameSettings"/> as the applied snapshot.
        /// </summary>
        protected void CaptureDerivedFrameSettingsAppliedSnapshot()
        {
            EnsureDerivedFrames();
            DerivedFrameInspectorSettings[] settingsArray = _derivedFrames.Settings;
            if (settingsArray == null || settingsArray.Length == 0)
            {
                _appliedDerivedFrameSettings = Array.Empty<DerivedFrameInspectorSettings>();
                return;
            }

            DerivedFrameInspectorSettings[] snapshot = new DerivedFrameInspectorSettings[settingsArray.Length];
            for (int i = 0; i < settingsArray.Length; i++)
            {
                snapshot[i] = settingsArray[i] != null ? settingsArray[i].Clone() : null;
            }

            _appliedDerivedFrameSettings = snapshot;
        }

        /// <summary>
        /// Clamps derived frame inspector values to supported ranges.
        /// </summary>
        protected void ValidateDerivedFrameInspectorFields()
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

        /// <summary>
        /// Replaces <see cref="MatSource"/> and subscribes to its C# events for UnityEvent bridging.
        /// </summary>
        /// <param name="matSource">The source to wrap.</param>
        protected void SetMatSource(IMatSource matSource)
        {
            UnsubscribeMatSourceEvents();
            MatSource = matSource;
            SubscribeMatSourceEvents(matSource);
        }

        /// <summary>
        /// Schedules a debounced apply of inspector-requested changes during Play mode.
        /// </summary>
        /// <remarks>
        /// Use this from <see cref="OnValidate"/> and from property setters that require a full
        /// release and re-initialize. Properties such as <see cref="FlipHorizontal"/> apply to
        /// <see cref="MatSource"/> immediately when it is set and do not use this method.
        /// Inspector changes received while initialization is in progress are deferred until it completes.
        /// </remarks>
        protected void RequestApplyChanges()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            _applyPending = true;
            _applyDebounceTimer = APPLY_DEBOUNCE_SECONDS;
        }

        /// <summary>
        /// Returns <see langword="true"/> when a heavy re-initialization is required for pending inspector changes.
        /// </summary>
        /// <returns><see langword="true"/> when heavy changes are pending; otherwise <see langword="false"/>.</returns>
        protected virtual bool HasHeavyRequestedChanges()
        {
            return false;
        }

        /// <summary>
        /// Returns <see langword="true"/> when layout-affecting in-place updates can satisfy pending inspector changes.
        /// </summary>
        /// <returns><see langword="true"/> when layout cheap changes are pending; otherwise <see langword="false"/>.</returns>
        protected virtual bool HasLayoutCheapRequestedChanges()
        {
            EnsureCommonSettings();
            return _commonSettings.Rotate90Degree != _appliedRotate90Degree
                || _commonSettings.OutputColorFormat != _appliedOutputColorFormat
                || HasDerivedFrameLayoutCheapRequestedChanges();
        }

        /// <summary>
        /// Returns <see langword="true"/> when cheap in-place updates can satisfy pending inspector changes.
        /// </summary>
        /// <returns><see langword="true"/> when cheap changes are pending; otherwise <see langword="false"/>.</returns>
        protected virtual bool HasCheapRequestedChanges()
        {
            EnsureCommonSettings();
            return _commonSettings.FlipVertical != _appliedFlipVertical
                || _commonSettings.FlipHorizontal != _appliedFlipHorizontal
                || _commonSettings.InitTimeoutMs != _appliedInitTimeoutMs
                || HasDerivedFrameCheapRequestedChanges();
        }

        /// <summary>
        /// Applies layout-affecting pending inspector changes without a full release and re-initialization cycle.
        /// </summary>
        /// <remarks>
        /// Primary <see cref="Rotate90Degree"/> / <see cref="OutputColorFormat"/> updates re-establish
        /// <see cref="FrameMat"/> and raise <see cref="OnFrameMatLayoutChanged"/>.
        /// Derived <see cref="DerivedFrameInspectorSettings.ScaleRatio"/> / color updates sync to
        /// <see cref="MatSourceBase"/> and raise <see cref="OnDerivedFrameLayoutChanged"/> when the
        /// derived output layout changes, without waiting for the next source-frame tick.
        /// </remarks>
        protected virtual void ApplyLayoutCheapRequestedChanges()
        {
            SyncCommonLayoutSettingsToMatSource();
            CaptureCommonLayoutSettingsAppliedSnapshot();

            if (HasDerivedFrameLayoutCheapRequestedChanges())
            {
                SyncDerivedFramesToMatSource();
                CaptureDerivedFrameSettingsAppliedSnapshot();
            }
        }

        /// <summary>
        /// Applies cheap pending inspector changes without a full release and re-initialization cycle.
        /// </summary>
        /// <remarks>
        /// Flip / timeout and derived <see cref="DerivedFrameInspectorSettings.ProcessEveryNFrames"/> updates
        /// do not raise layout events.
        /// </remarks>
        protected virtual void ApplyCheapRequestedChanges()
        {
            SyncCommonCheapSettingsToMatSource();
            CaptureCommonCheapSettingsAppliedSnapshot();

            if (HasDerivedFrameCheapRequestedChanges())
            {
                SyncDerivedFramesToMatSource();
                CaptureDerivedFrameSettingsAppliedSnapshot();
            }
        }

        /// <summary>
        /// Synchronizes common layout settings to the wrapped <see cref="IMatSource"/>.
        /// </summary>
        protected void SyncCommonLayoutSettingsToMatSource()
        {
            EnsureCommonSettings();
            IMatTransformable matSourceTransformable = _subscribedMatSourceTransformable;
            if (matSourceTransformable != null)
            {
                matSourceTransformable.Rotate90Degree = _commonSettings.Rotate90Degree;
            }

            IMatSource matSource = MatSource;
            if (matSource != null)
            {
                matSource.OutputColorFormat = _commonSettings.OutputColorFormat;
            }
        }

        /// <summary>
        /// Synchronizes common cheap settings to the wrapped <see cref="IMatSource"/>.
        /// </summary>
        protected void SyncCommonCheapSettingsToMatSource()
        {
            EnsureCommonSettings();
            IMatTransformable matSourceTransformable = _subscribedMatSourceTransformable;
            if (matSourceTransformable != null)
            {
                matSourceTransformable.FlipVertical = _commonSettings.FlipVertical;
                matSourceTransformable.FlipHorizontal = _commonSettings.FlipHorizontal;
            }

            IMatSource matSource = MatSource;
            if (matSource != null)
            {
                matSource.InitTimeoutMs = _commonSettings.InitTimeoutMs;
            }
        }

        /// <summary>
        /// Synchronizes all common inspector settings to the wrapped <see cref="IMatSource"/>.
        /// </summary>
        protected void SyncCommonSettingsToMatSource()
        {
            SyncCommonLayoutSettingsToMatSource();
            SyncCommonCheapSettingsToMatSource();
        }

        /// <summary>
        /// Copies <paramref name="updateFrameMatOnTick"/> onto the wrapped <see cref="MatSourceBase"/> when wired.
        /// No-op when <see cref="MatSource"/> is not a <see cref="MatSourceBase"/>.
        /// </summary>
        /// <param name="updateFrameMatOnTick">
        /// Whether Playing ticks should copy grabber frames into the owned <see cref="IMatSource.FrameMat"/>.
        /// </param>
        protected void SyncUpdateFrameMatOnTickToMatSource(bool updateFrameMatOnTick)
        {
            if (MatSource is MatSourceBase matSourceBase)
            {
                matSourceBase.UpdateFrameMatOnTick = updateFrameMatOnTick;
            }
        }

        /// <summary>
        /// Stores the current common layout settings as the applied snapshot.
        /// </summary>
        protected void CaptureCommonLayoutSettingsAppliedSnapshot()
        {
            EnsureCommonSettings();
            _appliedRotate90Degree = _commonSettings.Rotate90Degree;
            _appliedOutputColorFormat = _commonSettings.OutputColorFormat;
        }

        /// <summary>
        /// Stores the current common cheap settings as the applied snapshot.
        /// </summary>
        protected void CaptureCommonCheapSettingsAppliedSnapshot()
        {
            EnsureCommonSettings();
            _appliedFlipVertical = _commonSettings.FlipVertical;
            _appliedFlipHorizontal = _commonSettings.FlipHorizontal;
            _appliedInitTimeoutMs = _commonSettings.InitTimeoutMs;
        }

        /// <summary>
        /// Stores the current common inspector settings as the applied snapshot.
        /// </summary>
        protected void CaptureCommonSettingsAppliedSnapshot()
        {
            CaptureCommonLayoutSettingsAppliedSnapshot();
            CaptureCommonCheapSettingsAppliedSnapshot();
        }

        /// <summary>
        /// Records the current inspector values as the applied snapshot.
        /// Call only after those values have been copied to <see cref="MatSource"/>, except when recording
        /// wired defaults before the first initialize.
        /// </summary>
        protected virtual void CaptureAppliedSnapshot()
        {
            CaptureCommonSettingsAppliedSnapshot();
            CaptureDerivedFrameSettingsAppliedSnapshot();
        }

        /// <summary>
        /// Copies common cheap and layout inspector settings to <see cref="MatSource"/>, then records the
        /// applied snapshot. Derived helpers that add source-specific snapshot fields should override
        /// <see cref="CaptureAppliedSnapshot"/>.
        /// </summary>
        protected void SyncCommonSettingsAndCaptureAppliedSnapshot()
        {
            SyncCommonSettingsToMatSource();
            CaptureAppliedSnapshot();
        }

        /// <summary>
        /// Applies heavy pending inspector changes, typically by releasing and re-initializing the wrapped source.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when heavy changes have been applied.</returns>
        protected virtual Task ApplyHeavyRequestedChangesAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Initializes (or recovers) the wrapped source with <see cref="PlaybackRestoreMode.Ready"/>
        /// after a prior successful initialize left the helper uninitialized (for example a failed Heavy re-init).
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when recovery initialize finishes.</returns>
        protected Task RecoverInitializeForHeavyApplyAsync(CancellationToken cancellationToken = default)
        {
            return RunInitializeAsync(PlaybackRestoreMode.Ready, cancellationToken);
        }

        /// <summary>
        /// Captures the current playback state for source-swap re-initialization.
        /// Delegates to the wrapped <see cref="IMatSourceReinitializable"/> when available.
        /// </summary>
        /// <returns>The playback state to restore after re-initialization.</returns>
        protected PlaybackRestoreMode CapturePlaybackRestoreMode()
        {
            if (_subscribedMatSourceReinitializable != null)
            {
                return _subscribedMatSourceReinitializable.CapturePlaybackRestoreMode();
            }

            if (IsPlaying)
            {
                return PlaybackRestoreMode.Playing;
            }

            if (IsPaused)
            {
                return PlaybackRestoreMode.Paused;
            }

            return PlaybackRestoreMode.Ready;
        }

        /// <summary>
        /// Initializes the wrapped <see cref="IMatSourceReinitializable"/> with the requested playback restore mode.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="playbackRestoreMode">Playback state to apply before <see cref="OnInitialized"/> is raised.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// A task that completes when initialization finishes, or immediately when initialization is already in progress.
        /// When <see cref="OnInitialized"/> ran on the same call stack, pending heavy inspector changes from that
        /// listener are applied before the task completes.
        /// </returns>
        protected Task RunInitializeAsync(
            PlaybackRestoreMode playbackRestoreMode,
            CancellationToken cancellationToken = default)
        {
            if (_isDisposed || _isInitializing)
            {
                return Task.CompletedTask;
            }

            return RunMatSourceInitOperationAsync(
                matSourceReinitializable => matSourceReinitializable.InitializeAsync(playbackRestoreMode, cancellationToken));
        }

        /// <summary>
        /// Re-initializes the wrapped <see cref="IMatSourceReinitializable"/> with the requested playback restore mode.
        /// When initialization is already in progress, the call is ignored.
        /// </summary>
        /// <param name="playbackRestoreMode">Playback state to apply before <see cref="OnInitialized"/> is raised.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>
        /// A task that completes when re-initialization finishes, or immediately when initialization is already in progress.
        /// When <see cref="OnInitialized"/> ran on the same call stack, pending heavy inspector changes from that
        /// listener are applied before the task completes.
        /// </returns>
        protected Task RunReinitializeAsync(
            PlaybackRestoreMode playbackRestoreMode,
            CancellationToken cancellationToken = default)
        {
            if (_isDisposed || _isInitializing)
            {
                return Task.CompletedTask;
            }

            return RunMatSourceInitOperationAsync(
                matSourceReinitializable => matSourceReinitializable.ReinitializeAsync(playbackRestoreMode, cancellationToken));
        }

        /// <summary>
        /// Applies pending inspector changes after debounce. Heavy changes take precedence over cheap changes.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that completes when requested changes have been applied.</returns>
        protected virtual async Task ApplyRequestedChangesAsync(CancellationToken cancellationToken = default)
        {
            if (HasHeavyRequestedChanges())
            {
                await ApplyHeavyRequestedChangesAsync(cancellationToken);
                return;
            }

            if (HasLayoutCheapRequestedChanges())
            {
                ApplyLayoutCheapRequestedChanges();
            }

            if (HasCheapRequestedChanges())
            {
                ApplyCheapRequestedChanges();
            }
        }

        /// <summary>
        /// Invokes <paramref name="action"/> on the Unity main thread.
        /// When already on the main thread, runs <paramref name="action"/> immediately.
        /// </summary>
        /// <param name="action">The action to invoke.</param>
        protected void InvokeOnMainThread(Action action)
        {
            if (action == null)
            {
                return;
            }

            if (IsOnMainThread())
            {
                action();
                return;
            }

            lock (_pendingMainThreadActionsLock)
            {
                _pendingMainThreadActions.Enqueue(action);
            }
        }

        // Private Methods
        private void EnsureCommonSettings()
        {
            if (_commonSettings == null)
            {
                _commonSettings = new SourceToMatCommonInspectorSettings();
            }
        }

        /// <summary>
        /// Copies <see cref="FlipVertical"/>, <see cref="FlipHorizontal"/>, and <see cref="InitTimeoutMs"/>
        /// to the wrapped source immediately and records them as applied.
        /// No-op when <see cref="MatSource"/> is not set. Does not call <see cref="RequestApplyChanges"/>.
        /// Safe to call while initialization is in progress.
        /// </summary>
        private void ApplyCommonCheapSettingsImmediatelyIfWired()
        {
            if (MatSource == null)
            {
                return;
            }

            SyncCommonCheapSettingsToMatSource();
            CaptureCommonCheapSettingsAppliedSnapshot();
        }

        /// <summary>
        /// Copies <see cref="Rotate90Degree"/> and <see cref="OutputColorFormat"/>
        /// to the wrapped source immediately and records them as applied.
        /// No-op when <see cref="MatSource"/> is not set. Does not call <see cref="RequestApplyChanges"/>.
        /// Safe to call while initialization is in progress.
        /// </summary>
        private void ApplyCommonLayoutSettingsImmediatelyIfWired()
        {
            if (MatSource == null)
            {
                return;
            }

            SyncCommonLayoutSettingsToMatSource();
            CaptureCommonLayoutSettingsAppliedSnapshot();
        }

        /// <summary>
        /// Copies <see cref="DerivedFrameSettings"/> to the wrapped source immediately and records them as applied.
        /// No-op when the wrapped source does not implement <see cref="IMatSourceDerivedFrames"/>.
        /// Does not call <see cref="RequestApplyChanges"/>. Safe to call while initialization is in progress.
        /// </summary>
        private void ApplyDerivedFrameSettingsImmediatelyIfWired()
        {
            if (DerivedFrames == null)
            {
                return;
            }

            SyncDerivedFramesToMatSource();
            CaptureDerivedFrameSettingsAppliedSnapshot();
        }

        /// <summary>
        /// Gets the common inspector settings stored on this helper.
        /// </summary>
        internal SourceToMatCommonInspectorSettings GetCommonInspectorSettings()
        {
            EnsureCommonSettings();
            return _commonSettings;
        }

        /// <summary>
        /// Copies shared common inspector settings onto this helper.
        /// When <see cref="MatSource"/> is set, <see cref="Rotate90Degree"/>, <see cref="FlipVertical"/>,
        /// <see cref="FlipHorizontal"/>, <see cref="OutputColorFormat"/>, and <see cref="InitTimeoutMs"/>
        /// are copied to the wrapped source immediately.
        /// </summary>
        /// <param name="source">The settings to copy.</param>
        internal void CopyCommonInspectorSettingsFrom(SourceToMatCommonInspectorSettings source)
        {
            if (source == null)
            {
                return;
            }

            EnsureCommonSettings();
            _commonSettings.CopyFrom(source);
            ApplyCommonLayoutSettingsImmediatelyIfWired();
            ApplyCommonCheapSettingsImmediatelyIfWired();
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

        private IMatSource RequireMatSource()
        {
            IMatSource matSource = MatSource;
            if (matSource == null)
            {
                throw new SourceToMatException("MatSource is not set.");
            }

            return matSource;
        }

        private async Task RunMatSourceInitOperationAsync(
            Func<IMatSourceReinitializable, Task> operation)
        {
            IMatSourceReinitializable matSourceReinitializable = RequireMatSourceReinitializable();

            // Inspector values used for this initialize are the applied baseline. After OnInitialized,
            // FlushPendingChangesAfterInitializeAsync must see only assignments from that listener.
            // Skip while a heavy apply owns the snapshot so mid-apply Requested* are not marked applied.
            if (!_isReapplying)
            {
                CaptureAppliedSnapshot();
            }

            _isInitializing = true;

            try
            {
                // Do not ConfigureAwait(false): MatSource init uses Unity grabber main-thread marshaling (WebGL deadlock).
                await operation(matSourceReinitializable);

                // Heavy re-init is a no-op while _isInitializing is true. Clear the flag first so
                // OnInitialized assignments such as RequestedWidth can run ApplyHeavyRequestedChangesAsync
                // before snapshots treat those values as already applied.
                _isInitializing = false;
                await FlushPendingChangesAfterInitializeAsync();
            }
            finally
            {
                _isInitializing = false;
                OnMatSourceInitOperationCompleted();
            }
        }

        /// <summary>
        /// Called when a wrapped <see cref="IMatSourceReinitializable"/> init or reinit operation completes,
        /// after <see cref="_isInitializing"/> is cleared and pending changes from <see cref="OnInitialized"/>
        /// have been applied to <see cref="MatSource"/>.
        /// Copies common cheap and layout settings to <see cref="MatSource"/>, then records the applied snapshot
        /// unless a heavy apply is already in progress (that path records the snapshot itself).
        /// </summary>
        protected virtual void OnMatSourceInitOperationCompleted()
        {
            // ApplyHeavyRequestedChangesAsync owns the snapshot while _isReapplying so mid-apply
            // Requested* changes are not marked applied early.
            // Downstream copies of a *ToMatHelper (HLCameraStreamToMatHelper) must keep this order:
            // apply pending changes, sync to MatSource, then snapshot.
            if (_isReapplying)
            {
                return;
            }

            SyncCommonSettingsAndCaptureAppliedSnapshot();
        }

        /// <summary>
        /// Applies pending inspector changes after an <see cref="OnInitialized"/> listener returns.
        /// Layout and cheap settings can be copied while initialization is still in progress.
        /// Heavy changes that require a new initialize wait until <see cref="_isInitializing"/> is cleared.
        /// </summary>
        private void FlushPendingChangesAfterOnInitialized()
        {
            if (_isDisposed)
            {
                return;
            }

            if (HasLayoutCheapRequestedChanges())
            {
                ApplyLayoutCheapRequestedChanges();
            }

            if (HasCheapRequestedChanges())
            {
                ApplyCheapRequestedChanges();
            }

            if (_isInitializing || _isReapplying)
            {
                return;
            }

            if (HasHeavyRequestedChanges())
            {
                _ = RunApplyRequestedChangesAsync();
            }
        }

        /// <summary>
        /// Applies remaining pending inspector changes after an init or reinit operation, including heavy
        /// fields assigned in a synchronous <see cref="OnInitialized"/> listener.
        /// </summary>
        /// <returns>A task that completes when pending changes have been applied, or immediately when none remain.</returns>
        private Task FlushPendingChangesAfterInitializeAsync()
        {
            if (_isDisposed || _isReapplying)
            {
                return Task.CompletedTask;
            }

            if (!HasHeavyRequestedChanges()
                && !HasLayoutCheapRequestedChanges()
                && !HasCheapRequestedChanges())
            {
                return Task.CompletedTask;
            }

            return RunApplyRequestedChangesAsync();
        }

        private IMatSourceReinitializable RequireMatSourceReinitializable()
        {
            if (MatSource == null)
            {
                throw new SourceToMatException("MatSource is not set.");
            }

            IMatSourceReinitializable matSourceReinitializable = _subscribedMatSourceReinitializable;
            if (matSourceReinitializable == null)
            {
                throw new SourceToMatException("MatSource does not implement IMatSourceReinitializable.");
            }

            return matSourceReinitializable;
        }

        private void SubscribeMatSourceEvents(IMatSource matSource)
        {
            _subscribedMatSourceEvents = matSource as IMatSourceEvents;
            _subscribedMatSourceTickable = matSource as IMatSourceTickable;
            _subscribedMatSourceTransformable = matSource as IMatTransformable;
            _subscribedMatSourceReinitializable = matSource as IMatSourceReinitializable;
            _subscribedMatSourceDerivedFrames = matSource as IMatSourceDerivedFrames;

            if (_subscribedMatSourceEvents == null)
            {
                return;
            }

            _subscribedMatSourceEvents.OnInitialized += HandleMatSourceInitialized;
            _subscribedMatSourceEvents.OnFrameMatLayoutChanged += HandleMatSourceFrameMatLayoutChanged;
            _subscribedMatSourceEvents.OnFrameMatUpdated += HandleMatSourceFrameMatUpdated;
            _subscribedMatSourceEvents.OnReleased += HandleMatSourceReleased;
            _subscribedMatSourceEvents.OnDisposed += HandleMatSourceDisposed;
            _subscribedMatSourceEvents.OnErrorOccurred += HandleMatSourceErrorOccurred;
            _subscribedMatSourceEvents.OnDerivedFrameLayoutChanged += HandleMatSourceDerivedFrameLayoutChanged;
        }

        private void UnsubscribeMatSourceEvents()
        {
            if (_subscribedMatSourceEvents != null)
            {
                _subscribedMatSourceEvents.OnInitialized -= HandleMatSourceInitialized;
                _subscribedMatSourceEvents.OnFrameMatLayoutChanged -= HandleMatSourceFrameMatLayoutChanged;
                _subscribedMatSourceEvents.OnFrameMatUpdated -= HandleMatSourceFrameMatUpdated;
                _subscribedMatSourceEvents.OnReleased -= HandleMatSourceReleased;
                _subscribedMatSourceEvents.OnDisposed -= HandleMatSourceDisposed;
                _subscribedMatSourceEvents.OnErrorOccurred -= HandleMatSourceErrorOccurred;
                _subscribedMatSourceEvents.OnDerivedFrameLayoutChanged -= HandleMatSourceDerivedFrameLayoutChanged;
            }

            _subscribedMatSourceEvents = null;
            _subscribedMatSourceTickable = null;
            _subscribedMatSourceTransformable = null;
            _subscribedMatSourceReinitializable = null;
            _subscribedMatSourceDerivedFrames = null;
        }

        private void HandleMatSourceInitialized()
        {
            _hasCompletedInitialize = true;
            InvokeOnMainThread(() =>
            {
                UnityEvent onInitialized = _lifecycleEvents != null ? _lifecycleEvents.OnInitialized : null;
                if (onInitialized != null)
                {
                    onInitialized.Invoke();
                }

                FlushPendingChangesAfterOnInitialized();
            });
        }

        private void HandleMatSourceFrameMatLayoutChanged()
        {
            InvokeOnMainThread(() =>
            {
                UnityEvent onFrameMatLayoutChanged = _frameEvents != null ? _frameEvents.OnFrameMatLayoutChanged : null;
                if (onFrameMatLayoutChanged != null)
                {
                    onFrameMatLayoutChanged.Invoke();
                }
            });
        }

        private void HandleMatSourceFrameMatUpdated()
        {
            InvokeOnMainThread(() =>
            {
                UnityEvent onFrameMatUpdated = _frameEvents != null ? _frameEvents.OnFrameMatUpdated : null;
                if (onFrameMatUpdated != null)
                {
                    onFrameMatUpdated.Invoke();
                }
            });
        }

        private void HandleMatSourceReleased()
        {
            InvokeOnMainThread(() =>
            {
                UnityEvent onReleased = _lifecycleEvents != null ? _lifecycleEvents.OnReleased : null;
                if (onReleased != null)
                {
                    onReleased.Invoke();
                }
            });
        }

        private void HandleMatSourceDisposed()
        {
            InvokeOnMainThread(() =>
            {
                UnityEvent onDisposed = _lifecycleEvents != null ? _lifecycleEvents.OnDisposed : null;
                if (onDisposed != null)
                {
                    onDisposed.Invoke();
                }
            });
        }

        private void HandleMatSourceErrorOccurred(SourceToMatErrorCode errorCode, string message)
        {
            InvokeOnMainThread(() =>
            {
                SourceToMatErrorUnityEvent onErrorOccurred = _errorEvents != null ? _errorEvents.OnErrorOccurred : null;
                if (onErrorOccurred != null)
                {
                    onErrorOccurred.Invoke(errorCode, message);
                }
            });
        }

        private void HandleMatSourceDerivedFrameLayoutChanged(string derivedFrameName)
        {
            InvokeOnMainThread(() =>
            {
                DerivedFrameLayoutChangedUnityEvent onDerivedFrameLayoutChanged =
                    _derivedFrames != null ? _derivedFrames.OnDerivedFrameLayoutChanged : null;
                if (onDerivedFrameLayoutChanged != null)
                {
                    onDerivedFrameLayoutChanged.Invoke(derivedFrameName);
                }
            });
        }

        private bool IsOnMainThread()
        {
            return SourceToMatUnityMainThreadUtils.IsUnityMainThreadAffinity(
                _mainThreadId,
                _mainThreadSynchronizationContext);
        }

        private void FlushPendingMainThreadActions()
        {
            if (_mainThreadId == 0)
            {
                _mainThreadId = Thread.CurrentThread.ManagedThreadId;
            }

            if (_mainThreadSynchronizationContext == null)
            {
                _mainThreadSynchronizationContext = SynchronizationContext.Current;
            }

            while (true)
            {
                Action action;
                lock (_pendingMainThreadActionsLock)
                {
                    if (_pendingMainThreadActions.Count == 0)
                    {
                        return;
                    }

                    action = _pendingMainThreadActions.Dequeue();
                }

                action();
            }
        }

        private void ClearPendingMainThreadActions()
        {
            lock (_pendingMainThreadActionsLock)
            {
                _pendingMainThreadActions.Clear();
            }
        }

        private void ProcessApplyDebounce()
        {
            if (!_applyPending)
            {
                return;
            }

            _applyDebounceTimer -= Time.deltaTime;
            if (_applyDebounceTimer > 0f)
            {
                return;
            }

            _applyPending = false;

            if (_isReapplying || _isInitializing)
            {
                RequestApplyChanges();
                return;
            }

            _ = RunApplyRequestedChangesAsync();
        }

        private async Task RunApplyRequestedChangesAsync()
        {
            _isReapplying = true;
            try
            {
                await ApplyRequestedChangesAsync();
            }
            finally
            {
                _isReapplying = false;
            }
        }

        private void CancelApplyDebounce()
        {
            _applyPending = false;
            _applyDebounceTimer = 0f;
        }

        private void TickMatSource(float deltaTime)
        {
            _subscribedMatSourceTickable?.Tick(deltaTime);
        }

#if UNITY_EDITOR
        private void LogManualTickIgnoredWarningOnce()
        {
            if (_manualTickIgnoredWarningLogged)
            {
                return;
            }

            _manualTickIgnoredWarningLogged = true;
            UnityEngine.Debug.LogWarning(
                "[SourceToMatHelperBase] Tick() was called while AutoTick is true. " +
                "Set AutoTick to false for manual tick driving, or rely on Update-driven ticking.",
                this);
        }
#endif

        private Task BeginMatSourceReleaseAsync(CancellationToken cancellationToken = default)
        {
            Task inFlightReleaseTask = _matSourceReleaseTask;
            if (inFlightReleaseTask != null && !inFlightReleaseTask.IsCompleted)
            {
                return inFlightReleaseTask;
            }

            IMatSource matSource = MatSource;
            if (_isDisposed || matSource == null)
            {
                return Task.CompletedTask;
            }

            _matSourceReleaseTask = matSource.ReleaseAsync(cancellationToken);
            return _matSourceReleaseTask;
        }

        private void WaitForMatSourceLifecycleBeforeDispose()
        {
            Task lifecycleTask = GetMatSourceLifecycleTaskForDisposeWait();
            if (lifecycleTask == null || lifecycleTask.IsCompleted)
            {
                return;
            }

            if (!PollUntilTaskCompleteOrTimeout(lifecycleTask, MAT_SOURCE_LIFECYCLE_WAIT_TIMEOUT))
            {
                UnityEngine.Debug.LogWarning(
                    $"[{GetType().Name}] Lifecycle wait timeout: LifecycleTask did not complete within {MAT_SOURCE_LIFECYCLE_WAIT_TIMEOUT.TotalMilliseconds:0}ms before Dispose.",
                    this);
            }
            else if (lifecycleTask.IsFaulted)
            {
                _ = lifecycleTask.Exception;
            }
        }

        private async Task WaitForMatSourceLifecycleBeforeDisposeAsync()
        {
            Task lifecycleTask = GetMatSourceLifecycleTaskForDisposeWait();
            if (lifecycleTask == null || lifecycleTask.IsCompleted)
            {
                return;
            }

            if (!await PollUntilTaskCompleteOrTimeoutAsync(lifecycleTask, MAT_SOURCE_LIFECYCLE_WAIT_TIMEOUT))
            {
                UnityEngine.Debug.LogWarning(
                    $"[{GetType().Name}] Lifecycle wait timeout: LifecycleTask did not complete within {MAT_SOURCE_LIFECYCLE_WAIT_TIMEOUT.TotalMilliseconds:0}ms before DisposeAsync.",
                    this);
            }
            else if (lifecycleTask.IsFaulted)
            {
                _ = lifecycleTask.Exception;
            }
        }

        private Task GetMatSourceLifecycleTaskForDisposeWait()
        {
            if (MatSource is MatSourceBase matSourceBase)
            {
                return matSourceBase.LifecycleTask;
            }

            return _matSourceReleaseTask;
        }

        /// <summary>
        /// Existing <see cref="Dispose"/> path only. Polls until <paramref name="task"/> completes or
        /// <paramref name="timeout"/> elapses (synchronous yield). Do not add new call sites;
        /// single-threaded hosts must use <see cref="DisposeAsync"/>.
        /// </summary>
        private static bool PollUntilTaskCompleteOrTimeout(Task task, TimeSpan timeout)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            while (!task.IsCompleted)
            {
                if (stopwatch.Elapsed >= timeout)
                {
                    return false;
                }

                Task.Yield().GetAwaiter().GetResult();
            }

            return true;
        }

        private static async Task<bool> PollUntilTaskCompleteOrTimeoutAsync(Task task, TimeSpan timeout)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            while (!task.IsCompleted)
            {
                if (stopwatch.Elapsed >= timeout)
                {
                    return false;
                }

                await Task.Yield();
            }

            return true;
        }

        private void CompleteDisposeCleanup()
        {
            UnsubscribeMatSourceEvents();
            MatSource = null;
            _matSourceReleaseTask = null;
            if (IsOnMainThread())
            {
                FlushPendingMainThreadActions();
                ClearPendingMainThreadActions();
            }

            _hasCompletedInitialize = false;
            _isDisposed = true;
        }
    }
}
