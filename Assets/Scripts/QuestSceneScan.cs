using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Meta.XR;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ImgprocModule;
using OpenCVForUnity.UnityIntegration;
using UnityEngine;

namespace TangibleInput
{
    // Optional scene-0 entry point. The MR camera owner retains the feed and texture.
    public sealed class QuestSceneScan : MonoBehaviour
    {
        PassthroughCameraAccess cameraFeed;
        EnvironmentRaycastManager depth;
        readonly Dictionary<int, string> objects = new Dictionary<int, string>();
        DateTime start;
        string path;
        int attempts;
        public string Status { get; private set; } = "Waiting for camera";
        public string Detail { get; private set; } = "Check headset camera permission";
        public SceneSnapshot Latest { get; private set; }

        void Report(string status, string detail)
        {
            Status = status;
            Detail = detail;
            Debug.Log($"[SceneScan] {status} - {detail}");
        }

        public void Initialize(PassthroughCameraAccess feed, string registry)
        {
            foreach (var entry in registry.Split(','))
            {
                var fields = entry.Split('=');
                if (fields.Length != 2 || !int.TryParse(fields[0], out int id) || id < 0 || id >= 50 ||
                    objects.ContainsKey(id) || string.IsNullOrWhiteSpace(fields[1]) ||
                    fields[1].Trim() == "horizontal-patch" || objects.ContainsValue(fields[1].Trim()))
                    throw new ArgumentException("Use unique 4x4_50 IDs and names, e.g. 0=phone,1=bottle.");
                objects.Add(id, fields[1].Trim());
            }
            cameraFeed = feed;
            path = Path.Combine(Application.persistentDataPath, "scene-" + Guid.NewGuid().ToString("N") + ".jsonl");
            Debug.Log($"[SceneScan] {registry}. A captures one observation. {path}");
        }

        void Update()
        {
            bool pressed = OVRInput.GetDown(OVRInput.RawButton.A);
            if (pressed) Debug.Log($"[SceneScan] A pressed {++attempts}");
            if (start == default && cameraFeed && cameraFeed.IsPlaying && cameraFeed.Timestamp != default)
            {
                start = cameraFeed.Timestamp;
                Report("Ready", "Keep the marker and table in view");
                if (EnvironmentRaycastManager.IsSupported)
                {
                    depth = FindAnyObjectByType<EnvironmentRaycastManager>();
                    if (!depth) depth = gameObject.AddComponent<EnvironmentRaycastManager>();
#if UNITY_ANDROID && !UNITY_EDITOR
                    const string permission = OVRPermissionsRequester.ScenePermission;
                    if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(permission))
                        UnityEngine.Android.Permission.RequestUserPermission(permission);
#endif
                }
                else Debug.LogWarning("[SceneScan] Depth unavailable. Marker visibility only.");
            }
            if (pressed) Capture();
        }

        public void Capture()
        {
            if (!cameraFeed || !cameraFeed.IsPlaying || start == default)
            {
                Report("A received - no frame", "Check camera access and try again");
                return;
            }
            long atMs = (cameraFeed.Timestamp - start).Ticks / TimeSpan.TicksPerMillisecond;
            if (atMs < 0 || (Latest != null && atMs <= Latest.AtMs))
            {
                Report("No new frame", "Wait for a fresh camera image");
                return;
            }
            var texture = cameraFeed.GetTexture();
            if (!texture)
            {
                Report("No camera texture", "Wait for a fresh camera image");
                return;
            }
            try
            {
                CaptureFrame(texture, atMs);
            }
            catch (Exception ex)
            {
                Report("Capture failed", ex.GetType().Name);
                Debug.LogException(ex);
            }
        }

        void CaptureFrame(Texture texture, long atMs)
        {
            var markers = ReadMarkers(texture);
            Debug.Log($"[SceneScan] Frame {atMs} ms, decoded IDs [{string.Join(",", markers.Select(m => m.id))}]");
            var pose = cameraFeed.GetCameraPose();
            bool canSample = depth && depth.isActiveAndEnabled && Quaternion.Dot(pose.rotation, pose.rotation) > .99f;
            Ray RayAt(float u, float v) => cameraFeed.ViewportPointToRay(new Vector2(u, v), pose);

            var tags = new List<(int, float, float, float?)>();
            var hits = new List<(float, float, float)>();
            foreach (var tag in markers)
            {
                if (!objects.ContainsKey(tag.id)) continue;
                float? y = null;
                if (canSample && depth.Raycast(RayAt(tag.u, tag.v), out var hit, 2f)) y = hit.point.y;
                tags.Add((tag.id, tag.u, tag.v, y));
            }
            if (canSample)
            {
                for (int row = -2; row <= 2; row++)
                for (int col = -2; col <= 2; col++)
                {
                    float u = .5f + .12f * col, v = .5f + .12f * row;
                    if (depth.Raycast(RayAt(u, v), out var hit, 2f) &&
                        hit.normalConfidence > 0 && hit.normal.y >= .94f)
                        hits.Add((u, v, hit.point.y));
                }
            }
            var snapshot = SceneScan.Capture(Latest, atMs, objects, tags, hits);
            var batch = new { atMs, observations = snapshot.Entities.Values.Select(e => e.Observation).ToArray(),
                              relations = snapshot.Relations };
            var json = JsonConvert.SerializeObject(batch, new JsonSerializerSettings {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Converters = { new StringEnumConverter() }
            });
            File.AppendAllText(path, json + "\n");
            Latest = snapshot;
            var seen = batch.observations.Where(o => o.MarkerId.HasValue && o.Visibility == Visibility.Visible)
                .Select(o => o.MarkerId.Value).ToArray();
            string result = seen.Length > 0 ? "ID " + string.Join(",", seen)
                : batch.observations.Any(o => o.Source == "duplicate-id") ? "Duplicate ID" : "No matching ID";
            Report($"Saved {attempts} - {result}", $"{hits.Count}/25 upward hits - plane " +
                (snapshot.Entities["horizontal-patch"].Observation.Visibility == Visibility.Visible ? "found" : "unknown"));
            Debug.Log($"[SceneScan] {hits.Count}/25 upward hits {json}");
        }

        static List<(int id, float u, float v)> ReadMarkers(Texture source)
        {
            int w = source.width, h = source.height;
            var prior = RenderTexture.active;
            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            var pixels = new Texture2D(w, h, TextureFormat.RGBA32, false);
            try
            {
                Graphics.Blit(source, rt);
                RenderTexture.active = rt;
                pixels.ReadPixels(new UnityEngine.Rect(0, 0, w, h), 0, 0, false);
                using var rgba = new Mat(h, w, CvType.CV_8UC4);
                using var gray = new Mat();
                OpenCVMatUnityUtils.Texture2DToMat(pixels, rgba);
                Imgproc.cvtColor(rgba, gray, Imgproc.COLOR_RGBA2GRAY);
                return SceneMarkers.Detect(gray);
            }
            finally
            {
                RenderTexture.active = prior;
                RenderTexture.ReleaseTemporary(rt);
                Destroy(pixels);
            }
        }
    }
}
