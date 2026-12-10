using System;
using UnityEngine;

public class TileMap
{
    public const int T_EMPTY = 0;

    public const int T_TOP = 2;

    public const int T_LEFT = 4;

    public const int T_RIGHT = 8;

    public const int T_TREE = 16;

    public const int T_WATERFALL = 32;

    public const int T_WATERFLOW = 64;

    public const int T_TOPFALL = 128;

    public const int T_OUTSIDE = 256;

    public const int T_DOWN1PIXEL = 512;

    public const int T_BRIDGE = 1024;

    public const int T_UNDERWATER = 2048;

    public const int T_SOLIDGROUND = 4096;

    public const int T_BOTTOM = 8192;

    public const int T_DIE = 16384;

    public const int T_HEBI = 32768;

    public const int T_BANG = 65536;

    public const int T_JUM8 = 131072;

    public const int T_NT0 = 262144;

    public const int T_NT1 = 524288;

    public const int T_CENTER = 1;

    public static int tmw;

    public static int tmh;

    public static int pxw;

    public static int pxh;

    public static int tileID;

    public static int lastTileID;

    public static int[] maps;

    public static int[] types;

    public static Image[] imgTile;

    public static Image imgTileSmall;

    public static Image imgMiniMap;

    public static Image imgWaterfall;

    public static Image imgTopWaterfall;

    public static Image imgWaterflow;

    public static Image imgWaterlowN;

    public static Image imgWaterlowN2;

    public static Image imgWaterF;

    public static Image imgLeaf;

    public static sbyte size;

    private static int bx;

    private static int dbx;

    private static int fx;

    private static int dfx;

    public static string[] instruction;

    public static int[] iX;

    public static int[] iY;

    public static int[] iW;

    public static int iCount;

    public static bool isMapDouble;

    public static string mapName;

    public static sbyte versionMap;

    public static int mapID;

    public static int lastBgID;

    public static int zoneID;

    public static int bgID;

    public static int bgType;

    public static int lastType;

    public static int typeMap;

    public static sbyte planetID;

    public static sbyte lastPlanetId;

    public static long timeTranMini;

    public static MyVector vGo;

    public static MyVector vItemBg;

    public static MyVector vCurrItem;

    public static string[] mapNames;

    public static sbyte MAP_NORMAL;

    public static Image bong;

    public const int TRAIDAT_DOINUI = 0;

    public const int TRAIDAT_RUNG = 1;

    public const int TRAIDAT_DAORUA = 2;

    public const int TRAIDAT_DADO = 3;

    public const int NAMEK_THUNGLUNG = 5;

    public const int NAMEK_DOINUI = 4;

    public const int NAMEK_RUNG = 6;

    public const int NAMEK_DAO = 7;

    public const int SAYAI_DOINUI = 8;

    public const int SAYAI_RUNG = 9;

    public const int SAYAI_CITY = 10;

    public const int SAYAI_NIGHT = 11;

    public const int KAMISAMA = 12;

    public const int TIME_ROOM = 13;

    public const int HELL = 15;

    public const int BEERUS = 16;

    public const int THE_HELL = 19;

    public static Image[] bgItem;

    public static MyVector vObject;

    public static int[] offlineId;

    public static int[] highterId;

    public static int[] toOfflineId;

    public static int[][] tileType;

    public static int[][][] tileIndex;

    public static int sizeMiniMap;

    public static int gssx;

    public static int gssxe;

    public static int gssy;

    public static int gssye;

    public static int countx;

    public static int county;

    private static int[] colorMini;

    public static int yWater;

    public static void loadBg()
    {
        bong = GameCanvas.loadImage("/mainImage/myTexture2dbong.png");
    }

    public static bool isVoDaiMap()
    {
        if (mapID != 51 && mapID != 103 && mapID != 112 && mapID != 113 && mapID != 129)
        {
            return mapID == 130;
        }
        return true;
    }

    public static bool isTrainingMap()
    {
        if (mapID != 39 && mapID != 40)
        {
            return mapID == 41;
        }
        return true;
    }

    public static bool mapPhuBang()
    {
        if (GameScr.phuban_Info != null)
        {
            return mapID == GameScr.phuban_Info.idmapPaint;
        }
        return false;
    }

    public static BgItem getBIById(int id)
    {
        for (int i = 0; i < vItemBg.size(); i++)
        {
            BgItem bgItem = (BgItem)vItemBg.elementAt(i);
            if (bgItem.id == id)
            {
                return bgItem;
            }
        }
        return null;
    }

