#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.Source2Mat.Editor
{
    /// <summary>
    /// Editor utilities for detecting an active Unity Device Simulator window.
    /// </summary>
    public class DeviceSimulatorUtils
    {
        // Public Methods
        /// <summary>
        /// Returns <see langword="true"/> when a Device Simulator editor window appears to be open.
        /// </summary>
        public static bool IsDeviceSimulatorActive()
        {
            foreach (EditorWindow window in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                string windowType = window.GetType().ToString();
                if (windowType.Contains("DeviceSimulator") || window.titleContent.text.Contains("Simulator"))
                {
                    return true;
                }
            }
            return false;
        }
    }
}

#endif
