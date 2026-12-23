using System;
using System.Linq;
using OpenCVForUnity.CoreModule;
using OpenCVForUnity.ObjdetectModule;
using TangibleInput;

static class MarkerProbe
{
    static void Main()
    {
        using var frame = new Mat(480, 640, CvType.CV_8UC1, new Scalar(255));
        using var dict = Objdetect.getPredefinedDictionary(Objdetect.DICT_4X4_50);
        using var art = new Mat();
        void Put(int id, int x, int y)
        {
            Objdetect.generateImageMarker(dict, id, 96, art, 1);
            using var patch = frame.submat(y, y + 96, x, x + 96);
            art.copyTo(patch);
        }
        if (SceneMarkers.Detect(frame).Count != 0) throw new Exception("Blank image");
        Put(0, 112, 72);
        Put(1, 432, 312);
        var both = SceneMarkers.Detect(frame);
        var first = both.Single(p => p.id == 0);
        if (both.Count != 2 || Math.Abs(first.u - .25) > .005 || Math.Abs(first.v - .75) > .005 ||
            both.Single(p => p.id == 1).v > .26) throw new Exception("ID or UV mismatch");
        Put(0, 112, 312);
        if (SceneMarkers.Detect(frame).Count(p => p.id == 0) != 2) throw new Exception("Duplicate lost");
        using var cover = frame.submat(72, 168, 112, 208);
        cover.setTo(new Scalar(255));
        if (SceneMarkers.Detect(frame).Count(p => p.id == 0) != 1) throw new Exception("Occlusion");
        Console.WriteLine("PASS OpenCV blank, IDs 0/1, UV, duplicate, occlusion");
    }
}
