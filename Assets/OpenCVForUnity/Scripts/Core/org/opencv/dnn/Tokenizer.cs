#if !UNITY_WSA_10_0

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.UtilsModule;

namespace OpenCVForUnity.DnnModule
{
    // C++: class Tokenizer
    /// <summary>
    ///  High-level tokenizer wrapper for DNN usage.
    /// </summary>
    /// <remarks>
    ///     Provides a simple API to encode and decode tokens for LLMs.
    ///     Models are loaded via Tokenizer::load().
    /// </remarks>
    /// <code language="c++">
    ///     using namespace cv::dnn;
    ///     Tokenizer tok = Tokenizer::load("/path/to/model/");
    ///     std::vector<int> ids = tok.encode("hello world");
    ///     std::string text = tok.decode(ids);
    /// </code>
    public class Tokenizer : DisposableOpenCVObject
    {

        protected override void Dispose(bool disposing)
        {

            try
            {
                if (disposing)
                {
                }
                if (IsEnabledDispose)
                {
                    if (_nativeObj != IntPtr.Zero)
                    {
                        dnn_Tokenizer_delete(_nativeObj);
                    }
                    _nativeObj = IntPtr.Zero;
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        protected internal Tokenizer(IntPtr addr) : base(addr)
        {

        }

        public IntPtr getNativeObjAddr()
        {
            return _nativeObj;
        }

        // internal usage only
        public static Tokenizer __fromPtr__(IntPtr addr)
        {
            return new Tokenizer(addr);
        }

        //
        // C++: static Tokenizer cv::dnn::Tokenizer::load(string model_config)
        //

        /// <summary>
        ///  Load a tokenizer from a model directory.
        /// </summary>
        /// <remarks>
        ///         Accepts either the model directory or the path to its `config.json`. The
        ///         directory must contain:
        ///          - `config.json`. An optional `method` field (one of: BPE, Gemma, SentencePiece,
        ///            Unigram, WordPiece) selects the family; without it the family is detected from
        ///            `tokenizer.json`, so a stock Hugging Face config works unmodified.
        ///          - `tokenizer.json` produced by the corresponding model family.
        /// </remarks>
        /// <param name="model_config">
        /// Model directory, or the path to its config.json.
        /// </param>
        /// <returns>
        ///  A Tokenizer ready for use. Throws cv::Exception if files are missing or `method` is unsupported.
        /// </returns>
        public static Tokenizer load(string model_config)
        {

            return new Tokenizer(DisposableObject.ThrowIfNullIntPtr(dnn_Tokenizer_load_10(model_config)));

        }

        //
        // C++:  vector_int cv::dnn::Tokenizer::encode(string text)
        //

        /// <summary>
        ///  Encode UTF-8 text to token ids.
        /// </summary>
        /// <remarks>
        ///         Special-token text in @p text is recognized and mapped to its own id, and any
        ///         wrapper the model's post_processor declares (e.g. BERT's `[CLS]`/`[SEP]`) is
        ///         applied.
        /// </remarks>
        /// <param name="text">
        /// UTF-8 input string.
        /// </param>
        /// <returns>
        ///  Vector of token ids (32-bit ids narrowed to int for convenience).
        /// </returns>
        public MatOfInt encode(string text)
        {
            ThrowIfDisposed();

            return MatOfInt.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(dnn_Tokenizer_encode_10(_nativeObj, text)));

        }

        //
        // C++:  vector_int cv::dnn::Tokenizer::encode(vector_string textChunks)
        //

        /// <summary>
        ///  Encode several text chunks as one sequence.
        /// </summary>
        /// <remarks>
        ///         The chunks are laid out the way the model's own post_processor declares a pair of
        ///         sequences, repeated for as many chunks as are given. For a BERT-family tokenizer
        ///         that is `[CLS] textChunks[0] [SEP] textChunks[1] [SEP] ... textChunks[N-1] [SEP]`;
        ///         for T5 it is `textChunks[0] </s> textChunks[1] </s> ...`. Whatever the template
        ///         puts between its two sequences is repeated between every neighbouring pair.
        ///        
        ///         A single chunk is encoded exactly like encode(const std::string&amp;). Two or more
        ///         require a tokenizer whose `post_processor` declares a `pair` template: BERT and
        ///         ALBERT, T5 and Gemma do; byte-level BPE models such as GPT-2 do not, and throw.
        /// </remarks>
        /// <param name="textChunks">
        /// UTF-8 input chunks; must not be empty.
        /// </param>
        /// <returns>
        ///  Vector of token ids. Throws cv::Exception if @p textChunks is empty, or if
        ///                 it holds more than one chunk and the loaded tokenizer has no pair template.
        /// </returns>
        public MatOfInt encode(List<string> textChunks)
        {
            ThrowIfDisposed();
            using Mat textChunks_mat = Converters.vector_string_to_Mat(textChunks);
            return MatOfInt.fromNativeAddr(DisposableObject.ThrowIfNullIntPtr(dnn_Tokenizer_encode_11(_nativeObj, textChunks_mat._nativeObj)));

        }

        //
        // C++:  string cv::dnn::Tokenizer::decode(vector_int tokens)
        //

        public string decode(MatOfInt tokens)
        {
            ThrowIfDisposed();
            tokens?.ThrowIfDisposed();
            Mat tokens_mat = tokens;
            IntPtr strPtr = DisposableObject.ThrowIfNullIntPtr(DisposableObject.ThrowIfNullIntPtr(dnn_Tokenizer_decode_10(_nativeObj, tokens_mat._nativeObj)));
            string retVal = Marshal.PtrToStringAnsi(strPtr);
            InternalUtils.FreeStringCopy(strPtr);

            return retVal;
        }

        private const string LIBNAME = NativeLibraryName.LIBNAME;

        // C++: static Tokenizer cv::dnn::Tokenizer::load(string model_config)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Tokenizer_load_10(string model_config);

        // C++:  vector_int cv::dnn::Tokenizer::encode(string text)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Tokenizer_encode_10(IntPtr nativeObj, string text);

        // C++:  vector_int cv::dnn::Tokenizer::encode(vector_string textChunks)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Tokenizer_encode_11(IntPtr nativeObj, IntPtr textChunks_mat_nativeObj);

        // C++:  string cv::dnn::Tokenizer::decode(vector_int tokens)
        [DllImport(LIBNAME)]
        private static extern IntPtr dnn_Tokenizer_decode_10(IntPtr nativeObj, IntPtr tokens_mat_nativeObj);

        // native support for java finalize() or cleaner
        [DllImport(LIBNAME)]
        private static extern void dnn_Tokenizer_delete(IntPtr nativeObj);

    }
}

#endif
