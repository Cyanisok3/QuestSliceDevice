// Copyright (c) Takashi Yoshinaga. All rights reserved.

using System;
using System.Collections;
using System.Collections.Generic;
using Meta.XR;
using UnityEngine;
using SliceLab;

namespace TryAR.MarkerTracking
{
    public class ArUcoTrackingAppCoordinator : MonoBehaviour, IPoseSource
    {
        public event Action<PoseSample> Sampled;
        private Profile config;
        private SliceMapping mapping;
        private StrataCloud cloud;
        private DateTime firstCapture, lastCapture;
        private float lastFrameTime, nextReport;
        private bool tracked, calibrated;
        private float millimetres = 49;
        private Vector3 calibratedPhone;

        private void Publish(bool found)
        {
            var target = m_markerGameObjectDictionary[0].transform;
            target.gameObject.SetActive(found);
            var sample = new PoseSample {
                id = config.proxyId, tracked = found,
                position = found ? target.position : Vector3.zero,
                rotation = found ? target.rotation : Quaternion.identity,
                seconds = (lastCapture-firstCapture).TotalSeconds
            };
            Sampled?.Invoke(sample);
            if (found != tracked || Time.unscaledTime >= nextReport)
            {
                float travel = calibrated && found
                    ? 100f * Vector3.Dot(sample.position - calibratedPhone, config.axis)
                    : float.NaN;
                Debug.Log($"[SliceLab] id=0 tracked={found} t={sample.seconds:F3} edge_mm={millimetres:F1} calibrated={calibrated} cut_cm={100*mapping.OffsetM:F2} from_B_cm={travel:F2}");
                nextReport=Time.unscaledTime+1f;
            }
            tracked=found;
        }

        private void DriveSlice(PoseSample sample)
        {
            if (calibrated && mapping.Apply(sample)) cloud.SetClippingPlaneOffset(mapping.OffsetM);
        }

        private void Calibrate()
        {
            var head=Camera.main;
            if (!tracked || !head || Time.unscaledTime-lastFrameTime > .25f) return;
            Vector3 right = Vector3.ProjectOnPlane(head.transform.right,Vector3.up).normalized;
            if (right.sqrMagnitude < .9f) return;
            config.axis = right;
            mapping = new SliceMapping(config);
            Vector3 phone=m_markerGameObjectDictionary[0].transform.position;
            calibratedPhone = phone;
            var forward=Vector3.Cross(right,Vector3.up);
            if (!cloud)
            {
                cloud=new GameObject("Phone-driven slice").AddComponent<StrataCloud>();
                cloud.Build();
            }
            cloud.transform.SetPositionAndRotation(phone + forward*.37f + Vector3.up*.25f + right*.1f,
                Quaternion.LookRotation(forward)*Quaternion.Euler(0,-28f,0));
            cloud.transform.localScale=Vector3.one*.65f;
            calibrated=true;
            Publish(true);
            Debug.Log($"[SliceLab] calibrated. Axis={right} length_mm={millimetres}");
        }
        /// <summary>
        /// Serializable class for mapping marker IDs to GameObjects in the Inspector.
        /// </summary>
        [Serializable]
        public class MarkerGameObjectPair
        {
            /// <summary>
            /// The unique ID of the AR marker to track.
            /// </summary>
            public int markerId;
            
            /// <summary>
            /// The GameObject to associate with this marker.
            /// </summary>
            public GameObject gameObject;
        }

        [Header("Passthrough Camera")]
        [SerializeField]
        private PassthroughCameraAccess m_passthroughCameraAccess;

        [Header("Marker Tracking")]
        [SerializeField] private ArUcoMarkerTracking m_arucoMarkerTracking;
        [SerializeField, Tooltip("List of marker IDs mapped to their corresponding GameObjects")]
        private List<MarkerGameObjectPair> m_markerGameObjectPairs = new List<MarkerGameObjectPair>();
        [SerializeField] MeshRenderer m_debugRenderer;

        private Dictionary<int, GameObject> m_markerGameObjectDictionary = new Dictionary<int, GameObject>();
       
        private Texture2D m_resultTexture;

        private Transform m_cameraAnchor;

        
        private bool m_showRecogResult = false;

