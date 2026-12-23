#if !UNITY_WSA_10_0

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using OpenCVForUnity.CoreModule;

namespace OpenCVForUnity.UnityIntegration.Worker.DnnModule.MediaPipe
{
    public partial class MediaPipeHolisticLandmarkerMultiBackend
    {
        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_HandRoiRefinementAsync(Mat roiBlob, CancellationToken cancellationToken)
        {
            if (_handRoiRefinementNet == null || _handRoiRefinementNetOutLayerNames == null)
            {
                _hhHandRoiRefinementForwardOutputList.Clear();
                return _hhHandRoiRefinementForwardOutputList;
            }

            _hhHandRoiRefinementForwardOutputList.Clear();
            _handRoiRefinementNet.SetInput(roiBlob);
            await _handRoiRefinementNet.ForwardAsync(_hhHandRoiRefinementForwardOutputList, _handRoiRefinementNetOutLayerNames, cancellationToken);
            return _hhHandRoiRefinementForwardOutputList;
        }

        /// <inheritdoc />
        protected override async Task<List<Mat>> InferenceSubgraph_SingleHandLandmarksAsync(Mat handBlob, CancellationToken cancellationToken)
        {
            if (_handLandmarksNet == null || _handLandmarksNetOutLayerNames == null)
            {
                _hhHandLandmarksForwardOutputList.Clear();
                return _hhHandLandmarksForwardOutputList;
            }

            _hhHandLandmarksForwardOutputList.Clear();
            _handLandmarksNet.SetInput(handBlob);
            await _handLandmarksNet.ForwardAsync(_hhHandLandmarksForwardOutputList, _handLandmarksNetOutLayerNames, cancellationToken);
            return _hhHandLandmarksForwardOutputList;
        }
    }
}
#endif
