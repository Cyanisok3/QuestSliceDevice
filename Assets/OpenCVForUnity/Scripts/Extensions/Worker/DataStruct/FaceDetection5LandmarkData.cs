using System;
using System.Runtime.InteropServices;

namespace OpenCVForUnity.Extensions.Worker.DataStruct
{
    /// <summary>
    /// Packed face-detection result with a bounding box, five facial landmarks, and a confidence score for DNN worker output buffers.
    /// </summary>
    /// <remarks>
    /// Sequential blittable layout; each element occupies <see cref="DATA_SIZE"/> bytes.
    /// When stored as a detection result <see cref="OpenCVForUnity.CoreModule.Mat"/> row (15 columns, CV_32FC1),
    /// field order matches OpenCV <c>FaceDetectorYN::detect</c> output:
    /// columns 0–3 bbox (x, y, w, h), 4–13 five landmarks (x, y pairs), 14 score.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public readonly struct FaceDetection5LandmarkData
    {
        // Constants
        /// <summary>
        /// Number of <see cref="Vec2f"/> landmarks in the packed layout.
        /// </summary>
        public const int LANDMARK_VEC2F_COUNT = 5;

        /// <summary>
        /// Number of 32-bit float values used to store landmarks.
        /// </summary>
        public const int LANDMARK_ELEMENT_COUNT = 2 * LANDMARK_VEC2F_COUNT;

        /// <summary>
        /// Number of 32-bit float fields in the packed layout.
        /// </summary>
        public const int ELEMENT_COUNT = 4 + LANDMARK_ELEMENT_COUNT + 1;

        /// <summary>
        /// Size of one packed element in bytes.
        /// </summary>
        public const int DATA_SIZE = ELEMENT_COUNT * 4;

        // Public Fields
        // Bounding box
        /// <summary>
        /// Gets the left x coordinate of the bounding box.
        /// </summary>
        public readonly float X;

        /// <summary>
        /// Gets the top y coordinate of the bounding box.
        /// </summary>
        public readonly float Y;

        /// <summary>
        /// Gets the width of the bounding box.
        /// </summary>
        public readonly float Width;

        /// <summary>
        /// Gets the height of the bounding box.
        /// </summary>
        public readonly float Height;

        // Key points
        /// <summary>
        /// Gets the right-eye landmark in image space.
        /// </summary>
        public readonly Vec2f RightEye;

        /// <summary>
        /// Gets the left-eye landmark in image space.
        /// </summary>
        public readonly Vec2f LeftEye;

        /// <summary>
        /// Gets the nose landmark in image space.
        /// </summary>
        public readonly Vec2f Nose;

        /// <summary>
        /// Gets the right mouth-corner landmark in image space.
        /// </summary>
        public readonly Vec2f RightMouth;

        /// <summary>
        /// Gets the left mouth-corner landmark in image space.
        /// </summary>
        public readonly Vec2f LeftMouth;

        // Confidence score [0, 1]
        /// <summary>
        /// Gets the detection confidence score in the range [0, 1].
        /// </summary>
        public readonly float Score;

        // Public Methods
        /// <summary>
        /// Creates a packed face-detection result.
        /// </summary>
        /// <param name="x">Left x coordinate of the bounding box.</param>
        /// <param name="y">Top y coordinate of the bounding box.</param>
        /// <param name="width">Width of the bounding box.</param>
        /// <param name="height">Height of the bounding box.</param>
        /// <param name="rightEye">Right-eye landmark.</param>
        /// <param name="leftEye">Left-eye landmark.</param>
        /// <param name="nose">Nose landmark.</param>
        /// <param name="rightMouth">Right mouth-corner landmark.</param>
        /// <param name="leftMouth">Left mouth-corner landmark.</param>
        /// <param name="score">Detection confidence score in the range [0, 1].</param>
        public FaceDetection5LandmarkData(float x, float y, float width, float height, Vec2f rightEye, Vec2f leftEye, Vec2f nose, Vec2f rightMouth, Vec2f leftMouth, float score)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            RightEye = rightEye;
            LeftEye = leftEye;
            Nose = nose;
            RightMouth = rightMouth;
            LeftMouth = leftMouth;
            Score = score;
        }

        /// <summary>
        /// Returns a string representation of this result.
        /// </summary>
        /// <returns>A string describing the bounding box, landmarks, and score.</returns>
        public override readonly string ToString()
        {
            return $"FaceDetection5LandmarkData(X:{X} Y:{Y} Width:{Width} Height:{Height} RightEye:{RightEye.ToString()} LeftEye:{LeftEye.ToString()} Nose:{Nose.ToString()} RightMouth:{RightMouth.ToString()} LeftMouth:{LeftMouth.ToString()} Score:{Score})";
        }
    }
}
