using System.Collections.Generic;
using UnityEngine;

namespace OpenCVForUnity.UnityIntegration.Helper.AR
{
    /// <summary>
    /// The ARHelper class manages ARCamera and ARGameObjects, automating the calculation of ARMatrix and updating the Transform of the specified UpdateTarget.
    /// </summary>
    /// <remarks>
    /// - Calculates the ARMatrix of registered ARGameObjects based on the settings of ARCamera and ARGameObjects.
    ///   Each <see cref="ARGameObject"/> delegates pose estimation to
    ///   <see cref="Extensions.AR.ARPoseEstimator"/>; ARHelper only orchestrates the call sequence.
    /// - Updates the Transform of the specified UpdateTarget (ARCamera or ARGameObject) using the calculated ARMatrix.
    /// - Allows control over automatic execution in LateUpdate() via boolean values.
    /// - Provides functionality to reset ImagePoints and ObjectPoints.
    /// </remarks>
    public class ARHelper : MonoBehaviour
    {
        // Enums
        /// <summary>
        /// The type of target to update.
        /// </summary>
        public enum ARUpdateTarget
        {
            ARGameObject,
            ARCamera
        }

        // Public Properties
        [SerializeField, Tooltip("Registered AR camera.")]
        protected ARCamera _arCamera;

        /// <summary>
        /// Registered AR camera.
        /// </summary>
        public virtual ARCamera ARCamera
        {
            get => _arCamera;
            set => _arCamera = value;
        }

        [SerializeField, Tooltip("Registered AR game objects.")]
        protected List<ARGameObject> _arGameObjects;

        /// <summary>
        /// Registered AR game objects.
        /// </summary>
        public virtual List<ARGameObject> ARGameObjects
        {
            get => _arGameObjects;
            set => _arGameObjects = value;
        }

        [Space(10)]

        [SerializeField, Tooltip("Specifies which transform UpdateTransform() updates (ARCamera or each ARGameObject).")]
        protected ARUpdateTarget _updateTarget;

        /// <summary>
        /// Specifies which transform <see cref="UpdateTransform"/> updates (<see cref="ARUpdateTarget.ARCamera"/> or each <see cref="ARGameObject"/>).
        /// </summary>
        public virtual ARUpdateTarget UpdateTarget
        {
            get => _updateTarget;
            set => _updateTarget = value;
        }

        [Space(10)]

        [SerializeField, Tooltip("If true, the CalculateARMatrix() method is automatically called in LateUpdate(). If false, it must be called manually.")]
        protected bool _calculateARMatrixInLateUpdate = true;

        /// <summary>
        /// If true, the CalculateARMatrix() method is automatically called in LateUpdate(). If false, it must be called manually.
        /// </summary>
        public virtual bool CalculateARMatrixInLateUpdate
        {
            get => _calculateARMatrixInLateUpdate;
            set => _calculateARMatrixInLateUpdate = value;
        }

        [SerializeField, Tooltip("If true, the UpdateTransform() method is automatically called in LateUpdate(). If false, it must be called manually.")]
        protected bool _updateTransformInLateUpdate = true;

        /// <summary>
        /// If true, the UpdateTransform() method is automatically called in LateUpdate(). If false, it must be called manually.
        /// </summary>
        public virtual bool UpdateTransformInLateUpdate
        {
            get => _updateTransformInLateUpdate;
            set => _updateTransformInLateUpdate = value;
        }

        // Private Fields
        /// <summary>
        /// Indicates whether this instance has been initialized.
        /// </summary>
        protected bool _hasInitDone = false;

        // Unity Lifecycle Methods
        /// <summary>
        /// Calls <see cref="CalculateARMatrix"/> and <see cref="UpdateTransform"/> when the corresponding auto-run flags are enabled.
        /// </summary>
        protected virtual void LateUpdate()
        {
            //Debug.Log("LateUpdate", this);

            if (_calculateARMatrixInLateUpdate)
            {
                CalculateARMatrix();
            }

            if (_updateTransformInLateUpdate)
            {
                UpdateTransform();
            }
        }

