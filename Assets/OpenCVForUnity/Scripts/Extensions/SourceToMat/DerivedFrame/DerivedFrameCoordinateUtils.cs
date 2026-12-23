using System;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.Extensions.SourceToMat.DerivedFrame
{
    /// <summary>
    /// Coordinate restoration helpers for detections computed on a scaled derived frame.
    /// </summary>
    public static class DerivedFrameCoordinateUtils
    {
        private const float UNITY_SCALE_RATIO_EPSILON = 1e-5f;

        /// <summary>
        /// Gets the multiplier that maps derived-frame coordinates back to the source layer size.
        /// </summary>
        /// <param name="scaleRatio">
        /// Derived frame <see cref="DerivedFrameSettings.ScaleRatio"/> (<c>1</c> = same size).
        /// </param>
        /// <returns>
        /// <c>1</c> when <paramref name="scaleRatio"/> is unity or invalid; otherwise <c>1 / scaleRatio</c>.
        /// </returns>
        public static float GetInverseScaleRatio(float scaleRatio)
        {
            if (IsUnityScaleRatio(scaleRatio) || scaleRatio <= 0f)
            {
                return 1f;
            }

            return 1f / scaleRatio;
        }

        /// <summary>
        /// Gets the multiplier that maps derived-frame coordinates back to the source layer size.
        /// </summary>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Inverse scale ratio for <paramref name="settings"/>.</returns>
        public static float GetInverseScaleRatio(DerivedFrameSettings settings)
        {
            if (settings == null)
            {
                return 1f;
            }

            return GetInverseScaleRatio(settings.ScaleRatio);
        }

        /// <summary>
        /// Restores a rectangle from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRect">Rectangle in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Rectangle mapped to source layer coordinates.</returns>
        public static Rect RestoreSourceSizeRect(Rect derivedFrameSpaceRect, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return derivedFrameSpaceRect.clone();
            }

            return new Rect(
                (int)(derivedFrameSpaceRect.x * inverseScaleRatio),
                (int)(derivedFrameSpaceRect.y * inverseScaleRatio),
                (int)(derivedFrameSpaceRect.width * inverseScaleRatio),
                (int)(derivedFrameSpaceRect.height * inverseScaleRatio));
        }

        /// <summary>
        /// Restores a rectangle from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRect">Rectangle in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Rectangle mapped to source layer coordinates.</returns>
        public static Rect RestoreSourceSizeRect(Rect derivedFrameSpaceRect, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeRect(derivedFrameSpaceRect, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores a rectangle from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRect">Rectangle in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Rectangle mapped to source layer coordinates.</returns>
        public static Rect2d RestoreSourceSizeRect2d(Rect2d derivedFrameSpaceRect, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return derivedFrameSpaceRect.clone();
            }

            return new Rect2d(
                derivedFrameSpaceRect.x * inverseScaleRatio,
                derivedFrameSpaceRect.y * inverseScaleRatio,
                derivedFrameSpaceRect.width * inverseScaleRatio,
                derivedFrameSpaceRect.height * inverseScaleRatio);
        }

        /// <summary>
        /// Restores a rectangle from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRect">Rectangle in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Rectangle mapped to source layer coordinates.</returns>
        public static Rect2d RestoreSourceSizeRect2d(Rect2d derivedFrameSpaceRect, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeRect2d(derivedFrameSpaceRect, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores a rotated rectangle from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRect">Rotated rectangle in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Rotated rectangle mapped to source layer coordinates.</returns>
        public static RotatedRect RestoreSourceSizeRotatedRect(RotatedRect derivedFrameSpaceRect, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return derivedFrameSpaceRect.clone();
            }

            return new RotatedRect(
                new Point(
                    derivedFrameSpaceRect.center.x * inverseScaleRatio,
                    derivedFrameSpaceRect.center.y * inverseScaleRatio),
                new Size(
                    derivedFrameSpaceRect.size.width * inverseScaleRatio,
                    derivedFrameSpaceRect.size.height * inverseScaleRatio),
                derivedFrameSpaceRect.angle);
        }

        /// <summary>
        /// Restores a rotated rectangle from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRect">Rotated rectangle in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Rotated rectangle mapped to source layer coordinates.</returns>
        public static RotatedRect RestoreSourceSizeRotatedRect(RotatedRect derivedFrameSpaceRect, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeRotatedRect(derivedFrameSpaceRect, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores a point from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoint">Point in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Point mapped to source layer coordinates.</returns>
        public static Point RestoreSourceSizePoint(Point derivedFrameSpacePoint, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return derivedFrameSpacePoint.clone();
            }

            return new Point(
                derivedFrameSpacePoint.x * inverseScaleRatio,
                derivedFrameSpacePoint.y * inverseScaleRatio);
        }

        /// <summary>
        /// Restores a point from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoint">Point in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Point mapped to source layer coordinates.</returns>
        public static Point RestoreSourceSizePoint(Point derivedFrameSpacePoint, DerivedFrameSettings settings)
        {
            return RestoreSourceSizePoint(derivedFrameSpacePoint, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores a 3D point from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoint">Point in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Point mapped to source layer coordinates.</returns>
        public static Point3 RestoreSourceSizePoint3(Point3 derivedFrameSpacePoint, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return derivedFrameSpacePoint.clone();
            }

            return new Point3(
                derivedFrameSpacePoint.x * inverseScaleRatio,
                derivedFrameSpacePoint.y * inverseScaleRatio,
                derivedFrameSpacePoint.z * inverseScaleRatio);
        }

        /// <summary>
        /// Restores a 3D point from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoint">Point in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Point mapped to source layer coordinates.</returns>
        public static Point3 RestoreSourceSizePoint3(Point3 derivedFrameSpacePoint, DerivedFrameSettings settings)
        {
            return RestoreSourceSizePoint3(derivedFrameSpacePoint, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores a keypoint from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceKeyPoint">Keypoint in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Keypoint mapped to source layer coordinates.</returns>
        public static KeyPoint RestoreSourceSizeKeyPoint(KeyPoint derivedFrameSpaceKeyPoint, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new KeyPoint(
                    (float)derivedFrameSpaceKeyPoint.pt.x,
                    (float)derivedFrameSpaceKeyPoint.pt.y,
                    derivedFrameSpaceKeyPoint.size,
                    derivedFrameSpaceKeyPoint.angle,
                    derivedFrameSpaceKeyPoint.response,
                    derivedFrameSpaceKeyPoint.octave,
                    derivedFrameSpaceKeyPoint.class_id);
            }

            return new KeyPoint(
                (float)(derivedFrameSpaceKeyPoint.pt.x * inverseScaleRatio),
                (float)(derivedFrameSpaceKeyPoint.pt.y * inverseScaleRatio),
                derivedFrameSpaceKeyPoint.size * inverseScaleRatio,
                derivedFrameSpaceKeyPoint.angle,
                derivedFrameSpaceKeyPoint.response,
                derivedFrameSpaceKeyPoint.octave,
                derivedFrameSpaceKeyPoint.class_id);
        }

        /// <summary>
        /// Restores a keypoint from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceKeyPoint">Keypoint in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Keypoint mapped to source layer coordinates.</returns>
        public static KeyPoint RestoreSourceSizeKeyPoint(KeyPoint derivedFrameSpaceKeyPoint, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeKeyPoint(derivedFrameSpaceKeyPoint, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores rectangles from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRects">Rectangles in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Rectangles mapped to source layer coordinates.</returns>
        public static MatOfRect RestoreSourceSizeMatOfRect(MatOfRect derivedFrameSpaceRects, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new MatOfRect(derivedFrameSpaceRects.clone());
            }

            Rect[] derivedFrameSpaceArray = derivedFrameSpaceRects.toArray();
            Rect[] sourceSpaceArray = new Rect[derivedFrameSpaceArray.Length];

            for (int i = 0; i < derivedFrameSpaceArray.Length; i++)
            {
                Rect derivedFrameSpaceRect = derivedFrameSpaceArray[i];
                sourceSpaceArray[i] = new Rect(
                    (int)(derivedFrameSpaceRect.x * inverseScaleRatio),
                    (int)(derivedFrameSpaceRect.y * inverseScaleRatio),
                    (int)(derivedFrameSpaceRect.width * inverseScaleRatio),
                    (int)(derivedFrameSpaceRect.height * inverseScaleRatio));
            }

            return new MatOfRect(sourceSpaceArray);
        }

        /// <summary>
        /// Restores rectangles from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRects">Rectangles in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Rectangles mapped to source layer coordinates.</returns>
        public static MatOfRect RestoreSourceSizeMatOfRect(MatOfRect derivedFrameSpaceRects, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeMatOfRect(derivedFrameSpaceRects, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores rectangles from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRects">Rectangles in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Rectangles mapped to source layer coordinates.</returns>
        public static MatOfRect2d RestoreSourceSizeMatOfRect2d(MatOfRect2d derivedFrameSpaceRects, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new MatOfRect2d(derivedFrameSpaceRects.clone());
            }

            Rect2d[] derivedFrameSpaceArray = derivedFrameSpaceRects.toArray();
            Rect2d[] sourceSpaceArray = new Rect2d[derivedFrameSpaceArray.Length];

            for (int i = 0; i < derivedFrameSpaceArray.Length; i++)
            {
                Rect2d derivedFrameSpaceRect = derivedFrameSpaceArray[i];
                sourceSpaceArray[i] = new Rect2d(
                    derivedFrameSpaceRect.x * inverseScaleRatio,
                    derivedFrameSpaceRect.y * inverseScaleRatio,
                    derivedFrameSpaceRect.width * inverseScaleRatio,
                    derivedFrameSpaceRect.height * inverseScaleRatio);
            }

            return new MatOfRect2d(sourceSpaceArray);
        }

        /// <summary>
        /// Restores rectangles from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRects">Rectangles in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Rectangles mapped to source layer coordinates.</returns>
        public static MatOfRect2d RestoreSourceSizeMatOfRect2d(MatOfRect2d derivedFrameSpaceRects, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeMatOfRect2d(derivedFrameSpaceRects, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores rotated rectangles from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRects">Rotated rectangles in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Rotated rectangles mapped to source layer coordinates.</returns>
        public static MatOfRotatedRect RestoreSourceSizeMatOfRotatedRect(
            MatOfRotatedRect derivedFrameSpaceRects,
            float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new MatOfRotatedRect(derivedFrameSpaceRects.clone());
            }

            RotatedRect[] derivedFrameSpaceArray = derivedFrameSpaceRects.toArray();
            RotatedRect[] sourceSpaceArray = new RotatedRect[derivedFrameSpaceArray.Length];

            for (int i = 0; i < derivedFrameSpaceArray.Length; i++)
            {
                RotatedRect derivedFrameSpaceRect = derivedFrameSpaceArray[i];
                sourceSpaceArray[i] = new RotatedRect(
                    new Point(
                        derivedFrameSpaceRect.center.x * inverseScaleRatio,
                        derivedFrameSpaceRect.center.y * inverseScaleRatio),
                    new Size(
                        derivedFrameSpaceRect.size.width * inverseScaleRatio,
                        derivedFrameSpaceRect.size.height * inverseScaleRatio),
                    derivedFrameSpaceRect.angle);
            }

            return new MatOfRotatedRect(sourceSpaceArray);
        }

        /// <summary>
        /// Restores rotated rectangles from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceRects">Rotated rectangles in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Rotated rectangles mapped to source layer coordinates.</returns>
        public static MatOfRotatedRect RestoreSourceSizeMatOfRotatedRect(
            MatOfRotatedRect derivedFrameSpaceRects,
            DerivedFrameSettings settings)
        {
            return RestoreSourceSizeMatOfRotatedRect(derivedFrameSpaceRects, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores points from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoints">Points in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Points mapped to source layer coordinates.</returns>
        public static MatOfPoint RestoreSourceSizeMatOfPoint(MatOfPoint derivedFrameSpacePoints, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new MatOfPoint(derivedFrameSpacePoints.clone());
            }

            Point[] derivedFrameSpaceArray = derivedFrameSpacePoints.toArray();
            Point[] sourceSpaceArray = new Point[derivedFrameSpaceArray.Length];

            for (int i = 0; i < derivedFrameSpaceArray.Length; i++)
            {
                Point derivedFrameSpacePoint = derivedFrameSpaceArray[i];
                sourceSpaceArray[i] = new Point(
                    derivedFrameSpacePoint.x * inverseScaleRatio,
                    derivedFrameSpacePoint.y * inverseScaleRatio);
            }

            return new MatOfPoint(sourceSpaceArray);
        }

        /// <summary>
        /// Restores points from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoints">Points in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Points mapped to source layer coordinates.</returns>
        public static MatOfPoint RestoreSourceSizeMatOfPoint(MatOfPoint derivedFrameSpacePoints, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeMatOfPoint(derivedFrameSpacePoints, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores points from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoints">Points in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Points mapped to source layer coordinates.</returns>
        public static MatOfPoint2f RestoreSourceSizeMatOfPoint2f(MatOfPoint2f derivedFrameSpacePoints, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new MatOfPoint2f(derivedFrameSpacePoints.clone());
            }

            Point[] derivedFrameSpaceArray = derivedFrameSpacePoints.toArray();
            Point[] sourceSpaceArray = new Point[derivedFrameSpaceArray.Length];

            for (int i = 0; i < derivedFrameSpaceArray.Length; i++)
            {
                Point derivedFrameSpacePoint = derivedFrameSpaceArray[i];
                sourceSpaceArray[i] = new Point(
                    (float)(derivedFrameSpacePoint.x * inverseScaleRatio),
                    (float)(derivedFrameSpacePoint.y * inverseScaleRatio));
            }

            return new MatOfPoint2f(sourceSpaceArray);
        }

        /// <summary>
        /// Restores points from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoints">Points in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Points mapped to source layer coordinates.</returns>
        public static MatOfPoint2f RestoreSourceSizeMatOfPoint2f(MatOfPoint2f derivedFrameSpacePoints, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeMatOfPoint2f(derivedFrameSpacePoints, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores 3D points from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoints">Points in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Points mapped to source layer coordinates.</returns>
        public static MatOfPoint3 RestoreSourceSizeMatOfPoint3(MatOfPoint3 derivedFrameSpacePoints, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new MatOfPoint3(derivedFrameSpacePoints.clone());
            }

            Point3[] derivedFrameSpaceArray = derivedFrameSpacePoints.toArray();
            Point3[] sourceSpaceArray = new Point3[derivedFrameSpaceArray.Length];

            for (int i = 0; i < derivedFrameSpaceArray.Length; i++)
            {
                Point3 derivedFrameSpacePoint = derivedFrameSpaceArray[i];
                sourceSpaceArray[i] = new Point3(
                    derivedFrameSpacePoint.x * inverseScaleRatio,
                    derivedFrameSpacePoint.y * inverseScaleRatio,
                    derivedFrameSpacePoint.z * inverseScaleRatio);
            }

            return new MatOfPoint3(sourceSpaceArray);
        }

        /// <summary>
        /// Restores 3D points from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoints">Points in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Points mapped to source layer coordinates.</returns>
        public static MatOfPoint3 RestoreSourceSizeMatOfPoint3(MatOfPoint3 derivedFrameSpacePoints, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeMatOfPoint3(derivedFrameSpacePoints, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores 3D points from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoints">Points in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Points mapped to source layer coordinates.</returns>
        public static MatOfPoint3f RestoreSourceSizeMatOfPoint3f(MatOfPoint3f derivedFrameSpacePoints, float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new MatOfPoint3f(derivedFrameSpacePoints.clone());
            }

            Point3[] derivedFrameSpaceArray = derivedFrameSpacePoints.toArray();
            Point3[] sourceSpaceArray = new Point3[derivedFrameSpaceArray.Length];

            for (int i = 0; i < derivedFrameSpaceArray.Length; i++)
            {
                Point3 derivedFrameSpacePoint = derivedFrameSpaceArray[i];
                sourceSpaceArray[i] = new Point3(
                    derivedFrameSpacePoint.x * inverseScaleRatio,
                    derivedFrameSpacePoint.y * inverseScaleRatio,
                    derivedFrameSpacePoint.z * inverseScaleRatio);
            }

            return new MatOfPoint3f(sourceSpaceArray);
        }

        /// <summary>
        /// Restores 3D points from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpacePoints">Points in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Points mapped to source layer coordinates.</returns>
        public static MatOfPoint3f RestoreSourceSizeMatOfPoint3f(MatOfPoint3f derivedFrameSpacePoints, DerivedFrameSettings settings)
        {
            return RestoreSourceSizeMatOfPoint3f(derivedFrameSpacePoints, settings == null ? 1f : settings.ScaleRatio);
        }

        /// <summary>
        /// Restores keypoints from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceKeyPoints">Keypoints in derived frame coordinates.</param>
        /// <param name="scaleRatio">Derived frame scale ratio.</param>
        /// <returns>Keypoints mapped to source layer coordinates.</returns>
        public static MatOfKeyPoint RestoreSourceSizeMatOfKeyPoint(
            MatOfKeyPoint derivedFrameSpaceKeyPoints,
            float scaleRatio)
        {
            float inverseScaleRatio = GetInverseScaleRatio(scaleRatio);
            if (IsUnityScaleRatio(inverseScaleRatio))
            {
                return new MatOfKeyPoint(derivedFrameSpaceKeyPoints.clone());
            }

            KeyPoint[] derivedFrameSpaceArray = derivedFrameSpaceKeyPoints.toArray();
            KeyPoint[] sourceSpaceArray = new KeyPoint[derivedFrameSpaceArray.Length];

            for (int i = 0; i < derivedFrameSpaceArray.Length; i++)
            {
                KeyPoint derivedFrameSpaceKeyPoint = derivedFrameSpaceArray[i];
                sourceSpaceArray[i] = new KeyPoint(
                    (float)(derivedFrameSpaceKeyPoint.pt.x * inverseScaleRatio),
                    (float)(derivedFrameSpaceKeyPoint.pt.y * inverseScaleRatio),
                    derivedFrameSpaceKeyPoint.size * inverseScaleRatio,
                    derivedFrameSpaceKeyPoint.angle,
                    derivedFrameSpaceKeyPoint.response,
                    derivedFrameSpaceKeyPoint.octave,
                    derivedFrameSpaceKeyPoint.class_id);
            }

            return new MatOfKeyPoint(sourceSpaceArray);
        }

        /// <summary>
        /// Restores keypoints from derived frame space to source layer space.
        /// </summary>
        /// <param name="derivedFrameSpaceKeyPoints">Keypoints in derived frame coordinates.</param>
        /// <param name="settings">Derived frame settings.</param>
        /// <returns>Keypoints mapped to source layer coordinates.</returns>
        public static MatOfKeyPoint RestoreSourceSizeMatOfKeyPoint(
            MatOfKeyPoint derivedFrameSpaceKeyPoints,
            DerivedFrameSettings settings)
        {
            return RestoreSourceSizeMatOfKeyPoint(derivedFrameSpaceKeyPoints, settings == null ? 1f : settings.ScaleRatio);
        }

        private static bool IsUnityScaleRatio(float scaleRatio)
        {
            return Math.Abs(scaleRatio - 1f) < UNITY_SCALE_RATIO_EPSILON;
        }
    }
}
