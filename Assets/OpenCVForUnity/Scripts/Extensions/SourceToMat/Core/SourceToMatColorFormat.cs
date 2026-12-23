namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Pixel channel layouts supported as input or output by SourceToMat sources.
    /// </summary>
    public enum SourceToMatColorFormat : int
    {
        GRAY = 0,
        RGB,
        BGR,
        RGBA,
        BGRA,
    }
}
