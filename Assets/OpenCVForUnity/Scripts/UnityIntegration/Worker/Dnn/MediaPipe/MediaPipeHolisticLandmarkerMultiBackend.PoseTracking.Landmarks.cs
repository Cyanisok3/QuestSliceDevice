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
        protected override async Task<List<Mat>> InferenceSubgraph_PoseLandmarksAsync(Mat poseBlob, CancellationToken cancellationToken)
        {
            if (_hpPoseLandmarksNetOutLayerNames == null || _hpPoseLandmarksNetOutLayerNames.Count == 0)
            {
                _hpPoseLandmarksNetOutLayerNames = _poseLandmarksNet.GetUnconnectedOutLayersNames();
            }

            _hpPoseLandmarksForwardOutputList.Clear();
            _poseLandmarksNet.SetInput(poseBlob);
            await _poseLandmarksNet.ForwardAsync(_hpPoseLandmarksForwardOutputList, _hpPoseLandmarksNetOutLayerNames, cancellationToken);
            return _hpPoseLandmarksForwardOutputList;
        }
    }
}
#endif
