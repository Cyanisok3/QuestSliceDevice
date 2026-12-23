using System;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;

namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Static helpers for color-format conversion and <see cref="Mat"/> geometric transforms used by SourceToMat.
    /// </summary>
    public static class SourceToMatUtils
    {
        // Public Methods
        /// <summary>
        /// Gets the number of channels for the specified color format.
        /// </summary>
        /// <param name="type">The color format.</param>
        /// <returns>
        /// Number of channels. Returns 1 for GRAY, 3 for RGB/BGR, 4 for RGBA/BGRA.
        /// Returns 4 for unknown formats.
        /// </returns>
        public static int Channels(SourceToMatColorFormat type)
        {
            switch (type)
            {
                case SourceToMatColorFormat.GRAY:
                    return 1;
                case SourceToMatColorFormat.RGB:
                case SourceToMatColorFormat.BGR:
                    return 3;
                case SourceToMatColorFormat.RGBA:
                case SourceToMatColorFormat.BGRA:
                    return 4;
                default:
                    return 4;
            }
        }

        /// <summary>
        /// Gets the OpenCV color conversion code needed for converting between two color formats.
        /// </summary>
        /// <param name="srcType">The source color format.</param>
        /// <param name="dstType">The destination color format.</param>
        /// <returns>OpenCV color conversion code. Returns -1 if conversion is not possible.</returns>
        /// <remarks>
        /// Supported color format conversions:
        /// - GRAY ⇔ RGB/BGR/RGBA/BGRA
        /// - RGB ⇔ GRAY/BGR/RGBA/BGRA
        /// - BGR ⇔ GRAY/RGB/RGBA/BGRA
        /// - RGBA ⇔ GRAY/RGB/BGR/BGRA
        /// - BGRA ⇔ GRAY/RGB/BGR/RGBA
        /// </remarks>
        public static int ColorConversionCodes(SourceToMatColorFormat srcType, SourceToMatColorFormat dstType)
        {
            if (srcType == SourceToMatColorFormat.GRAY)
            {
                if (dstType == SourceToMatColorFormat.RGB)
                {
                    return Imgproc.COLOR_GRAY2RGB;
                }
                else if (dstType == SourceToMatColorFormat.BGR)
                {
                    return Imgproc.COLOR_GRAY2BGR;
                }
                else if (dstType == SourceToMatColorFormat.RGBA)
                {
                    return Imgproc.COLOR_GRAY2RGBA;
                }
                else if (dstType == SourceToMatColorFormat.BGRA)
                {
                    return Imgproc.COLOR_GRAY2BGRA;
                }
            }
            else if (srcType == SourceToMatColorFormat.RGB)
            {
                if (dstType == SourceToMatColorFormat.GRAY)
                {
                    return Imgproc.COLOR_RGB2GRAY;
                }
                else if (dstType == SourceToMatColorFormat.BGR)
                {
                    return Imgproc.COLOR_RGB2BGR;
                }
                else if (dstType == SourceToMatColorFormat.RGBA)
                {
                    return Imgproc.COLOR_RGB2RGBA;
                }
                else if (dstType == SourceToMatColorFormat.BGRA)
                {
                    return Imgproc.COLOR_RGB2BGRA;
                }
            }
            else if (srcType == SourceToMatColorFormat.BGR)
            {
                if (dstType == SourceToMatColorFormat.GRAY)
                {
                    return Imgproc.COLOR_BGR2GRAY;
                }
                else if (dstType == SourceToMatColorFormat.RGB)
                {
                    return Imgproc.COLOR_BGR2RGB;
                }
                else if (dstType == SourceToMatColorFormat.RGBA)
                {
                    return Imgproc.COLOR_BGR2RGBA;
                }
                else if (dstType == SourceToMatColorFormat.BGRA)
                {
                    return Imgproc.COLOR_BGR2BGRA;
                }
            }
            else if (srcType == SourceToMatColorFormat.RGBA)
            {
                if (dstType == SourceToMatColorFormat.GRAY)
                {
                    return Imgproc.COLOR_RGBA2GRAY;
                }
                else if (dstType == SourceToMatColorFormat.RGB)
                {
                    return Imgproc.COLOR_RGBA2RGB;
                }
                else if (dstType == SourceToMatColorFormat.BGR)
                {
                    return Imgproc.COLOR_RGBA2BGR;
                }
                else if (dstType == SourceToMatColorFormat.BGRA)
                {
                    return Imgproc.COLOR_RGBA2BGRA;
                }
            }
            else if (srcType == SourceToMatColorFormat.BGRA)
            {
                if (dstType == SourceToMatColorFormat.GRAY)
                {
                    return Imgproc.COLOR_BGRA2GRAY;
                }
                else if (dstType == SourceToMatColorFormat.RGB)
                {
                    return Imgproc.COLOR_BGRA2RGB;
                }
                else if (dstType == SourceToMatColorFormat.BGR)
                {
                    return Imgproc.COLOR_BGRA2BGR;
                }
                else if (dstType == SourceToMatColorFormat.RGBA)
                {
                    return Imgproc.COLOR_BGRA2RGBA;
                }
            }

            return -1;
        }

        /// <summary>
        /// Copies <paramref name="sourceMat"/> into <paramref name="destinationMat"/>, converting color when needed.
        /// </summary>
        /// <param name="sourceMat">Source mat.</param>
        /// <param name="destinationMat">Destination mat.</param>
        /// <param name="sourceFormat">Source color format.</param>
        /// <param name="destinationFormat">Destination color format.</param>
        /// <returns>
        /// <see langword="true"/> when a same-format copy or supported conversion succeeded;
        /// <see langword="false"/> when conversion is unsupported.
        /// </returns>
        public static bool TryCopyOrConvertColor(
            Mat sourceMat,
            Mat destinationMat,
            SourceToMatColorFormat sourceFormat,
            SourceToMatColorFormat destinationFormat)
        {
            if (sourceFormat == destinationFormat)
            {
                sourceMat.copyTo(destinationMat);
                return true;
            }

            int conversionCode = ColorConversionCodes(sourceFormat, destinationFormat);
            if (conversionCode < 0)
            {
                return false;
            }

            Imgproc.cvtColor(sourceMat, destinationMat, conversionCode);
            return true;
        }

        /// <summary>
        /// Applies horizontal/vertical flips and an optional 90-degree clockwise rotation to <paramref name="inputMat"/>.
        /// </summary>
        /// <param name="inputMat">Input mat to transform.</param>
        /// <param name="rotated90Mat">
        /// Pre-allocated output for rotation. When <see langword="null"/>, rotation is skipped.
        /// Must be pre-allocated with swapped width/height and the same type as <paramref name="inputMat"/>.
        /// </param>
        /// <param name="flipVertical">Whether to flip vertically.</param>
        /// <param name="flipHorizontal">Whether to flip horizontally.</param>
        /// <returns><paramref name="rotated90Mat"/> when rotation succeeds; otherwise <paramref name="inputMat"/>.</returns>
        public static Mat ApplyMatTransformations(Mat inputMat, Mat rotated90Mat, bool flipVertical, bool flipHorizontal)
        {
            if (inputMat == null)
            {
                throw new ArgumentNullException(nameof(inputMat), "Input mat cannot be null.");
            }

            inputMat.ThrowIfDisposed();

            if (flipVertical || flipHorizontal)
            {
                int flipCode = 1;
                if (flipVertical && flipHorizontal)
                {
                    flipCode = -1;
                }
                else if (flipVertical)
                {
                    flipCode = 0;
                }

                Core.flip(inputMat, inputMat, flipCode);
            }

            if (rotated90Mat != null)
            {
                rotated90Mat.ThrowIfDisposed();

                if (rotated90Mat.width() == inputMat.height() &&
                    rotated90Mat.height() == inputMat.width() &&
                    rotated90Mat.type() == inputMat.type())
                {
                    Core.rotate(inputMat, rotated90Mat, Core.ROTATE_90_CLOCKWISE);
                    return rotated90Mat;
                }
            }

            return inputMat;
        }

        /// <summary>
        /// Returns whether <see cref="ProduceOutputMat"/> can read the source without mutating it
        /// or returning that same instance.
        /// </summary>
        /// <remarks>
        /// Returns <see langword="true"/> when color conversion or a 90-degree rotation will produce
        /// a separate result, and neither flip is requested.
        /// Flip is applied in place, so any flip request returns <see langword="false"/>.
        /// When this method returns <see langword="true"/>, <see cref="ProduceOutputMat"/> does not
        /// write to the source mat and does not return that instance. The caller keeps ownership of
        /// the source and disposes only the returned mat.
        /// When this method returns <see langword="false"/>, the result may be the source mat after
        /// an in-place flip. Pass an owned copy if the original pixels must be preserved.
        /// </remarks>
        /// <param name="sourceColorFormat">Color format of the source mat.</param>
        /// <param name="outputColorFormat">Requested output color format.</param>
        /// <param name="rotate90Degree">Whether a 90-degree clockwise rotation is requested.</param>
        /// <param name="flipVertical">Whether a vertical flip is requested.</param>
        /// <param name="flipHorizontal">Whether a horizontal flip is requested.</param>
        /// <returns>
        /// <see langword="true"/> when the source can be read without copy because conversion or
        /// rotation allocates a separate result and no flip is requested; otherwise
        /// <see langword="false"/>.
        /// </returns>
        public static bool CanReadSourceWithoutCopy(
            SourceToMatColorFormat sourceColorFormat,
            SourceToMatColorFormat outputColorFormat,
            bool rotate90Degree,
            bool flipVertical,
            bool flipHorizontal)
        {
            if (flipVertical || flipHorizontal)
            {
                return false;
            }

            return sourceColorFormat != outputColorFormat || rotate90Degree;
        }

        /// <summary>
        /// Produces an output mat from a grabber-sized source: color conversion, optional 90-degree
        /// clockwise rotation, and flip.
        /// </summary>
        /// <remarks>
        /// Does not take ownership of <paramref name="sourceMat"/>. When the returned instance is not
        /// <paramref name="sourceMat"/>, the caller still owns <paramref name="sourceMat"/>.
        /// When the returned instance is <paramref name="sourceMat"/>, dispose only the result.
        /// Flip may mutate <paramref name="sourceMat"/> in place when
        /// <paramref name="sourceColorFormat"/> already matches <paramref name="outputColorFormat"/>.
        /// The caller owns the returned mat and must dispose it.
        /// When <see cref="CanReadSourceWithoutCopy"/> is <see langword="true"/> for the same
        /// color formats, rotation, and flip arguments, this method does not mutate
        /// <paramref name="sourceMat"/> and does not return that instance.
        /// When <see cref="CanReadSourceWithoutCopy"/> is <see langword="false"/>, the result may
        /// be <paramref name="sourceMat"/> after an in-place flip. Pass an owned copy if the
        /// original pixels must be preserved.
        /// <paramref name="colorConversionScratch"/> is an optional color-conversion destination
        /// used only when converting color and rotating. It is never returned.
        /// When rotation produces a separate mat, this method does not dispose the scratch so the
        /// caller can reuse it. When <see langword="null"/>, conversion allocates a one-shot mat.
        /// Size or type mismatch is reallocated with <see cref="Mat.create(int, int, int)"/>.
        /// </remarks>
        /// <param name="sourceMat">Grabber-sized source mat.</param>
        /// <param name="sourceColorFormat">Color format of <paramref name="sourceMat"/>.</param>
        /// <param name="outputColorFormat">Requested output color format.</param>
        /// <param name="rotate90Degree">Whether to rotate 90 degrees clockwise after flip.</param>
        /// <param name="flipVertical">Whether to flip vertically before rotation.</param>
        /// <param name="flipHorizontal">Whether to flip horizontally before rotation.</param>
        /// <param name="usedUnsupportedColorFallback">
        /// <see langword="true"/> when color conversion is unsupported and a same-size copy was used instead.
        /// </param>
        /// <param name="colorConversionScratch">
        /// Optional color-conversion destination used only when converting color and rotating.
        /// Never returned as the result. When rotation produces a separate mat, this instance is
        /// left allocated for reuse. Pass <see langword="null"/> to allocate a one-shot conversion mat.
        /// </param>
        /// <returns>The produced output mat. The caller owns it and must dispose it.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="sourceMat"/> is <see langword="null"/>.</exception>
        public static Mat ProduceOutputMat(
            Mat sourceMat,
            SourceToMatColorFormat sourceColorFormat,
            SourceToMatColorFormat outputColorFormat,
            bool rotate90Degree,
            bool flipVertical,
            bool flipHorizontal,
            out bool usedUnsupportedColorFallback,
            Mat colorConversionScratch = null)
        {
            if (sourceMat == null)
            {
                throw new ArgumentNullException(nameof(sourceMat), "Parameter cannot be null.");
            }

            sourceMat.ThrowIfDisposed();

            usedUnsupportedColorFallback = false;

            Mat convertedMat = null;
            Mat rotated90Mat = null;
            bool convertedMatIsSource = false;
            bool convertedMatIsScratch = false;

            try
            {
                if (sourceColorFormat == outputColorFormat)
                {
                    convertedMat = sourceMat;
                    convertedMatIsSource = true;
                }
                else
                {
                    int convertedType = CvType.CV_8UC(Channels(outputColorFormat));
                    bool useColorConversionScratch = rotate90Degree && colorConversionScratch != null;
                    if (useColorConversionScratch)
                    {
                        colorConversionScratch.ThrowIfDisposed();
                        colorConversionScratch.create(sourceMat.rows(), sourceMat.cols(), convertedType);
                        convertedMat = colorConversionScratch;
                        convertedMatIsScratch = true;
                    }
                    else
                    {
                        convertedMat = new Mat(sourceMat.rows(), sourceMat.cols(), convertedType);
                    }

                    if (!TryCopyOrConvertColor(
                            sourceMat,
                            convertedMat,
                            sourceColorFormat,
                            outputColorFormat))
                    {
                        usedUnsupportedColorFallback = true;
                        sourceMat.copyTo(convertedMat);
                    }
                }

                if (rotate90Degree)
                {
                    rotated90Mat = new Mat(convertedMat.cols(), convertedMat.rows(), convertedMat.type());
                }

                Mat outputMat = ApplyMatTransformations(
                    convertedMat,
                    rotated90Mat,
                    flipVertical,
                    flipHorizontal);

                // Scratch is reusable and must not become the returned instance.
                if (convertedMatIsScratch && ReferenceEquals(outputMat, convertedMat))
                {
                    Mat ownedCopy = convertedMat.clone();
                    outputMat = ownedCopy;
                }

                if (!ReferenceEquals(outputMat, convertedMat) && !convertedMatIsSource && !convertedMatIsScratch)
                {
                    convertedMat.Dispose();
                }

                convertedMat = null;

                if (rotated90Mat != null && !ReferenceEquals(outputMat, rotated90Mat))
                {
                    rotated90Mat.Dispose();
                }

                rotated90Mat = null;
                return outputMat;
            }
            catch
            {
                if (!convertedMatIsSource && !convertedMatIsScratch)
                {
                    convertedMat?.Dispose();
                }

                rotated90Mat?.Dispose();
                throw;
            }
        }
    }
}
