using System;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.VideoModule;

namespace OpenCVForUnity.Extensions.MOT.ByteTrack
{
    /// <summary>
    /// Kalman filter for BYTETrack bounding box prediction and update.
    /// </summary>
    internal class BTKalmanFilter : IDisposable
    {
        // Private Fields
        private KalmanFilter _kf;
        private float _stdWeightPosition;
        private float _stdWeightVelocity;
        private Mat _measurementMat;
        private Mat _statePre;
        private Mat _statePost;
        private Mat _errorCovPre;
        private Mat _errorCovPost;
        private Mat _processNoiseCov;
        private Mat _measurementNoiseCov;
        private bool _resetRequested = false;
        private bool _disposed = false;

        // Constructors
        /// <summary>
        /// Initializes a new BYTETrack Kalman filter.
        /// </summary>
        /// <param name="stdWeightPosition">Standard deviation weight for position.</param>
        /// <param name="stdWeightVelocity">Standard deviation weight for velocity.</param>
        public BTKalmanFilter(float stdWeightPosition = 1f / 20, float stdWeightVelocity = 1f / 160)
        {
            _stdWeightPosition = stdWeightPosition;
            _stdWeightVelocity = stdWeightVelocity;

            // 8-dimensional state vector (position, aspect ratio, height, and their velocities)
            // 4-dimensional measurement vector (position, aspect ratio, height)
            _kf = new KalmanFilter(8, 4, 0, CvType.CV_32F);

            // Get references to the Kalman filter's properties
            _statePre = _kf.get_statePre();
            // To make the result same as the original code, set the reference of statePost to statePre
            _kf.set_statePost(_statePre);
            _statePost = _statePre;
            _errorCovPre = _kf.get_errorCovPre();
            _errorCovPost = _kf.get_errorCovPost();
            _measurementNoiseCov = _kf.get_measurementNoiseCov();
            _processNoiseCov = _kf.get_processNoiseCov();

            // Set transition matrix
            using (Mat transitionMatrix = _kf.get_transitionMatrix())
            {

                Span<float> allTransitionMatrix = transitionMatrix.AsSpan<float>();

                allTransitionMatrix[0] = 1f; allTransitionMatrix[4] = 1f;
                allTransitionMatrix[1 * 8 + 1] = 1f; allTransitionMatrix[1 * 8 + 5] = 1f;
                allTransitionMatrix[2 * 8 + 2] = 1f; allTransitionMatrix[2 * 8 + 6] = 1f;
                allTransitionMatrix[3 * 8 + 3] = 1f; allTransitionMatrix[3 * 8 + 7] = 1f;
                allTransitionMatrix[4 * 8 + 4] = 1f;
                allTransitionMatrix[5 * 8 + 5] = 1f;
                allTransitionMatrix[6 * 8 + 6] = 1f;
                allTransitionMatrix[7 * 8 + 7] = 1f;

                // 1, 0, 0, 0, 1, 0, 0, 0,
                // 0, 1, 0, 0, 0, 1, 0, 0,
                // 0, 0, 1, 0, 0, 0, 1, 0,
                // 0, 0, 0, 1, 0, 0, 0, 1,
                // 0, 0, 0, 0, 1, 0, 0, 0,
                // 0, 0, 0, 0, 0, 1, 0, 0,
                // 0, 0, 0, 0, 0, 0, 1, 0,
                // 0, 0, 0, 0, 0, 0, 0, 1
            }

            // Set measurement matrix
            using (Mat measurementMatrix = _kf.get_measurementMatrix())
            {

                Span<float> allMeasurementMatrix = measurementMatrix.AsSpan<float>();

                allMeasurementMatrix[0] = 1f;
                allMeasurementMatrix[1 * 8 + 1] = 1f;
                allMeasurementMatrix[2 * 8 + 2] = 1f;
                allMeasurementMatrix[3 * 8 + 3] = 1f;

                // 1, 0, 0, 0, 0, 0, 0, 0,
                // 0, 1, 0, 0, 0, 0, 0, 0,
                // 0, 0, 1, 0, 0, 0, 0, 0,
                // 0, 0, 0, 1, 0, 0, 0, 0
            }

            _measurementMat = new Mat(4, 1, CvType.CV_32FC1);
        }