    public static bool isOfflineMap()
    {
        for (int i = 0; i < offlineId.Length; i++)
        {
            if (mapID == offlineId[i])
            {
                return true;
            }
        }
        return false;
    }

    public static bool isHighterMap()
    {
        for (int i = 0; i < offlineId.Length; i++)
        {
            if (mapID == highterId[i])
            {
                return true;
            }
        }
        return false;
    }

    public static bool isToOfflineMap()
    {
        for (int i = 0; i < toOfflineId.Length; i++)
        {
            if (mapID == toOfflineId[i])
            {
                return true;
            }
        }
        return false;
    }

    public static void freeTilemap()
    {
        imgTile = null;
        mSystem.gcc();
    }

    public static void loadTileCreatChar()
    {
    }

    public static bool isExistMoreOne(int id)
    {
        if (id == 156 || id == 330 || id == 345 || id == 334)
        {
            return false;
        }
        if (mapID == 54 || mapID == 55 || mapID == 56 || mapID == 57 || mapID == 58 || mapID == 59 || mapID == 103)
        {
            return false;
        }
        int num = 0;
        for (int i = 0; i < vCurrItem.size(); i++)
        {
            if (((BgItem)vCurrItem.elementAt(i)).id == id)
            {
                num++;
            }
        }
        return num > 2;
    }

    public static void loadTileImage()
    {
        if (imgWaterfall == null)
        {
            imgWaterfall = GameCanvas.loadImageRMS("/tWater/wtf.png");
        }
        if (imgTopWaterfall == null)
        {
            imgTopWaterfall = GameCanvas.loadImageRMS("/tWater/twtf.png");
        }
        if (imgWaterflow == null)
        {
            imgWaterflow = GameCanvas.loadImageRMS("/tWater/wts.png");
        }
        if (imgWaterlowN == null)
        {
            imgWaterlowN = GameCanvas.loadImageRMS("/tWater/wtsN.png");
        }
        if (imgWaterlowN2 == null)
        {
            imgWaterlowN2 = GameCanvas.loadImageRMS("/tWater/wtsN2.png");
        }
        mSystem.gcc();
    }

    public static void setTile(int index, int[] mapsArr, int type)
    {
        for (int i = 0; i < mapsArr.Length; i++)
        {
            if (maps[index] == mapsArr[i])
            {
                types[index] |= type;
                break;
            }
        }
    }

    private static int[] collisionTypes;
    internal static bool CollisionReady => collisionTypes != null && collisionTypes == types;

    internal static void BeginCollisionLoad() => collisionTypes = null;

    public static void loadMap(int tileId)
    {
        pxh = tmh * size;
        pxw = tmw * size;
        Res.outz("load tile ID= " + tileID);
        int num = tileId - 1;
        for (int i = 0; i < tmw * tmh; i++)
        {
            for (int j = 0; j < tileType[num].Length; j++)
            {
                setTile(i, tileIndex[num][j], tileType[num][j]);
            }
        }
        collisionTypes = types;
    }

    public static bool isInAirMap()
    {
        if (mapID != 45 && mapID != 46)
        {
            return mapID == 48;
        }
        return true;
    }

    public static bool isDoubleMap()
    {
        if (!isMapDouble && mapID != 45 && mapID != 46 && mapID != 48 && mapID != 51 && mapID != 52 && mapID != 103 && mapID != 112 && mapID != 113 && mapID != 115 && mapID != 117 && mapID != 118 && mapID != 119 && mapID != 120 && mapID != 121 && mapID != 125 && mapID != 129)
        {
            return mapID == 130;
        }
        return true;
    }

