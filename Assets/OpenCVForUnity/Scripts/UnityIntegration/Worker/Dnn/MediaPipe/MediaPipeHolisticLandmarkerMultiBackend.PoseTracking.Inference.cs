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
        protected override async Task<List<Mat>> InferenceSubgraph_PoseDetection_HolisticAsync(Mat inputBlob, CancellationToken cancellationToken)
        {
            if (_hpPoseDetectorOutLayerNames == null || _hpPoseDetectorOutLayerNames.Count == 0)
            {
                _hpPoseDetectorOutLayerNames = _poseDetectorNet.GetUnconnectedOutLayersNames();
            }

            _hpPoseDetectorForwardOutputList.Clear();
            _poseDetectorNet.SetInput(inputBlob);
            await _poseDetectorNet.ForwardAsync(_hpPoseDetectorForwardOutputList, _hpPoseDetectorOutLayerNames, cancellationToken);
            return _hpPoseDetectorForwardOutputList;
        }
    }
}
#endif