        // Public Methods
        /// <summary>
        /// Initializes the Kalman filter state from a measurement rectangle.
        /// </summary>
        /// <param name="measurement">Initial bounding rectangle.</param>
        /// <returns>Updated bounding rectangle.</returns>
        public BTRect Initiate(in BTRect measurement)
        {
            ThrowIfDisposed();

            if (_resetRequested)
            {
                PerformReset();
            }

            float x = measurement.X;
            float y = measurement.Y;
            float width = measurement.Width;
            float height = measurement.Height;

            Span<float> allStatePre = _statePre.AsSpan<float>();

            allStatePre[0] = x + width / 2;
            allStatePre[1] = y + height / 2;
            allStatePre[2] = width / height;
            allStatePre[3] = height;
            allStatePre[4] = 0;
            allStatePre[5] = 0;
            allStatePre[6] = 0;
            allStatePre[7] = 0;

            Span<float> allErrorCovPre = _errorCovPre.AsSpan<float>();

            float heightSquared = 2 * _stdWeightPosition * height;
            heightSquared *= heightSquared;

            allErrorCovPre[0] = heightSquared;
            allErrorCovPre[1 * 8 + 1] = heightSquared;
            allErrorCovPre[2 * 8 + 2] = 1e-2f * 1e-2f;
            allErrorCovPre[3 * 8 + 3] = heightSquared;

            float velocitySquared = 10 * _stdWeightVelocity * height;
            velocitySquared *= velocitySquared;

            allErrorCovPre[4 * 8 + 4] = velocitySquared;
            allErrorCovPre[5 * 8 + 5] = velocitySquared;
            allErrorCovPre[6 * 8 + 6] = 1e-5f * 1e-5f;
            allErrorCovPre[7 * 8 + 7] = velocitySquared;

            return XyAhToRect(_statePost);
        }

        /// <summary>
        /// Predicts the next bounding rectangle using the Kalman filter.
        /// </summary>
        /// <param name="meanEightToZero">Whether to zero the eighth state component before prediction.</param>
        /// <returns>Predicted bounding rectangle.</returns>
        public BTRect Predict(bool meanEightToZero = false)
        {
            ThrowIfDisposed();

            if (_resetRequested)
            {
                PerformReset();
            }

            if (meanEightToZero)
            {

                _statePre.at<float>(7, 0)[0] = 0f;

            }

            // Update process noise covariance
            float statePre_3_0 = 0f;

            statePre_3_0 = _statePre.at<float>(3, 0)[0];

            Span<float> allProcessNoiseCov = _processNoiseCov.AsSpan<float>();

            float positionSquared = _stdWeightPosition * statePre_3_0;
            positionSquared *= positionSquared;
            float velocitySquared = _stdWeightVelocity * statePre_3_0;
            velocitySquared *= velocitySquared;

            allProcessNoiseCov[0] = positionSquared;
            allProcessNoiseCov[1 * 8 + 1] = positionSquared;
            allProcessNoiseCov[2 * 8 + 2] = 1e-2f * 1e-2f;
            allProcessNoiseCov[3 * 8 + 3] = positionSquared;
            allProcessNoiseCov[4 * 8 + 4] = velocitySquared;
            allProcessNoiseCov[5 * 8 + 5] = velocitySquared;
            allProcessNoiseCov[6 * 8 + 6] = 1e-5f * 1e-5f;
            allProcessNoiseCov[7 * 8 + 7] = velocitySquared;

            // Predict
            using (var prediction = _kf.predict())
            {
                return XyAhToRect(prediction);
            }
        }

