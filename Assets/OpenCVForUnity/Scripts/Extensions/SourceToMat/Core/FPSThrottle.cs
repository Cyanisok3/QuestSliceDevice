using System;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Throttles callbacks to a target frame rate, or invokes every tick when the target FPS is zero or negative.
    /// Used internally by image mat sources and video grabbers; not a primary public contract.
    /// </summary>
    public class FPSThrottle
    {
        // Private Fields
        private readonly float _interval;
        private float _timer;
        private bool _isPaused;

        // Public Properties
        /// <summary>
        /// Gets or sets whether the timer is paused.
        /// When resuming from pause, the internal timer is reset.
        /// </summary>
        public bool IsPaused
        {
            get { return _isPaused; }
            set
            {
                if (_isPaused != value)
                {
                    _isPaused = value;

                    if (!_isPaused)
                    {
                        _timer = 0f;
                    }
                }
            }
        }

        // Constructors
        /// <summary>
        /// Creates a throttle for the specified target FPS.
        /// </summary>
        /// <param name="targetFPS">
        /// Target FPS. When <paramref name="targetFPS"/> is 0 or less, <see cref="Update"/> invokes the callback every call.
        /// </param>
        public FPSThrottle(float targetFPS)
        {
            _interval = targetFPS > 0f ? 1f / targetFPS : 0f;
        }

        // Public Methods
        /// <summary>
        /// Resets the internal timer.
        /// </summary>
        public void Reset()
        {
            _timer = 0f;
        }

        /// <summary>
        /// Advances the timer and invokes <paramref name="onTick"/> when the FPS interval elapses.
        /// </summary>
        /// <param name="deltaTime">Elapsed time in seconds since the previous update.</param>
        /// <param name="onTick">Callback invoked when the interval is reached.</param>
        /// <returns><see langword="true"/> if the callback is invoked; otherwise <see langword="false"/>.</returns>
        public bool Update(float deltaTime, Action onTick)
        {
            if (_isPaused)
            {
                return false;
            }

            if (_interval == 0f)
            {
                onTick?.Invoke();
                return true;
            }

            _timer += deltaTime;

            if (_timer >= _interval)
            {
                _timer -= _interval;
                onTick?.Invoke();
                return true;
            }

            return false;
        }
    }
}