        /// <summary>
        /// Initializes the camera anchor, camera, and marker tracking system.
        /// </summary>
        private IEnumerator Start()
        {
        
            if(m_passthroughCameraAccess==null)
            {
                Debug.LogError("PassthroughCameraAccess reference is missing.");
                yield break;
            }

            // Create camera anchor dynamically
            CreateCameraAnchor();
            config=JsonUtility.FromJson<ProfileList>(Resources.Load<TextAsset>("SliceProfiles").text).profiles[0];
            mapping=new SliceMapping(config);
            Sampled+=DriveSlice;
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var intent = activity.Call<AndroidJavaObject>("getIntent"))
                millimetres = Mathf.Clamp(intent.Call<float>("getFloatExtra","marker_mm",millimetres),15,150);
#endif
            m_arucoMarkerTracking.ConfigurePhone(millimetres);
            foreach (var pair in m_markerGameObjectPairs) if(pair.gameObject) pair.gameObject.SetActive(false);

            // Initialize camera
            yield return InitializeCamera();

             
            //======================================================================================
            // CORE SETUP: Initialize the marker tracking system with camera parameters
            // This configures the ArUco detection with proper camera calibration values
            // and prepares the marker-to-GameObject mapping dictionary
            //======================================================================================
            InitializeMarkerTracking();
            
            // Set initial visibility states
            if(m_debugRenderer!=null){
                m_debugRenderer.gameObject.SetActive(m_showRecogResult);
            }
            SetMarkerObjectsVisibility(!m_showRecogResult);
        }



        /// <summary>
        /// Creates a camera anchor GameObject dynamically at runtime.
        /// </summary>
        private void CreateCameraAnchor()
        {
            GameObject anchorObject = new GameObject("CameraAnchor");
            m_cameraAnchor = anchorObject.transform;
        }

        /// <summary>
        /// Initializes the camera with appropriate resolution and waits until ready.
        /// </summary>
        private IEnumerator InitializeCamera()
        {
            while (!m_passthroughCameraAccess.IsPlaying)
            {
                yield return null;
            }
            yield return null; // Wait one frame to ensure camera is fully initialized
        }

        /// <summary>
        /// Updates camera poses, processes marker tracking, and handles input for toggling visualization mode.
        /// </summary>
        private void Update()
        {
            // Skip if camera or tracking system isn't ready
            if(m_passthroughCameraAccess==null || !m_arucoMarkerTracking.IsReady)
                return;

            // Toggle between camera view and AR visualization on button press
            HandleVisualizationToggle();
            if (OVRInput.GetDown(OVRInput.RawButton.B)) Calibrate();
            if (!m_passthroughCameraAccess.IsPlaying || m_passthroughCameraAccess.Timestamp <= lastCapture)
            {
                if (tracked && Time.unscaledTime-lastFrameTime > .25f) Publish(false);
                return;
            }
            lastCapture=m_passthroughCameraAccess.Timestamp;
            if (firstCapture==default) firstCapture=lastCapture;
            lastFrameTime=Time.unscaledTime;
            
            // Update tracking and visualization
            UpdateCameraPoses();
            
            //======================================================================================
            // CORE FUNCTIONALITY: Process marker detection and positioning of 3D objects
            // This is where ArUco markers are detected in the camera frame and 3D objects
            // are positioned in the scene according to marker positions
            //======================================================================================
            ProcessMarkerTracking();
        }

        /// <summary>
        /// Handles button input to toggle between recognition result display and AR marker objects.
        /// </summary>
        private void HandleVisualizationToggle()
        {
            if(m_debugRenderer==null)
                return;

            if (OVRInput.GetDown(OVRInput.RawButton.A))
            {
                m_showRecogResult = !m_showRecogResult;
                m_debugRenderer.gameObject.SetActive(m_showRecogResult);
                SetMarkerObjectsVisibility(!m_showRecogResult);
            }
        }

        /// <summary>
        /// Performs marker detection and pose estimation.
        /// This is the core functionality that processes camera frames to detect markers
        /// and position virtual objects in 3D space.
        /// </summary>
        private void ProcessMarkerTracking()
        {
            // Step 1: Detect ArUco markers in the current camera frame
            var texture = m_passthroughCameraAccess.GetTexture();
            if (!texture) { Publish(false); return; }
            m_arucoMarkerTracking.DetectMarker(texture, m_showRecogResult ? m_resultTexture : null);
            
            // Step 2: Estimate the pose of markers and position 3D objects accordingly
            // This maps the 2D marker positions to 3D space using the camera parameters
            m_arucoMarkerTracking.EstimatePoseCanonicalMarker(m_markerGameObjectDictionary, m_cameraAnchor);
            Publish(m_arucoMarkerTracking.PhoneDetected);
        }

