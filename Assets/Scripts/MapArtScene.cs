using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

internal sealed class MapArtScene
{
    internal enum Phase { Background, Ground, Foreground }

    [Serializable]
    private sealed class Manifest
    {
        public int version;
        public int mapId;
        public Asset[] assets;
        public Item[] items;
    }

    [Serializable]
    private sealed class Asset
    {
        public int length;
        public int width;
        public int height;
    }

    [Serializable]
    private sealed class Crop
    {
        public float x, y, width, height;
    }

    [Serializable]
    private sealed class Item
    {
        public int asset;
        public Phase phase;
        public float x, y, width, height, opacity, parallaxX, parallaxY;
        public float scrollSpeedX, scrollLoopWidth;
        public float tileFillSize;
        public bool repeatX, flipX, flipY, mirrorRepeatX;
        public Crop crop;
        [NonSerialized] public Rect source;
    }

    private static readonly Dictionary<int, MapArtScene> loaded = new Dictionary<int, MapArtScene>();
    private readonly Texture2D[] textures;
    private readonly Item[] items;
    internal readonly float GroundMaxY;

    private MapArtScene(Texture2D[] textures, Item[] items, float groundMaxY)
    {
        this.textures = textures;
        this.items = items;
        this.GroundMaxY = groundMaxY;
    }

#if UNITY_EDITOR
    internal static void Invalidate(int mapId)
    {
        if (!loaded.TryGetValue(mapId, out MapArtScene scene)) return;
        loaded.Remove(mapId);
        if (scene == null) return;
        foreach (Texture2D texture in scene.textures)
            UnityEngine.Object.Destroy(texture);
    }
#endif

    internal static MapArtScene Get(int mapId)
    {
        if (loaded.TryGetValue(mapId, out MapArtScene scene)) return scene;

        string folder = $"MapArt/{mapId}/";
        TextAsset text = Resources.Load<TextAsset>(folder + "scene");
        Texture2D[] textures = null;
        if (text != null)
        {
            try
            {
                using var stream = new MemoryStream(text.bytes, false);
                using var reader = new BinaryReader(stream);
                int metadataLength = reader.ReadInt32();
                if (metadataLength <= 0 || metadataLength > stream.Length - stream.Position)
                    throw new InvalidOperationException("Invalid scene package");
                Manifest data = JsonUtility.FromJson<Manifest>(Encoding.UTF8.GetString(reader.ReadBytes(metadataLength)));
                if (data == null || data.version != 1 || data.mapId != mapId || data.assets == null || data.items == null)
                    throw new InvalidOperationException("Invalid scene manifest");

                textures = new Texture2D[data.assets.Length];
                for (int i = 0; i < data.assets.Length; i++)
                {
                    int length = data.assets[i].length;
                    if (length <= 0 || length > stream.Length - stream.Position)
                        throw new InvalidOperationException("Invalid texture data length");
                    var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
                    {
                        filterMode = FilterMode.Point,
                        wrapMode = TextureWrapMode.Clamp
                    };
                    textures[i] = texture;
                    if (!ImageConversion.LoadImage(texture, reader.ReadBytes(length), true))
                        throw new InvalidOperationException($"Invalid texture #{i}");
                }

                float groundMaxY = 0f;
                foreach (Item item in data.items)
                {
                    if (item.asset < 0 || item.asset >= textures.Length || item.width <= 0 || item.height <= 0)
                        throw new InvalidOperationException("Invalid scene item");
                    if (item.phase == Phase.Ground && item.parallaxY >= 99.9f)
                        groundMaxY = Mathf.Max(groundMaxY, item.y + item.height);
                    Asset asset = data.assets[item.asset];
                    Texture2D texture = textures[item.asset];
                    float w = asset.width > 0 ? asset.width : texture.width;
                    float h = asset.height > 0 ? asset.height : texture.height;
                    Crop crop = item.crop;
                    item.source = crop != null && crop.width > 0 && crop.height > 0
                        ? new Rect(crop.x / w, 1 - (crop.y + crop.height) / h, crop.width / w, crop.height / h)
                        : new Rect(0, 0, 1, 1);
                    if (item.tileFillSize > 0)
                    {
                        texture.wrapMode = TextureWrapMode.Repeat;
                        float tilesHigh = item.height / item.tileFillSize;
                        item.source = new Rect(0, 1 - tilesHigh, item.width / item.tileFillSize, tilesHigh);
                    }
                }
                scene = new MapArtScene(textures, data.items, groundMaxY);
            }
            catch (Exception error)
            {
                if (textures != null)
                    foreach (Texture2D texture in textures)
                        if (texture != null) UnityEngine.Object.Destroy(texture);
                Debug.LogWarning($"Map Art {mapId}: {error.Message}");
            }
            finally { Resources.UnloadAsset(text); }
        }

        loaded.Add(mapId, scene);
        return scene;
    }

