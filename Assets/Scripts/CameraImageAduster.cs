using Meta.XR;
using UnityEngine;

public class CameraImageAduster : MonoBehaviour
{
    [SerializeField] private PassthroughCameraAccess _passthroughCameraAccess;
    [SerializeField] private float _distanceFromCamera = 1.0f;
    [SerializeField, Tooltip("Scene scan only, e.g. 0=phone,1=bottle. Leave empty for SliceLab.")]
    private string _sceneObjects;
   
    int frameCount;
    bool changing;
    SliceLab.CardSliceController slice;
    TangibleInput.QuestSceneScan scan;
    SliceLab.GuidePanel scanPanel;
    System.DateTime lastFrame;

    void Start()
    {
        if (gameObject.scene.buildIndex == 0 && _passthroughCameraAccess)
        {
#if SCENE_SCAN_PHONE
            _sceneObjects = "0=phone";
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            using var intent = UnityEngine.Android.AndroidApplication.currentActivity.Call<AndroidJavaObject>("getIntent");
            if (intent != null && intent.Call<bool>("hasExtra", "scene_scan"))
                _sceneObjects = intent.Call<string>("getStringExtra", "scene_scan");
#endif
            if (!string.IsNullOrWhiteSpace(_sceneObjects))
            {
                scan = gameObject.AddComponent<TangibleInput.QuestSceneScan>();
                scan.Initialize(_passthroughCameraAccess, _sceneObjects);
                scanPanel = new SliceLab.GuidePanel { Large = false };
                return;
            }
            slice=gameObject.AddComponent<SliceLab.CardSliceController>();
            slice.CameraFeed=_passthroughCameraAccess;
        }
    }

    void LateUpdate()
    {
        if (!scan || scanPanel == null || !Camera.main) return;
        scanPanel.Follow(Camera.main.transform);
        bool playing = _passthroughCameraAccess && _passthroughCameraAccess.IsPlaying;
        bool right = OVRInput.IsControllerConnected(OVRInput.Controller.RTouch);
        scanPanel.Draw("SceneScan", scan.Status, scan.Detail,
            right ? "A  Capture one frame" : "Wake the right controller",
            playing ? "Camera on" : "Waiting for camera", playing && right, 0, 0);
    }

    void OnDestroy() => scanPanel?.Dispose();

    // Update is called once per frame
    void Update()
    {
        if (!_passthroughCameraAccess || !_passthroughCameraAccess.IsPlaying || changing) return;
        if (_passthroughCameraAccess.Timestamp != lastFrame)
        {
            lastFrame = _passthroughCameraAccess.Timestamp;
            frameCount++;
            if (frameCount == 1 || frameCount == 30 || frameCount % 300 == 0)
                Debug.Log($"[SliceLab] camera frames={frameCount} resolution={_passthroughCameraAccess.CurrentResolution} timestamp={lastFrame.Ticks}");
        }
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == 0 &&
            frameCount >= 2 && slice && !slice.LockedForStudy && OVRInput.GetDown(OVRInput.RawButton.A))
        {
            changing = true;
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("1 - ArUcoMarkerTracking");
            return;
        }
        var pose = _passthroughCameraAccess.GetCameraPose();
        var intrinsics = _passthroughCameraAccess.Intrinsics;
        var image = _passthroughCameraAccess.CurrentResolution;
        var principalPoint = intrinsics.PrincipalPoint;
        var focalLength = intrinsics.FocalLength;
        var resolution = intrinsics.SensorResolution;
        transform.SetPositionAndRotation(pose.position + pose.rotation * Vector3.forward * _distanceFromCamera, pose.rotation);

        if (image.x <= 0 || image.y <= 0 || focalLength.x <= 0) return;
        var scale = Mathf.Max((float)image.x / resolution.x,(float)image.y / resolution.y);
        var scaleX = _distanceFromCamera * image.x / (focalLength.x * scale);
        var scaleY = scaleX * (image.y / (float)image.x);

        transform.localScale = new Vector3(scaleX, scaleY, 1.0f);

    }
}