        /// <summary>
        /// Toggles the visibility of all marker-associated GameObjects in the dictionary.
        /// </summary>
        /// <param name="isVisible">Whether the marker objects should be visible or not.</param>
        private void SetMarkerObjectsVisibility(bool isVisible)
        {
            // Toggle visibility for all GameObjects in the marker dictionary
            foreach (var markerObject in m_markerGameObjectDictionary.Values)
            {
                if (markerObject != null)
                {
                    var rendererList = markerObject.GetComponentsInChildren<Renderer>(true);
                    foreach (var meshRenderer in rendererList)
                    {
                        meshRenderer.enabled = isVisible;
                    }
                }
            }
        }
    
        /// <summary>
        /// Initializes the marker tracking system with camera parameters and builds the marker dictionary.
        /// This method configures the ArUco marker detection system with the correct camera parameters
        /// for accurate pose estimation.
        /// </summary>
        private void InitializeMarkerTracking()
        {
            // Step 1: Get camera intrinsic parameters
            // These intrinsic parameters are essential for accurate marker pose estimation
            var intrinsics = m_passthroughCameraAccess.Intrinsics;
            var cx = intrinsics.PrincipalPoint.x;  // Principal point X (optical center)
            var cy = intrinsics.PrincipalPoint.y;  // Principal point Y (optical center)
            var fx = intrinsics.FocalLength.x;     // Focal length X
            var fy = intrinsics.FocalLength.y;     // Focal length Y
            var width = intrinsics.SensorResolution.x;   // Image width
            var height = intrinsics.SensorResolution.y;  // Image height
            
            // Step 2: Scale parameters to match current camera resolution
            var currentResolution = m_passthroughCameraAccess.CurrentResolution;
            Debug.Log($"Camera Intrinsics - fx: {fx}, fy: {fy}, cx: {cx}, cy: {cy}, width: {width}, height: {height}");
            Debug.Log($"Current Camera Resolution - width: {currentResolution.x}, height: {currentResolution.y}");
            
            if (currentResolution.x != width || currentResolution.y != height)
            {
                // Match the centered sensor crop used by PassthroughCameraAccess.
                float scale = Mathf.Max((float)currentResolution.x / width,(float)currentResolution.y / height);
                fx *= scale;
                fy *= scale;
                cx = (cx - width*.5f)*scale + currentResolution.x*.5f;
                cy = (cy - height*.5f)*scale + currentResolution.y*.5f;
                width = currentResolution.x;
                height = currentResolution.y;
            }

            // Step 3: Initialize the ArUco tracking with camera parameters
            m_arucoMarkerTracking.Initialize(width, height, cx, cy, fx, fy);
            
            // Step 4: Build marker dictionary from serialized list
            // This maps marker IDs to the GameObjects that should be positioned at each marker
            BuildMarkerDictionary();
            
            // Step 5: Set up texture for visualization
            ConfigureResultTexture(width, height);
        }

        /// <summary>
        /// Builds the dictionary mapping marker IDs to GameObjects.
        /// </summary>
        private void BuildMarkerDictionary()
        {
            m_markerGameObjectDictionary.Clear();
            foreach (var pair in m_markerGameObjectPairs)
            {
                if (pair.markerId == 0 && pair.gameObject != null)
                {
                    m_markerGameObjectDictionary[pair.markerId] = pair.gameObject;
                }
            }
            if (!m_markerGameObjectDictionary.ContainsKey(0)) throw new InvalidOperationException("Marker ID 0 missing");
        }

        /// <summary>
        /// Configures the texture for displaying camera and tracking results.
        /// </summary>
        /// <param name="width">Width of the camera resolution</param>
        /// <param name="height">Height of the camera resolution</param>
        private void ConfigureResultTexture(int width, int height)
        {
            int divideNumber = m_arucoMarkerTracking.DivideNumber;
            m_resultTexture = new Texture2D(width/divideNumber, height/divideNumber, TextureFormat.RGB24, false);
            if (m_debugRenderer != null)
            {
                m_debugRenderer.material.mainTexture = m_resultTexture;
            }
        }

        /// <summary>
        /// Updates the camera anchor position and rotation based on the camera pose.
        /// </summary>
        private void UpdateCameraPoses()
        {
            // Update camera anchor position and rotation
            var cameraPose = m_passthroughCameraAccess.GetCameraPose();
            m_cameraAnchor.position = cameraPose.position;
            m_cameraAnchor.rotation = cameraPose.rotation;
        }
    }
}
