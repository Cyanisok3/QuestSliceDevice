using UnityEngine;

namespace OpenCVForUnity.UnityIntegration
{
    /// <summary>
    /// Canvas component that clears <see cref="DebugMat"/> windows when disabled.
    /// </summary>
    public class OpenCVDebugMatCanvas : MonoBehaviour
    {
        // Unity Lifecycle Methods
        private void OnDisable()
        {
            DebugMat.clear();
        }
    }
}