        /// <summary>
        /// Updates the Kalman filter state with a new measurement rectangle.
        /// </summary>
        /// <param name="measurement">Measurement bounding rectangle.</param>
        /// <returns>Corrected bounding rectangle.</returns>
        public BTRect Update(in BTRect measurement)
        {
            ThrowIfDisposed();

            if (_resetRequested)
            {
                PerformReset();
            }

            // Update measurement noise covariance
            float statePre_3_0 = 0f;

            statePre_3_0 = _statePre.at<float>(3, 0)[0];

            Span<float> allMeasurementNoiseCov = _measurementNoiseCov.AsSpan<float>();

            float positionSquared = _stdWeightPosition * statePre_3_0;
            positionSquared *= positionSquared;

            allMeasurementNoiseCov[0] = positionSquared;
            allMeasurementNoiseCov[1 * 4 + 1] = positionSquared;
            allMeasurementNoiseCov[2 * 4 + 2] = 1e-1f * 1e-1f;
            allMeasurementNoiseCov[3 * 4 + 3] = positionSquared;

            RectToXyAh(measurement, _measurementMat);

            // Update
            using (var corrected = _kf.correct(_measurementMat))
            {
                return XyAhToRect(corrected);
            }
        }

        /// <summary>
        /// Requests a reset of the Kalman filter internal state.
        /// </summary>
        public void Reset()
        {
            ThrowIfDisposed();

            _resetRequested = true;
        }

        /// <summary>
        /// Releases resources used by the Kalman filter.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Private Methods
        private void Dispose(bool disposing)
        {
            if (_disposed)
            {
                return;
            }

            if (disposing)
            {
                _kf?.Dispose();
                _kf = null;
                _measurementMat?.Dispose();
                _measurementMat = null;
            }

            _disposed = true;
        }

        ~BTKalmanFilter()
        {
            Dispose(false);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(GetType().FullName);
            }
        }

        private Mat RectToXyAh(in BTRect rect, Mat dst)
        {
            var xyah = dst;

            Span<float> allXyah = xyah.AsSpan<float>();

            allXyah[0] = rect.X + rect.Width / 2;
            allXyah[1] = rect.Y + rect.Height / 2;
            allXyah[2] = rect.Width / rect.Height;
            allXyah[3] = rect.Height;

            return xyah;
        }

        private BTRect XyAhToRect(Mat xyah)
        {

            Span<float> allXyah = xyah.AsSpan<float>();

            var xyahWidth = allXyah[2] * allXyah[3];
            return new BTRect(
                allXyah[0] - xyahWidth / 2,
                allXyah[1] - allXyah[3] / 2,
                xyahWidth,
                allXyah[3]
            );
        }

        private void PerformReset()
        {
            // Set error covariance to zero
            _errorCovPre.setTo((0, 0, 0, 0));
            _errorCovPost.setTo((0, 0, 0, 0));

            // Set process noise covariance to 1
            Span<float> allProcessNoiseCov = _processNoiseCov.AsSpan<float>();

            allProcessNoiseCov[0] = 1f;
            allProcessNoiseCov[1 * 8 + 1] = 1f;
            allProcessNoiseCov[2 * 8 + 2] = 1f;
            allProcessNoiseCov[3 * 8 + 3] = 1f;
            allProcessNoiseCov[4 * 8 + 4] = 1f;
            allProcessNoiseCov[5 * 8 + 5] = 1f;
            allProcessNoiseCov[6 * 8 + 6] = 1f;
            allProcessNoiseCov[7 * 8 + 7] = 1f;

            // 1, 0, 0, 0, 0, 0, 0, 0,
            // 0, 1, 0, 0, 0, 0, 0, 0,
            // 0, 0, 1, 0, 0, 0, 0, 0,
            // 0, 0, 0, 1, 0, 0, 0, 0,
            // 0, 0, 0, 0, 1, 0, 0, 0,
            // 0, 0, 0, 0, 0, 1, 0, 0,
            // 0, 0, 0, 0, 0, 0, 1, 0,
            // 0, 0, 0, 0, 0, 0, 0, 1

            // Set measurement noise covariance to 1
            Span<float> allMeasurementNoiseCov = _measurementNoiseCov.AsSpan<float>();

            allMeasurementNoiseCov[0] = 1f;
            allMeasurementNoiseCov[1 * 4 + 1] = 1f;
            allMeasurementNoiseCov[2 * 4 + 2] = 1f;
            allMeasurementNoiseCov[3 * 4 + 3] = 1f;

            // 1, 0, 0, 0,
            // 0, 1, 0, 0,
            // 0, 0, 1, 0,
            // 0, 0, 0, 1

            _resetRequested = false;
        }
    }
}
