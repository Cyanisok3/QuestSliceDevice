namespace OpenCVForUnity.Extensions.SourceToMat
{
    /// <summary>
    /// Optional meta properties for SourceToMat sources.
    /// Unsupported keys return <see langword="false"/> from try methods without throwing.
    /// </summary>
    public interface IMatMetaProperties
    {
        // Public Methods
        /// <summary>
        /// Attempts to get a meta property value by key.
        /// </summary>
        /// <param name="key">The meta key.</param>
        /// <param name="value">When this method returns <see langword="true"/>, the retrieved value; otherwise the default value.</param>
        /// <returns><see langword="true"/> when the key is supported and a value is available; otherwise <see langword="false"/>.</returns>
        public bool TryGetMeta(string key, out object value);

        /// <summary>
        /// Attempts to set a meta property value by key.
        /// </summary>
        /// <param name="key">The meta key.</param>
        /// <param name="value">The value to set.</param>
        /// <returns><see langword="true"/> when the key is supported and the value was applied; otherwise <see langword="false"/>.</returns>
        public bool TrySetMeta(string key, object value);
    }
}