        // Public Methods
        /// <summary>
        /// Initializes resources and sets the initial values.
        /// </summary>
        public virtual void Initialize()
        {
            _hasInitDone = true;
        }

        /// <summary>
        /// Resets the initialized state. Does not dispose registered <see cref="ARGameObject"/> instances.
        /// </summary>
        public virtual void Dispose()
        {
            _hasInitDone = false;
        }

        /// <summary>
        /// Calculate ARMatrix for each registered <see cref="ARGameObject"/> (pose estimation via
        /// <see cref="Extensions.AR.ARPoseEstimator"/> inside <see cref="ARGameObject.CalculateARMatrix"/>).
        /// Call before <see cref="UpdateTransform"/>.
        /// </summary>
        public virtual void CalculateARMatrix()
        {
            //Debug.Log("CalculateARMatrix", this);

            if (!_hasInitDone)
            {
                if (!_calculateARMatrixInLateUpdate)
                {
                    Debug.LogWarning("ARHelper has not been initialized.", this);
                }

                return;
            }

            if (_arCamera == null)
            {
                return;
            }

            foreach (var item in _arGameObjects)
            {
                if (item == null)
                {
                    continue;
                }

                item.CalculateARMatrix(this);
            }
        }

        /// <summary>
        /// Update the Transform of the specified UpdateTarget using the ARMatrix of ARGameObjects.
        /// This method uses the ARMatrix calculated by the CalculateARMatrix() method.
        /// This method assumes that the CalculateARMatrix() method has been called before this method.
        /// </summary>
        public virtual void UpdateTransform()
        {
            //Debug.Log("UpdateTransform", this);

            if (!_hasInitDone)
            {
                if (!_updateTransformInLateUpdate)
                {
                    Debug.LogWarning("ARHelper has not been initialized.", this);
                }

                return;
            }

            if (_arCamera == null)
            {
                return;
            }

            foreach (var item in _arGameObjects)
            {
                if (item == null)
                {
                    continue;
                }

                item.UpdateTransform(this);
            }
        }

        /// <summary>
        /// Resets the ImagePoints and ObjectPoints of ARGameObjects.
        /// </summary>
        public virtual void ResetARGameObjectsImagePointsAndObjectPoints()
        {
            if (!_hasInitDone)
            {
                Debug.LogWarning("ARHelper has not been initialized.", this);
                return;
            }

            foreach (var item in _arGameObjects)
            {
                if (item == null)
                {
                    continue;
                }

                item.ResetImagePointsAndObjectPoints();
            }
        }

        /// <summary>
        /// Resets pose-tracking state for all registered <see cref="ARGameObject"/> instances.
        /// </summary>
        /// <remarks>
        /// Clears solvePnP inputs, re-initializes each <see cref="ARGameObject"/> (including
        /// <see cref="Extensions.AR.ARPoseEstimator"/> filters), resets <see cref="ARGameObject"/>
        /// and <see cref="ARCamera"/> transforms, and deactivates AR game objects so
        /// <see cref="ARGameObject.OnEnterARCameraViewport"/> can fire again when tracking resumes.
        /// Call when camera intrinsics, image resolution, or correspondence points are no longer
        /// valid for the previous tracking session.
        /// </remarks>
        public virtual void ResetARGameObjectsTrackingState()
        {
            if (_arGameObjects != null)
            {
                foreach (var item in _arGameObjects)
                {
                    if (item == null)
                    {
                        continue;
                    }

                    item.ResetImagePointsAndObjectPoints();
                    item.Initialize();
                    item.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                    item.transform.localScale = Vector3.one;
                    item.gameObject.SetActive(false);
                }
            }

            if (_arCamera != null)
            {
                _arCamera.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            }
        }
    }
}
