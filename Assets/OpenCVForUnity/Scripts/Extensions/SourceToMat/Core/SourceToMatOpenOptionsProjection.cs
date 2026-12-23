using System;
using OpenCVForUnity.Extensions.SourceToMat.Options;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Projects one-shot <c>*OpenOptions</c> DTO values onto matching <c>Requested*</c> source properties.
    /// </summary>
    public static class SourceToMatOpenOptionsProjection
    {
        // Public Methods
        /// <summary>
        /// Copies <see cref="CameraOpenOptions"/> fields onto <see cref="ICameraMatSource.Requested*"/> properties.
        /// </summary>
        /// <param name="options">The camera open options to apply.</param>
        /// <param name="target">The camera source that receives the projected values.</param>
        public static void Apply(CameraOpenOptions options, ICameraMatSource target)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            target.RequestedDeviceName = options.DeviceName;
            target.RequestedWidth = options.Width;
            target.RequestedHeight = options.Height;
            target.RequestedFPS = options.FPS;
        }

        /// <summary>
        /// Copies <see cref="VideoFileOpenOptions"/> fields onto <see cref="IVideoFileMatSource"/> properties.
        /// </summary>
        /// <param name="options">The video file open options to apply.</param>
        /// <param name="target">The video file source that receives the projected values.</param>
        public static void Apply(VideoFileOpenOptions options, IVideoFileMatSource target)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            target.RequestedVideoFilePath = options.VideoFilePath;
            target.Loop = options.Loop;
        }

        /// <summary>
        /// Copies <see cref="VideoCaptureOpenOptions"/> fields onto <see cref="VideoCaptureMatSource"/> properties
        /// and applies the open-only API preference to the underlying grabber.
        /// </summary>
        /// <param name="options">The video capture open options to apply.</param>
        /// <param name="target">The video capture source that receives the projected values.</param>
        public static void Apply(VideoCaptureOpenOptions options, VideoCaptureMatSource target)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            Apply(new VideoFileOpenOptions
            {
                VideoFilePath = options.VideoFilePath,
                Loop = options.Loop
            }, target);
            target.ApplyApiPreferenceForOpen(options.ApiPreference);
        }

        /// <summary>
        /// Copies <see cref="ImageFileOpenOptions"/> fields onto <see cref="IImageFileMatSource"/> properties.
        /// </summary>
        /// <param name="options">The image open options to apply.</param>
        /// <param name="target">The image source that receives the projected values.</param>
        public static void Apply(ImageFileOpenOptions options, IImageFileMatSource target)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            target.RequestedImageFilePath = options.ImageFilePath;
            target.Repeat = options.Repeat;
        }
    }
}
