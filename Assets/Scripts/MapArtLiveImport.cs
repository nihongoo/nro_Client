#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

internal sealed class MapArtLiveImport
{
    [Serializable]
    private sealed class Request { public string token; public int mapId; }

    [Serializable]
    private sealed class MapInfo
    {
        public int id, width, height, tileSize, groundY;
        public string name;
        public MapArtCameraCapture.Guide[] guides;
    }

    [Serializable]
    private sealed class Crop { public float x, y, width, height; }

    [Serializable]
    private sealed class Item
    {
        public string asset, name, layer;
        public float x, y, width, height, parallaxX = 100, parallaxY = 100;
        public bool flipX, flipY, repeatX, mirrorRepeatX, hidden;
        public Crop crop;
    }

    [Serializable]
    private sealed class Tile { public int code; public string asset; public Crop crop; }

    [Serializable]
    private sealed class Capture
    {
        public string token, error;
        public MapInfo map;
        public int tileSet, columns, rows;
        public int[] cells, flags, textureLengths;
        public List<Tile> tiles;
        public List<Item> items;
    }

    private static readonly string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library"));
    private static string handled;
    private static float nextCheck;
    private static MapArtLiveImport current;

    private readonly Request request;
    private readonly Dictionary<Texture2D, string> names = new Dictionary<Texture2D, string>();
    private readonly List<Texture2D> textures = new List<Texture2D>();
    private readonly List<Item> background = new List<Item>();
    private Texture2D sky, far, meadow, bamboo;

    private MapArtLiveImport(Request request) { this.request = request; }

    internal static void BeginFrame()
    {
        current = null;
        if (!Application.isPlaying || Char.isLoadingMap || !TileMap.CollisionReady || Time.realtimeSinceStartup < nextCheck) return;
        nextCheck = Time.realtimeSinceStartup + 0.15f;
        string path = Path.Combine(directory, "MapArtImportRequest.json");
        try
        {
            if (!File.Exists(path) || DateTime.UtcNow - File.GetLastWriteTimeUtc(path) > TimeSpan.FromSeconds(20)) return;
            Request request = JsonUtility.FromJson<Request>(File.ReadAllText(path));
            if (request == null || string.IsNullOrEmpty(request.token) || request.token == handled || request.mapId != TileMap.mapID) return;
            current = new MapArtLiveImport(request);
        }
        catch (Exception error) when (error is IOException || error is ArgumentException || error is UnauthorizedAccessException) { }
    }

    internal static void SetV2Textures(Texture2D sky, Texture2D far, Texture2D meadow, Texture2D bamboo)
    {
        if (current == null) return;
        current.sky = sky;
        current.far = far;
        current.meadow = meadow;
        current.bamboo = bamboo;
    }

    internal static void RecordV2Row(Texture2D texture, int phase, int top, int sourceY, int rows,
        bool flipY, float bottom, int zoom, bool repeatX = true)
    {
        if (current == null) return;
        float height = Mathf.Min(rows, bottom - top);
        if (height < zoom) return;
        string layer = texture == current.sky ? "sky" : texture == current.far || texture == current.bamboo ? "far" : "mid";
        float parallax = layer == "sky" ? .78125f : layer == "far" ? 3.125f : texture == current.meadow ? 12.5f : 50f;
        current.background.Add(new Item
        {
            asset = current.TextureName(texture), name = layer == "sky" ? "Trời" : layer == "far" ? "Cảnh xa" : "Trung cảnh", layer = layer,
            x = phase / (float)zoom + GameScr.cmx * parallax / 100f, y = top / (float)zoom,
            width = texture.width / (float)zoom, height = height / zoom, parallaxX = parallax, parallaxY = 0,
            repeatX = repeatX, mirrorRepeatX = repeatX, flipY = flipY,
            crop = new Crop { x = 0, y = flipY ? sourceY + rows - height : sourceY, width = texture.width, height = height }
        });
    }

    internal static void FinishFrame(bool v2)
    {
        MapArtLiveImport session = current;
        current = null;
        if (session == null) return;
        handled = session.request.token;
        try { session.Export(v2); }
        catch (Exception error)
        {
            try { Write(new Capture { token = handled, error = error.Message }, Array.Empty<byte[]>()); }
            catch (Exception writeError) when (writeError is IOException || writeError is UnauthorizedAccessException)
            { Debug.LogWarning("Map Art import: " + writeError.Message); }
        }
    }

    private string TextureName(Texture2D texture)
    {
        if (names.TryGetValue(texture, out string name)) return name;
        name = "asset-" + textures.Count;
        names.Add(texture, name);
        textures.Add(texture);
        return name;
    }

    private void ReadLegacyBackground()
    {
        Image[] layers = GameCanvas.imgBG;
        if (layers == null || GameCanvas.layerSpeed == null) return;
        int cameraY = Mathf.Min(GameScr.cmy, GameCanvas.h);
        for (int i = Mathf.Min(3, layers.Length - 1); i >= 0; i--)
        {
            Image image = layers[i];
            if (image?.texture == null || image.getWidth() < 1 || image.getHeight() < 1) continue;
            int shift = GameCanvas.layerSpeed[i];
            float px = shift > 0 ? 100f / (1 << shift) : 0;
            float py = i > 0 ? 100f / (1 << i) : 0;
            int x = shift > 0 ? -((GameScr.cmx + (GameCanvas.moveX?[i] ?? 0)) >> shift) : 0;
            int y = GameCanvas.yb[i] - (i > 0 ? cameraY >> i : 0);
            background.Add(new Item
            {
                asset = TextureName(image.texture), name = "Nền " + (i + 1), layer = i == 0 ? "mid" : i == 1 ? "far" : "sky",
                x = x + GameScr.cmx * px / 100, y = y + GameScr.cmy * py / 100,
                width = image.getWidth(), height = image.getHeight(), parallaxX = px, parallaxY = py, repeatX = true
            });
        }
    }

