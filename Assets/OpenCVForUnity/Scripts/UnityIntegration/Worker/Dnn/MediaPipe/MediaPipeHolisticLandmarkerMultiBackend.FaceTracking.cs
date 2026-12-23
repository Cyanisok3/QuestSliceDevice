#if !UNITY_WSA_10_0

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe
{
    public partial class MediaPipeHolisticLandmarkerMultiBackend
    {
        /// <inheritdoc />
        protected override async Task<List<Mat>> HolisticFaceInferenceSubgraph_FaceDetectionAsync(int detH, CancellationToken cancellationToken)
        {
            if (_faceDetectorNet == null || _hfFaceDetectorOutLayerNames == null)
            {
                _hfFaceDetectorForwardOutputList.Clear();
                return _hfFaceDetectorForwardOutputList;
            }

            const int DET_C = 3;
            const float IMAGE_TO_TENSOR_DIVISOR = 127.5f;
            Mat letterboxBgr = _hfFaceDetectorLetterboxBgr;

            if (detH > 0)
            {
                if (_hfFaceDetectorInferenceBlob == null
                    || _hfFaceDetectorInferenceRgb8u == null
                    || _hfFaceDetectorInferenceRgb8u.rows() != detH
                    || _hfFaceDetectorInferenceRgb8u.cols() != detH)
                {
                    _hfFaceDetectorInferenceRgb8u?.Dispose();
                    _hfFaceDetectorInferenceBlob?.Dispose();
                    _hfFaceDetectorInferenceRgb8u = null;
                    _hfFaceDetectorInferenceBlob = null;
                    _hfFaceDetectorInferenceBlobHxW = null;

                    _hfFaceDetectorInferenceRgb8u = new Mat(detH, detH, CvType.CV_8UC3);
                    _hfFaceDetectorInferenceBlob = new Mat(new int[] { 1, detH, detH, DET_C }, CvType.CV_32FC1);
                    _hfFaceDetectorInferenceBlobHxW =
                        _hfFaceDetectorInferenceBlob.reshape(DET_C, new int[] { detH, detH });
                }

                if (letterboxBgr != null && !letterboxBgr.empty())
                {
                    Imgproc.cvtColor(letterboxBgr, _hfFaceDetectorInferenceRgb8u, Imgproc.COLOR_BGR2RGB);
                    _hfFaceDetectorInferenceRgb8u.convertTo(_hfFaceDetectorInferenceBlobHxW, CvType.CV_32F,
                        1.0 / IMAGE_TO_TENSOR_DIVISOR, -1.0);
                }
            }

            _hfFaceDetectorForwardOutputList.Clear();
            _faceDetectorNet.SetInput(_hfFaceDetectorInferenceBlob);
            await _faceDetectorNet.ForwardAsync(_hfFaceDetectorForwardOutputList, _hfFaceDetectorOutLayerNames, cancellationToken);
            return _hfFaceDetectorForwardOutputList;
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_SingleFaceLandmarksAsync(Mat faceBlob, CancellationToken cancellationToken)
        {
            if (_faceLandmarksNet == null || _hfFaceLandmarksNetOutLayerNames == null)
            {
                _hfFaceLandmarksForwardOutputList.Clear();
                return _hfFaceLandmarksForwardOutputList;
            }

            _hfFaceLandmarksForwardOutputList.Clear();
            _faceLandmarksNet.SetInput(faceBlob);
            await _faceLandmarksNet.ForwardAsync(_hfFaceLandmarksForwardOutputList, _hfFaceLandmarksNetOutLayerNames, cancellationToken);
            return _hfFaceLandmarksForwardOutputList;
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_FaceBlendshapesAsync(CancellationToken cancellationToken)
        {
            if (_faceBlendshapesNet == null || _hfFaceBlendshapesNetOutLayerNames == null)
            {
                _hfFaceBlendshapesForwardOutputList.Clear();
                return _hfFaceBlendshapesForwardOutputList;
            }

            _hfFaceBlendshapesForwardOutputList.Clear();
            _faceBlendshapesNet.SetInput(_hfFaceBlendshapesInputBlob);
            await _faceBlendshapesNet.ForwardAsync(_hfFaceBlendshapesForwardOutputList, _hfFaceBlendshapesNetOutLayerNames, cancellationToken);
            return _hfFaceBlendshapesForwardOutputList;
        }
    }
}
#endif
