#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

internal static class MapArtCameraCapture
{
    [Serializable]
    private sealed class Frame
    {
        public int mapId, x, y, skyColor;
        public float width, height, aspectScale;
        public Guide[] guides;
    }

    [Serializable]
    internal sealed class Guide
    {
        public string name;
        public int x, y, width, height;
    }

    private static readonly string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library", "MapArtCamera.json"));
    private static readonly UTF8Encoding utf8 = new UTF8Encoding(false);
    private static float nextCapture;
    private static string lastFrame;
    private static bool warned;

    internal static void Record(Vector2 viewport)
    {
        if (!Application.isPlaying || Time.realtimeSinceStartup < nextCapture) return;
        nextCapture = Time.realtimeSinceStartup + 0.15f;

        Matrix4x4 matrix = GUI.matrix;
        var frame = new Frame
        {
            mapId = TileMap.mapID, x = GameScr.cmx, y = GameScr.cmy,
            width = viewport.x, height = viewport.y, aspectScale = matrix.m00 / matrix.m11,
            skyColor = GameCanvas.skyColor & 0xffffff, guides = ReadGuides()
        };
        try
        {
            string json = JsonUtility.ToJson(frame);
            if (json == lastFrame && File.Exists(path)) return;
            string temp = path + ".tmp";
            File.WriteAllText(temp, json, utf8);
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
            lastFrame = json;
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
        {
            if (!warned) Debug.LogWarning("Map Art camera: " + error.Message);
            warned = true;
        }
    }

    internal static Guide[] ReadGuides()
    {
        var guides = new List<Guide>();
        MyVector npcs = GameScr.vNpc;
        for (int i = 0; npcs != null && i < npcs.size(); i++)
        {
            if (!(npcs.elementAt(i) is Npc npc) || npc.isHide || npc.statusMe == 15 || npc.template == null) continue;
            string label = npc.template.name;
            if (string.IsNullOrEmpty(label)) label = "NPC #" + npc.template.npcTemplateId;
            guides.Add(new Guide { name = label, x = npc.cx, y = npc.cy });
        }

        MyVector portals = TileMap.vGo;
        for (int i = 0; portals != null && i < portals.size(); i++)
        {
            if (!(portals.elementAt(i) is Waypoint portal)) continue;
            string[] lines = portal.popup?.says;
            guides.Add(new Guide
            {
                name = lines == null ? "Cổng" : string.Join(" ", lines),
                x = portal.minX, y = portal.minY,
                width = portal.maxX - portal.minX, height = portal.maxY - portal.minY
            });
        }

        return guides.ToArray();
    }
}
#endif