    private void ReadProps(List<Item> items)
    {
        MyVector props = TileMap.vCurrItem;
        for (int i = 0; props != null && i < props.size(); i++)
        {
            if (!(props.elementAt(i) is BgItem prop)) continue;
            string imageId = prop.idImage.ToString();
            Image image = (Image)BgItem.imgNew.get(imageId);
            if (prop.layer != 2 && prop.layer != 4 && !prop.isNotBlend())
                image = (Image)BgItem.imgNew.get(imageId + "blend" + prop.layer) ?? image;
            if (image?.texture == null || image.getWidth() <= 1 || image.getHeight() <= 1) continue;
            items.Add(new Item
            {
                asset = TextureName(image.texture), name = "Cảnh vật #" + prop.id,
                layer = prop.layer <= 1 ? "near" : "foreground",
                x = prop.x + prop.dx, y = prop.y + prop.dy, width = image.getWidth(), height = image.getHeight(),
                flipX = prop.trans == mGraphics.TRANS_MIRROR || prop.trans == mGraphics.TRANS_ROT180,
                flipY = prop.trans == mGraphics.TRANS_MIRROR_ROT180 || prop.trans == mGraphics.TRANS_ROT180,
                hidden = prop.layer == 4 || prop.idImage == 96
            });
        }
    }

    private List<Tile> ReadTiles(int[] cells)
    {
        Image[] images = TileMap.imgTile;
        var tiles = new List<Tile>();
        if (images == null || images.Length == 0) return tiles;
        var seen = new HashSet<int>();
        int pixels = TileMap.size * mGraphics.zoomLevel;
        foreach (int cell in cells)
        {
            if (cell <= 0 || !seen.Add(cell)) continue;
            Image image = images.Length == 1 ? images[0] : cell <= images.Length ? images[cell - 1] : null;
            if (image?.texture == null) continue;
            int y = (cell - 1) * pixels;
            if (images.Length == 1 && (image.texture.width < pixels || image.texture.height < y + pixels)) continue;
            tiles.Add(new Tile { code = cell, asset = TextureName(image.texture),
                crop = images.Length == 1 ? new Crop { y = y, width = pixels, height = pixels } : null });
        }
        return tiles;
    }

    private void Export(bool v2)
    {
        int columns = TileMap.tmw, rows = TileMap.tmh, size = TileMap.size;
        int count = checked(columns * rows);
        if (count < 1 || TileMap.maps.Length < count || TileMap.types.Length < count)
            throw new InvalidOperationException("Lưới map chưa sẵn sàng.");

        if (!v2) ReadLegacyBackground();
        var cells = new int[count];
        var flags = new int[count];
        Array.Copy(TileMap.maps, cells, count);
        Array.Copy(TileMap.types, flags, count);
        List<Tile> tiles = ReadTiles(cells);
        ReadProps(background);
        var pngs = new byte[textures.Count][];
        var lengths = new int[textures.Count];
        long total = 0;
        for (int i = 0; i < textures.Count; i++)
        {
            pngs[i] = EncodeTexture(textures[i]);
            lengths[i] = pngs[i].Length;
            total += lengths[i];
            if (total > 64 * 1024 * 1024) throw new InvalidOperationException("Ảnh map vượt giới hạn nhập 64 MiB.");
        }
        Write(new Capture
        {
            token = request.token, map = new MapInfo { id = request.mapId, name = TileMap.mapName,
                width = columns * size, height = rows * size, tileSize = size,
                groundY = Mathf.Clamp(TileMap.GetMapV2TerrainTop(), 0, rows * size), guides = MapArtCameraCapture.ReadGuides() },
            tileSet = TileMap.tileID, columns = columns, rows = rows, cells = cells, flags = flags,
            textureLengths = lengths, tiles = tiles, items = background
        }, pngs);
    }

    private static byte[] EncodeTexture(Texture2D texture)
    {
        RenderTexture previous = RenderTexture.active;
        RenderTexture target = RenderTexture.GetTemporary(texture.width, texture.height, 0, RenderTextureFormat.ARGB32);
        Texture2D copy = null;
        try
        {
            Graphics.Blit(texture, target);
            RenderTexture.active = target;
            copy = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, copy.width, copy.height), 0, 0, false);
            return ImageConversion.EncodeToPNG(copy);
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            if (copy != null) UnityEngine.Object.Destroy(copy);
        }
    }

    private static void Write(Capture capture, byte[][] textures)
    {
        string path = Path.Combine(directory, "MapArtImportResult.bytes");
        string temp = path + ".tmp";
        byte[] metadata = Encoding.UTF8.GetBytes(JsonUtility.ToJson(capture));
        using (var file = new BinaryWriter(File.Create(temp)))
        {
            file.Write(metadata.Length);
            file.Write(metadata);
            foreach (byte[] png in textures) file.Write(png);
        }
        if (File.Exists(path)) File.Replace(temp, path, null);
        else File.Move(temp, path);
    }
}
#endif
