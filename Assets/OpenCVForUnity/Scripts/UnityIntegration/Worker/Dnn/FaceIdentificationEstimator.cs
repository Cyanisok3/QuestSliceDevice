#if !UNITY_WSA_10_0

using System;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.DnnModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule
{
    [Obsolete("Use OpenCVForUnity.Extensions.Worker.DnnModule.FaceIdentificationEstimator. This compatibility type will be removed in a future version.")]
    public class FaceIdentificationEstimator : OpenCVForUnity.Extensions.Worker.DnnModule.FaceIdentificationEstimator
    {
        // Public Methods
        public FaceIdentificationEstimator(string fdModelFilepath, string sfModelFilepath, Size inputSize,
            float scoreThreshold = 0.9f, float nmsThreshold = 0.3f, int topK = 5000,
            double cosineSimilarThreshold = 0.363, double l2normSimilarThreshold = 1.128,
            float trackThresh = 0.5f, float highThresh = 0.6f, float matchThresh = 0.8f,
            int trackBuffer = 30, int backend = Dnn.DNN_BACKEND_OPENCV, int target = Dnn.DNN_TARGET_CPU)
            : base(fdModelFilepath, sfModelFilepath, inputSize, scoreThreshold, nmsThreshold, topK,
                cosineSimilarThreshold, l2normSimilarThreshold, trackThresh, highThresh, matchThresh,
                trackBuffer, backend, target)
        {
        }
    }
}
#endif