    public static void getTile()
    {
        if (Main.typeClient == 3 || Main.typeClient == 5)
        {
            if (mGraphics.zoomLevel == 1)
            {
                imgTile = new Image[1];
                imgTile[0] = GameCanvas.loadImage("/t/" + tileID + ".png");
                return;
            }
            imgTile = new Image[100];
            for (int i = 0; i < imgTile.Length; i++)
            {
                imgTile[i] = GameCanvas.loadImage("/t/" + tileID + "/" + (i + 1) + ".png");
            }
            return;
        }
        if (mGraphics.zoomLevel == 1)
        {
            if (imgTile != null)
            {
                for (int j = 0; j < imgTile.Length; j++)
                {
                    if (imgTile[j] != null)
                    {
                        imgTile[j].texture = null;
                        imgTile[j] = null;
                    }
                }
                mSystem.gcc();
            }
            imgTile = new Image[100];
            string empty = string.Empty;
            for (int k = 0; k < imgTile.Length; k++)
            {
                empty = ((k >= 9) ? ("/t/" + tileID + "/t_" + (k + 1)) : ("/t/" + tileID + "/t_0" + (k + 1)));
                imgTile[k] = GameCanvas.loadImage(empty);
            }
            return;
        }
        Image image = GameCanvas.loadImageRMS("/t/" + tileID + "$1.png");
        if (image != null)
        {
            Rms.DeleteStorage("x" + mGraphics.zoomLevel + "t" + tileID);
            imgTile = new Image[100];
            for (int l = 0; l < imgTile.Length; l++)
            {
                imgTile[l] = GameCanvas.loadImageRMS("/t/" + tileID + "$" + (l + 1) + ".png");
            }
        }
        else
        {
            image = GameCanvas.loadImageRMS("/t/" + tileID + ".png");
            if (image != null)
            {
                Rms.DeleteStorage("$");
                imgTile = new Image[1];
                imgTile[0] = image;
            }
        }
    }

    public static void paintTile(mGraphics g, int frame, int indexX, int indexY)
    {
        if (imgTile != null)
        {
            if (imgTile.Length == 1)
            {
                g.drawRegion(imgTile[0], 0, frame * size, size, size, 0, indexX * size, indexY * size, 0);
            }
            else
            {
                g.drawImage(imgTile[frame], indexX * size, indexY * size, 0);
            }
        }
    }

    public static void paintTile(mGraphics g, int frame, int x, int y, int w, int h)
    {
        if (imgTile != null)
        {
            if (imgTile.Length == 1)
            {
                g.drawRegion(imgTile[0], 0, frame * w, w, w, 0, x, y, 0);
            }
            else
            {
                g.drawImage(imgTile[frame], x, y, 0);
            }
        }
    }

