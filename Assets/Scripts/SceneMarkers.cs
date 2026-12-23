using System;
using System.Collections.Generic;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ObjdetectModule;

namespace TangibleInput
{
    // Full image only. No tracked ROI, filtering, pose history or reference reset.
    public static class SceneMarkers
    {
        public static List<(int id, float u, float v)> Detect(Mat gray)
        {
            using var dictionary = Objdetect.getPredefinedDictionary(Objdetect.DICT_4X4_50);
            using var detector = new ArucoDetector(dictionary);
            using var ids = new Mat();
            var corners = new List<Mat>();
            var result = new List<(int, float, float)>();
            try
            {
                detector.detectMarkers(gray, corners, ids);
                if (corners.Count == 0) return result;
                var codes = new int[corners.Count];
                var xy = new float[8];
                if (ids.total() != codes.Length || ids.get(0, 0, codes) < codes.Length)
                    throw new InvalidOperationException("Incomplete marker IDs.");
                for (int i = 0; i < codes.Length; i++)
                {
                    if (corners[i].get(0, 0, xy) < xy.Length)
                        throw new InvalidOperationException("Incomplete marker corners.");
                    float x = (xy[0] + xy[2] + xy[4] + xy[6]) * .25f;
                    float y = (xy[1] + xy[3] + xy[5] + xy[7]) * .25f;
                    result.Add((codes[i], (x + .5f) / gray.cols(), 1f - (y + .5f) / gray.rows()));
                }
                return result;
            }
            finally
            {
                foreach (var corner in corners) corner.Dispose();
            }
        }
    }
}