    internal void Paint(Phase phase, Vector2 viewport, float offsetX = 0, float offsetY = 0)
    {
        bool paintSecondary = GraphicsSettings.ShouldPaintSecondaryBackground;
        if (phase == Phase.Foreground && !paintSecondary) return;

        Color previous = GUI.color;
        try
        {
            if (phase == Phase.Background)
            {
                PaintBehindScene(viewport, paintSecondary);
                if (!paintSecondary) return;
            }

            foreach (Item item in items)
            {
                if (item.phase != phase) continue;
                float y = item.y - GameScr.cmy * item.parallaxY / 100f + offsetY;
                if (y + item.height <= 0 || y >= viewport.y) continue;
                float x = item.x - GameScr.cmx * item.parallaxX / 100f + offsetX;
                GUI.color = new Color(1, 1, 1, Mathf.Clamp01(item.opacity / 100f));
                PaintRow(item, viewport, item.source, x, y, item.height, item.flipY);
            }
        }
        finally { GUI.color = previous; }
    }

    private void PaintBehindScene(Vector2 viewport, bool paintSecondary)
    {
        int zoom = mGraphics.zoomLevel;
        int sky = GameCanvas.skyColor;
        GUI.color = new Color32((byte)(sky >> 16), (byte)(sky >> 8), (byte)sky, 255);
        GUI.DrawTexture(new Rect(0, 0, viewport.x * zoom, viewport.y * zoom), Texture2D.whiteTexture);
        if (!paintSecondary) return;

        Item last = null;
        float bottom = 0;
        foreach (Item item in items)
        {
            if (item.phase != Phase.Background || !item.repeatX || item.opacity < 100) continue;
            float end = item.y + item.height - GameScr.cmy * item.parallaxY / 100f;
            if (end <= bottom) continue;
            bottom = end;
            last = item;
        }
        if (last == null || bottom >= viewport.y) return;

        // Taller viewports can extend below the artwork's reference frame.
        Rect row = last.source;
        row.height = Mathf.Min(row.height, 1f / textures[last.asset].height);
        if (last.flipY) row.y = last.source.yMax - row.height;
        GUI.color = Color.white;
        float x = last.x - GameScr.cmx * last.parallaxX / 100f;
        PaintRow(last, viewport, row, x, bottom, viewport.y - bottom, false);
    }