    public static void paintTilemapLOW(mGraphics g)
    {
        for (int i = GameScr.gssx; i < GameScr.gssxe; i++)
        {
            for (int j = GameScr.gssy; j < GameScr.gssye; j++)
            {
                int num = maps[j * tmw + i] - 1;
                if (num != -1)
                {
                    paintTile(g, num, i, j);
                }
                if ((tileTypeAt(i, j) & 0x20) == 32)
                {
                    g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
                }
                else if ((tileTypeAt(i, j) & 0x40) == 64)
                {
                    if ((tileTypeAt(i, j - 1) & 0x20) == 32)
                    {
                        g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
                    }
                    else if ((tileTypeAt(i, j - 1) & 0x1000) == 4096)
                    {
                        paintTile(g, 21, i, j);
                    }
                    Image arg = ((tileID == 5) ? imgWaterlowN : ((tileID != 8) ? imgWaterflow : imgWaterlowN2));
                    g.drawRegion(arg, 0, (GameCanvas.gameTick % 8 >> 2) * 24, 24, 24, 0, i * size, j * size, 0);
                }
                if ((tileTypeAt(i, j) & 0x800) == 2048)
                {
                    if ((tileTypeAt(i, j - 1) & 0x20) == 32)
                    {
                        g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 4), 24, 24, 0, i * size, j * size, 0);
                    }
                    else if ((tileTypeAt(i, j - 1) & 0x1000) == 4096)
                    {
                        paintTile(g, 21, i, j);
                    }
                    paintTile(g, maps[j * tmw + i] - 1, i, j);
                }
            }
        }
    }

    internal static void PaintGroundItemAuras(mGraphics g)
    {
        if (!GraphicsSettings.ShouldPaintSecondaryBackground)
        {
            return;
        }
        for (int i = 0; i < GameScr.vItemMap.size(); i++)
        {
            ((ItemMap)GameScr.vItemMap.elementAt(i)).paintAuraItemEff(g);
        }
    }

    internal static void PaintMapArtWaterfalls(Vector2 viewport, float offsetX, float offsetY, RectInt? drawTiles = null)
    {
        if (Char.isLoadingMap || !GraphicsSettings.ShouldPaintSecondaryBackground)
        {
            return;
        }
        Texture2D bodyTex = imgWaterfall?.texture;
        Texture2D topTex = imgTopWaterfall?.texture;
        if (bodyTex == null && topTex == null)
        {
            return;
        }
        RectInt visible = GetMapTileBounds(drawTiles);
        Color previous = GUI.color;
        GUI.color = Color.white;
        try
        {
            Rect bodySource = default;
            if (bodyTex != null)
            {
                int frames = Mathf.Max(1, Mathf.RoundToInt(bodyTex.height / (float)Mathf.Max(1, bodyTex.width)));
                int frame = (GameCanvas.gameTick % (frames * 2)) >> 1;
                float fh = 1f / frames;
                bodySource = new Rect(0f, 1f - (frame + 1) * fh, 1f, fh);
            }
            Rect topSource = default;
            if (topTex != null)
            {
                int frames = Mathf.Max(1, Mathf.RoundToInt(topTex.height / (float)Mathf.Max(1, topTex.width)));
                int frame = (GameCanvas.gameTick % (frames * 2)) >> 1;
                float fh = 1f / frames;
                topSource = new Rect(0f, 1f - (frame + 1) * fh, 1f, fh);
            }
            for (int j = visible.xMin; j < visible.xMax; j++)
            {
                if (j <= 0 || j >= tmw - 1)
                {
                    continue;
                }
                for (int k = visible.yMin; k < visible.yMax; k++)
                {
                    int type = tileTypeAt(j, k);
                    if ((type & 0x100) == 256)
                    {
                        continue;
                    }
                    if ((type & 0x20) == 32)
                    {
                        if (bodyTex != null)
                        {
                            MapArtScene.DrawGroundRegion(bodyTex, viewport, bodySource,
                                j * size - GameScr.cmx + offsetX, k * size - GameScr.cmy + offsetY, size, size);
                        }
                    }
                    else if ((type & 0x80) == 128)
                    {
                        if (topTex != null)
                        {
                            MapArtScene.DrawGroundRegion(topTex, viewport, topSource,
                                j * size - GameScr.cmx + offsetX, k * size - GameScr.cmy + offsetY, size, size);
                        }
                    }
                }
            }
        }
        finally
        {
            GUI.color = previous;
        }
    }

    public static void paintTilemap(mGraphics g, RectInt? drawTiles = null)
    {
        if (Char.isLoadingMap)
        {
            return;
        }
        GameScr.gI().paintBgItem(g, 1);
        PaintGroundItemAuras(g);
        RectInt visible = GetMapTileBounds(drawTiles);
        for (int j = visible.xMin; j < visible.xMax; j++)
        {
            for (int k = visible.yMin; k < visible.yMax; k++)
            {
                if (j == 0 || j == tmw - 1)
                {
                    continue;
                }
                int num = maps[k * tmw + j] - 1;
                if ((tileTypeAt(j, k) & 0x100) == 256)
                {
                    continue;
                }
                if ((tileTypeAt(j, k) & 0x20) == 32)
                {
                    g.drawRegion(imgWaterfall, 0, 24 * (GameCanvas.gameTick % 8 >> 1), 24, 24, 0, j * size, k * size, 0);
                }
                else if ((tileTypeAt(j, k) & 0x80) == 128)
                {
                    g.drawRegion(imgTopWaterfall, 0, 24 * (GameCanvas.gameTick % 8 >> 1), 24, 24, 0, j * size, k * size, 0);
                }
                else
                {
                    if (tileID == 13 && num != -1)
                    {
                        continue;
                    }
                    if (tileID == 2 && (tileTypeAt(j, k) & 0x200) == 512 && num != -1)
                    {
                        paintTile(g, num, j * size, k * size, 24, 1);
                        paintTile(g, num, j * size, k * size + 1, 24, 24);
                    }
                    if ((tileTypeAt(j, k) & 0x10) == 16)
                    {
                        bx = j * size - GameScr.cmx;
                        dbx = bx - GameScr.gW2;
                        dfx = (size - 2) * dbx / size;
                        fx = dfx + GameScr.gW2;
                        paintTile(g, num, fx + GameScr.cmx, k * size, 24, 24);
                    }
                    else if ((tileTypeAt(j, k) & 0x200) == 512)
                    {
                        if (num != -1)
                        {
                            paintTile(g, num, j * size, k * size, 24, 1);
                            paintTile(g, num, j * size, k * size + 1, 24, 24);
                        }
                    }
                    else if (num != -1)
                    {
                        paintTile(g, num, j, k);
                    }
                }
            }
        }
        // The V2 margin pass draws the visible edge columns and their repeats together.
        if (drawTiles.HasValue) return;
        if (GameScr.cmx < 24)
        {
            for (int l = visible.yMin; l < visible.yMax; l++)
            {
                int num2 = maps[l * tmw + 1] - 1;
                if (num2 != -1)
                {
                    paintTile(g, num2, 0, l);
                }
            }
        }
        if (GameScr.cmx <= GameScr.cmxLim)
        {
            return;
        }
        int num3 = tmw - 2;
        for (int m = visible.yMin; m < visible.yMax; m++)
        {
            int num4 = maps[m * tmw + num3] - 1;
            if (num4 != -1)
            {
                paintTile(g, num4, num3 + 1, m);
            }
        }
    }

    internal static RectInt GetViewportTileBounds(mGraphics g, Vector2 viewport)
    {
        int x = -g.getTranslateX();
        int y = mGraphics.addYWhenOpenKeyBoard - g.getTranslateY();
        int left = Mathf.FloorToInt(x / (float)size);
        int top = Mathf.FloorToInt(y / (float)size);
        int right = Mathf.CeilToInt((x + viewport.x) / size);
        int bottom = Mathf.CeilToInt((y + viewport.y) / size);
        return new RectInt(left, top, right - left, bottom - top);
    }

    private static RectInt GetMapTileBounds(RectInt? drawTiles)
    {
        if (!drawTiles.HasValue)
            return new RectInt(GameScr.gssx, GameScr.gssy, GameScr.gssxe - GameScr.gssx, GameScr.gssye - GameScr.gssy);
        RectInt bounds = drawTiles.Value;
        int left = Mathf.Clamp(bounds.xMin - 1, 0, tmw);
        int top = Mathf.Clamp(bounds.yMin - 1, 0, tmh);
        int right = Mathf.Clamp(bounds.xMax + 1, left, tmw);
        int bottom = Mathf.Clamp(bounds.yMax + 1, top, tmh);
        return new RectInt(left, top, right - left, bottom - top);
    }

    internal static void PaintMapV2Terrain(mGraphics g, RectInt visible, bool includeEdgeColumns)
    {
        if (tmw < 3 || tmh < 2 || maps == null || maps.Length < tmw * tmh) return;
        // The outside marker can be transparent. Use a body tile for the deep ground instead.
        int deepTile = (tileID == 4 ? 17 : 22) - 1;
        int deepStart = includeEdgeColumns ? tmh - 1 : tmh;
        for (int y = Mathf.Max(deepStart, visible.yMin); y < visible.yMax; y++)
            for (int x = visible.xMin; x < visible.xMax; x++)
                paintTile(g, deepTile, x, y);

        int leftEnd = Mathf.Min(visible.xMax, includeEdgeColumns ? 1 : 0);
        int rightStart = Mathf.Max(visible.xMin, includeEdgeColumns ? tmw - 1 : tmw);
        if (visible.xMin < leftEnd)
            PaintMapV2Edge(g, visible, visible.xMin, leftEnd, FindMapV2EdgeColumn(false));
        if (rightStart < visible.xMax)
            PaintMapV2Edge(g, visible, rightStart, visible.xMax, FindMapV2EdgeColumn(true));
    }

    internal static int GetMapV2TerrainTop()
    {
        if (tmw < 3 || tmh < 2 || maps == null || maps.Length < tmw * tmh) return pxh;
        int column = FindMapV2EdgeColumn(false);
        for (int row = 0; row < tmh - 1; row++)
            if (IsMapV2TerrainTile(maps[row * tmw + column])) return row * size;
        return pxh;
    }

    private static int FindMapV2EdgeColumn(bool right)
    {
        for (int distance = 1; distance < tmw - 1; distance++)
        {
            int column = right ? tmw - 1 - distance : distance;
            for (int row = 0; row < tmh - 1; row++)
                if (IsMapV2TerrainTile(maps[row * tmw + column])) return column;
        }
        return right ? tmw - 2 : 1;
    }

    private static bool IsMapV2TerrainTile(int tile)
        => tile > 0 && tile != (tileID == 4 ? 19 : 39);

    private static void PaintMapV2Edge(mGraphics g, RectInt visible, int left, int right, int sourceColumn)
    {
        // Preserve holes below terrain in this column so the scenery remains visible through them.
        for (int y = Mathf.Max(0, visible.yMin); y < Mathf.Min(tmh - 1, visible.yMax); y++)
        {
            int tile = maps[y * tmw + sourceColumn];
            if (!IsMapV2TerrainTile(tile)) continue;
            for (int x = left; x < right; x++)
                paintTile(g, tile - 1, x, y);
        }
    }

    public static bool isWaterEff()
    {
        if (mapID != 54 && mapID != 55 && mapID != 56 && mapID != 57 && mapID != 138)
        {
            return mapID != 167;
        }
        return false;
    }

    public static void paintOutTilemap(mGraphics g, RectInt? drawTiles = null, bool extendWaterToEdges = false)
    {
        if (!GraphicsSettings.ShouldPaintSecondaryBackground)
        {
            return;
        }
        int num = 0;
        RectInt visible = GetMapTileBounds(drawTiles);
        for (int i = visible.xMin; i < visible.xMax; i++)
        {
            for (int j = visible.yMin; j < visible.yMax; j++)
            {
                num++;
                int waterColumn = extendWaterToEdges && tmw > 2 ? Mathf.Clamp(i, 1, tmw - 2) : i;
                if ((tileTypeAt(waterColumn, j) & 0x40) != 64)
                {
                    continue;
                }
                Image arg = ((tileID == 5) ? imgWaterlowN : ((tileID != 8) ? imgWaterflow : imgWaterlowN2));
                if (!isWaterEff())
                {
                    g.drawRegion(arg, 0, 0, 24, 24, 0, i * size, j * size - 1, 0);
                    g.drawRegion(arg, 0, 0, 24, 24, 0, i * size, j * size - 3, 0);
                }
                g.drawRegion(arg, 0, (GameCanvas.gameTick % 8 >> 2) * 24, 24, 24, 0, i * size, j * size - 12, 0);
                if (yWater == 0 && isWaterEff())
                {
                    yWater = j * size - 12;
                    int color = 16777215;
                    if (GameCanvas.typeBg == 2)
                    {
                        color = 10871287;
                    }
                    else if (GameCanvas.typeBg == 4)
                    {
                        color = 8111470;
                    }
                    else if (GameCanvas.typeBg == 7)
                    {
                        color = 5693125;
                    }
                    else if (GameCanvas.typeBg == 19)
                    {
                        color = 16711680;
                    }
                    BackgroudEffect.addWater(color, yWater + 15);
                }
            }
        }
        BackgroudEffect.paintWaterAll(g);
    }

    public static void loadMapFromResource(int mapID)
    {
        DataInputStream dataInputStream = MyStream.readFile("/mymap/" + mapID);
        tmw = (ushort)dataInputStream.read();
        tmh = (ushort)dataInputStream.read();
        maps = new int[dataInputStream.available()];
        for (int i = 0; i < tmw * tmh; i++)
        {
            maps[i] = (ushort)dataInputStream.read();
        }
        types = new int[maps.Length];
    }

    public static int tileAt(int x, int y)
    {
        try
        {
            return maps[y * tmw + x];
        }
        catch (Exception)
        {
            return 1000;
        }
    }

    public static MovePoint getSafeBossApproachPoint(int x, int y, int previousY)
    {
        if (types == null || tmw <= 0 || tmh <= 0 || types.Length < tmw * tmh)
        {
            return new MovePoint(x, y);
        }
        int width = tmw * size;
        int height = tmh * size;
        int margin = System.Math.Min(size, (width - 1) / 2);
        x = System.Math.Max(margin, System.Math.Min(x, width - margin - 1));
        y = System.Math.Max(0, System.Math.Min(y, height - size));
        int column = x / size;
        int row = y / size;
        // The tiles under a floor can contain visible dirt without the floor flag.
        if (maps != null && maps.Length >= tmw * tmh)
        {
            int surfaceRow = -1;
            for (int i = row; i >= 0 && maps[i * tmw + column] != 0; i--)
            {
                if ((types[i * tmw + column] & 2) != 0) surfaceRow = i;
            }
            if (surfaceRow >= 0)
            {
                y = surfaceRow * size;
                row = surfaceRow;
            }
        }
        if ((types[row * tmw + column] & 2) != 0)
        {
            while (row > 0 && (types[(row - 1) * tmw + column] & 2) != 0) row--;
            y = row * size;
        }
        int startRow = System.Math.Max(0, System.Math.Min(previousY, y) / size);
        for (int i = startRow; i <= y / size; i++)
        {
            if ((types[i * tmw + column] & 2) != 0)
            {
                y = System.Math.Min(y, i * size);
                break;
            }
        }
        return new MovePoint(x, y);
    }

    internal static bool IsClearMapEntry(int x, int y)
    {
        if (x < 0 || x >= pxw || y < 0 || y >= pxh || size <= 0 || types == null
            || types.Length < tmw * tmh) return false;
        const int blocked = T_OUTSIDE | T_SOLIDGROUND | T_DIE;
        const int walls = T_LEFT | T_RIGHT;
        int flags = tileTypeAtPixel(x, y);
        return (flags & blocked) == 0 && (flags & walls) != walls;
    }

    internal static bool IsMapEntryGround(int x, int y)
        => IsClearMapEntry(x, y) && y % size == 0 && tileTypeAt(x, y, T_TOP);

    internal static MovePoint ResolveMapEntry(int x, int y, int halfBody, int bodyHeight, bool landOnFloor = true)
    {
        if (size <= 0 || tmw <= 0 || tmh <= 0 || types == null || types.Length < tmw * tmh
            || maps == null || maps.Length < tmw * tmh) return new MovePoint(x, y);

        bool clear = CanStandAtMapEntry(x, y, halfBody, bodyHeight);
        if (clear && IsMapEntryGround(x, y)) return new MovePoint(x, y);
        if (clear && !IsBuriedMapEntry(x, y)) {
            int floor = y / size * size;
            if (IsMapEntryGround(x, floor) && CanStandAtMapEntry(x, floor, halfBody, bodyHeight))
                return new MovePoint(x, floor);
            if (landOnFloor) {
                for (floor += size; floor < pxh; floor += size) {
                    if (!CanStandAtMapEntry(x, floor, halfBody, bodyHeight)) break;
                    if (IsMapEntryGround(x, floor)) return new MovePoint(x, floor);
                }
            }
            return new MovePoint(x, y);
        }

        int bestScore = int.MaxValue;
        MovePoint best = null;
        for (int row = 1; row < tmh; row++) {
            int floor = row * size;
            for (int column = 0; column < tmw; column++) {
                int startX = column * size;
                int candidateX = System.Math.Max(startX, System.Math.Min(x, startX + size - 1));
                if (!IsMapEntryGround(candidateX, floor)) continue;
                if (!CanStandAtMapEntry(candidateX, floor, halfBody, bodyHeight)) {
                    candidateX = startX + size / 2;
                    if (!CanStandAtMapEntry(candidateX, floor, halfBody, bodyHeight)) continue;
                }
                int score = System.Math.Abs(candidateX - x) + System.Math.Abs(floor - y);
                if (score >= bestScore) continue;
                bestScore = score;
                best = new MovePoint(candidateX, floor);
            }
        }
        return best ?? new MovePoint(x, y);
    }

    private static bool CanStandAtMapEntry(int x, int y, int halfBody, int bodyHeight)
    {
        if (!IsClearMapEntry(x, y) || x - halfBody < 0 || x + halfBody >= pxw || y < bodyHeight) return false;
        for (int row = (y - bodyHeight) / size; row <= (y - 1) / size; row++)
            for (int column = (x - halfBody) / size; column <= (x + halfBody) / size; column++)
                if (!IsClearMapEntry(column * size, row * size)) return false;
        return true;
    }

    private static bool IsBuriedMapEntry(int x, int y)
    {
        int column = x / size;
        for (int row = y / size; row >= 0 && maps[row * tmw + column] != 0; row--)
            if ((types[row * tmw + column] & T_TOP) != 0) return true;
        return false;
    }

    public static int tileTypeAt(int x, int y)
    {
        try
        {
            return types[y * tmw + x];
        }
        catch (Exception)
        {
            return 1000;
        }
    }

    public static int tileTypeAtPixel(int px, int py)
    {
        try
        {
            return types[py / size * tmw + px / size];
        }
        catch (Exception)
        {
            return 1000;
        }
    }

    public static bool tileTypeAt(int px, int py, int t)
    {
        try
        {
            return (types[py / size * tmw + px / size] & t) == t;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static void setTileTypeAtPixel(int px, int py, int t)
    {
        types[py / size * tmw + px / size] |= t;
    }

    public static void setTileTypeAt(int x, int y, int t)
    {
        types[y * tmw + x] = t;
    }

    public static void killTileTypeAt(int px, int py, int t)
    {
        types[py / size * tmw + px / size] &= ~t;
    }

    public static int tileYofPixel(int py)
    {
        return py / size * size;
    }

    public static int tileXofPixel(int px)
    {
        return px / size * size;
    }

    public static int GetMapEndX()
    {
        return pxw;
    }

    public static int GetMapEndY()
    {
        return pxh;
    }

    public static void loadMainTile()
    {
        if (lastTileID != tileID)
        {
            getTile();
            lastTileID = tileID;
        }
    }

    static TileMap()
    {
        lastTileID = -1;
        size = 24;
        isMapDouble = false;
        mapName = string.Empty;
        versionMap = 1;
        lastBgID = -1;
        lastType = -1;
        lastPlanetId = -1;
        vGo = new MyVector();
        vItemBg = new MyVector();
        vCurrItem = new MyVector();
        MAP_NORMAL = 0;
        bgItem = new Image[8];
        vObject = new MyVector();
        offlineId = new int[6] { 21, 22, 23, 39, 40, 41 };
        highterId = new int[6] { 21, 22, 23, 24, 25, 26 };
        toOfflineId = new int[3] { 0, 7, 14 };
        sizeMiniMap = 2;
        colorMini = new int[2] { 5257738, 8807192 };
        yWater = 0;
    }

    public static void paintTilemapLuoi(mGraphics g, RectInt? drawTiles = null)
    {
        if (Char.isLoadingMap)
            return;

        g.setColor(16711680);
        GameScr.gI().paintBgItem(g, 1);
        PaintGroundItemAuras(g);

        RectInt visible = GetMapTileBounds(drawTiles);
        for (int j = visible.xMin; j < visible.xMax; j++)
        {
            for (int k = visible.yMin; k < visible.yMax; k++)
            {
                int tileIndex = k * tmw + j;
                int px = j * 24;
                int py = k * 24;

                if (maps[tileIndex] != 0 &&
                    (
                        (!tileTypeAt(px, (k + 1) * 24, 2) &&
                         !tileTypeAt(px, (k + 2) * 24, 2) &&
                         !tileTypeAt(px, py, 2)) ||
                        tileTypeAt(px, py, 2)
                    ))
                {
                    // Vẽ lưới như cũ
                    if (j > 0)
                    {
                        g.drawRect(px, py + 8, 24, 24); // khung lưới (giữ nguyên)
                    }
                    else
                    {
                        g.fillRect(px, k * 8, 24, 24); // riêng cột 0
                    }

                    // Vẽ "1" chỉ cho bề mặt đứng
                    bool isSolid = tileTypeAt(px, py, 2);
                    bool isSurface = isSolid &&
                        (!tileTypeAt(px, py - 24, 2) ||  // trên là không khí
                         !tileTypeAt(px - 24, py, 2) || // trái là không khí
                         !tileTypeAt(px + 24, py, 2));  // phải là không khí

                    if (isSurface)
                    {
                        g.setColor(0xffffff); // màu trắng
                        mFont.tahoma_7b_white.drawString(g, "1", px + 8, py + 10, 0);
                    }
                }
            }
        }

        // Rìa trái
        if (drawTiles.HasValue ? visible.xMin == 0 : GameScr.cmx < 24)
        {
            for (int l = visible.yMin; l < visible.yMax; l++)
            {
                int px = 0;
                int py = l * 24;
                bool isSolid = tileTypeAt(px, py, 2);
                bool isSurface = isSolid &&
                    (!tileTypeAt(px, py - 24, 2) ||  // trên là không khí
                     !tileTypeAt(px + 24, py, 2));   // phải là không khí
                if (isSurface)
                {
                    g.setColor(0xffffff);
                    mFont.tahoma_7b_white.drawString(g, "1", px + 8, py + 10, 0);
                }
                int num = maps[l * tmw + 1] - 1;
                if (num != -1)
                {
                    paintTile(g, num, 0, l);
                }
            }
        }

        // Rìa phải
        if (drawTiles.HasValue ? visible.xMax == tmw : GameScr.cmx > GameScr.cmxLim)
        {
            int num2 = tmw - 2;
            for (int m = visible.yMin; m < visible.yMax; m++)
            {
                int px = (num2 + 1) * 24;
                int py = m * 24;
                bool isSolid = tileTypeAt(px, py, 2);
                bool isSurface = isSolid &&
                    (!tileTypeAt(px, py - 24, 2) ||  // trên là không khí
                     !tileTypeAt(px - 24, py, 2));   // trái là không khí
                if (isSurface)
                {
                    g.setColor(0xffffff);
                    mFont.tahoma_7b_white.drawString(g, "1", px + 8, py + 10, 0);
                }
                int num3 = maps[m * tmw + num2] - 1;
                if (num3 != -1)
                {
                    paintTile(g, num3, num2 + 1, m);
                }
            }
        }
    }
}
