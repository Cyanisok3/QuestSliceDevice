using UnityEngine;
using UnityEngine.UI;

namespace OpenCVForUnity.UnityIntegration
{
    /// <summary>
    /// UI handler for the enlarged image preview panel in <see cref="DebugMat"/>.
    /// </summary>
    public class BigImageWindow : MonoBehaviour
    {
        // Public Fields
        public RectTransform BigImageRectTransform;

        public InputField DumpInputField;

        // Public Methods
        /// <summary>
        /// Hides the enlarged image preview panel and dump input field.
        /// </summary>
        public void OnPointerClick()
        {
            //Debug.Log("OnPointerClick " + this.name, this);

            BigImageRectTransform.gameObject.SetActive(false);
            DumpInputField.gameObject.SetActive(false);
        }
    }
}