    private void PaintRow(Item item, Vector2 viewport, Rect source, float x, float y, float height, bool flipY)
    {
        bool spacedScroll = !item.repeatX && item.scrollSpeedX != 0 && item.scrollLoopWidth >= item.width;
        float step = spacedScroll ? item.scrollLoopWidth : item.width;
        if ((item.repeatX || spacedScroll) && item.scrollSpeedX != 0)
        {
            float period = item.repeatX && item.mirrorRepeatX ? step * 2 : step;
            x -= (float)((Time.timeAsDouble * item.scrollSpeedX) % period);
        }
        bool repeats = item.repeatX || spacedScroll;
        int first = spacedScroll ? Mathf.FloorToInt((-x - item.width) / step) + 1
            : item.repeatX ? Mathf.FloorToInt(-x / step) : 0;
        int end = repeats ? Mathf.CeilToInt((viewport.x - x) / step) : 1;
        for (int tile = first; tile < end; tile++)
        {
            bool flipX = item.flipX ^ (item.repeatX && item.mirrorRepeatX && (tile & 1) != 0);
            float left = x + tile * step;
            float right = item.repeatX ? x + (tile + 1) * step : left + item.width;
            Draw(textures[item.asset], viewport, source, left, right, y, item.width, height,
                flipX, flipY, item.repeatX, item.phase == Phase.Ground);
        }
    }

    internal static void DrawGroundRegion(Texture2D texture, Vector2 viewport, Rect source,
        float x, float y, float width, float height)
    {
        Draw(texture, viewport, source, x, x + width, y, width, height, false, false, false, true);
    }

    private static void Draw(Texture2D texture, Vector2 viewport, Rect source,
        float x, float rightEdge, float y, float width, float height, bool flipX, bool flipY,
        bool repeatX, bool snapGround)
    {
        float left = Mathf.Max(0, x), right = Mathf.Min(viewport.x, rightEdge);
        float top = Mathf.Max(0, y), bottom = Mathf.Min(viewport.y, y + height);
        if (left >= right || top >= bottom) return;

        float u = (left - x) / width, v = (bottom - y) / height;
        float du = (right - left) / width, dv = (bottom - top) / height;
        var uv = new Rect(source.x + (flipX ? 1 - u : u) * source.width,
            source.y + (flipY ? v : 1 - v) * source.height,
            (flipX ? -du : du) * source.width, (flipY ? -dv : dv) * source.height);
        int zoom = mGraphics.zoomLevel;
        float drawLeft = left * zoom, drawRight = right * zoom;
        float drawTop = top * zoom, drawBottom = bottom * zoom;
        if (repeatX || snapGround)
        {
            // Adjacent ground tiles need identical screen-space edges at fractional camera zoom.
            Matrix4x4 matrix = GUI.matrix;
            if (left > 0) drawLeft = SnapScreenEdge(drawLeft, matrix.m00, matrix.m03);
            if (right < viewport.x) drawRight = SnapScreenEdge(drawRight, matrix.m00, matrix.m03);
            if (snapGround)
            {
                if (top > 0) drawTop = SnapScreenEdge(drawTop, matrix.m11, matrix.m13);
                if (bottom < viewport.y) drawBottom = SnapScreenEdge(drawBottom, matrix.m11, matrix.m13);
            }
            if (drawLeft >= drawRight || drawTop >= drawBottom) return;
        }
        var destination = Rect.MinMaxRect(drawLeft, drawTop, drawRight, drawBottom);
        GUI.DrawTextureWithTexCoords(destination, texture, uv, true);
    }

    private static float SnapScreenEdge(float edge, float scale, float offset)
        => (Mathf.Round(edge * scale + offset) - offset) / scale;
}

#if UNITY_EDITOR
internal sealed class MapArtSceneImporter : UnityEditor.AssetPostprocessor
{
    private const string Root = "Assets/Resources/MapArt/";
    private const string SceneFile = "/scene.bytes";

    private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (!Application.isPlaying) return;
        InvalidateScenes(imported);
        InvalidateScenes(deleted);
        InvalidateScenes(moved);
        InvalidateScenes(movedFrom);
    }

    private static void InvalidateScenes(string[] paths)
    {
        foreach (string path in paths)
        {
            if (!path.StartsWith(Root, StringComparison.Ordinal) || !path.EndsWith(SceneFile, StringComparison.Ordinal))
                continue;
            int length = path.Length - Root.Length - SceneFile.Length;
            if (length > 0 && int.TryParse(path.Substring(Root.Length, length), out int mapId))
                MapArtScene.Invalidate(mapId);
        }
    }
}
#endif
