using System;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Manages named <see cref="DerivedFrameProcessor"/> instances and drives them each tick.
    /// </summary>
    public sealed class DerivedFrameCollection : IDisposable
    {
        // Private Fields
        private const float SCALE_RATIO_COMPARISON_EPSILON = 0.0001f;

        private readonly Dictionary<string, DerivedFrameProcessor> _processors =
            new Dictionary<string, DerivedFrameProcessor>(StringComparer.Ordinal);

        private readonly Dictionary<string, FrameMatLayoutSignature> _committedLayouts =
            new Dictionary<string, FrameMatLayoutSignature>(StringComparer.Ordinal);

        private bool _disposed;

        // Public Properties
        /// <summary>
        /// Gets the number of registered derived frames.
        /// </summary>
        public int Count => _processors.Count;

        /// <summary>
        /// Gets the registered derived frame outputs.
        /// </summary>
        public IEnumerable<IDerivedFrame> Items
        {
            get
            {
                foreach (DerivedFrameProcessor processor in _processors.Values)
                {
                    yield return processor;
                }
            }
        }

        // Public Events
        /// <summary>
        /// Occurs when a derived frame output layout (columns, rows, type) is first committed or changes.
        /// </summary>
        public event Action<string> LayoutChanged;

        /// <summary>
        /// Occurs when a derived frame is newly registered or when layout-affecting settings
        /// (<see cref="DerivedFrameSettings.ScaleRatio"/> / <see cref="DerivedFrameSettings.OutputColorFormat"/>) change.
        /// </summary>
        /// <remarks>
        /// Hosts such as <c>MatSourceBase</c> use this to re-sync output buffers immediately so
        /// <see cref="LayoutChanged"/> can fire without waiting for the next source-frame tick.
        /// Non-layout updates such as <see cref="DerivedFrameSettings.ProcessEveryNFrames"/> do not raise this event.
        /// </remarks>
        public event Action LayoutAffectingSettingsChanged;

        // Public Methods
        /// <summary>
        /// Registers a new derived frame or updates an existing one with the same <see cref="DerivedFrameSettings.Name"/>.
        /// Layout-affecting updates (<see cref="DerivedFrameSettings.ScaleRatio"/> / <see cref="DerivedFrameSettings.OutputColorFormat"/>)
        /// raise <see cref="LayoutAffectingSettingsChanged"/> so hosts can re-sync output buffers without waiting for the next source-frame tick.
        /// </summary>
        /// <param name="settings">Derived frame configuration.</param>
        /// <exception cref="ArgumentNullException"><paramref name="settings"/> is <see langword="null"/>.</exception>
        /// <exception cref="ArgumentException"><see cref="DerivedFrameSettings.Name"/> is null or empty.</exception>
        /// <exception cref="ObjectDisposedException">This collection has been disposed.</exception>
        public void AddOrUpdateSettings(DerivedFrameSettings settings)
        {
            ThrowIfDisposed();

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings), "Settings cannot be null.");
            }

            if (string.IsNullOrEmpty(settings.Name))
            {
                throw new ArgumentException("Derived frame name is required.", nameof(settings));
            }

            if (_processors.TryGetValue(settings.Name, out DerivedFrameProcessor existingProcessor))
            {
                DerivedFrameSettings existingSettings = existingProcessor.Settings;
                bool layoutSettingsChanged = HasLayoutAffectingChanges(existingSettings, settings);
                CopySettingsProperties(settings, existingSettings);
                existingProcessor.ResetTickState();
                if (layoutSettingsChanged)
                {
                    _committedLayouts.Remove(settings.Name);
                    LayoutAffectingSettingsChanged?.Invoke();
                }

                return;
            }

            _processors[settings.Name] = new DerivedFrameProcessor(CloneSettings(settings));
            LayoutAffectingSettingsChanged?.Invoke();
        }

        /// <summary>
        /// Removes the derived frame with the specified name.
        /// </summary>
        /// <param name="name">Derived frame name.</param>
        /// <returns>
        /// <see langword="true"/> when a derived frame was removed; otherwise <see langword="false"/>.
        /// </returns>
        /// <exception cref="ObjectDisposedException">This collection has been disposed.</exception>
        public bool RemoveSettings(string name)
        {
            ThrowIfDisposed();

            if (!_processors.TryGetValue(name, out DerivedFrameProcessor processor))
            {
                return false;
            }

            processor.Dispose();
            _processors.Remove(name);
            _committedLayouts.Remove(name);
            return true;
        }

        /// <summary>
        /// Removes all registered derived frames.
        /// </summary>
        /// <exception cref="ObjectDisposedException">This collection has been disposed.</exception>
        public void ClearSettings()
        {
            ThrowIfDisposed();

            foreach (DerivedFrameProcessor processor in _processors.Values)
            {
                processor.Dispose();
            }

            _processors.Clear();
            _committedLayouts.Clear();
        }

        /// <summary>
        /// Gets the derived frame output for the specified name.
        /// </summary>
        /// <param name="name">Derived frame name.</param>
        /// <returns>The derived frame output view.</returns>
        /// <remarks>
        /// For configuration such as <see cref="DerivedFrameSettings"/>, use <see cref="GetProcessor(string)"/>.
        /// </remarks>
        /// <exception cref="KeyNotFoundException">No derived frame is registered with <paramref name="name"/>.</exception>
        /// <exception cref="ObjectDisposedException">This collection has been disposed.</exception>
        public IDerivedFrame Get(string name)
        {
            return RequireProcessor(name);
        }

        /// <summary>
        /// Gets the derived frame processor for the specified name, including its <see cref="DerivedFrameSettings"/>.
        /// </summary>
        /// <param name="name">Derived frame name.</param>
        /// <returns>The derived frame processor.</returns>
        /// <exception cref="KeyNotFoundException">No derived frame is registered with <paramref name="name"/>.</exception>
        /// <exception cref="ObjectDisposedException">This collection has been disposed.</exception>
        public IDerivedFrameProcessor GetProcessor(string name)
        {
            return RequireProcessor(name);
        }

        /// <summary>
        /// Tries to get the derived frame processor for the specified name.
        /// </summary>
        /// <param name="name">Derived frame name.</param>
        /// <param name="processor">When this method returns <see langword="true"/>, the processor; otherwise <see langword="null"/>.</param>
        /// <returns>
        /// <see langword="true"/> when a derived frame is registered with <paramref name="name"/>; otherwise <see langword="false"/>.
        /// </returns>
        /// <exception cref="ObjectDisposedException">This collection has been disposed.</exception>
        public bool TryGetProcessor(string name, out IDerivedFrameProcessor processor)
        {
            ThrowIfDisposed();

            if (_processors.TryGetValue(name, out DerivedFrameProcessor concrete))
            {
                processor = concrete;
                return true;
            }

            processor = null;
            return false;
        }

        private DerivedFrameProcessor RequireProcessor(string name)
        {
            ThrowIfDisposed();

            if (!_processors.TryGetValue(name, out DerivedFrameProcessor processor))
            {
                throw new KeyNotFoundException($"Derived frame '{name}' is not registered.");
            }

            return processor;
        }

        /// <summary>
        /// Resets per-tick counters for all registered derived frames.
        /// </summary>
        internal void ResetAllTickState()
        {
            if (_disposed)
            {
                return;
            }

            foreach (DerivedFrameProcessor processor in _processors.Values)
            {
                processor.ResetTickState();
            }
        }

        /// <summary>
        /// Clears committed derived output layout signatures.
        /// Called when the host primary layout state is reset so the next derived layout commit
        /// follows the same init-phase suppression rules as the primary layer.
        /// </summary>
        internal void ResetCommittedLayouts()
        {
            if (_disposed)
            {
                return;
            }

            _committedLayouts.Clear();
        }

        /// <summary>
        /// Re-applies derived frames whose output buffers do not match the current source layout,
        /// then commits layout changes and raises <see cref="LayoutChanged"/> when the committed signature changes.
        /// </summary>
        /// <param name="sourceFrameMat">Source layer frame mat.</param>
        /// <param name="context">Per-tick metadata from the host source.</param>
        /// <param name="pendingLayoutChanges">
        /// When non-null, appends derived frame names whose output layout changed instead of raising <see cref="LayoutChanged"/>.
        /// </param>
        internal void SyncBuffersIfStale(
            Mat sourceFrameMat,
            in DerivedFrameContext context,
            IList<string> pendingLayoutChanges = null)
        {
            if (_disposed || _processors.Count == 0 || sourceFrameMat == null || sourceFrameMat.IsDisposed)
            {
                return;
            }

            foreach (KeyValuePair<string, DerivedFrameProcessor> entry in _processors)
            {
                DerivedFrameProcessor processor = entry.Value;
                if (!IsOutputBufferStale(processor, sourceFrameMat))
                {
                    continue;
                }

                ApplyProcessor(entry.Key, processor, sourceFrameMat, in context, pendingLayoutChanges);
            }
        }

        /// <summary>
        /// Re-applies all registered derived frames from the current source frame, regardless of layout staleness.
        /// </summary>
        /// <param name="sourceFrameMat">Source layer frame mat.</param>
        /// <param name="context">Per-tick metadata from the host source.</param>
        internal void ApplyAll(Mat sourceFrameMat, in DerivedFrameContext context)
        {
            if (_disposed || _processors.Count == 0 || sourceFrameMat == null || sourceFrameMat.IsDisposed)
            {
                return;
            }

            foreach (KeyValuePair<string, DerivedFrameProcessor> entry in _processors)
            {
                ApplyProcessor(entry.Key, entry.Value, sourceFrameMat, in context);
            }
        }

        /// <summary>
        /// Evaluates and applies all registered derived frames for the current tick.
        /// </summary>
        /// <param name="sourceFrameMat">Source layer frame mat.</param>
        /// <param name="context">Per-tick metadata from the host source.</param>
        internal void TickAll(Mat sourceFrameMat, in DerivedFrameContext context)
        {
            if (_disposed || _processors.Count == 0)
            {
                return;
            }

            foreach (KeyValuePair<string, DerivedFrameProcessor> entry in _processors)
            {
                DerivedFrameProcessor processor = entry.Value;
                DerivedFrameDecision decision = processor.Evaluate(context);

                switch (decision)
                {
                    case DerivedFrameDecision.Skip:
                        processor.SetDidUpdateThisFrame(false);
                        break;
                    case DerivedFrameDecision.Recompute:
                        ApplyProcessor(entry.Key, processor, sourceFrameMat, in context);
                        break;
                }
            }
        }

        /// <summary>
        /// Releases all derived frame output buffers.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            ClearSettings();
            _disposed = true;
        }

        // Private Methods
        private void ApplyProcessor(
            string derivedFrameName,
            DerivedFrameProcessor processor,
            Mat sourceFrameMat,
            in DerivedFrameContext context,
            IList<string> pendingLayoutChanges = null)
        {
            processor.Apply(sourceFrameMat, null, context);
            processor.SetDidUpdateThisFrame(true);
            CommitLayoutIfNeeded(derivedFrameName, processor, sourceFrameMat, forceRecommit: false, pendingLayoutChanges);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(DerivedFrameCollection));
            }
        }

        private void CommitLayoutIfNeeded(
            string derivedFrameName,
            DerivedFrameProcessor processor,
            Mat sourceFrameMat,
            bool forceRecommit,
            IList<string> pendingLayoutChanges = null)
        {
            if (!processor.TryGetOutputLayout(sourceFrameMat, out FrameMatLayoutSignature currentLayout))
            {
                return;
            }

            if (!forceRecommit && _committedLayouts.TryGetValue(derivedFrameName, out FrameMatLayoutSignature committedLayout))
            {
                if (currentLayout.Equals(committedLayout))
                {
                    return;
                }

                _committedLayouts[derivedFrameName] = currentLayout;
                NotifyLayoutChanged(derivedFrameName, pendingLayoutChanges);
                return;
            }

            if (forceRecommit && _committedLayouts.TryGetValue(derivedFrameName, out FrameMatLayoutSignature previousLayout))
            {
                if (currentLayout.Equals(previousLayout))
                {
                    return;
                }

                _committedLayouts[derivedFrameName] = currentLayout;
                NotifyLayoutChanged(derivedFrameName, pendingLayoutChanges);
                return;
            }

            _committedLayouts[derivedFrameName] = currentLayout;
            NotifyLayoutChanged(derivedFrameName, pendingLayoutChanges);
        }

        private void NotifyLayoutChanged(string derivedFrameName, IList<string> pendingLayoutChanges)
        {
            if (pendingLayoutChanges != null)
            {
                pendingLayoutChanges.Add(derivedFrameName);
                return;
            }

            LayoutChanged?.Invoke(derivedFrameName);
        }

        private static DerivedFrameSettings CloneSettings(DerivedFrameSettings settings)
        {
            return new DerivedFrameSettings
            {
                Name = settings.Name,
                ScaleRatio = settings.ScaleRatio,
                OutputColorFormat = settings.OutputColorFormat,
                ProcessEveryNFrames = settings.ProcessEveryNFrames,
            };
        }

        private static void CopySettingsProperties(DerivedFrameSettings source, DerivedFrameSettings destination)
        {
            destination.Name = source.Name;
            destination.ScaleRatio = source.ScaleRatio;
            destination.OutputColorFormat = source.OutputColorFormat;
            destination.ProcessEveryNFrames = source.ProcessEveryNFrames;
        }

        private static bool HasLayoutAffectingChanges(DerivedFrameSettings previous, DerivedFrameSettings incoming)
        {
            if (Math.Abs(previous.ScaleRatio - incoming.ScaleRatio) > SCALE_RATIO_COMPARISON_EPSILON)
            {
                return true;
            }

            return !OutputColorFormatEquals(previous.OutputColorFormat, incoming.OutputColorFormat);
        }

        private static bool OutputColorFormatEquals(SourceToMatColorFormat? left, SourceToMatColorFormat? right)
        {
            if (!left.HasValue && !right.HasValue)
            {
                return true;
            }

            if (left.HasValue != right.HasValue)
            {
                return false;
            }

            return left.Value == right.Value;
        }

        private static bool IsOutputBufferStale(DerivedFrameProcessor processor, Mat sourceFrameMat)
        {
            if (!processor.TryGetOutputLayout(sourceFrameMat, out FrameMatLayoutSignature expectedLayout))
            {
                return false;
            }

            Mat outputMat = processor.FrameMat;
            if (outputMat == null || outputMat.IsDisposed)
            {
                return true;
            }

            return outputMat.cols() != expectedLayout.Cols
                || outputMat.rows() != expectedLayout.Rows
                || outputMat.type() != expectedLayout.MatType;
        }
    }
}
