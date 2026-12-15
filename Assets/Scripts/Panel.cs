using Assets.src.g;
using Hud;
using Mod.CuongLe;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public partial class Panel : IActionListener, IChatable
{
    public class PlayerChat
    {
        public string name;

        public int charID;

        public bool isNewMessage;

        public List<InfoItem> chats = new List<InfoItem>();

        public PlayerChat(string name, int charId)
        {
            this.name = name;
            charID = charId;
            isNewMessage = true;
        }
    }

    public bool isShow;

    public int X;

    public int Y;

    public int W;

    public int H;

    public int ITEM_HEIGHT;

    public int TAB_W;

    public int TAB_W_NEW;

    public int cmtoY;

    public int cmy;

    public int cmdy;

    public int cmvy;

    public int cmyLim;

    public int xc;

    public int[] cmyLast;

    public int cmtoX;

    public int cmx;

    public int cmxLim;

    public int cmxMap;

    public int cmyMap;

    public int cmxMapLim;

    public int cmyMapLim;

    public int cmyQuest;

    public static Image imgBantay;

    public static Image imgX;

    private Texture2D planetMapImage;

    public TabClanIcon tabIcon;

    public MyVector vItemCombine = new MyVector();

    public int moneyGD;

    public int friendMoneyGD;

    public bool isLock;

    public bool isFriendLock;

    public bool isAccept;

    public bool isFriendAccep;

    public string topName;

    public ChatTextField chatTField;

    public static string specialInfo;

    public static short spearcialImage;

    public static Image imgStar;

    public static Image imgMaxStar;

    public static Image imgStar8;


    public static Image imgStarCuongHoa;

    public static Image imgNew;

    public static Image imgXu;

    public static Image imgTicket;

    public static Image imgLuong;

    public static Image imgLuongKhoa;

    private static Image imgUp;

    private static Image imgDown;

    private int mapStartScrollX;

    private int mapStartScrollY;

    private int selectedMapId = -1;
    private bool mapActionPressed;

    private Command left = new Command(mResources.SELECT, 0);

    public int type;

    public int currentTabIndex;

    public int startTabPos;

    public int[] lastTabIndex;

    public string[][] currentTabName;

    private int[] currClanOption;




    public string[][] mainTabName;

    public string[] mapNames;

    public string[] planetNames;

    public static string[] strTool;

    public static string[] strAccount;

    public static string[] strAuto;

    public static int graphics;

    public string[][] shopTabName;

    public int[] maxPageShop;

    public int[] currPageShop;

    private static string[][] boxTabName;

    private static string[][] boxCombine;

    private static string[][] boxZone;

    private static string[][] boxMap;

    private static string[][] boxGD;


    public string[][][] tabName = new string[27][][]
    {
        null,
        null,
        boxTabName,
        boxZone,
        boxMap,
        null,
        null,
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        boxCombine,
        boxGD,
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        Array.Empty<string[]>(),
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } },
        new string[1][] { new string[1] { string.Empty } }
    };

    private static sbyte BOX_BAG;

    private static sbyte BAG_BOX;

    private static sbyte BOX_BODY;

    private static sbyte BODY_BOX;

    private static sbyte BAG_BODY;

    private static sbyte BODY_BAG;

    private static sbyte BAG_PET;

    private static sbyte PET_BAG;

    public int hasUse;


    public int currentListLength;

    private int[] lastSelect;

    public Item currItem;

    public Clan currClan;

    public ClanMessage currMess;

    public Member currMem;

    public Clan[] clans;

    public MyVector member;

    public MyVector myMember;

    public MyVector logChat = new MyVector();

    public MyVector vPlayerMenu = new MyVector();

    public MyVector vFriend = new MyVector();

    public MyVector vMyGD = new MyVector();

    public MyVector vFriendGD = new MyVector();

    public MyVector vTop = new MyVector();

    public MyVector vEnemy = new MyVector();

    public MyVector vFlag = new MyVector();

    public MyVector vPlayerMenu_id = new MyVector();

    public Command cmdClose;

    public static bool CanNapTien;

    public static int WIDTH_PANEL;

    private int position;

    public string playerChat;

    public Dictionary<string, PlayerChat> chats = new Dictionary<string, PlayerChat>();

    public Char charMenu;

    private bool isThachDau;

    public int typeShop = -1;

    public int xScroll;

    public int yScroll;

    public int wScroll;

    public int hScroll;

    public ChatPopup cp;

    public int idIcon;

    public int[] partID;

    private int timeShow;

    public bool isBoxClan;

    public int w;

    private int pa;

    public int selected;

    private int cSelected;

    private int newSelected;

    private bool isClanOption;

    public bool isSearchClan;

    public bool isMessage;

    public bool isViewMember;

    public const int TYPE_MAIN = 0;

    public const int TYPE_SHOP = 1;

    public const int TYPE_BOX = 2;

    public const int TYPE_ZONE = 3;

    public const int TYPE_MAP = 4;

    public const int TYPE_CLANS = 5;

    public const int TYPE_INFOMATION = 6;

    public const int TYPE_BODY = 7;

    public const int TYPE_MESS = 8;

    public const int TYPE_ARCHIVEMENT = 9;

    public const int PLAYER_MENU = 10;

    public const int TYPE_FRIEND = 11;

    public const int TYPE_COMBINE = 12;

    public const int TYPE_GIAODICH = 13;

    public const int TYPE_MAPTRANS = 14;

    public const int TYPE_TOP = 15;

    public const int TYPE_ENEMY = 16;

    public const int TYPE_KIGUI = 17;

    public const int TYPE_FLAG = 18;

    public const int TYPE_ACCOUNT = 20;

    public const int TYPE_PET_MAIN = 21;

    public const int TYPE_AUTO = 22;

    public const int TYPE_GAMEINFO = 23;

    public const int TYPE_GAMEINFOSUB = 24;

    public const int TYPE_SPEACIALSKILL = 25;

    private int pointerDownTime;

    private int pointerDownFirstX;

    private int[] pointerDownLastX = new int[3];

    private bool pointerIsDowning;

    private bool isDownWhenRunning;

    private int dragAnchorY, dragAnchorScroll;

    private bool wantUpdateList;

    private int waitToPerform;

    private int cmRun;

    private int keyTouchLock = -1;

    private int keyToundGD = -1;

    private int keyTouchCombine = -1;

    private int keyTouchMapButton = -1;

    public int indexMouse = -1;

    private bool justRelease;

    private int keyTouchTab = -1;

    private int nTableItem;

    public string[][] clansOption = new string[2][]
    {
        mResources.findClan,
        mResources.createClan
    };

    public string clanInfo = string.Empty;

    public string clanReport = string.Empty;

    private bool isHaveClan;

    private Scroll scroll;

    private int cmvx;

    private int cmdx;

    private bool isSelectPlayerMenu;


    private static string log;

    private int tt;



    private int[] zoneColor = new int[3] { 43520, 14743570, 14155776 };

    public string[] combineInfo;

    public string[] combineTopInfo;

    public static int[] color1;

    public static int[] color2;





    private bool isUp;

    private int compare;

    public static string strWantToBuy;

    public int xstart;

    public int ystart;

    public int popupW = 140;

    public int popupH = 160;

    public int cmySK;

    public int cmtoYSK;

    public int cmdySK;

    public int cmvySK;

    public int cmyLimSK;

    public int popupY;

    public int popupX;

    public int isborderIndex;

    public int isselectedRow;

    public int indexSize = 28;

    public int indexTitle;

    public int indexSelect;

    public int indexRow = -1;

    public int indexRowMax;

    public int indexMenu;

    public int columns = 6;

    public int rows;

    public int inforX;

    public int inforY;

    public int inforW;

    public int inforH;

    private int yPaint;

    // Vertices follow the 500 x 640 Kaio artwork. The same contour drives drawing and touch.
    private sealed class MapOutline
    {
        private readonly Vector2[] vertices;
        private readonly Rect bounds;
        private Texture2D stroke;

        public MapOutline(params int[] coordinates)
        {
            vertices = new Vector2[coordinates.Length / 2];
            Vector2 min = Vector2.positiveInfinity, max = Vector2.negativeInfinity;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector2 v = new Vector2(coordinates[i * 2], coordinates[i * 2 + 1]);
                vertices[i] = v;
                min = Vector2.Min(min, v);
                max = Vector2.Max(max, v);
            }
            bounds = Rect.MinMaxRect(min.x - 4, min.y - 4, max.x + 4, max.y + 4);
        }

        public bool Contains(Vector2 p)
        {
            if (!bounds.Contains(p)) return false;
            bool inside = false;
            Vector2 a = vertices[vertices.Length - 1];
            foreach (Vector2 b in vertices)
            {
                if ((a.y > p.y) != (b.y > p.y) && p.x < a.x + (b.x - a.x) * (p.y - a.y) / (b.y - a.y))
                    inside = !inside;
                a = b;
            }
            return inside;
        }

        private Texture2D BuildStroke()
        {
            int w = (int)bounds.width, h = (int)bounds.height;
            var pixels = new Color32[w * h];
            Vector2 a = vertices[vertices.Length - 1] - bounds.position;
            foreach (Vector2 vertex in vertices)
            {
                Vector2 b = vertex - bounds.position;
                // Stamp round strokes at half-pixel intervals, once per contour.
                int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) * 2));
                for (int i = 0; i < steps; i++)
                {
                    Vector2 p = Vector2.Lerp(a, b, (float)i / steps);
                    for (int y = (int)p.y - 3; y <= (int)p.y + 3; y++)
                    for (int x = (int)p.x - 3; x <= (int)p.x + 3; x++)
                    {
                        int index = (h - 1 - y) * w + x;
                        float distance = Vector2.Distance(p, new Vector2(x + 0.5f, y + 0.5f));
                        byte alpha = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(1.3f - distance));
                        if (alpha > pixels[index].a) pixels[index] = new Color32(255, 236, 147, alpha);
                    }
                }
                a = b;
            }
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        public void Draw(Rect artwork)
        {
            if (stroke == null) stroke = BuildStroke();
            float scale = artwork.width / 500f;
            GUI.DrawTexture(new Rect(artwork.position + bounds.position * scale, bounds.size * scale),
                stroke);
        }
    }

    private static readonly Dictionary<int, MapOutline> kaioOutlines = new Dictionary<int, MapOutline>
    {
        { 45, new MapOutline(
            330,163, 312,158, 290,147, 272,132, 266,124, 266,118, 281,111, 281,85, 277,81, 279,77,
            285,77, 288,81, 284,85, 284,111, 289,109, 290,96, 295,86, 324,86, 326,73, 336,58,
            346,73, 348,86, 377,86, 382,96, 383,109, 388,111, 388,85, 384,81, 387,77, 392,77,
            395,81, 391,85, 391,111, 406,119, 401,130, 375,151, 341,163) },
        { 46, new MapOutline(
            333,363, 312,358, 286,346, 272,336, 253,314, 256,304, 253,303, 253,298, 267,292, 278,290,
            277,282, 260,278, 253,273, 259,261, 272,248, 286,238, 304,229, 330,221, 342,221, 368,229,
            386,238, 400,248, 413,261, 419,273, 412,278, 395,282, 395,290, 412,294, 420,300, 416,306,
            419,311, 418,316, 400,336, 386,346, 368,355, 339,363) },
        { 48, new MapOutline(
            95,181, 86,179, 77,174, 69,168, 62,160, 56,150, 52,139, 52,125, 54,114, 61,99,
            68,91, 76,85, 93,78, 106,78, 114,68, 121,65, 131,67, 137,73, 138,78, 138,86,
            152,100, 159,114, 160,127, 159,142, 152,159, 143,169, 129,178, 117,181) },
        { 50, new MapOutline(
            116,598, 110,595, 80,592, 77,589, 69,588, 65,585, 65,580, 68,568, 67,556, 94,509,
            94,495, 101,474, 99,459, 102,451, 102,433, 99,418, 96,414, 98,407, 97,398, 113,389,
            129,388, 124,386, 124,383, 132,382, 132,359, 135,355, 138,355, 139,382, 147,383, 147,385,
            142,387, 172,391, 175,398, 175,411, 172,418, 175,427, 175,489, 173,497, 179,506, 178,508,
            185,515, 194,537, 204,546, 209,578, 207,585, 197,593, 177,596, 127,598) }
    };

    private sealed class WorldMapPlanet
    {
        public readonly int PlanetId;
        public readonly string Name;
        public readonly string ImagePath;
        // Center and diameter in the 1000 x 1600 universe artwork.
        public readonly Vector3Int UniverseNode;
        public bool UsesList => ImagePath == null;
        public readonly bool NeedsPointGlows;
        public readonly Dictionary<int, MapOutline> Outlines;
        public readonly Vector3Int[] Points; // map ID, artwork X, artwork Y
        private Texture2D artwork;
        private int artworkZoom;

        public Texture2D LoadArtwork()
        {
            int zoom = mGraphics.zoomLevel;
            if (artwork != null && artworkZoom == zoom) return artwork;

            // Server resources use x2map0, x3map0, etc. Keep hit coordinates in x1 units.
            Texture2D texture = GameCanvas.loadImageRMS(ImagePath)?.texture;
            if (texture == null || texture.width < WorldMapWidth * zoom)
                return LoadBundledMapArtwork(ImagePath);

            artwork = texture;
            artworkZoom = zoom;
            return artwork;
        }

        public WorldMapPlanet(int planetId, string name, string imagePath, Vector3Int node, Vector3Int[] points,
            bool needsPointGlows = false, Dictionary<int, MapOutline> outlines = null)
        {
            Outlines = outlines;
            NeedsPointGlows = needsPointGlows;
            PlanetId = planetId;
            Name = name;
            ImagePath = imagePath;
            UniverseNode = node;
            Points = points;
        }

        public WorldMapPlanet(string name, Vector3Int node, params int[] mapIds)
            : this(-1, name, null, node, new Vector3Int[mapIds.Length])
        {
            for (int i = 0; i < mapIds.Length; i++)
                Points[i] = new Vector3Int(mapIds[i], 0, 0);
        }
    }

    private const string UniverseMapImagePath = "/img/map_universe.png";

    private static readonly WorldMapPlanet[] worldMapPlanets =
    {
        new WorldMapPlanet(0, "Trái đất", "/img/map0.png", new Vector3Int(250, 240, 280), new[]
        {
            new Vector3Int(21, 39, 28), new Vector3Int(0, 42, 60), new Vector3Int(1, 105, 48),
            new Vector3Int(2, 93, 96), new Vector3Int(24, 61, 88), new Vector3Int(3, 93, 131),
            new Vector3Int(4, 142, 136), new Vector3Int(5, 165, 95), new Vector3Int(6, 210, 32),
            new Vector3Int(27, 100, 200), new Vector3Int(28, 165, 189), new Vector3Int(29, 220, 167),
            new Vector3Int(30, 233, 120), new Vector3Int(42, 10, 110), new Vector3Int(47, 125, 26),
            new Vector3Int(46, 125, 8)
        }),
        new WorldMapPlanet(1, "Namek", "/img/map1.png", new Vector3Int(740, 368, 240), new[]
        {
            new Vector3Int(22, 55, 136), new Vector3Int(7, 30, 84), new Vector3Int(8, 93, 69),
            new Vector3Int(9, 80, 34), new Vector3Int(25, 24, 25), new Vector3Int(11, 149, 42),
            new Vector3Int(12, 219, 32), new Vector3Int(13, 220, 110), new Vector3Int(10, 233, 192),
            new Vector3Int(31, 170, 70), new Vector3Int(32, 148, 106), new Vector3Int(33, 195, 156),
            new Vector3Int(34, 148, 210), new Vector3Int(43, 10, 57)
        }),
        new WorldMapPlanet(2, "Xayda", "/img/map2.png", new Vector3Int(460, 608, 260), new[]
        {
            new Vector3Int(23, 90, 10), new Vector3Int(14, 95, 43), new Vector3Int(15, 144, 20),
            new Vector3Int(16, 234, 36), new Vector3Int(26, 231, 69), new Vector3Int(17, 122, 87),
            new Vector3Int(18, 176, 112), new Vector3Int(20, 158, 167), new Vector3Int(19, 205, 160),
            new Vector3Int(35, 54, 151), new Vector3Int(36, 105, 173), new Vector3Int(37, 159, 207),
            new Vector3Int(38, 231, 194), new Vector3Int(44, 27, 29)
        }),
        new WorldMapPlanet(-1, "Kaio", "/img/map_kaio.png", new Vector3Int(140, 688, 150), new[]
        {
            new Vector3Int(48, 53, 62),
            new Vector3Int(45, 168, 55),
            new Vector3Int(46, 168, 148),
            new Vector3Int(50, 68, 245)
        }, outlines: kaioOutlines),
        new WorldMapPlanet(-1, "Cold", "/img/map_cold.png", new Vector3Int(840, 736, 220), new[]
        {
            new Vector3Int(107, 48, 46),
            new Vector3Int(110, 204, 84),
            new Vector3Int(106, 41, 135),
            new Vector3Int(108, 137, 153),
            new Vector3Int(109, 187, 273),
            new Vector3Int(105, 67, 278)
        }, needsPointGlows: true),
        new WorldMapPlanet(-1, "Fide", "/img/map_fide.png", new Vector3Int(600, 976, 170), new[]
        {
            new Vector3Int(68, 48, 32), new Vector3Int(69, 47, 82), new Vector3Int(70, 135, 73),
            new Vector3Int(71, 198, 68), new Vector3Int(72, 200, 108), new Vector3Int(64, 192, 148),
            new Vector3Int(65, 190, 184), new Vector3Int(63, 134, 175), new Vector3Int(66, 76, 187),
            new Vector3Int(67, 41, 214), new Vector3Int(73, 63, 253), new Vector3Int(74, 46, 298),
            new Vector3Int(75, 115, 300), new Vector3Int(76, 163, 275), new Vector3Int(77, 198, 304),
            new Vector3Int(81, 218, 346), new Vector3Int(82, 173, 358), new Vector3Int(83, 143, 391),
            new Vector3Int(79, 79, 378), new Vector3Int(80, 47, 403)
        }, needsPointGlows: true),
        new WorldMapPlanet(-1, "Yardart", "/img/map_yardart.png", new Vector3Int(190, 1120, 210), new[]
        {
            new Vector3Int(131, 39, 157),
            new Vector3Int(132, 118, 78),
            new Vector3Int(133, 201, 45)
        }, needsPointGlows: true),
        new WorldMapPlanet(-1, "Tương lai", "/img/map_tuong_lai.png", Vector3Int.zero, new[]
        {
            new Vector3Int(102, 36, 36), new Vector3Int(92, 132, 50), new Vector3Int(93, 206, 72),
            new Vector3Int(94, 188, 122), new Vector3Int(96, 122, 135), new Vector3Int(97, 42, 164),
            new Vector3Int(98, 110, 218), new Vector3Int(99, 194, 240), new Vector3Int(100, 196, 286),
            new Vector3Int(103, 48, 288)
        }, needsPointGlows: true),
        new WorldMapPlanet("Bill", new Vector3Int(820, 1296, 180), 154),
        new WorldMapPlanet("Ngục tù", new Vector3Int(430, 1376, 200), 155, 166)
    };

    private static readonly int FuturePlanetIndex = Array.FindIndex(worldMapPlanets, p => p.ImagePath == "/img/map_tuong_lai.png");
    private static Texture2D futureShip;
    private bool openedFromEarth;
    private static Texture2D imgUniverseMap;
    private bool ShowingDestinations => !inUniverseMap && worldMapPlanets[viewPlanetIndex].UsesList;
    private int DestinationRowHeight => Mathf.Max(28, Mathf.CeilToInt(44f / mGraphics.zoomLevel));

    private int viewPlanetIndex;

    private int previousPlanetIndex;
    private Vector2Int previousPlanetScroll;

    private bool inUniverseMap;

    private bool mapBackPressed;

    private bool mapPointerDownInScroll;

    private bool mapDragged;

    private int mapDownX;

    private int mapDownY;

    private const int MapDragThreshold = 10;

    private const int MapTouchRadius = 22;

    private int MapBarHeight => Mathf.Max(30, Mathf.CeilToInt(44f / mGraphics.zoomLevel));
    private int MapViewHeight => inUniverseMap ? hScroll : Mathf.Max(1, hScroll - MapBarHeight);
    private Rect MapActionBounds => new Rect(xScroll + wScroll - 58, yScroll + MapViewHeight, 58, MapBarHeight);
    private bool CanTravel => selectedMapId >= 0 && selectedMapId != TileMap.mapID
        && (!AutoMap.isXmaping || selectedMapId != AutoMap.IdMapEnd);

    private int xMove;

    private int yMove;

    public static bool isPaintMap;

    public bool isClose;

    private int infoSelect;

    public static MyVector vGameInfo;

    public static string[] contenInfo;

    public bool isViewChatServer;

    private int currInfoItem;

    public Char charInfo;

    private bool isChangeZone;

    private bool isKiguiXu;

    private bool isKiguiLuong;

    private int delayKigui;

    public sbyte combineSuccess = -1;

    public int idNPC;

    public int xS;

    public int yS;

    private int rS;

    private int angleS;

    private int angleO;

    private int iAngleS;

    private int iDotS;

    private int speed;

    private int[] xArgS;

    private int[] yArgS;

    private int[] xDotS;

    private int[] yDotS;

    private int time;

    private int typeCombine;

    private int countUpdate;

    private int countR;

    private int countWait;

    private bool isSpeedCombine;

    private bool isCompleteEffCombine = true;

    private bool isPaintCombine;

    public bool isDoneCombine = true;

    public short iconID1;

    public short iconID2;

    public short iconID3;

    public short[] iconID;

    public string[][] speacialTabName;

    public static int[] sizeUpgradeEff;

    public static int nsize;

    public const sbyte COLOR_WHITE = 0;

    public const sbyte COLOR_GREEN = 1;

    public const sbyte COLOR_PURPLE = 2;

    public const sbyte COLOR_ORANGE = 3;

    public const sbyte COLOR_BLUE = 4;

    public const sbyte COLOR_YELLOW = 5;

    public const sbyte COLOR_RED = 6;

    public const sbyte COLOR_BLACK = 7;

    public static int[][] colorUpgradeEffect;

    public const int color_item_white = 15987701;

    public const int color_item_green = 2786816;

    public const int color_item_purple = 7078041;

    public const int color_item_orange = 12537346;

    public const int color_item_blue = 1269146;

    public const int color_item_yellow = 13279744;

    public const int color_item_red = 11599872;

    public const int color_item_black = 2039326;

    private Image imgo_0;

    private Image imgo_1;

    private Image imgo_2;

    private Image imgo_3;

    public const int numItem = 20;

    public const sbyte INVENTORY_TAB = 1;

    public sbyte size_tab;


    public Panel()
    {
        init();
        cmdClose = new Command(string.Empty, this, 1003, null);
        cmdClose.img = GameCanvas.loadImage("/mainImage/myTexture2dbtX.png");
        cmdClose.cmdClosePanel = true;
        currItem = null;
    }

    public static void loadBg()
    {
        imgBantay = GameCanvas.loadImage("/mainImage/myTexture2dbantay.png");
        imgX = GameCanvas.loadImage("/mainImage/myTexture2dbtX.png");
        imgXu = GameCanvas.loadImage("/mainImage/myTexture2dimgMoney.png");
        imgLuong = GameCanvas.loadImage("/mainImage/myTexture2dimgDiamond.png");
        imgLuongKhoa = GameCanvas.loadImage("/mainImage/luongkhoa.png");
        imgUp = GameCanvas.loadImage("/mainImage/myTexture2dup.png");
        imgDown = GameCanvas.loadImage("/mainImage/myTexture2ddown.png");
        imgStar = GameCanvas.loadImage("/mainImage/star.png");
        imgMaxStar = GameCanvas.loadImage("/mainImage/starE.png");
        imgStar8 = GameCanvas.loadImage("/mainImage/star8.png");
        imgStarCuongHoa = mSystem.loadImage("/mainImage/starCH.png");
        imgNew = GameCanvas.loadImage("/mainImage/new.png");
        imgTicket = GameCanvas.loadImage("/mainImage/ticket12.png");
    }

    public void init()
    {
        lastTabIndex = new int[tabName.Length];
        for (int i = 0; i < lastTabIndex.Length; i++)
        {
            lastTabIndex[i] = -1;
        }
    }

    private WorldMapPlanet GetWorldMapPlanet(int index)
    {
        return worldMapPlanets[Mathf.Clamp(index, 0, worldMapPlanets.Length - 1)];
    }

    private static int FindMappedPlanet()
    {
        for (int i = 0; i < worldMapPlanets.Length; i++)
        {
            Vector3Int[] points = worldMapPlanets[i].Points;
            for (int j = 0; j < points.Length; j++)
            {
                if (points[j].x == TileMap.mapID)
                {
                    return i;
                }
            }
        }
        return -1;
    }

    private static int FindPlanetIndexForCurrentMap()
    {
        int index = FindMappedPlanet();
        if (index >= 0) return index;
        for (int i = 0; i < worldMapPlanets.Length; i++)
        {
            if (worldMapPlanets[i].PlanetId >= 0 && worldMapPlanets[i].PlanetId == TileMap.planetID)
            {
                return i;
            }
        }
        return 0;
    }

    // Destination coordinates use a 250-unit reference width. Every planet artwork covers the map viewport.
    private const int WorldMapWidth = 250;
    private float PlanetWidth => planetMapImage == null ? Mathf.Max(1, wScroll)
        : Mathf.Max(Mathf.Max(1, wScroll), MapViewHeight * (float)planetMapImage.width / planetMapImage.height);
    private float PlanetHeight => planetMapImage == null ? Mathf.Max(1, MapViewHeight)
        : PlanetWidth * planetMapImage.height / planetMapImage.width;
    private int MapContentWidth => inUniverseMap || ShowingDestinations
        ? Mathf.Max(1, wScroll) : Mathf.CeilToInt(PlanetWidth);

    private int MapPixel(int coordinate) => Mathf.RoundToInt(coordinate * PlanetWidth / WorldMapWidth);

    // Center in Earth artwork coordinates, before scrolling.
    private Vector2Int FutureShipCenter => new Vector2Int(MapPixel(52), MapPixel(150));
    private int FutureShipHeight => Mathf.Clamp(MapPixel(32), 24, 42);

    private bool HitsFutureShip(WorldMapPlanet planet, int x, int y)
    {
        if (planet.PlanetId != 0 || FuturePlanetIndex < 0) return false;
        Vector2Int center = FutureShipCenter;
        int dy = y - yScroll - center.y;
        return Mathf.Abs(x - xScroll - center.x) <= 22
            && dy >= -FutureShipHeight / 2 - 3 && dy <= FutureShipHeight / 2 + 14;
    }

    private Rect UniversePlanetBounds(WorldMapPlanet planet)
    {
        float scale = MapContentWidth / 1000f;
        Vector3Int node = planet.UniverseNode;
        float radius = node.z * scale / 2;
        return new Rect(xScroll + node.x * scale - radius, yScroll + node.y * scale - radius,
            radius * 2, radius * 2);
    }

    private int GetMapImageHeight()
    {
        if (ShowingDestinations) return worldMapPlanets[viewPlanetIndex].Points.Length * DestinationRowHeight;
        if (!inUniverseMap) return Mathf.CeilToInt(PlanetHeight);
        Texture2D image = imgUniverseMap;
        return image != null ? Mathf.CeilToInt(image.height * (float)MapContentWidth / image.width) : 220;
    }

    private const int MapInfoHeight = 50;
    private Rect MapHeaderBounds => new Rect(xScroll, MapInfoHeight, wScroll, yScroll - MapInfoHeight);
    private Rect UniverseBackButtonBounds
    {
        get
        {
            Rect header = MapHeaderBounds;
            return new Rect(header.x, header.center.y - 10, Mathf.Min(54, header.width * 0.4f), 20);
        }
    }

    private static Texture2D LoadBundledMapArtwork(string path) => Resources.Load<Texture2D>(Main.res + "/x1" + GameCanvas.cutPng(path));

    private static bool IsSpaceshipStationMap(int mapId)
    {
        if (TileMap.mapNames != null && mapId >= 0 && mapId < TileMap.mapNames.Length)
        {
            string name = TileMap.mapNames[mapId];
            if (!string.IsNullOrEmpty(name) && name.IndexOf("Trạm tàu vũ trụ", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }
        // The stock IDs also identify the station when the server uses a translated name.
        return mapId == 24 || mapId == 25 || mapId == 26;
    }

    private int FindNearestUniversePlanet(int canvasX, int canvasY)
    {
        int bestIndex = -1;
        int bestDistSq = int.MaxValue;
        for (int i = 0; i < worldMapPlanets.Length; i++)
        {
            if (worldMapPlanets[i].UniverseNode.z <= 0) continue;
            Rect bounds = UniversePlanetBounds(worldMapPlanets[i]);
            var point = new Vector2(canvasX, canvasY);
            int labelWidth = Mathf.Max(46, mFont.tahoma_7b_white.getWidth(worldMapPlanets[i].Name) + 6);
            Rect label = new Rect(bounds.center.x - labelWidth / 2f, bounds.yMax, labelWidth, 18);
            float size = Mathf.Max(bounds.width, 44);
            Rect hit = new Rect(bounds.center.x - size / 2, bounds.center.y - size / 2, size, size);
            int distSq = (int)((bounds.center - point).sqrMagnitude);
            if ((hit.Contains(point) || label.Contains(point)) && distSq < bestDistSq)
            {
                bestDistSq = distSq;
                bestIndex = i;
            }
        }
        return bestIndex;
    }

    private int FindNearestMapPoint(WorldMapPlanet planet, int canvasX, int canvasY, int radius)
    {
        if (planet.UsesList)
        {
            int row = (canvasY - yScroll) / DestinationRowHeight;
            return canvasY >= yScroll && row < planet.Points.Length ? row : -1;
        }
        int bestIndex = -1;
        int bestDistSq = int.MaxValue;
        Vector3Int[] points = planet.Points;
        for (int i = 0; i < points.Length; i++)
        {
            if (AutoMap.IsOtherRaceHomeMap(points[i].x))
            {
                continue;
            }
            int dx = MapPixel(points[i].y) + xScroll - canvasX;
            int dy = MapPixel(points[i].z) + yScroll - canvasY;
            if (planet.Outlines != null && planet.Outlines.TryGetValue(points[i].x, out MapOutline outline)
                && outline.Contains(new Vector2(canvasX - xScroll, canvasY - yScroll) * (500f / PlanetWidth)))
                return i;
            int distSq = dx * dx + dy * dy;
            if (Res.abs(dx) <= radius && Res.abs(dy) <= radius && distSq < bestDistSq)
            {
                bestDistSq = distSq;
                bestIndex = i;
            }
        }
        return bestIndex;
    }

    private void OpenUniverseMap()
    {
        previousPlanetIndex = viewPlanetIndex;
        previousPlanetScroll = new Vector2Int(cmxMap, cmyMap);
        inUniverseMap = true;
        if (imgUniverseMap == null) imgUniverseMap = LoadBundledMapArtwork(UniverseMapImagePath);
        if (BackgroudEffect.imgSao == null)
            BackgroudEffect.imgSao = GameCanvas.loadImageRMS("/bg/sao.png");
        cmxMapLim = cmxMap = 0;
        cmyMapLim = Mathf.Max(0, GetMapImageHeight() - hScroll);
        WorldMapPlanet focusPlanet = worldMapPlanets[viewPlanetIndex].UniverseNode.z > 0
            ? worldMapPlanets[viewPlanetIndex] : worldMapPlanets[0];
        Vector2 center = UniversePlanetBounds(focusPlanet).center;
        xMove = Mathf.RoundToInt(center.x);
        yMove = Mathf.RoundToInt(center.y);
        cmyMap = Mathf.Clamp(yMove - yScroll - hScroll / 2, 0, cmyMapLim);
        ResetMapSelection();
    }

    private void LoadMapPlanet(int planetIndex)
    {
        openedFromEarth = false;
        inUniverseMap = false;
        viewPlanetIndex = Mathf.Clamp(planetIndex, 0, worldMapPlanets.Length - 1);
        WorldMapPlanet planet = worldMapPlanets[viewPlanetIndex];
        planetMapImage = planet.UsesList ? null : planet.LoadArtwork();
        int mapW = MapContentWidth;
        int mapH = GetMapImageHeight();
        cmxMapLim = Mathf.Max(0, mapW - wScroll);
        cmyMapLim = Mathf.Max(0, mapH - MapViewHeight);
        int currentIdx = -1;
        for (int i = 0; i < planet.Points.Length; i++)
        {
            if (TileMap.mapID == planet.Points[i].x)
            {
                currentIdx = i;
                break;
            }
        }
        if (planet.UsesList)
        {
            cmxMap = 0;
            xMove = xScroll + wScroll / 2;
            yMove = yScroll + Mathf.Max(currentIdx, 0) * DestinationRowHeight + DestinationRowHeight / 2;
            cmyMap = Mathf.Clamp(yMove - yScroll - MapViewHeight / 2, 0, cmyMapLim);
        }
        else if (currentIdx >= 0)
        {
            xMove = xScroll + MapPixel(planet.Points[currentIdx].y);
            yMove = yScroll + MapPixel(planet.Points[currentIdx].z);
            cmxMap = Mathf.Clamp(xMove - xScroll - wScroll / 2, 0, cmxMapLim);
            cmyMap = Mathf.Clamp(yMove - yScroll - MapViewHeight / 2, 0, cmyMapLim);
        }
        else
        {
            cmxMap = cmxMapLim / 2;
            cmyMap = cmyMapLim / 2;
            xMove = xScroll + mapW / 2;
            yMove = yScroll + mapH / 2;
        }
        ResetMapSelection();
    }

    private void ResetMapSelection()
    {
        selectedMapId = -1;
        mapActionPressed = false;
        pointerIsDowning = false;
        mapPointerDownInScroll = false;
        mapDragged = false;
        mapBackPressed = false;
    }

    private void NavigateMapBack()
    {
        if (!inUniverseMap && !openedFromEarth)
        {
            OpenUniverseMap();
            return;
        }
        bool returningToShip = openedFromEarth;
        LoadMapPlanet(previousPlanetIndex);
        cmxMap = Mathf.Clamp(previousPlanetScroll.x, 0, cmxMapLim);
        cmyMap = Mathf.Clamp(previousPlanetScroll.y, 0, cmyMapLim);
        if (returningToShip && !GameCanvas.isTouch)
        {
            xMove = xScroll + FutureShipCenter.x;
            yMove = yScroll + FutureShipCenter.y;
        }
    }

    private void setType(int position)
    {
        typeShop = -1;
        bool compactBoxPanel = type == TYPE_BOX
            || (type == TYPE_BODY && GameCanvas.panel != null && (GameCanvas.panel.type == TYPE_BOX || GameCanvas.panel.type == TYPE_SHOP));
        if (compactBoxPanel)
        {
            int targetWidth = Mathf.RoundToInt(HudLayout.GetRect(InventoryFrame.Root).width);
            int maxDualWidth = Mathf.Max(140, (GameCanvas.w - 16) / 2);
            W = Mathf.Clamp(targetWidth, 140, Mathf.Min(WIDTH_PANEL + 16, maxDualWidth));
        }
        else
        {
            W = WIDTH_PANEL + 42;
        }
        H = GameCanvas.h;
        X = 0;
        Y = 0;
        ITEM_HEIGHT = 24;
        this.position = position;
        switch (position)
        {
            case 1:
                wScroll = W - 4;
                xScroll = GameCanvas.w - wScroll;
                yScroll = 80;
                hScroll = H - 101;
                X = xScroll - 2;
                cmx = -(GameCanvas.w + W);
                cmtoX = GameCanvas.w - W;
                break;
            case 0:
                xScroll = 2;
                yScroll = 80;
                wScroll = W - 4;
                hScroll = H - 101;
                cmx = wScroll;
                cmtoX = 0;
                X = 0;
                break;
        }
        TAB_W = W / 7 - 1;
        currentTabIndex = 0;
        currentTabName = tabName[type];
        if (currentTabName.Length < 5)
        {
            TAB_W += 5;
        }
        if (compactBoxPanel && currentTabName.Length > 1)
        {
            TAB_W = Mathf.Max(40, (wScroll - 2) / currentTabName.Length);
            startTabPos = xScroll + 1;
        }
        else
        {
            startTabPos = xScroll + wScroll / 2 - currentTabName.Length * TAB_W / 2;
        }
        lastSelect = new int[currentTabName.Length + (type == 0 ? 1 : 0)];
        cmyLast = new int[currentTabName.Length + (type == 0 ? 1 : 0)];
        for (int i = 0; i < currentTabName.Length; i++)
        {
            lastSelect[i] = (GameCanvas.isTouch ? (-1) : 0);
        }
        if (lastTabIndex[type] != -1)
        {
            currentTabIndex = lastTabIndex[type];
        }
        if (currentTabIndex < 0)
        {
            currentTabIndex = 0;
        }
        if (currentTabIndex > currentTabName.Length - 1 && !(type == 0 && currentTabIndex == DiscipleTab))
        {
            currentTabIndex = currentTabName.Length - 1;
        }
        scroll = null;
    }

    public void setTypeMapTrans()
    {
        type = 14;
        setType(0);
        setTabMapTrans();
        cmx = (cmtoX = 0);
    }

    public void setTypeInfomatioin()
    {
        type = 6;
        cmx = wScroll;
        cmtoX = 0;
    }

    public void setTypeMap()
    {
        if (ShowQuestMapButton)
        {
            if (Hint.isOnTask(2, 0))
            {
                Hint.isViewMap = true;
                GameScr.info1.addInfo(mResources.go_to_quest, 0);
            }
            if (Hint.isOnTask(3, 0))
            {
                Hint.isViewPotential = true;
            }
            type = 4;
            currentTabName = tabName[type];
            startTabPos = xScroll + wScroll / 2 - currentTabName.Length * TAB_W / 2;
            cmx = (cmtoX = 0);
            setTabMap();
        }
    }

    public void setTypeArchivement()
    {
        currentListLength = Char.myCharz().arrArchive.Length;
        setType(0);
        type = 9;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = 0);
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    public void setTypeKiGuiOnly()
    {
        type = 17;
        setType(1);
        setTabKiGui();
        typeShop = 2;
        currentTabIndex = 0;
    }

    public void setTabChatManager()
    {
        currentListLength = chats.Count;
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
    }

    public void setTabChatPlayer()
    {
    }

    public void setTypeChatPlayer()
    {
    }

    public void setTabKiGui()
    {
        ITEM_HEIGHT = 24;
        currentListLength = Char.myCharz().arrItemShop[4].Length;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    public void setTypeBodyOnly()
    {
        type = 7;
        setType(1);
        setTabInventory(resetSelect: true);
        currentTabIndex = 0;
    }

    public void addChatMessage(InfoItem info)
    {
        logChat.insertElementAt(info, 0);
        if (logChat.size() > 20)
        {
            logChat.removeElementAt(logChat.size() - 1);
        }
    }

    private bool IsNewMessage(string name)
    {
        return false;
    }

    public bool IsHaveNewMessage()
    {
        return false;
    }

    private void ClearNewMessage(string name)
    {
    }

    public void addPlayerMenu(Command pm)
    {
        vPlayerMenu.addElement(pm);
    }

    public void setTabPlayerMenu()
    {
        ITEM_HEIGHT = 24;
        currentListLength = vPlayerMenu.size();
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    private string[][] flagDescriptionLines = Array.Empty<string[]>();

    public void setTypeFlag()
    {
        if (Equals(GameCanvas.panel) && mainTabName != null && mainTabName.Length >= 7)
        {
            OpenFunctionsFlagPage();
            return;
        }
        type = 18;
        setType(0);
        ITEM_HEIGHT = 24;
        flagDescriptionLines = new string[vFlag.size()][];
        for (int i = 0; i < flagDescriptionLines.Length; i++)
        {
            Item item = (Item)vFlag.elementAt(i);
            ItemOption option = item?.itemOption?.Length > 0 ? item.itemOption[0] : null;
            if (option?.optionTemplate == null || option.optionTemplate.id == 102 || option.optionTemplate.id == 107)
            {
                continue;
            }

            string[] lines = mFont.tahoma_7_blue.splitFontArray(option.getOptionString(), wScroll - 36);
            flagDescriptionLines[i] = lines;
            ITEM_HEIGHT = Mathf.Max(ITEM_HEIGHT, 14 + 10 * lines.Length);
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
        setTabFlag();
    }

    public void setTabFlag()
    {
        currentListLength = vFlag.size();
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        if (selected > currentListLength - 1)
        {
            selected = currentListLength - 1;
        }
        cmx = (cmtoX = 0);
    }

    public void setTypePlayerMenu(Char c)
    {
        type = 10;
        setType(0);
        setTabPlayerMenu();
        charMenu = c;
    }

    public void setTypeFriend()
    {
        if (Equals(GameCanvas.panel) && mainTabName != null && mainTabName.Length >= 7)
        {
            OpenFunctionsFriendsPage();
            return;
        }
        type = 11;
        setType(0);
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        setTabFriend();
    }

    public void setTypeEnemy()
    {
        if (Equals(GameCanvas.panel) && mainTabName != null && mainTabName.Length >= 7)
        {
            OpenFunctionsEnemiesPage();
            return;
        }
        type = 16;
        setType(0);
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        setTabEnemy();
    }

    public void setTypeTop(sbyte t)
    {
        type = 15;
        setType(0);
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        setTabTop();
        isThachDau = t != 0;
    }

    public void setTabTop()
    {
        currentListLength = vTop.size();
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        if (selected > currentListLength - 1)
        {
            selected = currentListLength - 1;
        }
        cmx = (cmtoX = 0);
    }

    public void setTabFriend()
    {
        if (FunctionsPanelActive && functionsPage == FunctionsPage.Friends)
        {
            functionsLayoutFrame = -1;
            return;
        }
        currentListLength = vFriend.size();
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        if (selected > currentListLength - 1)
        {
            selected = currentListLength - 1;
        }
        cmx = (cmtoX = 0);
    }

    public void setTabEnemy()
    {
        currentListLength = vEnemy.size();
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        if (selected > currentListLength - 1)
        {
            selected = currentListLength - 1;
        }
        cmx = (cmtoX = 0);
    }

    public void setTypeMessage()
    {
        type = 8;
        setType(0);
        setTabMessage();
        currentTabIndex = 0;
    }

    public void setTypeLockInventory()
    {
        type = 8;
        setType(0);
        setTabMessage();
        currentTabIndex = 0;
    }

    public void setTypeShop(int typeShop)
    {
        type = 1;
        setType(0);
        setTabShop();
        currentTabIndex = 0;
        this.typeShop = typeShop;
        if (GameCanvas.panel2 != null && GameCanvas.panel2.type == TYPE_BODY)
        {
            GameCanvas.panel2.tabName[7] = new string[2][]
            {
                new string[2] { "Hành trang", string.Empty },
                new string[2] { "Chi tiết", string.Empty }
            };
            GameCanvas.panel2.setTypeBodyOnly();
        }
    }

    public void setTypeBox()
    {
        type = 2;
        if (GameCanvas.w > 2 * WIDTH_PANEL)
        {
            boxTabName = new string[1][] { mResources.chestt };
        }
        else
        {
            boxTabName = new string[3][]
            {
                mResources.chestt,
                mResources.inventory,
                new string[2] { "Chi tiết", string.Empty }
            };
        }
        tabName[2] = boxTabName;
        setType(0);
        if (currentTabIndex == 0)
        {
            setTabBox();
        }
        if (currentTabIndex == 1)
        {
            setTabInventory(resetSelect: true);
        }
        if (GameCanvas.w > 2 * WIDTH_PANEL)
        {
            GameCanvas.panel2 = new Panel();
            GameCanvas.panel2.tabName[7] = new string[2][]
            {
                new string[2] { "Hành trang", string.Empty },
                new string[2] { "Chi tiết", string.Empty }
            };
            GameCanvas.panel2.setTypeBodyOnly();
            GameCanvas.panel2.show();
        }
    }

    public void setTypeCombine()
    {
        type = 12;
        if (GameCanvas.w > 2 * WIDTH_PANEL)
        {
            boxCombine = new string[1][] { mResources.combine };
        }
        else
        {
            boxCombine = new string[2][]
            {
                mResources.combine,
                mResources.inventory
            };
        }
        tabName[type] = boxCombine;
        setType(0);
        if (currentTabIndex == 0)
        {
            setTabCombine();
        }
        if (currentTabIndex == 1)
        {
            setTabInventory(resetSelect: true);
        }
        if (GameCanvas.w > 2 * WIDTH_PANEL)
        {
            GameCanvas.panel2 = new Panel();
            GameCanvas.panel2.tabName[7] = new string[1][] { new string[1] { string.Empty } };
            GameCanvas.panel2.setTypeBodyOnly();
            GameCanvas.panel2.show();
        }
        combineSuccess = -1;
        isDoneCombine = true;
    }

    public void setTabCombine()
    {
        currentListLength = vItemCombine.size() + 1;
        ITEM_HEIGHT = 24;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 9;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    public void setTypeAuto()
    {
        type = 22;
        setType(0);
        setTabAuto();
        cmx = (cmtoX = 0);
    }

    private void setTabAuto()
    {
        currentListLength = strAuto.Length;
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
    }

    public void setTypePetMain()
    {
        if (!Char.myCharz().havePet) return;
        setTypeMain();
        SelectInventoryFrameTab(DiscipleTab);
    }

    public void setTypeMain()
    {
        SetTypeMain(false);
    }

    private void SetTypeMain(bool returnToSocial)
    {
        functionsSocialList = false;
        type = 0;
        setType(0);
        if (returnToSocial)
        {
            currentTabIndex = lastTabIndex[type] = 6;
            return;
        }
        if (currentTabName.Length >= 7 && (currentTabIndex == 4 || currentTabIndex == 5))
        {
            currentTabIndex = 6;
            lastTabIndex[type] = currentTabIndex;
        }
        if (currentTabIndex == 1)
        {
            setTabInventory(resetSelect: true);
        }
        if (currentTabIndex == 2)
        {
            setTabSkill();
        }
        if (currentTabIndex == 3)
        {
            if (mainTabName.Length == 4)
            {
                setTabTool();
            }
            else
            {
                setTabClans();
            }
        }
        if (currentTabIndex == 5)
        {
            setTabBox();
        }
        if (currentTabIndex == 6)
        {
            if (InventoryFrameActive) ResetFunctionsPanel(FunctionsPage.Root);
            else setTabTool();
        }
    }

    public void setTypeZone()
    {
        if (Equals(GameCanvas.panel) && mainTabName != null && mainTabName.Length >= 7)
        {
            OpenFunctionsZonePage();
            return;
        }
        type = 3;
        setType(0);
        setTabZone();
        cmx = (cmtoX = 0);
    }

    public void addItemDetail(Item item)
    {
        try
        {
            cp = new ChatPopup();
            string empty = string.Empty;
            string text = string.Empty;
            if (item.template.gender != Char.myCharz().cgender)
            {
                if (item.template.gender == 0)
                {
                    text = text + "\n|7|1|" + mResources.from_earth;
                }
                else if (item.template.gender == 1)
                {
                    text = text + "\n|7|1|" + mResources.from_namec;
                }
                else if (item.template.gender == 2)
                {
                    text = text + "\n|7|1|" + mResources.from_sayda;
                }
            }
            string text2 = string.Empty;
            if (item.itemOption != null)
            {
                for (int i = 0; i < item.itemOption.Length; i++)
                {
                    if (item.itemOption[i].optionTemplate.id == 72)
                    {
                        text2 = " [+" + item.itemOption[i].param + "]";
                    }
                }
            }
            bool flag = false;
            if (item.itemOption != null)
            {
                for (int j = 0; j < item.itemOption.Length; j++)
                {
                    if (item.itemOption[j].optionTemplate.id == 41)
                    {
                        flag = true;
                        if (item.itemOption[j].param == 1)
                        {
                            text = text + "|0|1|" + item.template.name + " [" + item.template.id + "] " + text2;
                        }
                        if (item.itemOption[j].param == 2)
                        {
                            text = text + "|2|1|" + item.template.name + " [" + item.template.id + "] " + text2;
                        }
                        if (item.itemOption[j].param == 3)
                        {
                            text = text + "|8|1|" + item.template.name + " [" + item.template.id + "] " + text2;
                        }
                        if (item.itemOption[j].param == 4)
                        {
                            text = text + "|7|1|" + item.template.name + " [" + item.template.id + "] " + text2;
                        }
                    }
                }
            }
            if (!flag)
            {
                text = text + "|0|1|" + item.template.name + " [" + item.template.id + "] " + text2;
            }
            if (item.itemOption != null)
            {
                for (int k = 0; k < item.itemOption.Length; k++)
                {
                    if (item.itemOption[k].optionTemplate.name.StartsWith("$"))
                    {
                        empty = item.itemOption[k].getOptiongColor();
                        if (item.itemOption[k].param == 1)
                        {
                            text = text + "\n|1|1|" + empty;
                        }
                        if (item.itemOption[k].param == 0)
                        {
                            text = text + "\n|0|1|" + empty;
                        }
                    }
                    else
                    {
                        empty = item.itemOption[k].getOptionString();
                        if (!empty.Equals(string.Empty))
                        {
                            if (item.itemOption[k].optionTemplate.id == 72)
                            {
                                continue;
                            }
                            if (item.itemOption[k].optionTemplate.id == 102)
                            {
                                cp.starSlot = (sbyte)item.itemOption[k].param;
                            }
                            else if (item.itemOption[k].optionTemplate.id == 107)
                            {
                                cp.maxStarSlot = (sbyte)item.itemOption[k].param;
                            }
                            else
                            {
                                text = text + "\n|1|1|" + empty;
                            }
                        }
                    }
                    if (item.itemOption[k].optionTemplate.id != 228)
                    {
                        continue;
                    }
                    Res.outz("========>>> " + item.itemOption[k].optionTemplate.name + "_" + item.itemOption[k].param);
                    if (item.itemOption[k].param > 7)
                    {
                        for (int l = 0; l < item.itemOption[k].param - 7; l++)
                        {
                            cp.starCuongHoa[l + 7] = true;
                        }
                    }
                }
            }
            if (currItem.template.strRequire > 1)
            {
                string text3 = mResources.pow_request + ": " + currItem.template.strRequire;
                if (currItem.template.strRequire > Char.myCharz().cPower)
                {
                    text = text + "\n|3|1|" + text3;
                    string text4 = text;
                    text = text4 + "\n|3|1|" + mResources.your_pow + ": " + Char.myCharz().cPower;
                }
                else
                {
                    text = text + "\n|6|1|" + text3;
                }
            }
            else
            {
                text += "\n|6|1|";
            }
            currItem.compare = getCompare(currItem);
            text += "\n--";
            text = text + "\n|6|" + item.template.description;
            if (!item.reason.Equals(string.Empty))
            {
                if (!item.template.description.Equals(string.Empty))
                {
                    text += "\n--";
                }
                text = text + "\n|2|" + item.reason;
            }
            if (cp.maxStarSlot > 0)
            {
                text += "\n\n";
            }
            if (item.IsPetItem) {
                text += "\n|2|~pet-timer~";
                cp.PetTimerItem = item;
            }
            popUpDetailInit(cp, text);
            idIcon = item.template.iconID;
            partID = null;
            charInfo = null;
        }
        catch (Exception ex)
        {
            Res.outz("ex " + ex.StackTrace);
        }
    }

    public void popUpDetailInit(ChatPopup cp, string chat)
    {
        cp.isClip = false;
        bool dualBox = (BoxChestGridActive || BoxBagGridActive) && GameCanvas.panel != null && GameCanvas.panel2 != null;
        int gapLeft = dualBox ? GameCanvas.panel.X + GameCanvas.panel.W : 0;
        int gapRight = dualBox ? GameCanvas.panel2.X : 0;
        int gapWidth = gapRight - gapLeft;
        bool useCenterGap = dualBox && gapWidth >= 110;
        if (useCenterGap)
        {
            cp.sayWidth = Mathf.Clamp(gapWidth - 12, 110, 210);
            cp.cx = gapLeft + (gapWidth - cp.sayWidth) / 2;
        }
        else if (BoxChestGridActive || BoxBagGridActive)
        {
            cp.sayWidth = Mathf.Min(208, Mathf.Max(110, GameCanvas.w - 16));
            cp.cx = Mathf.Clamp(X + (W - cp.sayWidth) / 2, 4, Mathf.Max(4, GameCanvas.w - cp.sayWidth - 4));
        }
        else
        {
            cp.sayWidth = 208;
            cp.cx = 3 + X - ((position == 1) ? (Res.abs(cp.sayWidth - W) - 8) : 0);
        }
        cp.says = mFont.tahoma_7_red.splitFontArray(chat, cp.sayWidth - 10);
        cp.delay = 10000000;
        cp.c = null;
        cp.sayRun = 7;
        cp.ch = 15 - cp.sayRun + cp.says.Length * 12 + 10;
        if (cp.ch > GameCanvas.h - 80)
        {
            cp.ch = GameCanvas.h - 80;
            cp.lim = cp.says.Length * 12 - cp.ch + 17;
            if (cp.lim < 0)
            {
                cp.lim = 0;
            }
            ChatPopup.cmyText = 0;
            cp.isClip = true;
        }
        if (useCenterGap)
        {
            int totalH = cp.ch + GameCanvas.menu.menuH + 6;
            cp.cy = Mathf.Clamp((GameCanvas.h - totalH) / 2, 10, Mathf.Max(10, GameCanvas.h - totalH - 6));
            GameCanvas.menu.menuX = Mathf.Clamp(gapLeft + (gapWidth - GameCanvas.menu.w) / 2, gapLeft + 4, Mathf.Max(gapLeft + 4, gapRight - GameCanvas.menu.w - 4));
            GameCanvas.menu.menuY = Mathf.Min(GameCanvas.h - GameCanvas.menu.menuH - 4, cp.cy + cp.ch + 6);
        }
        else
        {
            cp.cy = GameCanvas.menu.menuY - cp.ch;
            while (cp.cy < 10)
            {
                cp.cy++;
                GameCanvas.menu.menuY++;
            }
        }
        cp.mH = 0;
        cp.strY = 10;
    }

    public void popUpDetailInitArray(ChatPopup cp, string[] chat)
    {
        cp.sayWidth = 160;
        cp.cx = 3 + X;
        cp.says = chat;
        cp.delay = 10000000;
        cp.c = null;
        cp.sayRun = 7;
        cp.ch = 15 - cp.sayRun + cp.says.Length * 12 + 10;
        cp.cy = GameCanvas.menu.menuY - cp.ch;
        cp.mH = 0;
        cp.strY = 10;
    }

    public void addMessageDetail(ClanMessage cm)
    {
        cp = new ChatPopup();
        string text = "|0|" + cm.playerName;
        text = text + "\n|1|" + Member.getRole(cm.role);
        for (int i = 0; i < myMember.size(); i++)
        {
            Member member = (Member)myMember.elementAt(i);
            if (cm.playerId == member.ID)
            {
                string text2 = text;
                text = text2 + "\n|5|" + mResources.clan_capsuledonate + ": " + member.clanPoint;
                text2 = text;
                text = text2 + "\n|5|" + mResources.clan_capsuleself + ": " + member.curClanPoint;
                text2 = text;
                text = text2 + "\n|4|" + mResources.give_pea + ": " + member.donate + mResources.time;
                text2 = text;
                text = text2 + "\n|4|" + mResources.receive_pea + ": " + member.receive_donate + mResources.time;
                partID = new int[3] { member.head, member.leg, member.body };
                break;
            }
        }
        text += "\n--";
        for (int j = 0; j < cm.chat.Length; j++)
        {
            text = text + "\n" + cm.chat[j];
        }
        if (cm.type == 1)
        {
            string text3 = text;
            text = text3 + "\n|6|" + mResources.received + " " + cm.recieve + "/" + cm.maxCap;
        }
        popUpDetailInit(cp, text);
        charInfo = null;
    }

    public void addThachDauDetail(TopInfo t)
    {
        string text = "|0|1|" + t.name;
        text = text + "\n|1|Top " + t.rank;
        text = text + "\n|1|" + t.info;
        text = text + "\n|2|" + t.info2;
        cp = new ChatPopup();
        popUpDetailInit(cp, text);
        partID = new int[3] { t.headID, t.leg, t.body };
        currItem = null;
        charInfo = null;
    }

    public void addClanMemberDetail(Member m)
    {
        string text = "|0|1|" + m.name;
        string text2 = "\n|2|1|";
        if (m.role == 0)
        {
            text2 = "\n|7|1|";
        }
        if (m.role == 1)
        {
            text2 = "\n|1|1|";
        }
        if (m.role == 2)
        {
            text2 = "\n|0|1|";
        }
        text = text + text2 + Member.getRole(m.role);
        string text3 = text;
        text = text3 + "\n|2|1|" + mResources.power + ": " + m.powerPoint;
        text += "\n--";
        text3 = text;
        text = text3 + "\n|5|" + mResources.clan_capsuledonate + ": " + m.clanPoint;
        text3 = text;
        text = text3 + "\n|5|" + mResources.clan_capsuleself + ": " + m.curClanPoint;
        text3 = text;
        text = text3 + "\n|4|" + mResources.give_pea + ": " + m.donate + mResources.time;
        text3 = text;
        text = text3 + "\n|4|" + mResources.receive_pea + ": " + m.receive_donate + mResources.time;
        text3 = text;
        text = text3 + "\n|6|" + mResources.join_date + ": " + m.joinTime;
        cp = new ChatPopup();
        popUpDetailInit(cp, text);
        partID = new int[3] { m.head, m.leg, m.body };
        currItem = null;
        charInfo = null;
    }

    public void addClanDetail(Clan cl)
    {
        try
        {
            string text = "|0|" + cl.name;
            string[] array = mFont.tahoma_7_green.splitFontArray(cl.slogan, wScroll - 60);
            for (int i = 0; i < array.Length; i++)
            {
                text = text + "\n|2|" + array[i];
            }
            text += "\n--";
            string text2 = text;
            text = text2 + "\n|7|" + mResources.clan_leader + ": " + cl.leaderName;
            text2 = text;
            text = text2 + "\n|1|" + mResources.power_point + ": " + cl.powerPoint;
            text2 = text;
            text = text2 + "\n|4|" + mResources.member + ": " + cl.currMember + "/" + cl.maxMember;
            text2 = text;
            text = text2 + "\n|4|" + mResources.level + ": " + cl.level;
            text2 = text;
            text = text2 + "\n|4|" + mResources.clan_birthday + ": " + NinjaUtil.getDate(cl.date);
            cp = new ChatPopup();
            popUpDetailInit(cp, text);
            idIcon = ClanImage.getClanImage((short)cl.imgID).idImage[0];
            currItem = null;
        }
        catch (Exception ex)
        {
            Res.outz("Throw  exception " + ex.StackTrace);
        }
    }



    public void show()
    {
        SetDefaultClosePosition();
        cmdClose.isPlaySoundButton = false;
        ChatPopup.currChatPopup = null;
        InfoDlg.hide();
        timeShow = 20;
        isShow = true;
        isClose = false;
        SoundMn.gI().panelOpen();
        if (isTypeShop())
        {
            Char.myCharz().setPartOld();
        }
    }

    private void SetDefaultClosePosition()
    {
        if (GameCanvas.isTouch)
        {
            cmdClose.x = 198;
            cmdClose.y = 3;
        }
        else
        {
            cmdClose.x = GameCanvas.w - 19;
            cmdClose.y = GameCanvas.h - 19;
        }
    }

    public void chatTFUpdateKey()
    {
        if (chatTField != null && chatTField.isShow)
        {
            if (chatTField.left != null && (GameCanvas.keyPressed[12] || mScreen.getCmdPointerLast(chatTField.left)) && chatTField.left != null)
            {
                chatTField.left.performAction();
            }
            if (chatTField.right != null && (GameCanvas.keyPressed[13] || mScreen.getCmdPointerLast(chatTField.right)) && chatTField.right != null)
            {
                chatTField.right.performAction();
            }
            if (chatTField.center != null && (GameCanvas.keyPressed[(!Main.isPC) ? 5 : 25] || mScreen.getCmdPointerLast(chatTField.center)) && chatTField.center != null)
            {
                chatTField.center.performAction();
            }
            if (chatTField.isShow && GameCanvas.keyAsciiPress != 0)
            {
                chatTField.keyPressed(GameCanvas.keyAsciiPress);
                GameCanvas.keyAsciiPress = 0;
            }
            GameCanvas.clearKeyHold();
            GameCanvas.clearKeyPressed();
        }
    }

    public void updateKey()
    {
        if (InventoryFrameActive && UpdateInventoryFrameInput()) return;
        int offset = InventoryFrameActive ? 0 : SyncLegacyPanelLayout();
        if (offset == 0)
        {
            UpdatePanelKeys();
            return;
        }
        OffsetPanelPointer(-offset);
        try { UpdatePanelKeys(); }
        finally { OffsetPanelPointer(offset); }
    }

    private static void OffsetPanelPointer(int offset)
    {
        GameCanvas.px += offset;
        GameCanvas.pxFirst += offset;
        GameCanvas.pxLast += offset;
        GameCanvas.pxMouse += offset;
    }

    private void UpdatePanelKeys()
    {
        if ((chatTField != null && chatTField.isShow) || !GameCanvas.panel.isDoneCombine || InfoDlg.isShow)
        {
            return;
        }
        if (tabIcon != null && tabIcon.isShow)
        {
            tabIcon.updateKey();
        }
        else
        {
            if (isClose || !isShow)
            {
                return;
            }
            if (cmdClose.isPointerPressInside())
            {
                cmdClose.performAction();
                return;
            }
            if (GameCanvas.keyPressed[13])
            {
                if (type == 4)
                {
                    GameCanvas.keyPressed[13] = false;
                    NavigateMapBack();
                    return;
                }
                hide();
                return;
            }
            if (type != 4 && (GameCanvas.keyPressed[12] || GameCanvas.keyPressed[(!Main.isPC) ? 5 : 25]))
            {
                if (left.idAction > 0)
                {
                    perform(left.idAction, left.p);
                }
                else
                {
                    waitToPerform = 2;
                }
            }
            if (Equals(GameCanvas.panel) && GameCanvas.panel2 == null && GameCanvas.isPointerJustRelease && !GameCanvas.isPointer(X, Y, W, H) && !pointerIsDowning)
            {
                hide();
                return;
            }
            if (!isClanOption && type != 4)
            {
                updateKeyInTabBar();
            }
            switch (type)
            {
                case 0:
                    if (currentTabIndex == 0)
                    {
                        updateKeyQuest();
                        GameCanvas.clearKeyPressed();
                        return;
                    }
                    if (currentTabIndex == 1)
                    {
                        updateKeyInventory();
                    }
                    if (currentTabIndex == 2)
                    {
                        updateKeySkill();
                    }
                    if (currentTabIndex == 3)
                    {
                        if (mainTabName.Length == 4)
                        {
                            updateKeyTool();
                        }
                        else
                        {
                            updateKeyClans();
                        }
                    }
                    if (currentTabIndex == 4)
                    {
                        updateKeyScrollView();
                    }
                    if (currentTabIndex == 5)
                    {
                        updateKeyScrollView();
                    }
                    if (currentTabIndex == 6)
                    {
                        updateKeyTool();
                    }
                    break;
                case 1:
                case 17:
                case 25:
                    if (currentTabIndex < currentTabName.Length - ((GameCanvas.panel2 == null) ? 1 : 0) && type != 17)
                    {
                        updateKeyScrollView();
                    }
                    else if (typeShop == 0)
                    {
                        updateKeyInventory();
                    }
                    else
                    {
                        updateKeyScrollView();
                    }
                    break;
                case 2:
                    updateKeyInventory();
                    break;
                case 3:
                    updateKeyScrollView();
                    break;
                case 4:
                    updateKeyMap();
                    GameCanvas.clearKeyPressed();
                    return;
                case 7:
                    updateKeyInventory();
                    break;
                case 8:
                    updateKeyScrollView();
                    break;
                case 9:
                    updateKeyScrollView();
                    break;
                case 10:
                    updateKeyScrollView();
                    break;
                case 11:
                case 16:
                    updateKeyScrollView();
                    break;
                case 12:
                    updateKeyCombine();
                    break;
                case 13:
                    updateKeyGiaoDich();
                    break;
                case 14:
                    updateKeyScrollView();
                    break;
                case 15:
                    updateKeyScrollView();
                    break;
                case 18:
                    updateKeyScrollView();
                    break;
                case 20:
                    updateKeyScrollView();
                    break;
                case 22:
                    updateKeyAuto();
                    break;
                case 23:
                case 24:
                    updateKeyScrollView();
                    break;
            }
            GameCanvas.clearKeyHold();
            for (int i = 0; i < GameCanvas.keyPressed.Length; i++)
            {
                GameCanvas.keyPressed[i] = false;
            }
        }
    }

    private void updateKeyAuto()
    {
    }

    private void keyGiaodich()
    {
        updateKeyScrollView();
    }

    private void updateKeyGiaoDich()
    {
        if (currentTabIndex == 0)
        {
            if (Equals(GameCanvas.panel))
            {
                RefreshTradeBagBounds();
                updateKeyScrollView();
            }
            if (Equals(GameCanvas.panel2))
            {
                keyGiaodich();
            }
        }
        if (currentTabIndex == 1 || currentTabIndex == 2)
        {
            keyGiaodich();
        }
    }

    private void updateKeyTool()
    {
        updateKeyScrollView();
    }

    private void updateKeySkill()
    {
        updateKeyScrollView();
    }

    private void updateKeyClanIcon()
    {
        updateKeyScrollView();
    }

    public void setTabGiaoDich(bool isMe)
    {
        currentListLength = ((!isMe) ? (vFriendGD.size() + 3) : (vMyGD.size() + 3));
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
    }

    public void setTypeGiaoDich(Char cGD)
    {
        type = 13;
        tabName[type] = boxGD;
        isAccept = false;
        isLock = false;
        isFriendLock = false;
        vMyGD.removeAllElements();
        vFriendGD.removeAllElements();
        moneyGD = 0;
        friendMoneyGD = 0;
        if (GameCanvas.w > 2 * WIDTH_PANEL)
        {
            GameCanvas.panel2 = new Panel();
            GameCanvas.panel2.type = 13;
            GameCanvas.panel2.tabName[type] = new string[1][] { mResources.item_receive };
            GameCanvas.panel2.setType(1);
            GameCanvas.panel2.setTabGiaoDich(isMe: false);
            GameCanvas.panel.tabName[type] = new string[2][]
            {
                mResources.inventory,
                mResources.item_give
            };
            GameCanvas.panel2.show();
            GameCanvas.panel2.charMenu = cGD;
        }
        if (Equals(GameCanvas.panel))
        {
            setType(0);
        }
        if (TradeBagActive)
        {
            SetTradeBag();
        }
        if (currentTabIndex == 1)
        {
            setTabGiaoDich(isMe: true);
        }
        if (currentTabIndex == 2)
        {
            setTabGiaoDich(isMe: false);
        }
        charMenu = cGD;
    }

    private void paintGiaoDich(mGraphics g, bool isMe)
    {
        g.setColor(16711680);
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        MyVector myVector = ((!isMe) ? vFriendGD : vMyGD);
        for (int i = 0; i < currentListLength; i++)
        {
            int num = xScroll + 36;
            int num2 = yScroll + i * ITEM_HEIGHT;
            int num3 = wScroll - 36;
            int num4 = ITEM_HEIGHT - 1;
            int num5 = xScroll;
            int num6 = yScroll + i * ITEM_HEIGHT;
            int num7 = 34;
            int num8 = ITEM_HEIGHT - 1;
            if (num2 - cmy > yScroll + hScroll || num2 - cmy < yScroll - ITEM_HEIGHT)
            {
                continue;
            }
            if (i == currentListLength - 1)
            {
                if (!isMe)
                {
                    continue;
                }
                g.setColor(15196114);
                g.fillRect(num5, num2, wScroll, num4);
                if (!isLock)
                {
                    if (!isFriendLock)
                    {
                        mFont.tahoma_7_grey.drawString(g, mResources.opponent + mResources.not_lock_trade, xScroll + wScroll / 2, num2 + num4 / 2 - 4, mFont.CENTER);
                    }
                    else
                    {
                        mFont.tahoma_7_grey.drawString(g, mResources.opponent + mResources.locked_trade, xScroll + wScroll / 2, num2 + num4 / 2 - 4, mFont.CENTER);
                    }
                }
                else if (isFriendLock)
                {
                    g.setColor(15196114);
                    g.fillRect(num5, num2, wScroll, num4);
                    g.drawImage((i != selected) ? GameScr.imgLbtn2 : GameScr.imgLbtnFocus2, xScroll + wScroll - 5, num2 + 2, StaticObj.TOP_RIGHT);
                    ((i != selected) ? mFont.tahoma_7b_dark : mFont.tahoma_7b_green2).drawString(g, mResources.done, xScroll + wScroll - 22, num2 + 7, 2);
                    mFont.tahoma_7_grey.drawString(g, mResources.opponent + mResources.locked_trade, xScroll + 5, num2 + num4 / 2 - 4, mFont.LEFT);
                }
                else
                {
                    mFont.tahoma_7_grey.drawString(g, mResources.opponent + mResources.not_lock_trade, xScroll + wScroll / 2, num2 + num4 / 2 - 4, mFont.CENTER);
                }
                continue;
            }
            if (i == currentListLength - 2)
            {
                if (isMe)
                {
                    g.setColor(15196114);
                    g.fillRect(num5, num2, wScroll, num4);
                    if (!isAccept)
                    {
                        if (!isLock)
                        {
                            g.drawImage((i != selected) ? GameScr.imgLbtn2 : GameScr.imgLbtnFocus2, xScroll + wScroll - 5, num2 + 2, StaticObj.TOP_RIGHT);
                            ((i != selected) ? mFont.tahoma_7b_dark : mFont.tahoma_7b_green2).drawString(g, mResources.mlock, xScroll + wScroll - 22, num2 + 7, 2);
                            mFont.tahoma_7_grey.drawString(g, mResources.you + mResources.not_lock_trade, xScroll + 5, num2 + num4 / 2 - 4, mFont.LEFT);
                        }
                        else
                        {
                            g.drawImage((i != selected) ? GameScr.imgLbtn2 : GameScr.imgLbtnFocus2, xScroll + wScroll - 5, num2 + 2, StaticObj.TOP_RIGHT);
                            ((i != selected) ? mFont.tahoma_7b_dark : mFont.tahoma_7b_green2).drawString(g, mResources.CANCEL, xScroll + wScroll - 22, num2 + 7, 2);
                            mFont.tahoma_7_grey.drawString(g, mResources.you + mResources.locked_trade, xScroll + 5, num2 + num4 / 2 - 4, mFont.LEFT);
                        }
                    }
                }
                else if (!isFriendLock)
                {
                    mFont.tahoma_7b_dark.drawString(g, mResources.not_lock_trade_upper, xScroll + wScroll / 2, num2 + num4 / 2 - 4, mFont.CENTER);
                }
                else
                {
                    mFont.tahoma_7b_dark.drawString(g, mResources.locked_trade_upper, xScroll + wScroll / 2, num2 + num4 / 2 - 4, mFont.CENTER);
                }
                continue;
            }
            if (i == currentListLength - 3)
            {
                if (isLock)
                {
                    g.setColor(13748667);
                }
                else
                {
                    g.setColor((i != selected) ? 15196114 : 16383818);
                }
                g.fillRect(num, num2, num3, num4);
                if (isLock)
                {
                    g.setColor(13748667);
                }
                else
                {
                    g.setColor((i != selected) ? 9993045 : 7300181);
                }
                g.fillRect(num5, num6, num7, num8);
                g.drawImage(imgXu, num5 + num7 / 2, num6 + num8 / 2, 3);
                mFont.tahoma_7_green2.drawString(g, NinjaUtil.getMoneys((!isMe) ? friendMoneyGD : moneyGD) + " " + mResources.XU, num + 5, num2 + 11, 0);
                mFont.tahoma_7_green.drawString(g, mResources.money_trade, num + 5, num2, 0);
                continue;
            }
            if (myVector.size() == 0)
            {
                return;
            }
            if (isLock)
            {
                g.setColor(13748667);
            }
            else
            {
                g.setColor((i != selected) ? 15196114 : 16383818);
            }
            g.fillRect(num, num2, num3, num4);
            if (isLock)
            {
                g.setColor(13748667);
            }
            else
            {
                g.setColor((i != selected) ? 9993045 : 9541120);
            }
            Item item = (Item)myVector.elementAt(i);
            if (item != null)
            {
                for (int j = 0; j < item.itemOption.Length; j++)
                {
                    if (item.itemOption[j].optionTemplate.id != 72 || item.itemOption[j].param <= 0)
                    {
                        continue;
                    }
                    sbyte color_Item_Upgrade = GetColor_Item_Upgrade(item.itemOption[j].param);
                    if (GetColor_ItemBg(color_Item_Upgrade) != -1)
                    {
                        if (isLock)
                        {
                            g.setColor(13748667);
                        }
                        else
                        {
                            g.setColor((i != selected) ? GetColor_ItemBg(color_Item_Upgrade) : GetColor_ItemBg(color_Item_Upgrade));
                        }
                    }
                }
            }
            g.fillRect(num5, num6, num7, num8);
            if (item == null)
            {
                continue;
            }
            string text = string.Empty;
            mFont mFont2 = mFont.tahoma_7_green2;
            if (item.itemOption != null)
            {
                for (int k = 0; k < item.itemOption.Length; k++)
                {
                    if (item.itemOption[k].optionTemplate.id == 72)
                    {
                        text = " [+" + item.itemOption[k].param + "]";
                    }
                    if (item.itemOption[k].optionTemplate.id == 41)
                    {
                        if (item.itemOption[k].param == 1)
                        {
                            mFont2 = GetFont(0);
                        }
                        else if (item.itemOption[k].param == 2)
                        {
                            mFont2 = GetFont(2);
                        }
                        else if (item.itemOption[k].param == 3)
                        {
                            mFont2 = GetFont(8);
                        }
                        else if (item.itemOption[k].param == 4)
                        {
                            mFont2 = GetFont(7);
                        }
                    }
                }
            }
            mFont2.drawString(g, item.template.name + text, num + 5, num2 + 1, 0);
            string text2 = string.Empty;
            if (item.itemOption != null)
            {
                if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                {
                    text2 += item.itemOption[0].getOptionString();
                }
                mFont mFont3 = mFont.tahoma_7_blue;
                if (item.compare < 0 && item.template.type != 5)
                {
                    mFont3 = mFont.tahoma_7_red;
                }
                if (item.itemOption.Length > 1)
                {
                    for (int l = 1; l < item.itemOption.Length; l++)
                    {
                        if (item.itemOption[l] != null && item.itemOption[l].optionTemplate.id != 102 && item.itemOption[l].optionTemplate.id != 107)
                        {
                            text2 = text2 + "," + item.itemOption[l].getOptionString();
                        }
                    }
                }
                mFont3.drawString(g, text2, num + 5, num2 + 11, mFont.LEFT);
            }
            SmallImage.drawSmallImage(g, item.template.iconID, num5 + num7 / 2, num6 + num8 / 2, 0, 3);
            if (item.itemOption != null)
            {
                for (int m = 0; m < item.itemOption.Length; m++)
                {
                    paintOptItem(g, item.itemOption[m].optionTemplate.id, item.itemOption[m].param, num5, num6, num7, num8);
                }
                for (int n = 0; n < item.itemOption.Length; n++)
                {
                    paintOptSlotItem(g, item.itemOption[n].optionTemplate.id, item.itemOption[n].param, num5, num6, num7, num8);
                }
            }
            if (item.quantity > 1)
            {
                mFont.tahoma_7_yellow.drawString(g, string.Empty + item.quantity, num5 + num7, num6 + num8 - mFont.tahoma_7_yellow.getHeight(), 1);
            }
        }
        paintScrollArrow(g);
    }

    private bool ActivateWorldMapPoint(WorldMapPlanet planet, int x, int y)
    {
        if (inUniverseMap)
        {
            int index = FindNearestUniversePlanet(x, y);
            if (index < 0) return false;
            SoundMn.gI().buttonClick();
            LoadMapPlanet(index);
            return true;
        }

        if (HitsFutureShip(planet, x, y))
        {
            SoundMn.gI().buttonClick();
            previousPlanetIndex = viewPlanetIndex;
            previousPlanetScroll = new Vector2Int(cmxMap, cmyMap);
            LoadMapPlanet(FuturePlanetIndex);
            openedFromEarth = true;
            return true;
        }
        int hit = FindNearestMapPoint(planet, x, y, MapTouchRadius);
        if (hit < 0) return false;
        Vector3Int point = planet.Points[hit];
        SoundMn.gI().buttonClick();
        selectedMapId = point.x;
        return true;
    }

    private void PerformMapAction()
    {
        SoundMn.gI().buttonClick();
        if (CanTravel)
        {
            AutoMap.StartWorldMapTo(selectedMapId);
            timeShow = 0;
            hide();
        }
        else if (AutoMap.isXmaping)
        {
            AutoMap.FinishXmap();
            AutoTrain.isGoBack = false;
            Char.myCharz().currentMovePoint = null;
            selectedMapId = -1;
        }
    }

    private void updateKeyMap()
    {
        WorldMapPlanet planet = GetWorldMapPlanet(viewPlanetIndex);
        if (planet == null)
        {
            return;
        }
        int mapW = MapContentWidth;
        int mapH = GetMapImageHeight();
        cmxMapLim = Mathf.Max(0, mapW - wScroll);
        cmyMapLim = Mathf.Max(0, mapH - MapViewHeight);
        Vector2 pointer = new Vector2(GameCanvas.px, GameCanvas.py);
        Rect view = new Rect(xScroll, yScroll, wScroll, MapViewHeight);
        // JustDown stays set during a hold. Capture the origin only once per gesture.
        if (!pointerIsDowning && GameCanvas.isPointerJustDown && (GameCanvas.isPointerDown || GameCanvas.isPointerJustRelease))
        {
            mapDownX = GameCanvas.pxFirst;
            mapDownY = GameCanvas.pyFirst;
            Vector2 origin = new Vector2(mapDownX, mapDownY);
            mapBackPressed = !inUniverseMap && UniverseBackButtonBounds.Contains(origin);
            mapActionPressed = !inUniverseMap && (CanTravel || AutoMap.isXmaping) && MapActionBounds.Contains(origin);
            mapPointerDownInScroll = view.Contains(origin);
            pointerIsDowning = mapBackPressed || mapActionPressed || mapPointerDownInScroll;
            mapDragged = false;
            mapStartScrollX = cmxMap;
            mapStartScrollY = cmyMap;
        }
        if (pointerIsDowning)
        {
            int dx = mapDownX - GameCanvas.px;
            int dy = mapDownY - GameCanvas.py;
            mapDragged |= Mathf.Abs(dx) > MapDragThreshold || Mathf.Abs(dy) > MapDragThreshold;
            if (mapDragged && mapPointerDownInScroll)
            {
                cmxMap = Mathf.Clamp(mapStartScrollX + dx, 0, cmxMapLim);
                cmyMap = Mathf.Clamp(mapStartScrollY + dy, 0, cmyMapLim);
            }
            if (GameCanvas.isPointerJustRelease)
            {
                bool back = mapBackPressed && UniverseBackButtonBounds.Contains(pointer);
                bool action = mapActionPressed && MapActionBounds.Contains(pointer);
                bool tap = mapPointerDownInScroll && view.Contains(pointer);
                pointerIsDowning = mapBackPressed = mapActionPressed = mapPointerDownInScroll = false;
                GameCanvas.clearAllPointerEvent();
                if (mapDragged) return;
                if (back)
                {
                    SoundMn.gI().buttonClick();
                    NavigateMapBack();
                }
                else if (action) PerformMapAction();
                else if (tap && !ActivateWorldMapPoint(planet, (int)pointer.x + cmxMap, (int)pointer.y + cmyMap))
                    selectedMapId = -1;
                return;
            }
            if (!GameCanvas.isPointerDown)
                pointerIsDowning = mapBackPressed = mapActionPressed = mapPointerDownInScroll = false;
        }
        if (GameCanvas.keyHold[(!Main.isPC) ? 2 : 21])
        {
            yMove -= 5;
            cmyMap = yMove - (yScroll + MapViewHeight / 2);
            if (yMove < yScroll)
            {
                yMove = yScroll;
            }
        }
        if (GameCanvas.keyHold[(!Main.isPC) ? 8 : 22])
        {
            yMove += 5;
            cmyMap = yMove - (yScroll + MapViewHeight / 2);
            if (yMove > yScroll + mapH)
            {
                yMove = yScroll + mapH;
            }
        }
        if (GameCanvas.keyHold[(!Main.isPC) ? 4 : 23])
        {
            xMove -= 5;
            cmxMap = xMove - xScroll - wScroll / 2;
            if (xMove < xScroll)
            {
                xMove = xScroll;
            }
        }
        if (GameCanvas.keyHold[(!Main.isPC) ? 6 : 24])
        {
            xMove += 5;
            cmxMap = xMove - xScroll - wScroll / 2;
            if (xMove > xScroll + mapW)
            {
                xMove = xScroll + mapW;
            }
        }
        if (!GameCanvas.isTouch && GameCanvas.keyPressed[(!Main.isPC) ? 5 : 25])
        {
            GameCanvas.keyPressed[(!Main.isPC) ? 5 : 25] = false;
            int hit = inUniverseMap || HitsFutureShip(planet, xMove, yMove) ? -1 : FindNearestMapPoint(planet, xMove, yMove, MapTouchRadius);
            if (hit >= 0 && selectedMapId == planet.Points[hit].x && (CanTravel || AutoMap.isXmaping))
                PerformMapAction();
            else
                ActivateWorldMapPoint(planet, xMove, yMove);
            return;
        }
        if (cmxMap < 0)
        {
            cmxMap = 0;
        }
        if (cmxMap > cmxMapLim)
        {
            cmxMap = cmxMapLim;
        }
        if (cmyMap < 0)
        {
            cmyMap = 0;
        }
        if (cmyMap > cmyMapLim)
        {
            cmyMap = cmyMapLim;
        }
    }

    private void updateKeyCombine()
    {
        if (currentTabIndex == 0)
        {
            updateKeyScrollView();
            keyTouchCombine = -1;
            if (selected == vItemCombine.size() && GameCanvas.isPointerClick)
            {
                GameCanvas.isPointerClick = false;
                keyTouchCombine = 1;
            }
        }
        if (currentTabIndex == 1)
        {
            updateKeyScrollView();
        }
    }

    private void updateKeyQuest()
    {
        if (GameCanvas.keyHold[(!Main.isPC) ? 2 : 21])
        {
            cmyQuest -= 5;
        }
        if (GameCanvas.keyHold[(!Main.isPC) ? 8 : 22])
        {
            cmyQuest += 5;
        }
        cmyQuest = Mathf.Clamp(cmyQuest, 0, scroll?.cmyLim ?? 0);
        if (scroll != null)
        {
            if (!GameCanvas.isTouch)
            {
                scroll.cmy = scroll.cmtoY = cmyQuest;
            }
            scroll.updateKey();
        }
        keyTouchMapButton = -1;
        if (ShowQuestMapButton && QuestMapButtonBounds.Contains(new Vector2(GameCanvas.px, GameCanvas.py))
            && (scroll == null || !scroll.pointerIsDowning))
        {
            keyTouchMapButton = 1;
            if (GameCanvas.isPointerJustRelease)
            {
                SoundMn.gI().buttonClick();
                waitToPerform = 2;
                GameCanvas.clearAllPointerEvent();
            }
        }
    }

    private void getCurrClanOtion()
    {
        isClanOption = false;
        if (type != 0 || mainTabName.Length != 5 || currentTabIndex != 3)
        {
            return;
        }
        isClanOption = false;
        if (selected == 0)
        {
            currClanOption = new int[clansOption.Length];
            for (int i = 0; i < currClanOption.Length; i++)
            {
                currClanOption[i] = i;
            }
            if (!isViewMember)
            {
                isClanOption = true;
            }
        }
        else if (selected != 1 && !isSearchClan && selected > 0)
        {
            currClanOption = new int[1];
            for (int j = 0; j < currClanOption.Length; j++)
            {
                currClanOption[j] = j;
            }
            isClanOption = true;
        }
    }

    private void updateKeyClansOption()
    {
        if (currClanOption == null)
        {
            return;
        }
        if (GameCanvas.keyPressed[(!Main.isPC) ? 4 : 23])
        {
            currMess = getCurrMessage();
            cSelected--;
            if (selected == 0 && cSelected < 0)
            {
                cSelected = currClanOption.Length - 1;
            }
            if (selected > 1 && isMessage && currMess.option != null && cSelected < 0)
            {
                cSelected = currMess.option.Length - 1;
            }
        }
        else if (GameCanvas.keyPressed[(!Main.isPC) ? 6 : 24])
        {
            currMess = getCurrMessage();
            cSelected++;
            if (selected == 0 && cSelected > currClanOption.Length - 1)
            {
                cSelected = 0;
            }
            if (selected > 1 && isMessage && currMess.option != null && cSelected > currMess.option.Length - 1)
            {
                cSelected = 0;
            }
        }
    }

    private void updateKeyClans()
    {
        updateKeyScrollView();
        updateKeyClansOption();
    }

    private void checkOptionSelect()
    {
        try
        {
            if (type != 0 || currentTabIndex != 3 || mainTabName.Length == 5 || selected == -1)
            {
                return;
            }
            int num = 0;
            if (selected == 0)
            {
                num = xScroll + wScroll / 2 - clansOption.Length * TAB_W / 2;
                cSelected = (GameCanvas.px - num) / TAB_W;
            }
            else
            {
                currMess = getCurrMessage();
                if (currMess != null && currMess.option != null)
                {
                    num = xScroll + wScroll - 2 - currMess.option.Length * 40;
                    cSelected = (GameCanvas.px - num) / 40;
                }
            }
            if (GameCanvas.px < num)
            {
                cSelected = -1;
            }
        }
        catch (Exception ex)
        {
            Res.outz("Throw err " + ex.StackTrace);
        }
    }

    public void updateScroolMouse(int a)
    {
        if (ScrollFunctionsPanelMouse(a)) return;
        if (ScrollSkillPanelMouse(a)) return;
        if (ScrollInventoryBagMouse(a)) return;
        if (BoxDetailTabActive)
        {
            if (BoxDetailContainerRect.Contains(new Vector2(GameCanvas.pxMouse, GameCanvas.pyMouse)))
                boxDetailScroll = Mathf.Clamp(boxDetailScroll - a * 18, 0, boxDetailScrollMax);
            return;
        }
        if (AnyGridPanelActive)
        {
            if (GridPanelViewport.Contains(new Vector2(GameCanvas.pxMouse, GameCanvas.pyMouse)))
                cmtoY = Mathf.Clamp(cmtoY - a * 24, 0, cmyLim);
            return;
        }
        bool flag = false;
        if (GameCanvas.pxMouse < xScroll || GameCanvas.pxMouse > xScroll + wScroll)
        {
            return;
        }
        if (indexMouse == -1)
        {
            indexMouse = selected;
        }
        if (a > 0)
        {
            indexMouse -= a;
            flag = true;
        }
        else if (a < 0)
        {
            indexMouse += -a;
            flag = true;
        }
        if (indexMouse < 0)
        {
            indexMouse = 0;
        }
        if (flag)
        {
            cmtoY = indexMouse * 12;
            if (cmtoY > cmyLim)
            {
                cmtoY = cmyLim;
            }
            if (cmtoY < 0)
            {
                cmtoY = 0;
            }
        }
    }

    private void updateKeyScrollView()
    {
        if (BoxDetailTabActive)
        {
            UpdateBoxDetailTabInput();
            return;
        }
        bool gridPanel = AnyGridPanelActive;
        if (currentListLength <= 0 && !gridPanel)
        {
            return;
        }
        bool flag = false;
        if (gridPanel)
        {
            if (GridPanelSlotCount > 0) MoveGridPanelSelection();
        }
        else if (GameCanvas.keyPressed[(!Main.isPC) ? 2 : 21])
        {
            flag = true;
            {
                selected--;
                if (type == 24)
                {
                    selected -= 2;
                    if (selected < 0)
                    {
                        selected = 0;
                    }
                }
                else if (selected < 0)
                {
                    if (Equals(GameCanvas.panel) && typeShop == 2 && currentTabIndex <= 3 && maxPageShop[currentTabIndex] > 1)
                    {
                        InfoDlg.showWait();
                        if (currPageShop[currentTabIndex] <= 0)
                        {
                            Service.gI().kigui(4, -1, (sbyte)currentTabIndex, maxPageShop[currentTabIndex] - 1, -1);
                        }
                        else
                        {
                            Service.gI().kigui(4, -1, (sbyte)currentTabIndex, currPageShop[currentTabIndex] - 1, -1);
                        }
                        return;
                    }
                    selected = currentListLength - 1;
                    if (isClanOption)
                    {
                        selected = -1;
                    }
                    if (size_tab > 0)
                    {
                        selected = -1;
                    }
                }
                lastSelect[currentTabIndex] = selected;
                cSelected = 0;
                getCurrClanOtion();
            }
        }
        else if (GameCanvas.keyPressed[(!Main.isPC) ? 8 : 22])
        {
            flag = true;
            {
                selected++;
                if (type == 24)
                {
                    selected += 2;
                    if (selected > currentListLength - 1)
                    {
                        selected = currentListLength - 1;
                    }
                }
                else if (selected > currentListLength - 1)
                {
                    if (Equals(GameCanvas.panel) && typeShop == 2 && currentTabIndex <= 3 && maxPageShop[currentTabIndex] > 1)
                    {
                        InfoDlg.showWait();
                        if (currPageShop[currentTabIndex] >= maxPageShop[currentTabIndex] - 1)
                        {
                            Service.gI().kigui(4, -1, (sbyte)currentTabIndex, 0, -1);
                        }
                        else
                        {
                            Service.gI().kigui(4, -1, (sbyte)currentTabIndex, currPageShop[currentTabIndex] + 1, -1);
                        }
                        return;
                    }
                    selected = 0;
                }
                lastSelect[currentTabIndex] = selected;
                cSelected = 0;
                getCurrClanOtion();
            }
        }
        if (flag)
        {
            cmtoY = selected * ITEM_HEIGHT - hScroll / 2;
            if (cmtoY > cmyLim)
            {
                cmtoY = cmyLim;
            }
            if (cmtoY < 0)
            {
                cmtoY = 0;
            }
            cmy = cmtoY;
        }
        if (GameCanvas.isPointerDown)
        {
            justRelease = false;
            if (!pointerIsDowning && GameCanvas.isPointer(xScroll, yScroll, wScroll, hScroll))
            {
                for (int i = 0; i < pointerDownLastX.Length; i++)
                {
                    pointerDownLastX[0] = GameCanvas.py;
                }
                pointerDownFirstX = GameCanvas.py;
                pointerIsDowning = true;
                dragAnchorY = GameCanvas.py;
                dragAnchorScroll = cmy;
                isDownWhenRunning = cmRun != 0;
                cmRun = 0;
            }
            else if (pointerIsDowning)
            {
                pointerDownTime++;
                if (pointerDownTime > 5 && pointerDownFirstX == GameCanvas.py && !isDownWhenRunning)
                {
                    pointerDownFirstX = -1000;
                    selected = gridPanel ? GridPanelSlotAt(GameCanvas.px, GameCanvas.py)
                        : (cmtoY + GameCanvas.py - yScroll) / ITEM_HEIGHT;
                    if (selected >= currentListLength)
                    {
                        selected = -1;
                    }
                    checkOptionSelect();
                }
                else
                {
                    indexMouse = -1;
                }
                int num = GameCanvas.py - pointerDownLastX[0];
                if (num != 0 && selected != -1)
                {
                    selected = -1;
                    cSelected = -1;
                }
                for (int num2 = pointerDownLastX.Length - 1; num2 > 0; num2--)
                {
                    pointerDownLastX[num2] = pointerDownLastX[num2 - 1];
                }
                pointerDownLastX[0] = GameCanvas.py;
                if (InventoryFrameActive && currentTabIndex == 6)
                {
                    cmtoY = System.Math.Max(0, System.Math.Min(cmyLim, dragAnchorScroll - (GameCanvas.py - dragAnchorY)));
                    cmy = cmtoY;
                }
                else
                {
                    cmtoY -= num;
                    if (cmtoY < 0)
                    {
                        cmtoY = 0;
                    }
                    if (cmtoY > cmyLim)
                    {
                        cmtoY = cmyLim;
                    }
                    if (cmy < 0 || cmy > cmyLim)
                    {
                        num /= 2;
                    }
                    cmy -= num;
                }
                if (cmy < -(GameCanvas.h / 3))
                {
                    wantUpdateList = true;
                }
                else
                {
                    wantUpdateList = false;
                }

            }
        }
        if (!GameCanvas.isPointerJustRelease || !pointerIsDowning)
        {
            return;
        }
        justRelease = true;
        int i2 = GameCanvas.py - pointerDownLastX[0];
        GameCanvas.isPointerJustRelease = false;
        if (Res.abs(i2) < 20 && Res.abs(GameCanvas.py - pointerDownFirstX) < 20 && !isDownWhenRunning)
        {
            cmRun = 0;
            cmtoY = cmy;
            pointerDownFirstX = -1000;
            selected = gridPanel ? GridPanelSlotAt(GameCanvas.px, GameCanvas.py)
                : (cmtoY + GameCanvas.py - yScroll) / ITEM_HEIGHT;
            if (selected >= currentListLength)
            {
                selected = -1;
            }
            checkOptionSelect();
            pointerDownTime = 0;
            waitToPerform = 10;

            SoundMn.gI().panelClick();
        }
        else if (selected != -1 && pointerDownTime > 5)
        {
            pointerDownTime = 0;
            waitToPerform = 1;
        }
        else if (selected == -1 && !isDownWhenRunning)
        {
            if (cmy < 0)
            {
                cmtoY = 0;
            }
            else if (cmy > cmyLim)
            {
                cmtoY = cmyLim;
            }
            else
            {
                int num5 = GameCanvas.py - pointerDownLastX[0] + (pointerDownLastX[0] - pointerDownLastX[1]) + (pointerDownLastX[1] - pointerDownLastX[2]);
                num5 = ((num5 > 10) ? 10 : ((num5 < -10) ? (-10) : 0));
                cmRun = -num5 * 100;
            }
        }
        if (isTabInven() && GameCanvas.py < yScroll + 21)
        {
            updateKeyInvenTab();
        }
        pointerIsDowning = false;
        pointerDownTime = 0;
        GameCanvas.isPointerJustRelease = false;
    }

    private void updateKeyInTabBar()
    {
        if (InventoryFrameActive) return;
        if ((scroll != null && scroll.pointerIsDowning) || pointerIsDowning)
        {
            return;
        }
        int num = currentTabIndex;
        if (!IsTabOption())
        {
            if (GameCanvas.keyPressed[(!Main.isPC) ? 6 : 24])
            {
                if (isTabInven())
                {
                    if (selected >= 0)
                    {
                        updateKeyInvenTab();
                    }
                    else
                    {
                        currentTabIndex++;
                        if (currentTabIndex >= currentTabName.Length)
                        {
                            if (GameCanvas.panel2 != null)
                            {
                                currentTabIndex = currentTabName.Length - 1;
                                GameCanvas.isFocusPanel2 = true;
                            }
                            else
                            {
                                currentTabIndex = 0;
                            }
                        }
                        selected = lastSelect[currentTabIndex];
                        lastTabIndex[type] = currentTabIndex;
                    }
                }
                else
                {
                    currentTabIndex++;
                    if (currentTabIndex >= currentTabName.Length)
                    {
                        if (GameCanvas.panel2 != null)
                        {
                            currentTabIndex = currentTabName.Length - 1;
                            GameCanvas.isFocusPanel2 = true;
                        }
                        else
                        {
                            currentTabIndex = 0;
                        }
                    }
                    selected = lastSelect[currentTabIndex];
                    lastTabIndex[type] = currentTabIndex;
                }
            }
            if (GameCanvas.keyPressed[(!Main.isPC) ? 4 : 23])
            {
                currentTabIndex--;
                if (currentTabIndex < 0)
                {
                    currentTabIndex = currentTabName.Length - 1;
                }
                if (GameCanvas.isFocusPanel2)
                {
                    GameCanvas.isFocusPanel2 = false;
                }
                selected = lastSelect[currentTabIndex];
                lastTabIndex[type] = currentTabIndex;
            }
        }
        keyTouchTab = -1;
        for (int i = 0; i < currentTabName.Length; i++)
        {
            if (!GameCanvas.isPointer(startTabPos + i * TAB_W, 52, TAB_W - 1, 25))
            {
                continue;
            }
            keyTouchTab = i;
            if (GameCanvas.isPointerJustRelease)
            {
                currentTabIndex = i;
                lastTabIndex[type] = i;
                GameCanvas.isPointerJustRelease = false;
                selected = lastSelect[currentTabIndex];
                if (num == currentTabIndex && cmRun == 0)
                {
                    cmtoY = 0;
                    selected = (GameCanvas.isTouch ? (-1) : 0);
                }
                break;
            }
        }
        if (num == currentTabIndex)
        {
            return;
        }
        size_tab = 0;
        SoundMn.gI().panelClick();
        switch (type)
        {
            case 0:
                if (currentTabIndex == 0)
                {
                    setTabTask();
                }
                if (currentTabIndex == 1)
                {
                    setTabInventory(resetSelect: true);
                }
                if (currentTabIndex == 2)
                {
                    setTabSkill();
                }
                if (currentTabIndex == 3)
                {
                    if (mainTabName.Length > 4)
                    {
                        setTabClans();
                    }
                    else
                    {
                        setTabTool();
                    }
                }
                if (currentTabIndex == 5)
                {
                    setTabBox();
                }
                if (currentTabIndex == 6)
                {
                    if (InventoryFrameActive) ResetFunctionsPanel(FunctionsPage.Root);
                    else setTabTool();
                }
                break;
            case 1:
                setTabShop();
                break;
            case 2:
                if (currentTabIndex == 0)
                {
                    setTabBox();
                }
                if (currentTabIndex == 1)
                {
                    setTabInventory(resetSelect: true);
                }
                break;
            case 7:
                if (currentTabIndex == 0)
                {
                    setTabInventory(resetSelect: true);
                }
                break;
            case 3:
                setTabZone();
                break;
            case 12:
                if (currentTabIndex == 0)
                {
                    setTabCombine();
                }
                if (currentTabIndex == 1)
                {
                    setTabInventory(resetSelect: true);
                }
                break;
            case 25:
                setTabSpeacialSkill();
                break;
            case 13:
                if (currentTabIndex == 0)
                {
                    if (Equals(GameCanvas.panel))
                    {
                        SetTradeBag();
                    }
                    else if (Equals(GameCanvas.panel2))
                    {
                        setTabGiaoDich(isMe: false);
                    }
                }
                if (currentTabIndex == 1)
                {
                    setTabGiaoDich(isMe: true);
                }
                if (currentTabIndex == 2)
                {
                    setTabGiaoDich(isMe: false);
                }
                break;
        }
        selected = lastSelect[currentTabIndex];
    }

    private void setTabTool()
    {
        SoundMn.gI().getSoundOption();
        currentListLength = strTool.Length;
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
    }

    public void initTabClans()
    {
        if (isSearchClan)
        {
            currentListLength = ((clans != null) ? (clans.Length + 2) : 2);
            clanInfo = mResources.clan_list;
        }
        else if (isViewMember)
        {
            clanReport = string.Empty;
            currentListLength = ((member != null) ? member.size() : myMember.size()) + 2;
            clanInfo = mResources.member + " " + ((currClan == null) ? Char.myCharz().clan.name : currClan.name);
        }
        else if (isMessage)
        {
            currentListLength = ClanMessage.vMessage.size() + 2;
            clanInfo = mResources.msg;
            clanReport = string.Empty;
        }
        if (Char.myCharz().clan == null)
        {
            clansOption = new string[2][]
            {
                mResources.findClan,
                mResources.createClan
            };
        }
        else if (!isViewMember)
        {
            if (myMember.size() > 1)
            {
                clansOption = new string[3][]
                {
                    mResources.chatClan,
                    mResources.request_pea2,
                    mResources.memberr
                };
            }
            else
            {
                clansOption = new string[1][] { mResources.memberr };
            }
        }
        else if (Char.myCharz().role > 0)
        {
            clansOption = new string[2][]
            {
                mResources.msgg,
                mResources.leaveClan
            };
        }
        else if (myMember.size() > 1)
        {
            clansOption = new string[4][]
            {
                mResources.msgg,
                mResources.leaveClan,
                mResources.khau_hieuu,
                mResources.bieu_tuongg
            };
        }
        else
        {
            clansOption = new string[3][]
            {
                mResources.msgg,
                mResources.khau_hieuu,
                mResources.bieu_tuongg
            };
        }
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
    }

    public void setTabClans()
    {
        GameScr.isNewClanMessage = false;
        ITEM_HEIGHT = 24;
        if (lastSelect != null && lastSelect[3] == 0)
        {
            lastSelect[3] = -1;
        }
        currentListLength = 2;
        if (Char.myCharz().clan != null)
        {
            isMessage = true;
            isViewMember = false;
            isSearchClan = false;
        }
        else
        {
            isMessage = false;
            isViewMember = false;
            isSearchClan = true;
        }
        if (Char.myCharz().clan != null)
        {
            currentListLength = ClanMessage.vMessage.size() + 2;
        }
        initTabClans();
        cSelected = -1;
        if (chatTField == null)
        {
            chatTField = new ChatTextField();
            chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
            chatTField.initChatTextField();
            chatTField.parentScreen = GameCanvas.panel;
        }
        if (Char.myCharz().clan == null)
        {
            clanReport = mResources.findingClan;
            Service.gI().searchClan(string.Empty);
        }
        selected = lastSelect[currentTabIndex];
        if (GameCanvas.isTouch)
        {
            selected = -1;
        }
    }

    public void initLogMessage()
    {
        currentListLength = logChat.size() + 1;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        cmx = (cmtoX = 0);
    }

    private void setTabMessage()
    {
        ITEM_HEIGHT = 24;
        initLogMessage();
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    public void setTabShop()
    {
        ITEM_HEIGHT = 24;
        if (currentTabIndex == currentTabName.Length - 1 && GameCanvas.panel2 == null && typeShop != 2)
        {
            currentListLength = checkCurrentListLength(Char.myCharz().arrItemBody.Length + Char.myCharz().arrItemBag.Length);
        }
        else
        {
            currentListLength = Char.myCharz().arrItemShop[currentTabIndex].Length;
        }
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    private void setTabSkill()
    {
        if (InventoryFrameActive) { OpenSkillPanel(); return; }
        ITEM_HEIGHT = 30;
        currentListLength = Char.myCharz().nClass.availableSkillTemplates.Length + 6;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = cmyLim;
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    private void setTabMapTrans()
    {
        ITEM_HEIGHT = 24;
        currentListLength = mapNames.Length;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        cmy = (cmtoY = 0);
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    private void setTabZone()
    {
        ITEM_HEIGHT = 24;
        currentListLength = GameScr.gI().zones.Length;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        cmy = (cmtoY = 0);
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    private void setTabBox()
    {
        if (BoxChestGridActive)
        {
            RefreshGridPanelBounds();
            cmy = cmtoY = Mathf.Clamp(cmyLast[currentTabIndex], 0, cmyLim);
            selected = GameCanvas.isTouch ? -1 : 0;
            return;
        }
        currentListLength = Char.myCharz().arrItemBox.Length;
        ITEM_HEIGHT = 24;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 9;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    private void setTabInventory(bool resetSelect)
    {
        if (BoxBagGridActive)
        {
            RefreshGridPanelBounds();
            cmy = cmtoY = Mathf.Clamp(cmyLast[currentTabIndex], 0, cmyLim);
            if (resetSelect)
            {
                selected = GameCanvas.isTouch ? -1 : GridPanelSelectedOffset;
            }
            return;
        }

        currentListLength = Char.myCharz().arrItemBody.Length + Char.myCharz().arrItemBag.Length;
        ITEM_HEIGHT = 24;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = 0);
        }
        if (resetSelect)
        {
            selected = (GameCanvas.isTouch ? (-1) : 0);
        }
    }

    private void setTabMap()
    {
        if (!isPaintMap)
        {
            return;
        }
        LoadMapPlanet(FindPlanetIndexForCurrentMap());
    }

    private void setTabTask()
    {
        cmyQuest = 0;
    }

    public void moveCamera()
    {
        if (timeShow > 0)
        {
            timeShow--;
        }
        if (justRelease && Equals(GameCanvas.panel) && typeShop == 2 && maxPageShop[currentTabIndex] > 1)
        {
            if (cmy < -50)
            {
                InfoDlg.showWait();
                justRelease = false;
                if (currPageShop[currentTabIndex] <= 0)
                {
                    Service.gI().kigui(4, -1, (sbyte)currentTabIndex, maxPageShop[currentTabIndex] - 1, -1);
                }
                else
                {
                    Service.gI().kigui(4, -1, (sbyte)currentTabIndex, currPageShop[currentTabIndex] - 1, -1);
                }
            }
            else if (cmy > cmyLim + 50)
            {
                justRelease = false;
                InfoDlg.showWait();
                if (currPageShop[currentTabIndex] >= maxPageShop[currentTabIndex] - 1)
                {
                    Service.gI().kigui(4, -1, (sbyte)currentTabIndex, 0, -1);
                }
                else
                {
                    Service.gI().kigui(4, -1, (sbyte)currentTabIndex, currPageShop[currentTabIndex] + 1, -1);
                }
            }
        }
        if (cmx != cmtoX && !pointerIsDowning)
        {
            cmvx = cmtoX - cmx << 2;
            cmdx += cmvx;
            cmx += cmdx >> 3;
            cmdx &= 15;
        }
        if (Math.abs(cmtoX - cmx) < 10)
        {
            cmx = cmtoX;
        }
        if (isClose)
        {
            isClose = false;
            cmtoX = wScroll;
        }
        if (cmtoX >= wScroll - 10 && cmx >= wScroll - 10 && position == 0)
        {
            isShow = false;
            cleanCombine();
            if (isChangeZone)
            {
                isChangeZone = false;
                if (Char.myCharz().cHP > 0 && Char.myCharz().statusMe != 14)
                {
                    InfoDlg.showWait();
                    if (type == 3)
                    {
                        Service.gI().requestChangeZone(selected, -1);
                    }
                    else if (type == 14)
                    {
                        Service.gI().requestMapSelect(selected);
                    }
                }
            }
            if (isSelectPlayerMenu)
            {
                isSelectPlayerMenu = false;
                int num = vPlayerMenu.size() - vPlayerMenu_id.size();
                if (Char.myCharz().charFocus != null)
                {
                    if (selected - num < 0)
                    {
                        Char.myCharz().charFocus.menuSelect = selected;
                    }
                    else
                    {
                        Char.myCharz().charFocus.menuSelect = short.Parse((string)vPlayerMenu_id.elementAt(selected - num));
                    }
                }
                ((Command)vPlayerMenu.elementAt(selected)).performAction();
            }
            vPlayerMenu.removeAllElements();
            vPlayerMenu_id.removeAllElements();
            charMenu = null;
        }
        if (cmRun != 0 && !pointerIsDowning)
        {
            cmtoY += cmRun / 100;
            if (cmtoY < 0)
            {
                cmtoY = 0;
            }
            else if (cmtoY > cmyLim)
            {
                cmtoY = cmyLim;
            }
            else
            {
                cmy = cmtoY;
            }
            cmRun = cmRun * 9 / 10;
            if (cmRun < 100 && cmRun > -100)
            {
                cmRun = 0;
            }
        }
        if (cmy != cmtoY && !pointerIsDowning)
        {
            cmvy = cmtoY - cmy << 2;
            cmdy += cmvy;
            cmy += cmdy >> 4;
            cmdy &= 15;
        }
        cmyLast[currentTabIndex] = cmy;
    }

    public void paintDetail(mGraphics g)
    {
        if (cp == null || cp.says == null)
        {
            return;
        }
        cp.paint(g);
        int num = cp.cx + 13;
        int num2 = cp.cy + 11;
        if (type == 15)
        {
            num += 5;
            num2 += 26;
        }
        if (type == 0 && currentTabIndex == 3)
        {
            if (isSearchClan)
            {
                num -= 5;
            }
            else if (partID != null || charInfo != null)
            {
                num = cp.cx + 21;
                num2 = cp.cy + 40;
            }
        }
        if (partID != null)
        {
            Part part = GameScr.parts[partID[0]];
            Part part2 = GameScr.parts[partID[1]];
            Part part3 = GameScr.parts[partID[2]];
            SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num + Char.CharInfo[0][0][1] + part.pi[Char.CharInfo[0][0][0]].dx, num2 - Char.CharInfo[0][0][2] + part.pi[Char.CharInfo[0][0][0]].dy, 0, 0);
            SmallImage.drawSmallImage(g, part2.pi[Char.CharInfo[0][1][0]].id, num + Char.CharInfo[0][1][1] + part2.pi[Char.CharInfo[0][1][0]].dx, num2 - Char.CharInfo[0][1][2] + part2.pi[Char.CharInfo[0][1][0]].dy, 0, 0);
            SmallImage.drawSmallImage(g, part3.pi[Char.CharInfo[0][2][0]].id, num + Char.CharInfo[0][2][1] + part3.pi[Char.CharInfo[0][2][0]].dx, num2 - Char.CharInfo[0][2][2] + part3.pi[Char.CharInfo[0][2][0]].dy, 0, 0);
        }
        else if (charInfo != null)
        {
            charInfo.paintCharBody(g, num + 5, num2 + 25, 1, 0, isPaintBag: true);
        }
        else if (idIcon != -1)
        {
            SmallImage.drawSmallImage(g, idIcon, cp.cx + 8, cp.cy + 2, 0, mGraphics.TOP | mGraphics.LEFT);
        }
        if (currItem != null && currItem.template.type != 5)
        {
            if (currItem.compare > 0)
            {
                g.drawImage(imgUp, num - 7, num2 + 13, 3);
                mFont.tahoma_7b_green.drawString(g, Res.abs(currItem.compare) + string.Empty, num + 1, num2 + 8, 0);
            }
            else if (currItem.compare < 0 && currItem.compare != -1)
            {
                g.drawImage(imgDown, num - 7, num2 + 13, 3);
                mFont.tahoma_7b_red.drawString(g, Res.abs(currItem.compare) + string.Empty, num + 1, num2 + 8, 0);
            }
        }
    }

    public void paintTop(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        g.setColor(0);
        if (currentListLength == 0)
        {
            return;
        }
        int num = (cmy + hScroll) / 24 + 1;
        if (num < hScroll / 24 + 1)
        {
            num = hScroll / 24 + 1;
        }
        if (num > currentListLength)
        {
            num = currentListLength;
        }
        int num2 = cmy / 24;
        if (num2 >= num)
        {
            num2 = num - 1;
        }
        if (num2 < 0)
        {
            num2 = 0;
        }
        for (int i = num2; i < num; i++)
        {
            int num3 = xScroll;
            int num4 = yScroll + i * ITEM_HEIGHT;
            int num5 = 24;
            int h = ITEM_HEIGHT - 1;
            int num6 = xScroll + num5;
            int num7 = yScroll + i * ITEM_HEIGHT;
            int num8 = wScroll - num5;
            int num9 = ITEM_HEIGHT - 1;
            g.setColor((i != selected) ? 15196114 : 16383818);
            g.fillRect(num6, num7, num8, num9);
            g.setColor((i != selected) ? 9993045 : 9541120);
            g.fillRect(num3, num4, num5, h);
            TopInfo topInfo = (TopInfo)vTop.elementAt(i);
            if (topInfo.headICON != -1)
            {
                SmallImage.drawSmallImage(g, topInfo.headICON, num3, num4, 0, 0);
            }
            else
            {
                Part part = GameScr.parts[topInfo.headID];
                SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num3 + part.pi[Char.CharInfo[0][0][0]].dx, num4 + num9 - 1, 0, mGraphics.BOTTOM | mGraphics.LEFT);
            }
            g.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
            if (topInfo.pId != Char.myCharz().charID)
            {
                mFont.tahoma_7b_green.drawString(g, topInfo.name, num6 + 5, num7, 0);
            }
            else
            {
                mFont.tahoma_7b_red.drawString(g, topInfo.name, num6 + 5, num7, 0);
            }
            mFont.tahoma_7_blue.drawString(g, topInfo.info, num6 + num8 - 5, num7 + 11, 1);
            mFont.tahoma_7_green2.drawString(g, mResources.rank + ": " + topInfo.rank + string.Empty, num6 + 5, num7 + 11, 0);
        }
        paintScrollArrow(g);
    }

    public void paint(mGraphics g)
    {
        if (InventoryFrameActive) { PaintInventoryFrame(g); return; }
        int offset = SyncLegacyPanelLayout();
        if (!legacySafeArea)
        {
            PaintLegacyPanel(g, true);
            return;
        }

        int paintOffset = offset + (position == 1 ? cmtoX - X : 0);
        var matrix = GUI.matrix;
        try
        {
            if (GameCanvas.panel.combineSuccess == -1) PaintLegacyBackdrop(g, offset);
            GUI.matrix = matrix * Matrix4x4.Translate(new Vector3(paintOffset * mGraphics.zoomLevel, 0, 0));
            PaintLegacyPanel(g, false);
        }
        finally { GUI.matrix = matrix; }
    }

    private bool legacySafeArea;
    private int legacyCloseWidth, legacyCloseHeight;
    private HorizontalAnchor LegacyEdge => position == 1 ? HorizontalAnchor.Right : HorizontalAnchor.Left;

    internal Rect PanelInputBounds
    {
        get
        {
            if (InventoryFrameActive && HudLayout.ControlBounds.width < GameCanvas.w)
                return HudLayout.GetRect(InventoryFrame.Root);
            int offset = InventoryFrameActive ? 0 : SyncLegacyPanelLayout();
            return new Rect(X + offset, Y, W, H);
        }
    }

    internal bool ContainsPanelPointer()
    {
        Rect bounds = PanelInputBounds;
        return GameCanvas.isPointer((int)bounds.x, (int)bounds.y, (int)bounds.width, (int)bounds.height);
    }

    private int SyncLegacyPanelLayout()
    {
        bool hasInsets = HudLayout.ControlBounds.width < GameCanvas.w;
        if (!hasInsets && !legacySafeArea) return 0;
        if (hasInsets && !legacySafeArea)
        {
            legacyCloseWidth = cmdClose.w;
            legacyCloseHeight = cmdClose.h;
        }
        else if (!hasInsets)
        {
            SetDefaultClosePosition();
            cmdClose.w = legacyCloseWidth;
            cmdClose.h = legacyCloseHeight;
        }
        legacySafeArea = hasInsets;

        bool compactBox = type == TYPE_BOX
            || (type == TYPE_BODY && GameCanvas.panel != null && (GameCanvas.panel.type == TYPE_BOX || GameCanvas.panel.type == TYPE_SHOP));
        int preferredWidth = compactBox
            ? Mathf.Clamp(Mathf.RoundToInt(HudLayout.GetRect(InventoryFrame.Root).width), 140, Mathf.Min(WIDTH_PANEL + 16, Mathf.Max(140, (GameCanvas.w - 16) / 2)))
            : WIDTH_PANEL + 42;
        bool paired = GameCanvas.panel2 != null && GameCanvas.panel2.isShow;
        Rect dock = hasInsets ? HudLayout.DockPanel(LegacyEdge, preferredWidth, paired) : new Rect(0, 0, preferredWidth, GameCanvas.h);
        int nextWidth = (int)dock.width;
        int nextX = position == 1 ? GameCanvas.w - nextWidth + 2 : 0;
        if (W != nextWidth || X != nextX)
        {
            if (position == 1)
            {
                cmx += nextX - X;
                cmtoX += nextX - X;
            }
            else
            {
                if (cmx > 0) cmx = Mathf.Max(0, cmx + nextWidth - W);
                if (cmtoX > 0) cmtoX = Mathf.Max(0, cmtoX + nextWidth - W);
            }
            X = nextX;
            W = nextWidth;
            xScroll = X + 2;
            wScroll = W - 4;
            if (compactBox && currentTabName.Length > 1)
            {
                TAB_W = Mathf.Max(40, (wScroll - 2) / currentTabName.Length);
                startTabPos = xScroll + 1;
            }
            else
            {
                TAB_W = W / 7 - 1 + (currentTabName.Length < 5 ? 5 : 0);
                startTabPos = xScroll + wScroll / 2 - currentTabName.Length * TAB_W / 2;
            }
        }

        if (hasInsets && cmdClose.img != null)
        {
            cmdClose.w = cmdClose.img.getWidth();
            cmdClose.h = cmdClose.img.getHeight();
            cmdClose.x = X + W - cmdClose.w - 3;
            cmdClose.y = 3;
        }
        return hasInsets ? (int)dock.x - X : 0;
    }

    private void PaintLegacyBackdrop(mGraphics g, int offset)
    {
        Rect dock = new Rect(X + offset, Y, W, H);
        Rect backdrop = HudLayout.PanelBackdrop(dock, LegacyEdge);
        // The frame follows the legacy opening/closing animation; the bleed travels with it.
        int animation = (position == 1 ? cmtoX : 0) - cmx;
        int left = (int)backdrop.x + animation;
        GameScr.resetTranslate(g);
        InventoryFrame.Clip(g, HudLayout.ScreenBounds);
        GameCanvas.paintz.paintFrameSimple(left, Y, (int)backdrop.width, H, g);
        g.setColor(InventoryFrame.SlotBackground);
        g.fillRect(left + 1, Y + 1, (int)backdrop.width - 2, 49);
        if (ShowsLegacyMoney)
        {
            g.setColor(InventoryFrame.MoneyBackground);
            g.fillRect(left + 1, H - 20, (int)backdrop.width - 2, 19);
        }
    }

    private void PaintLegacyPanel(mGraphics g, bool paintFrame)
    {
        g.translate(-g.getTranslateX(), -g.getTranslateY() + mGraphics.addYWhenOpenKeyBoard);
        g.translate(-cmx, 0);
        g.translate(X, Y);
        if (GameCanvas.panel.combineSuccess != -1)
        {
            if (Equals(GameCanvas.panel))
            {
                paintCombineEff(g);
            }
            return;
        }
        if (paintFrame) GameCanvas.paintz.paintFrameSimple(X, Y, W, H, g);
        try
        {
            paintTopInfo(g);
        }
        catch (Exception)
        {
        }
        paintBottomMoneyInfo(g);
        if (!paintFrame) g.setClip(X + 1, Y, W - 2, H);
        paintTab(g);
        switch (type)
        {
            case 0:
                if (currentTabIndex == 0)
                {
                    paintTask(g);
                }
                if (currentTabIndex == 1)
                {
                    paintInventory(g);
                }
                if (currentTabIndex == 2)
                {
                    PaintSkillPanel(g);
                }
                if (currentTabIndex == 3)
                {
                    if (mainTabName.Length == 4)
                    {
                        paintTools(g);
                    }
                    else
                    {
                        paintClans(g);
                    }
                }
                if (currentTabIndex == 5)
                {
                    paintBox(g);
                }
                if (currentTabIndex == 6)
                {
                    paintTools(g);
                }
                break;
            case 1:
                paintShop(g);
                break;
            case 2:
                if (currentTabIndex == 0)
                {
                    PaintBoxChestGrid(g);
                }
                else if (currentTabIndex == 1)
                {
                    PaintBoxBagGrid(g);
                }
                else if (BoxDetailTabActive)
                {
                    PaintBoxDetailTab(g);
                }
                break;
            case 3:
                paintZone(g);
                break;
            case 4:
                paintMap(g);
                break;
            case 7:
                if (BoxDetailTabActive) PaintBoxDetailTab(g);
                else if (BoxBagGridActive) PaintBoxBagGrid(g);
                else paintInventory(g);
                break;
            case 8:
                paintLogChat(g);
                break;
            case 9:
                paintArchivement(g);
                break;
            case 10:
                paintPlayerMenu(g);
                break;
            case 11:
                paintFriend(g);
                break;
            case 12:
                if (currentTabIndex == 0)
                {
                    paintCombine(g);
                }
                if (currentTabIndex == 1)
                {
                    paintInventory(g);
                }
                break;
            case 13:
                if (currentTabIndex == 0)
                {
                    if (Equals(GameCanvas.panel))
                    {
                        PaintTradeBag(g);
                    }
                    else
                    {
                        paintGiaoDich(g, isMe: false);
                    }
                }
                if (currentTabIndex == 1)
                {
                    paintGiaoDich(g, isMe: true);
                }
                if (currentTabIndex == 2)
                {
                    paintGiaoDich(g, isMe: false);
                }
                break;
            case 14:
                paintMapTrans(g);
                break;
            case 15:
                paintTop(g);
                break;
            case 16:
                paintEnemy(g);
                break;
            case 17:
                paintShop(g);
                break;
            case 18:
                paintFlagChange(g);
                break;
            case 20:
                paintAccount(g);
                break;
            case 22:
                paintAuto(g);
                break;
            case 23:
                paintGameInfo(g);
                break;
            case 24:
                paintGameSubInfo(g);
                break;
            case 25:
                paintSpeacialSkill(g);
                break;
        }
        GameScr.resetTranslate(g);
        if (!paintFrame && position == 1) g.translate(X - cmtoX, 0);
        paintDetail(g);
        if (cmx == cmtoX && !GameCanvas.menu.showMenu)
        {
            if (IsModernShopOrBoxPanel)
            {
                Rect closeRect = new Rect(X + W - 21, 3, 18, 18);
                cmdClose.x = (int)closeRect.x;
                cmdClose.y = (int)closeRect.y;
                cmdClose.w = (int)closeRect.width;
                cmdClose.h = (int)closeRect.height;
                InventoryFrame.Clip(g, new Rect(X, Y, W, H));
                InventoryFrame.Rounded(g, closeRect, InventoryFrame.EquipmentBackground);
                g.drawImage(imgX, (int)closeRect.center.x, (int)closeRect.center.y, mGraphics.HCENTER | mGraphics.VCENTER);
            }
            else
            {
                cmdClose.paint(g);
            }
        }
        if (tabIcon != null && tabIcon.isShow)
        {
            tabIcon.paint(g);
        }
        g.translate(-g.getTranslateX(), -g.getTranslateY());
        g.translate(X, Y);
        g.translate(-cmx, 0);
        InventoryFrame.Clip(g, HudLayout.ScreenBounds);
    }

    private void paintShop(mGraphics g)
    {
        try
        {
            if (type == 1 && currentTabIndex == currentTabName.Length - 1 && GameCanvas.panel2 == null && typeShop != 2)
            {
                paintInventory(g);
                return;
            }
            g.setColor(16711680);
            g.setClip(xScroll, yScroll, wScroll, hScroll);
            if (typeShop == 2 && Equals(GameCanvas.panel))
            {
                if (currentTabIndex <= 3 && GameCanvas.isTouch)
                {
                    if (cmy < -50)
                    {
                        GameCanvas.paintShukiren(xScroll + wScroll / 2, yScroll + 30, g);
                    }
                    else if (cmy < 0)
                    {
                        mFont.tahoma_7_grey.drawString(g, mResources.getDown, xScroll + wScroll / 2, yScroll + 15, 2);
                    }
                    else if (cmyLim >= 0)
                    {
                        if (cmy > cmyLim + 50)
                        {
                            GameCanvas.paintShukiren(xScroll + wScroll / 2, yScroll + hScroll - 30, g);
                        }
                        else if (cmy > cmyLim)
                        {
                            mFont.tahoma_7_grey.drawString(g, mResources.getUp, xScroll + wScroll / 2, yScroll + hScroll - 25, 2);
                        }
                    }
                }
                if (Char.myCharz().arrItemShop[currentTabIndex].Length == 0 && type != 17)
                {
                    mFont.tahoma_7_grey.drawString(g, mResources.notYetSell, xScroll + wScroll / 2, yScroll + hScroll / 2 - 10, 2);
                    return;
                }
            }
            g.translate(0, -cmy);
            Item[] array = Char.myCharz().arrItemShop[currentTabIndex];
            if (typeShop == 2 && (currentTabIndex == 6 || type == 17))
            {
                array = Char.myCharz().arrItemShop[4];
                if (array.Length == 0)
                {
                    mFont.tahoma_7_grey.drawString(g, mResources.notYetSell, xScroll + wScroll / 2, yScroll + hScroll / 2 - 10, 2);
                    return;
                }
            }
            int num = array.Length;
            for (int i = 0; i < num; i++)
            {
                int num2 = xScroll + 26;
                int num3 = yScroll + i * ITEM_HEIGHT;
                int num4 = wScroll - 26;
                int h = ITEM_HEIGHT - 1;
                int num5 = xScroll;
                int num6 = yScroll + i * ITEM_HEIGHT;
                int num7 = 24;
                int num8 = ITEM_HEIGHT - 1;
                if (num3 - cmy > yScroll + hScroll || num3 - cmy < yScroll - ITEM_HEIGHT)
                {
                    continue;
                }
                InventoryFrame.PaintSection(g, new Rect(xScroll, num3, wScroll, h), (i != selected) ? InventoryFrame.EquipmentBackground : InventoryFrame.Accent);
                InventoryFrame.Rounded(g, new Rect(num5 + 2, num6 + 1, num7 - 2, num8 - 2), (i != selected) ? InventoryFrame.SlotBackground : 9541120);
                Item item = array[i];
                if (item != null)
                {
                    string text = string.Empty;
                    mFont mFont2 = mFont.tahoma_7_green2;
                    if (item.isMe != 0 && typeShop == 2 && currentTabIndex <= 3 && !Equals(GameCanvas.panel2) && item.template.name.Length < 20)
                    {
                        mFont2 = mFont.tahoma_7b_green;
                    }
                    if (item.itemOption != null)
                    {
                        for (int j = 0; j < item.itemOption.Length; j++)
                        {
                            if (item.itemOption[j].optionTemplate.id == 72)
                            {
                                text = " [+" + item.itemOption[j].param + "]";
                            }
                            if (item.itemOption[j].optionTemplate.id == 41)
                            {
                                if (item.itemOption[j].param == 1)
                                {
                                    mFont2 = GetFont(0);
                                }
                                else if (item.itemOption[j].param == 2)
                                {
                                    mFont2 = GetFont(2);
                                }
                                else if (item.itemOption[j].param == 3)
                                {
                                    mFont2 = GetFont(8);
                                }
                                else if (item.itemOption[j].param == 4)
                                {
                                    mFont2 = GetFont(7);
                                }
                            }
                        }
                    }
                    mFont2.drawString(g, item.template.name + text, num2 + 5, num3 + 6, 0);
                    if (item.buySpec > 0)
                    {
                        SmallImage.drawSmallImage(g, item.iconSpec, num2 + num4 - 12, num3 + 11, 0, 3);
                        mFont.tahoma_7b_blue.drawString(g, Res.formatNumber(item.buySpec), num2 + num4 - 22, num3 + 6, mFont.RIGHT);
                    }
                    if (item.buyCoin != 0 || item.buyGold != 0)
                    {
                        if (typeShop != 2 && item.powerRequire == 0)
                        {
                            if (item.buyCoin > 0 && item.buyGold > 0)
                            {
                                if (item.buyCoin > 0)
                                {
                                    g.drawImage(imgXu, num2 + num4 - 12, num3 + 7, 3);
                                    mFont.tahoma_7b_dark.drawString(g, Res.formatNumber(item.buyCoin), num2 + num4 - 22, num3 + 1, mFont.RIGHT);
                                }
                                if (item.buyGold > 0)
                                {
                                    g.drawImage(imgLuong, num2 + num4 - 12, num3 + 7 + 11, 3);
                                    mFont.tahoma_7b_green.drawString(g, Res.formatNumber(item.buyGold), num2 + num4 - 22, num3 + 12, mFont.RIGHT);
                                }
                            }
                            else
                            {
                                if (item.buyCoin > 0)
                                {
                                    g.drawImage(imgXu, num2 + num4 - 12, num3 + 11, 3);
                                    mFont.tahoma_7b_dark.drawString(g, Res.formatNumber(item.buyCoin), num2 + num4 - 22, num3 + 6, mFont.RIGHT);
                                }
                                if (item.buyGold > 0)
                                {
                                    g.drawImage(imgLuong, num2 + num4 - 12, num3 + 11, 3);
                                    mFont.tahoma_7b_green.drawString(g, Res.formatNumber(item.buyGold), num2 + num4 - 22, num3 + 6, mFont.RIGHT);
                                }
                            }
                        }
                        if (typeShop == 2 && currentTabIndex <= 3 && !Equals(GameCanvas.panel2))
                        {
                            if (item.buyCoin > 0 && item.buyGold > 0)
                            {
                                if (item.buyCoin > 0)
                                {
                                    g.drawImage(imgXu, num2 + num4 - 12, num3 + 7, 3);
                                    mFont2 = ((Char.myCharz().xu >= item.buyCoin) ? mFont.tahoma_7b_dark : mFont.tahoma_7b_red);
                                    mFont2.drawString(g, Res.formatNumber2(item.buyCoin), num2 + num4 - 22, num3 + 1, mFont.RIGHT);
                                }
                                if (item.buyGold > 0)
                                {
                                    g.drawImage(imgLuong, num2 + num4 - 12, num3 + 7 + 11, 3);
                                    mFont2 = ((Char.myCharz().luong >= item.buyGold) ? mFont.tahoma_7b_green : mFont.tahoma_7b_red);
                                    mFont2.drawString(g, Res.formatNumber2(item.buyGold), num2 + num4 - 22, num3 + 12, mFont.RIGHT);
                                }
                            }
                            else
                            {
                                if (item.buyCoin > 0)
                                {
                                    g.drawImage(imgXu, num2 + num4 - 12, num3 + 7, 3);
                                    mFont2 = ((Char.myCharz().xu >= item.buyCoin) ? mFont.tahoma_7b_dark : mFont.tahoma_7b_red);
                                    mFont2.drawString(g, Res.formatNumber2(item.buyCoin), num2 + num4 - 22, num3 + 1, mFont.RIGHT);
                                }
                                if (item.buyGold > 0)
                                {
                                    g.drawImage(imgLuong, num2 + num4 - 12, num3 + 7, 3);
                                    mFont2 = ((Char.myCharz().luong >= item.buyGold) ? mFont.tahoma_7b_green : mFont.tahoma_7b_red);
                                    mFont2.drawString(g, Res.formatNumber2(item.buyGold), num2 + num4 - 22, num3 + 1, mFont.RIGHT);
                                }
                                try
                                {
                                    mFont2 = mFont.tahoma_7b_green;
                                    if (!Char.myCharz().cName.Equals(item.nameNguoiKyGui))
                                    {
                                        mFont2 = mFont.tahoma_7b_green;
                                    }
                                    mFont2.drawString(g, item.nameNguoiKyGui, num2 + num4 - 6, num3 + 1 + mFont.tahoma_7b_red.getHeight(), mFont.RIGHT);
                                }
                                catch (Exception)
                                {
                                }
                            }
                        }
                    }
                    SmallImage.drawSmallImage(g, item.template.iconID, num5 + num7 / 2, num6 + num8 / 2, 0, 3);
                    if (item.quantity > 1)
                    {
                        mFont.tahoma_7_yellow.drawString(g, string.Empty + item.quantity, num5 + num7, num6 + num8 - mFont.tahoma_7_yellow.getHeight(), 1);
                    }
                    if (item.newItem && GameCanvas.gameTick % 10 > 5)
                    {
                        g.drawImage(imgNew, num5 + num7 / 2, num3 + 19, 3);
                    }
                }
                if (typeShop != 2 || (!Equals(GameCanvas.panel2) && currentTabIndex != 4) || item.buyType == 0)
                {
                    continue;
                }
                if (item.buyType == 1)
                {
                    mFont.tahoma_7_green.drawString(g, mResources.dangban, num2 + num4 - 6, num3 + 1, mFont.RIGHT);
                    if (item.buyCoin != -1)
                    {
                        g.drawImage(imgXu, num2 + num4 - 12, num3 + 19, 3);
                        mFont.tahoma_7b_dark.drawString(g, Res.formatNumber2(item.buyCoin), num2 + num4 - 22, num3 + 13, mFont.RIGHT);
                    }
                    else if (item.buyGold != -1)
                    {
                        g.drawImage(imgLuong, num2 + num4 - 12, num3 + 17, 3);
                        mFont.tahoma_7b_green.drawString(g, Res.formatNumber2(item.buyGold), num2 + num4 - 22, num3 + 11, mFont.RIGHT);
                    }
                }
                else if (item.buyType == 2)
                {
                    mFont.tahoma_7b_blue.drawString(g, mResources.daban, num2 + num4 - 6, num3 + 1, mFont.RIGHT);
                    if (item.buyCoin != -1)
                    {
                        g.drawImage(imgXu, num2 + num4 - 12, num3 + 17, 3);
                        mFont.tahoma_7b_dark.drawString(g, Res.formatNumber2(item.buyCoin), num2 + num4 - 22, num3 + 11, mFont.RIGHT);
                    }
                    else if (item.buyGold != -1)
                    {
                        g.drawImage(imgLuong, num2 + num4 - 12, num3 + 17, 3);
                        mFont.tahoma_7b_green.drawString(g, Res.formatNumber2(item.buyGold), num2 + num4 - 22, num3 + 11, mFont.RIGHT);
                    }
                }
            }
            PaintModernScrollRail(g);
        }
        catch (Exception)
        {
        }
    }

    private void paintAuto(mGraphics g)
    {
    }

    private void paintScrollArrow(mGraphics g)
    {
        g.translate(-g.getTranslateX(), -g.getTranslateY());
        if ((cmy > 24 && currentListLength > 0) || (Equals(GameCanvas.panel) && typeShop == 2 && maxPageShop[currentTabIndex] > 1))
        {
            g.drawRegion(Mob.imgHP, 0, 0, 9, 6, 1, xScroll + wScroll - 12, yScroll + 3, 0);
        }
        if ((cmy < cmyLim && currentListLength > 0) || (Equals(GameCanvas.panel) && typeShop == 2 && maxPageShop[currentTabIndex] > 1))
        {
            g.drawRegion(Mob.imgHP, 0, 0, 9, 6, 0, xScroll + wScroll - 12, yScroll + hScroll - 8, 0);
        }
    }

    private void paintTools(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        for (int i = 0; i < currentListLength; i++)
        {
            int num = xScroll;
            int num2 = yScroll + i * ITEM_HEIGHT;
            int num3 = wScroll - 1;
            int h = ITEM_HEIGHT - 1;
            if (num2 - cmy > yScroll + hScroll || num2 - cmy < yScroll - ITEM_HEIGHT)
            {
                continue;
            }
            g.setColor((i != selected) ? 15196114 : 16383818);
            g.fillRect(num, num2, num3, h);
            int tool = InventoryToolIndex(i);
            string label = strTool[tool];
            if (label == mResources.change_account) label = GuestCredentials.AccountMenuLabel;
            mFont.tahoma_7b_dark.drawString(g, label, xScroll + wScroll / 2, num2 + 6, mFont.CENTER);
            if (!label.Equals(mResources.gameInfo))
            {
                continue;
            }
            for (int j = 0; j < vGameInfo.size(); j++)
            {
                if (!((GameInfo)vGameInfo.elementAt(j)).hasRead)
                {
                    if (GameCanvas.gameTick % 20 > 10)
                    {
                        g.drawImage(imgNew, num + 10, num2 + 10, 3);
                    }
                    break;
                }
            }
        }
        paintScrollArrow(g);
    }

    private void paintGameSubInfo(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        for (int i = 0; i < contenInfo.Length; i++)
        {
            _ = xScroll;
            int num = yScroll + i * 15;
            _ = wScroll;
            _ = ITEM_HEIGHT;
            if (num - cmy <= yScroll + hScroll && num - cmy >= yScroll - ITEM_HEIGHT)
            {
                mFont.tahoma_7b_dark.drawString(g, contenInfo[i], xScroll + 5, num + 6, mFont.LEFT);
            }
        }
        paintScrollArrow(g);
    }

    private void paintGameInfo(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        for (int i = 0; i < vGameInfo.size(); i++)
        {
            GameInfo gameInfo = (GameInfo)vGameInfo.elementAt(i);
            int num = xScroll;
            int num2 = yScroll + i * ITEM_HEIGHT;
            int num3 = wScroll - 1;
            int h = ITEM_HEIGHT - 1;
            if (num2 - cmy <= yScroll + hScroll && num2 - cmy >= yScroll - ITEM_HEIGHT)
            {
                g.setColor((i != selected) ? 15196114 : 16383818);
                g.fillRect(num, num2, num3, h);
                mFont.tahoma_7b_dark.drawString(g, gameInfo.main, xScroll + wScroll / 2, num2 + 6, mFont.CENTER);
                if (!gameInfo.hasRead && GameCanvas.gameTick % 20 > 10)
                {
                    g.drawImage(imgNew, num + 10, num2 + 10, 3);
                }
            }
        }
        paintScrollArrow(g);
    }



    private void paintMapTrans(mGraphics g)
    {
        g.setColor(16711680);
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        for (int i = 0; i < mapNames.Length; i++)
        {
            _ = xScroll;
            int num = yScroll + i * ITEM_HEIGHT;
            _ = wScroll;
            int h = ITEM_HEIGHT - 1;
            _ = xScroll;
            _ = yScroll;
            _ = ITEM_HEIGHT;
            _ = ITEM_HEIGHT;
            if (num - cmy <= yScroll + hScroll && num - cmy >= yScroll - ITEM_HEIGHT)
            {
                g.setColor((i != selected) ? 15196114 : 16383818);
                g.fillRect(xScroll, num, wScroll, h);
                mFont.tahoma_7b_blue.drawString(g, mapNames[i], 5, num + 1, 0);
                mFont.tahoma_7_grey.drawString(g, planetNames[i], 5, num + 11, 0);
            }
        }
        paintScrollArrow(g);
    }

    private void paintZone(mGraphics g)
    {
        g.setColor(16711680);
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        int[] zones = GameScr.gI().zones;
        int[] pts = GameScr.gI().pts;
        for (int i = 0; i < pts.Length; i++)
        {
            int num = xScroll + 36;
            int num2 = yScroll + i * ITEM_HEIGHT;
            int num3 = wScroll - 36;
            int h = ITEM_HEIGHT - 1;
            int num4 = xScroll;
            int y = yScroll + i * ITEM_HEIGHT;
            int num5 = 34;
            int h2 = ITEM_HEIGHT - 1;
            if (num2 - cmy > yScroll + hScroll || num2 - cmy < yScroll - ITEM_HEIGHT)
            {
                continue;
            }
            g.setColor((i != selected) ? 15196114 : 16383818);
            g.fillRect(num, num2, num3, h);
            g.setColor(zoneColor[pts[i]]);
            g.fillRect(num4, y, num5, h2);
            if (zones[i] != -1)
            {
                if (pts[i] != 1)
                {
                    mFont.tahoma_7_yellow.drawString(g, zones[i] + string.Empty, num4 + num5 / 2, num2 + 6, mFont.CENTER);
                }
                else
                {
                    mFont.tahoma_7_grey.drawString(g, zones[i] + string.Empty, num4 + num5 / 2, num2 + 6, mFont.CENTER);
                }
                mFont.tahoma_7_green2.drawString(g, GameScr.gI().numPlayer[i] + "/" + GameScr.gI().maxPlayer[i], num + 5, num2 + 6, 0);
            }
            if (GameScr.gI().rankName1[i] != null)
            {
                mFont.tahoma_7_grey.drawString(g, GameScr.gI().rankName1[i] + "(Top " + GameScr.gI().rank1[i] + ")", num + num3 - 2, num2 + 1, mFont.RIGHT);
                mFont.tahoma_7_grey.drawString(g, GameScr.gI().rankName2[i] + "(Top " + GameScr.gI().rank2[i] + ")", num + num3 - 2, num2 + 11, mFont.RIGHT);
            }
        }
        paintScrollArrow(g);
    }

    private void paintSpeacialSkill(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        g.setColor(0);
        if (currentListLength == 0)
        {
            return;
        }
        int num = (cmy + hScroll) / 24 + 1;
        if (num < hScroll / 24 + 1)
        {
            num = hScroll / 24 + 1;
        }
        if (num > currentListLength)
        {
            num = currentListLength;
        }
        int num2 = cmy / 24;
        if (num2 >= num)
        {
            num2 = num - 1;
        }
        if (num2 < 0)
        {
            num2 = 0;
        }
        for (int i = num2; i < num; i++)
        {
            int num3 = xScroll;
            int num4 = yScroll + i * ITEM_HEIGHT;
            int num5 = 24;
            int num6 = ITEM_HEIGHT - 1;
            int num7 = xScroll + num5;
            int num8 = yScroll + i * ITEM_HEIGHT;
            int num9 = wScroll - num5;
            int h = ITEM_HEIGHT - 1;
            g.setColor((i != selected) ? 15196114 : 16383818);
            g.fillRect(num7, num8, num9, h);
            g.setColor((i != selected) ? 9993045 : 9541120);
            g.fillRect(num3, num4, num5, num6);
            SmallImage.drawSmallImage(g, Char.myCharz().imgSpeacialSkill[currentTabIndex][i], num3 + num5 / 2, num4 + num6 / 2, 0, 3);
            string[] array = mFont.tahoma_7_grey.splitFontArray(Char.myCharz().infoSpeacialSkill[currentTabIndex][i], 140);
            for (int j = 0; j < array.Length; j++)
            {
                mFont.tahoma_7_grey.drawString(g, array[j], num7 + 5, num8 + 1 + j * 11, 0);
            }
        }
        paintScrollArrow(g);
    }

    private void paintBox(mGraphics g)
    {
        g.setColor(16711680);
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        Item[] arrItemBox = Char.myCharz().arrItemBox;
        int num = arrItemBox.Length;
        for (int i = 0; i < num; i++)
        {
            int num2 = xScroll + 36;
            int num3 = yScroll + i * ITEM_HEIGHT;
            int num4 = wScroll - 36;
            int h = ITEM_HEIGHT - 1;
            int num5 = xScroll;
            int num6 = yScroll + i * ITEM_HEIGHT;
            int num7 = 34;
            int num8 = ITEM_HEIGHT - 1;
            if (num3 - cmy > yScroll + hScroll || num3 - cmy < yScroll - ITEM_HEIGHT)
            {
                continue;
            }
            InventoryFrame.PaintSection(g, new Rect(xScroll, num3, wScroll, h), (i != selected) ? InventoryFrame.EquipmentBackground : InventoryFrame.Accent);
            Item item = arrItemBox[i];
            int boxIconColor = (i != selected) ? InventoryFrame.SlotBackground : 9541120;
            if (item != null)
            {
                if (item.isHaveOption(34))
                {
                    boxIconColor = (i != selected) ? color1[0] : color2[0];
                }
                else if (item.isHaveOption(35))
                {
                    boxIconColor = (i != selected) ? color1[1] : color2[1];
                }
                else if (item.isHaveOption(36))
                {
                    boxIconColor = (i != selected) ? color1[2] : color2[2];
                }
            }
            InventoryFrame.Rounded(g, new Rect(num5 + 2, num6 + 1, num7 - 2, num8 - 2), boxIconColor);
            if (item == null)
            {
                continue;
            }
            string text = string.Empty;
            if (item.itemOption != null)
            {
                for (int j = 0; j < item.itemOption.Length; j++)
                {
                    if (item.itemOption[j].optionTemplate.id == 72)
                    {
                        text = " [" + item.itemOption[j].getOptionString() + "]";
                    }
                    if (item.itemOption[j].optionTemplate.id == 107)
                    {
                        mFont mFont2 = ((!GameCanvas.lowGraphic) ? mFont.tahoma_7b_dark : mFont.tahoma_7);
                        mFont2.drawString(g, item.itemOption[j].param.ToString(), num2 + 157, num3 + 7, 0);
                        g.drawImage(imgStar, mFont2.getWidth("") + num2 + 167, num3 + 5);
                    }
                }
            }
            mFont.tahoma_7_green2.drawString(g, text + item.template.name, num2 + 5, num3 + 1, 0);
            string text2 = string.Empty;
            if (item.itemOption != null)
            {
                if (item.itemOption.Length != 0 && item.itemOption[0] != null)
                {
                    text2 += item.itemOption[0].getOptionString();
                }
                mFont mFont3 = mFont.tahoma_7_blue;
                if (item.compare < 0 && item.template.type != 5)
                {
                    mFont3 = mFont.tahoma_7_red;
                }
                if (item.itemOption.Length > 1)
                {
                    for (int k = 1; k < item.itemOption.Length; k++)
                    {
                        if (item.itemOption[k] != null && item.itemOption[k].optionTemplate.id != 102 && item.itemOption[k].optionTemplate.id != 107)
                        {
                            text2 = text2 + "," + item.itemOption[k].getOptionString();
                        }
                    }
                }
                mFont3.drawString(g, text2, num2 + 5, num3 + 11, mFont.LEFT);
            }
            SmallImage.drawSmallImage(g, item.template.iconID, num5 + num7 / 2 - ((item.quantity > 1) ? 8 : 0), num6 + num8 / 2, 0, 3);
            if (item.quantity > 1)
            {
                mFont.tahoma_7_yellow.drawString(g, "x" + item.quantity, num5 + num7, num6 + 13, 1);
            }
        }
        PaintModernScrollRail(g);
    }

    public Member getCurrMember()
    {
        if (selected < 2)
        {
            return null;
        }
        if (selected > ((member == null) ? myMember.size() : member.size()) + 1)
        {
            return null;
        }
        if (member != null)
        {
            return (Member)member.elementAt(selected - 2);
        }
        return (Member)myMember.elementAt(selected - 2);
    }

    public ClanMessage getCurrMessage()
    {
        if (selected < 2)
        {
            return null;
        }
        if (selected > ClanMessage.vMessage.size() + 1)
        {
            return null;
        }
        return (ClanMessage)ClanMessage.vMessage.elementAt(selected - 2);
    }

    public Clan getCurrClan()
    {
        if (selected < 2)
        {
            return null;
        }
        if (selected > clans.Length + 1)
        {
            return null;
        }
        return clans[selected - 2];
    }

    private void paintLogChat(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        g.setColor(0);
        if (logChat.size() == 0)
        {
            mFont.tahoma_7_green2.drawString(g, mResources.no_msg, xScroll + wScroll / 2, yScroll + hScroll / 2 - mFont.tahoma_7.getHeight() / 2 + 24, 2);
        }
        for (int i = 0; i < currentListLength; i++)
        {
            int num = xScroll;
            int num2 = yScroll + i * ITEM_HEIGHT;
            int num3 = 24;
            int h = ITEM_HEIGHT - 1;
            int num4 = xScroll + num3;
            int num5 = yScroll + i * ITEM_HEIGHT;
            int num6 = wScroll - num3;
            int num7 = ITEM_HEIGHT - 1;
            if (i == 0)
            {
                g.setColor(15196114);
                g.fillRect(num, num5, wScroll, num7);
                g.drawImage((i != selected) ? GameScr.imgLbtn2 : GameScr.imgLbtnFocus2, xScroll + wScroll - 5, num5 + 2, StaticObj.TOP_RIGHT);
                ((i != selected) ? mFont.tahoma_7b_dark : mFont.tahoma_7b_green2).drawString(g, (!isViewChatServer) ? mResources.on : mResources.off, xScroll + wScroll - 22, num5 + 7, 2);
                mFont.tahoma_7_grey.drawString(g, (!isViewChatServer) ? mResources.onPlease : mResources.offPlease, xScroll + 5, num5 + num7 / 2 - 4, mFont.LEFT);
                continue;
            }
            g.setColor((i != selected) ? 15196114 : 16383818);
            g.fillRect(num4, num5, num6, num7);
            g.setColor((i != selected) ? 9993045 : 9541120);
            g.fillRect(num, num2, num3, h);
            InfoItem infoItem = (InfoItem)logChat.elementAt(i - 1);
            if (infoItem.charInfo.headICON != -1)
            {
                SmallImage.drawSmallImage(g, infoItem.charInfo.headICON, num, num2, 0, 0);
            }
            else
            {
                Part part = GameScr.parts[infoItem.charInfo.head];
                SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num + part.pi[Char.CharInfo[0][0][0]].dx, num2 + part.pi[Char.CharInfo[0][0][0]].dy, 0, 0);
            }
            g.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
            _ = mFont.tahoma_7b_dark;
            mFont.tahoma_7b_green2.drawString(g, infoItem.charInfo.cName, num4 + 5, num5, 0);
            mFont.tahoma_7_blue.drawString(g, Res.split(infoItem.s, "|", 0)[2], num4 + 5, num5 + 11, 0);
        }
        paintScrollArrow(g);
    }

    private void paintFlagChange(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        g.setColor(0);
        for (int i = 0; i < currentListLength; i++)
        {
            int num = xScroll + 26;
            int num2 = yScroll + i * ITEM_HEIGHT;
            int num3 = wScroll - 26;
            int h = ITEM_HEIGHT - 1;
            int num4 = xScroll;
            int num5 = yScroll + i * ITEM_HEIGHT;
            int num6 = 24;
            int num7 = ITEM_HEIGHT - 1;
            if (num2 - cmy > yScroll + hScroll || num2 - cmy < yScroll - ITEM_HEIGHT)
            {
                continue;
            }
            g.setColor((i != selected) ? 15196114 : 16383818);
            g.fillRect(num, num2, num3, h);
            g.setColor((i != selected) ? 9993045 : 9541120);
            g.fillRect(num4, num5, num6, num7);
            Item item = (Item)vFlag.elementAt(i);
            if (item == null)
            {
                continue;
            }
            mFont.tahoma_7_green2.drawString(g, item.template.name, num + 5, num2 + 1, 0);
            string[] description = flagDescriptionLines[i];
            if (description != null)
            {
                for (int line = 0; line < description.Length; line++)
                {
                    mFont.tahoma_7_blue.drawString(g, description[line], num + 5, num2 + 11 + line * 10, 0);
                }
            }
            if (item.itemOption != null && item.itemOption.Length >= 1)
            {
                SmallImage.drawSmallImage(g, item.template.iconID, num4 + num6 / 2, num5 + num7 / 2, 0, 3);
            }
        }
        paintScrollArrow(g);
    }

    private void paintEnemy(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        g.setColor(0);
        if (currentListLength == 0)
        {
            mFont.tahoma_7_green2.drawString(g, mResources.no_enemy, xScroll + wScroll / 2, yScroll + hScroll / 2 - mFont.tahoma_7.getHeight() / 2, 2);
            return;
        }
        for (int i = 0; i < currentListLength; i++)
        {
            int num = xScroll;
            int num2 = yScroll + i * ITEM_HEIGHT;
            int num3 = 24;
            int h = ITEM_HEIGHT - 1;
            int num4 = xScroll + num3;
            int num5 = yScroll + i * ITEM_HEIGHT;
            int num6 = wScroll - num3;
            int h2 = ITEM_HEIGHT - 1;
            g.setColor((i != selected) ? 15196114 : 16383818);
            g.fillRect(num4, num5, num6, h2);
            g.setColor((i != selected) ? 9993045 : 9541120);
            g.fillRect(num, num2, num3, h);
            InfoItem infoItem = (InfoItem)vEnemy.elementAt(i);
            if (infoItem.charInfo.headICON != -1)
            {
                SmallImage.drawSmallImage(g, infoItem.charInfo.headICON, num, num2, 0, 0);
            }
            else
            {
                Part part = GameScr.parts[infoItem.charInfo.head];
                SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num + part.pi[Char.CharInfo[0][0][0]].dx, num2 + 3 + part.pi[Char.CharInfo[0][0][0]].dy, 0, 0);
            }
            g.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
            if (infoItem.isOnline)
            {
                mFont.tahoma_7b_green.drawString(g, infoItem.charInfo.cName, num4 + 5, num5, 0);
                mFont.tahoma_7_blue.drawString(g, infoItem.s, num4 + 5, num5 + 11, 0);
            }
            else
            {
                mFont.tahoma_7_grey.drawString(g, infoItem.charInfo.cName, num4 + 5, num5, 0);
                mFont.tahoma_7_grey.drawString(g, infoItem.s, num4 + 5, num5 + 11, 0);
            }
        }
        paintScrollArrow(g);
    }

    private void paintFriend(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        g.setColor(0);
        if (currentListLength == 0)
        {
            mFont.tahoma_7_green2.drawString(g, mResources.no_friend, xScroll + wScroll / 2, yScroll + hScroll / 2 - mFont.tahoma_7.getHeight() / 2, 2);
            return;
        }
        for (int i = 0; i < currentListLength; i++)
        {
            int num = xScroll;
            int num2 = yScroll + i * ITEM_HEIGHT;
            int num3 = 24;
            int h = ITEM_HEIGHT - 1;
            int num4 = xScroll + num3;
            int num5 = yScroll + i * ITEM_HEIGHT;
            int num6 = wScroll - num3;
            int h2 = ITEM_HEIGHT - 1;
            g.setColor((i != selected) ? 15196114 : 16383818);
            g.fillRect(num4, num5, num6, h2);
            g.setColor((i != selected) ? 9993045 : 9541120);
            g.fillRect(num, num2, num3, h);
            InfoItem infoItem = (InfoItem)vFriend.elementAt(i);
            if (infoItem.charInfo.headICON != -1)
            {
                SmallImage.drawSmallImage(g, infoItem.charInfo.headICON, num, num2, 0, 0);
            }
            else
            {
                Part part = GameScr.parts[infoItem.charInfo.head];
                SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num + part.pi[Char.CharInfo[0][0][0]].dx, num2 + 3 + part.pi[Char.CharInfo[0][0][0]].dy, 0, 0);
            }
            g.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
            if (infoItem.isOnline)
            {
                mFont.tahoma_7b_green.drawString(g, infoItem.charInfo.cName, num4 + 5, num5, 0);
                mFont.tahoma_7_blue.drawString(g, infoItem.s, num4 + 5, num5 + 11, 0);
            }
            else
            {
                mFont.tahoma_7_grey.drawString(g, infoItem.charInfo.cName, num4 + 5, num5, 0);
                mFont.tahoma_7_grey.drawString(g, infoItem.s, num4 + 5, num5 + 11, 0);
            }
        }
        paintScrollArrow(g);
    }

    public void paintPlayerMenu(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        for (int i = 0; i < vPlayerMenu.size(); i++)
        {
            int x = xScroll;
            int num = yScroll + i * ITEM_HEIGHT;
            int num2 = wScroll - 1;
            int h = ITEM_HEIGHT - 1;
            if (num - cmy <= yScroll + hScroll && num - cmy >= yScroll - ITEM_HEIGHT)
            {
                Command command = (Command)vPlayerMenu.elementAt(i);
                g.setColor((i != selected) ? 15196114 : 16383818);
                g.fillRect(x, num, num2, h);
                if (command.caption2.Equals(string.Empty))
                {
                    mFont.tahoma_7b_dark.drawString(g, command.caption, xScroll + wScroll / 2, num + 6, mFont.CENTER);
                    continue;
                }
                mFont.tahoma_7b_dark.drawString(g, command.caption, xScroll + wScroll / 2, num + 1, mFont.CENTER);
                mFont.tahoma_7b_dark.drawString(g, command.caption2, xScroll + wScroll / 2, num + 11, mFont.CENTER);
            }
        }
        paintScrollArrow(g);
    }

    private void paintClans(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(-cmx, -cmy);
        g.setColor(0);
        int num = xScroll + wScroll / 2 - clansOption.Length * TAB_W / 2;
        if (currentListLength == 2)
        {
            mFont.tahoma_7_green2.drawString(g, clanReport, xScroll + wScroll / 2, yScroll + 24 + hScroll / 2 - mFont.tahoma_7.getHeight() / 2, 2);
            if (isMessage && myMember.size() == 1)
            {
                for (int i = 0; i < mResources.clanEmpty.Length; i++)
                {
                    mFont.tahoma_7b_dark.drawString(g, mResources.clanEmpty[i], xScroll + wScroll / 2, yScroll + 24 + hScroll / 2 - mResources.clanEmpty.Length * 12 / 2 + i * 12, mFont.CENTER);
                }
            }
        }
        if (isMessage)
        {
            currentListLength = ClanMessage.vMessage.size() + 2;
        }
        for (int j = 0; j < currentListLength; j++)
        {
            int num2 = xScroll;
            int num3 = yScroll + j * ITEM_HEIGHT;
            int num4 = 24;
            int num5 = ITEM_HEIGHT - 1;
            int num6 = xScroll + num4;
            int num7 = yScroll + j * ITEM_HEIGHT;
            int num8 = wScroll - num4;
            int num9 = ITEM_HEIGHT - 1;
            if (num7 - cmy > yScroll + hScroll || num7 - cmy < yScroll - ITEM_HEIGHT)
            {
                continue;
            }
            switch (j)
            {
                case 1:
                    g.setColor((j != selected) ? 15196114 : 16383818);
                    g.fillRect(xScroll, num7, wScroll, num9);
                    if (clanInfo != null)
                    {
                        mFont.tahoma_7b_dark.drawString(g, clanInfo, xScroll + wScroll / 2, num7 + 6, mFont.CENTER);
                    }
                    continue;
                case 0:
                    {
                        for (int k = 0; k < clansOption.Length; k++)
                        {
                            g.setColor((k != cSelected || j != selected) ? 15723751 : 16383818);
                            g.fillRect(num + k * TAB_W, num7, TAB_W - 1, 23);
                            for (int l = 0; l < clansOption[k].Length; l++)
                            {
                                mFont.tahoma_7_grey.drawString(g, clansOption[k][l], num + k * TAB_W + TAB_W / 2, yScroll + l * 11, mFont.CENTER);
                            }
                        }
                        continue;
                    }
            }
            if (isSearchClan)
            {
                if (clans == null || clans.Length == 0)
                {
                    continue;
                }
                g.setColor((j != selected) ? 15196114 : 16383818);
                g.fillRect(num6, num7, num8, num9);
                g.setColor((j != selected) ? 9993045 : 9541120);
                g.fillRect(num2, num3, num4, num5);
                if (ClanImage.isExistClanImage(clans[j - 2].imgID))
                {
                    if (ClanImage.getClanImage((short)clans[j - 2].imgID).idImage != null)
                    {
                        SmallImage.drawSmallImage(g, ClanImage.getClanImage((short)clans[j - 2].imgID).idImage[0], num2 + num4 / 2, num3 + num5 / 2, 0, StaticObj.VCENTER_HCENTER);
                    }
                }
                else
                {
                    ClanImage clanImage = new ClanImage();
                    clanImage.ID = clans[j - 2].imgID;
                    if (!ClanImage.isExistClanImage(clanImage.ID))
                    {
                        ClanImage.addClanImage(clanImage);
                    }
                }
                string st = ((clans[j - 2].name.Length <= 23) ? clans[j - 2].name : (clans[j - 2].name.Substring(0, 23) + "..."));
                mFont.tahoma_7b_green2.drawString(g, st, num6 + 5, num7, 0);
                g.setClip(num6, num7, num8 - 10, num9);
                mFont.tahoma_7_blue.drawString(g, clans[j - 2].slogan, num6 + 5, num7 + 11, 0);
                g.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
                mFont.tahoma_7_green2.drawString(g, clans[j - 2].currMember + "/" + clans[j - 2].maxMember, num6 + num8 - 5, num7, mFont.RIGHT);
                continue;
            }
            if (isViewMember)
            {
                g.setColor((j != selected) ? 15196114 : 16383818);
                g.fillRect(num6, num7, num8, num9);
                g.setColor((j != selected) ? 9993045 : 9541120);
                g.fillRect(num2, num3, num4, num5);
                Member member = ((this.member == null) ? ((Member)myMember.elementAt(j - 2)) : ((Member)this.member.elementAt(j - 2)));
                if (member.headICON != -1)
                {
                    SmallImage.drawSmallImage(g, member.headICON, num2, num3, 0, 0);
                }
                else
                {
                    Part part = GameScr.parts[member.head];
                    SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, num2 + part.pi[Char.CharInfo[0][0][0]].dx, num3 + 3 + part.pi[Char.CharInfo[0][0][0]].dy, 0, 0);
                }
                g.setClip(xScroll, yScroll + cmy, wScroll, hScroll);
                mFont mFont2 = mFont.tahoma_7b_dark;
                if (member.role == 0)
                {
                    mFont2 = mFont.tahoma_7b_red;
                }
                else if (member.role == 1)
                {
                    mFont2 = mFont.tahoma_7b_green;
                }
                else if (member.role == 2)
                {
                    mFont2 = mFont.tahoma_7b_green2;
                }
                mFont2.drawString(g, member.name, num6 + 5, num7, 0);
                mFont.tahoma_7_blue.drawString(g, mResources.power + ": " + member.powerPoint, num6 + 5, num7 + 11, 0);
                SmallImage.drawSmallImage(g, 7223, num6 + num8 - 7, num7 + 12, 0, 3);
                mFont.tahoma_7_blue.drawString(g, string.Empty + member.clanPoint, num6 + num8 - 15, num7 + 6, mFont.RIGHT);
                continue;
            }
            if (!isMessage || ClanMessage.vMessage.size() == 0)
            {
                continue;
            }
            ClanMessage clanMessage = (ClanMessage)ClanMessage.vMessage.elementAt(j - 2);
            g.setColor((j != selected || clanMessage.option != null) ? 15196114 : 16383818);
            g.fillRect(num2, num3, num8 + num4, num9);
            clanMessage.paint(g, num2, num3);
            if (clanMessage.option == null)
            {
                continue;
            }
            int num10 = xScroll + wScroll - 2 - clanMessage.option.Length * 40;
            for (int m = 0; m < clanMessage.option.Length; m++)
            {
                if (m == cSelected && j == selected)
                {
                    g.drawImage(GameScr.imgLbtnFocus2, num10 + m * 40 + 20, num7 + num9 / 2, StaticObj.VCENTER_HCENTER);
                    mFont.tahoma_7b_green2.drawString(g, clanMessage.option[m], num10 + m * 40 + 20, num7 + 6, mFont.CENTER);
                }
                else
                {
                    g.drawImage(GameScr.imgLbtn2, num10 + m * 40 + 20, num7 + num9 / 2, StaticObj.VCENTER_HCENTER);
                    mFont.tahoma_7b_dark.drawString(g, clanMessage.option[m], num10 + m * 40 + 20, num7 + 6, mFont.CENTER);
                }
            }
        }
        paintScrollArrow(g);
    }

    private void paintArchivement(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        g.setColor(0);
        if (currentListLength == 0)
        {
            mFont.tahoma_7_green2.drawString(g, mResources.no_mission, xScroll + wScroll / 2, yScroll + hScroll / 2 - mFont.tahoma_7.getHeight() / 2, 2);
        }
        else
        {
            if (Char.myCharz().arrArchive == null || Char.myCharz().arrArchive.Length != currentListLength)
            {
                return;
            }
            for (int i = 0; i < currentListLength; i++)
            {
                int num = xScroll;
                int num2 = yScroll + i * ITEM_HEIGHT;
                int num3 = wScroll;
                int num4 = ITEM_HEIGHT - 1;
                Archivement archivement = Char.myCharz().arrArchive[i];
                g.setColor((i != selected || ((archivement.isRecieve || archivement.isFinish) && (!archivement.isRecieve || !archivement.isFinish))) ? 15196114 : 16383818);
                g.fillRect(num, num2, num3, num4);
                if (archivement == null)
                {
                    continue;
                }
                if (!archivement.isFinish)
                {
                    mFont.tahoma_7.drawString(g, archivement.info1, num + 5, num2, 0);
                    mFont.tahoma_7_green.drawString(g, archivement.money + " " + mResources.RUBY, num + num3 - 5, num2, mFont.RIGHT);
                    mFont.tahoma_7_red.drawString(g, archivement.info2, num + 5, num2 + 11, 0);
                }
                else if (archivement.isFinish && !archivement.isRecieve)
                {
                    mFont.tahoma_7.drawString(g, archivement.info1, num + 5, num2, 0);
                    mFont.tahoma_7_blue.drawString(g, mResources.reward_mission + archivement.money + " " + mResources.RUBY, num + 5, num2 + 11, 0);
                    if (i == selected)
                    {
                        mFont.tahoma_7b_green2.drawString(g, mResources.receive_upper, num + num3 - 20, num2 + 6, mFont.CENTER);
                        mFont.tahoma_7b_dark.drawString(g, mResources.receive_upper, num + num3 - 20, num2 + 6, mFont.CENTER);
                    }
                    else
                    {
                        g.drawImage(GameScr.imgLbtn2, num + num3 - 20, num2 + num4 / 2, StaticObj.VCENTER_HCENTER);
                        mFont.tahoma_7b_dark.drawString(g, mResources.receive_upper, num + num3 - 20, num2 + 6, mFont.CENTER);
                    }
                }
                else if (archivement.isFinish && archivement.isRecieve)
                {
                    mFont.tahoma_7_green.drawString(g, archivement.info1, num + 5, num2, 0);
                    mFont.tahoma_7_green.drawString(g, archivement.info2, num + 5, num2 + 11, 0);
                }
            }
            paintScrollArrow(g);
        }
    }

    private void paintCombine(mGraphics g)
    {
        g.setColor(16711680);
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        if (vItemCombine.size() == 0)
        {
            if (combineInfo != null)
            {
                for (int i = 0; i < combineInfo.Length; i++)
                {
                    mFont.tahoma_7b_dark.drawString(g, combineInfo[i], xScroll + wScroll / 2, yScroll + hScroll / 2 - combineInfo.Length * 14 / 2 + i * 14 + 5, 2);
                }
            }
            return;
        }
        for (int j = 0; j < vItemCombine.size() + 1; j++)
        {
            int num = xScroll + 36;
            int num2 = yScroll + j * ITEM_HEIGHT;
            int num3 = wScroll - 36;
            int num4 = ITEM_HEIGHT - 1;
            int num5 = xScroll;
            int num6 = yScroll + j * ITEM_HEIGHT;
            int num7 = 34;
            int num8 = ITEM_HEIGHT - 1;
            if (num2 - cmy > yScroll + hScroll || num2 - cmy < yScroll - ITEM_HEIGHT)
            {
                continue;
            }
            if (j == vItemCombine.size())
            {
                if (vItemCombine.size() > 0)
                {
                    if (!GameCanvas.isTouch && j == selected)
                    {
                        g.setColor(16383818);
                        g.fillRect(num5, num2, wScroll, num4 + 2);
                    }
                    if ((j == selected && keyTouchCombine == 1) || (!GameCanvas.isTouch && j == selected))
                    {
                        g.drawImage(GameScr.imgLbtnFocus, xScroll + wScroll / 2, num2 + num4 / 2 + 1, StaticObj.VCENTER_HCENTER);
                        mFont.tahoma_7b_green2.drawString(g, mResources.UPGRADE, xScroll + wScroll / 2, num2 + num4 / 2 - 4, mFont.CENTER);
                    }
                    else
                    {
                        g.drawImage(GameScr.imgLbtn, xScroll + wScroll / 2, num2 + num4 / 2 + 1, StaticObj.VCENTER_HCENTER);
                        mFont.tahoma_7b_dark.drawString(g, mResources.UPGRADE, xScroll + wScroll / 2, num2 + num4 / 2 - 4, mFont.CENTER);
                    }
                }
                continue;
            }
            g.setColor((j != selected) ? 15196114 : 16383818);
            g.fillRect(num, num2, num3, num4);
            g.setColor((j != selected) ? 9993045 : 9541120);
            Item item = (Item)vItemCombine.elementAt(j);
            if (item != null)
            {
                for (int k = 0; k < item.itemOption.Length; k++)
                {
                    if (item.itemOption[k].optionTemplate.id == 72 && item.itemOption[k].param > 0)
                    {
                        sbyte color_Item_Upgrade = GetColor_Item_Upgrade(item.itemOption[k].param);
                        if (GetColor_ItemBg(color_Item_Upgrade) != -1)
                        {
                            g.setColor((j != selected) ? GetColor_ItemBg(color_Item_Upgrade) : GetColor_ItemBg(color_Item_Upgrade));
                        }
                    }
                }
            }
            g.fillRect(num5, num6, num7, num8);
            if (item == null)
            {
                continue;
            }
            string text = string.Empty;
            mFont mFont2 = mFont.tahoma_7_green2;
            if (item.itemOption != null)
            {
                for (int l = 0; l < item.itemOption.Length; l++)
                {
                    if (item.itemOption[l].optionTemplate.id == 72)
                    {
                        text = " [+" + item.itemOption[l].param + "]";
                    }
                    if (item.itemOption[l].optionTemplate.id == 41)
                    {
                        if (item.itemOption[l].param == 1)
                        {
                            mFont2 = GetFont(0);
                        }
                        else if (item.itemOption[l].param == 2)
                        {
                            mFont2 = GetFont(2);
                        }
                        else if (item.itemOption[l].param == 3)
                        {
                            mFont2 = GetFont(8);
                        }
                        else if (item.itemOption[l].param == 4)
                        {
                            mFont2 = GetFont(7);
                        }
                    }
                }
            }
            mFont2.drawString(g, item.template.name + text, num + 5, num2 + 1, 0);
            string text2 = string.Empty;
            if (item.itemOption != null)
            {
                if (item.itemOption.Length != 0 && item.itemOption[0] != null && item.itemOption[0].optionTemplate.id != 102 && item.itemOption[0].optionTemplate.id != 107)
                {
                    text2 += item.itemOption[0].getOptionString();
                }
                mFont mFont3 = mFont.tahoma_7_blue;
                if (item.compare < 0 && item.template.type != 5)
                {
                    mFont3 = mFont.tahoma_7_red;
                }
                if (item.itemOption.Length > 1)
                {
                    for (int m = 1; m < item.itemOption.Length; m++)
                    {
                        if (item.itemOption[m] != null && item.itemOption[m].optionTemplate.id != 102 && item.itemOption[m].optionTemplate.id != 107)
                        {
                            text2 = text2 + "," + item.itemOption[m].getOptionString();
                        }
                    }
                }
                mFont3.drawString(g, text2, num + 5, num2 + 11, mFont.LEFT);
            }
            SmallImage.drawSmallImage(g, item.template.iconID, num5 + num7 / 2, num6 + num8 / 2, 0, 3);
            if (item.itemOption != null)
            {
                for (int n = 0; n < item.itemOption.Length; n++)
                {
                    paintOptItem(g, item.itemOption[n].optionTemplate.id, item.itemOption[n].param, num5, num6, num7, num8);
                }
                for (int num9 = 0; num9 < item.itemOption.Length; num9++)
                {
                    paintOptSlotItem(g, item.itemOption[num9].optionTemplate.id, item.itemOption[num9].param, num5, num6, num7, num8);
                }
            }
            if (item.quantity > 1)
            {
                mFont.tahoma_7_yellow.drawString(g, string.Empty + item.quantity, num5 + num7, num6 + num8 - mFont.tahoma_7_yellow.getHeight(), 1);
            }
        }
        paintScrollArrow(g);
    }

    private void paintInventory(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        Item[] arrItemBody = Char.myCharz().arrItemBody;
        Item[] arrItemBag = Char.myCharz().arrItemBag;
        for (int i = 0; i < arrItemBody.Length + arrItemBag.Length; i++)
        {
            bool flag = i < arrItemBody.Length;
            int num = i;
            int num2 = i - arrItemBody.Length;
            int num3 = xScroll + 36;
            int num4 = yScroll + i * ITEM_HEIGHT;
            int num5 = wScroll - 36;
            int h = ITEM_HEIGHT - 1;
            int num6 = xScroll;
            int num7 = num4;
            int num8 = 34;
            int num9 = ITEM_HEIGHT - 1;
            if (num4 - cmy > yScroll + hScroll || num4 - cmy < yScroll - ITEM_HEIGHT)
            {
                continue;
            }
            Item item = ((!flag) ? arrItemBag[num2] : arrItemBody[num]);
            if (IsModernShopOrBoxPanel)
            {
                InventoryFrame.PaintSection(g, new Rect(xScroll, num4, wScroll, h), (i == selected) ? InventoryFrame.Accent : ((!flag) ? 15723751 : InventoryFrame.EquipmentBackground));
            }
            else
            {
                g.setColor((i == selected) ? 16383818 : ((!flag) ? 15723751 : 15196114));
                g.fillRect(num3, num4, num5, h);
            }
            int iconColor = (i == selected) ? 9541120 : ((!flag) ? 11837316 : 9993045);
            if (item != null)
            {
                if (item.isHaveOption(34))
                {
                    iconColor = (i != selected) ? color1[0] : color2[0];
                }
                else if (item.isHaveOption(35))
                {
                    iconColor = (i != selected) ? color1[1] : color2[1];
                }
                else if (item.isHaveOption(36))
                {
                    iconColor = (i != selected) ? color1[2] : color2[2];
                }
            }
            if (item != null && item.isSelect && GameCanvas.panel.type == 12)
            {
                iconColor = (i != selected) ? 6047789 : 7040779;
            }
            if (IsModernShopOrBoxPanel)
            {
                InventoryFrame.Rounded(g, new Rect(num6 + 2, num7 + 1, num8 - 2, num9 - 2), iconColor);
            }
            else
            {
                g.setColor(iconColor);
                g.fillRect(num6, num7, num8, num9);
            }
            if (item == null)
            {
                continue;
            }
            string text = string.Empty;
            if (item.itemOption != null)
            {
                for (int j = 0; j < item.itemOption.Length; j++)
                {
                    if (item.itemOption[j].optionTemplate.id == 72)
                    {
                        text = " [+" + item.itemOption[j].param + "]";
                    }
                    if (item.itemOption[j].optionTemplate.id == 107)
                    {
                        mFont mFont2 = ((!GameCanvas.lowGraphic) ? mFont.tahoma_7b_dark : mFont.tahoma_7);
                        mFont2.drawString(g, item.itemOption[j].param.ToString(), num3 + 159, num4, 0);
                        g.drawImage(imgStar, mFont2.getWidth("") + num3 + 164, num4);
                        DoHoa.getInstance().paintInfoOption(g, item, num3 + 176, num4 + 11);
                    }
                }
            }
            mFont.tahoma_7_green2.drawString(g, item.template.name + text, num3 + 5, num4 + 1, 0);
            string text2 = string.Empty;
            if (item.itemOption != null)
            {
                if (item.itemOption.Length != 0 && item.itemOption[0] != null && item.itemOption[0].optionTemplate.id != 102 && item.itemOption[0].optionTemplate.id != 107)
                {
                    text2 += item.itemOption[0].getOptionString();
                }
                mFont mFont3 = mFont.tahoma_7_blue;
                if (item.compare < 0 && item.template.type != 5)
                {
                    mFont3 = mFont.tahoma_7_red;
                }
                if (item.itemOption.Length > 1)
                {
                    for (int k = 1; k < 2; k++)
                    {
                        if (item.itemOption[k] != null && item.itemOption[k].optionTemplate.id != 102 && item.itemOption[k].optionTemplate.id != 107 && item.itemOption[k].optionTemplate.id != 21)
                        {
                            text2 = text2 + "," + item.itemOption[k].getOptionString();
                        }
                    }
                }
                mFont3.drawString(g, text2, num3 + 5, num4 + 11, mFont.LEFT);
            }
            SmallImage.drawSmallImage(g, item.template.iconID, num6 + num8 / 2 - ((item.quantity > 1) ? 8 : 0), num7 + num9 / 2, 0, 3);
            if (item.quantity > 1)
            {
                mFont.tahoma_7_yellow.drawString(g, "x" + item.quantity, num6 + num8, num7 + 13, 1);
            }
        }
        if (IsModernShopOrBoxPanel) PaintModernScrollRail(g);
        else paintScrollArrow(g);
    }

    private void paintTab(mGraphics g)
    {
        if (type == 23 || type == 24)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.gameInfo, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 20)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.account, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 22)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.autoFunction, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 18)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.change_flag, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 13 && Equals(GameCanvas.panel2))
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.item_receive2, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 12 && GameCanvas.panel2 != null)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.UPGRADE, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 11)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.friend, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 16)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.enemy, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 15)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, topName, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 2 && GameCanvas.panel2 != null)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.chest, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 9)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.achievement_mission, xScroll + wScroll / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 3)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.select_zone, startTabPos + TAB_W / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 14)
        {
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            mFont.tahoma_7b_dark.drawString(g, mResources.select_map, startTabPos + TAB_W / 2, 59, mFont.CENTER);
            return;
        }
        if (type == 4)
        {
            Rect header = MapHeaderBounds;
            InventoryFrame.Clip(g, header);
            mFont font = mFont.tahoma_7b_dark;
            int textY = Mathf.RoundToInt(header.center.y - font.getHeight() * 0.5f);
            string title = "Bản đồ vũ trụ";
            float titleLeft = header.x;
            if (!inUniverseMap)
            {
                Rect back = UniverseBackButtonBounds;
                InventoryFrame.PaintSection(g, back, mapBackPressed ? InventoryFrame.Accent : InventoryFrame.EquipmentBackground);
                font.drawString(g, openedFromEarth ? "Trái đất" : "Vũ trụ", (int)back.center.x, textY, mFont.CENTER);
                titleLeft = back.xMax;
                title = worldMapPlanets[viewPlanetIndex].Name;
            }
            font.drawString(g, title, Mathf.RoundToInt((titleLeft + header.xMax) * 0.5f), textY, mFont.CENTER);
            return;
        }
        if (type == 7 && currentTabName.Length <= 1)
        {
            mFont.tahoma_7b_dark.drawString(g, mResources.trangbi, startTabPos + TAB_W / 2, 59, mFont.CENTER);
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            return;
        }
        if (type == 17)
        {
            mFont.tahoma_7b_dark.drawString(g, mResources.kigui, startTabPos + TAB_W / 2, 59, mFont.CENTER);
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            return;
        }
        if (type == 8)
        {
            mFont.tahoma_7b_dark.drawString(g, mResources.msg, startTabPos + TAB_W / 2, 59, mFont.CENTER);
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            return;
        }
        if (type == 10)
        {
            mFont.tahoma_7b_dark.drawString(g, mResources.wat_do_u_want, startTabPos + TAB_W / 2, 59, mFont.CENTER);
            g.setColor(13524492);
            g.fillRect(X + 1, 78, W - 2, 1);
            return;
        }
        if (currentTabIndex == 3 && mainTabName.Length != 4)
        {
            g.translate(-cmx, 0);
        }
        for (int i = 0; i < currentTabName.Length; i++)
        {
            g.setColor((i != currentTabIndex) ? 16773296 : 6805896);
            PopUp.paintPopUp(g, startTabPos + i * TAB_W, 52, TAB_W - 1, 25, (i == currentTabIndex) ? 1 : 0, isButton: true);
            if (i == keyTouchTab)
            {
                g.drawImage(ItemMap.imageFlare, startTabPos + i * TAB_W + TAB_W / 2, 62, 3);
            }
            mFont mFont2 = ((i != currentTabIndex) ? mFont.tahoma_7_grey : mFont.tahoma_7_green2);
            if (!currentTabName[i][1].Equals(string.Empty))
            {
                mFont2.drawString(g, currentTabName[i][0], startTabPos + i * TAB_W + TAB_W / 2, 53, mFont.CENTER);
                mFont2.drawString(g, currentTabName[i][1], startTabPos + i * TAB_W + TAB_W / 2, 64, mFont.CENTER);
            }
            else
            {
                mFont2.drawString(g, currentTabName[i][0], startTabPos + i * TAB_W + TAB_W / 2, 59, mFont.CENTER);
            }
            if (type == 0 && currentTabName.Length == 5 && GameScr.isNewClanMessage && GameCanvas.gameTick % 4 == 0)
            {
                g.drawImage(ItemMap.imageFlare, startTabPos + 3 * TAB_W + TAB_W / 2, 77, mGraphics.BOTTOM | mGraphics.HCENTER);
            }
        }
        g.setColor(13524492);
        g.fillRect(1, 78, W - 2, 1);
    }

    private bool IsModernShopOrBoxPanel => type == 1 || type == 2 || type == 7 || type == 17;

    private bool ShowsLegacyMoney => type != 13 || (currentTabIndex != 2 && !Equals(GameCanvas.panel2));

    private void PaintModernScrollRail(mGraphics g, bool undoScrollTranslate = true)
    {
        if (undoScrollTranslate && cmyLim > 0 && hScroll > 0) g.translate(0, cmy);
        InventoryFrame.Clip(g, HudLayout.ScreenBounds);
    }

    private void paintBottomMoneyInfo(mGraphics g)
    {
        if (ShowsLegacyMoney)
        {
            PaintInventoryMoneyRow(g, new Rect(X + 1, H - 20, W - 2, 19));
        }
    }

    private void paintClanInfo(mGraphics g)
    {
        if (Char.myCharz().clan == null)
        {
            SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), 25, 50, 0, 33);
            mFont.tahoma_7b_white.drawString(g, mResources.not_join_clan, (wScroll - 50) / 2 + 50, 20, mFont.CENTER);
        }
        else if (!isViewMember)
        {
            Clan clan = Char.myCharz().clan;
            if (clan != null)
            {
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), 25, 50, 0, 33);
                mFont.tahoma_7b_white.drawString(g, clan.name, 60, 4, mFont.LEFT, mFont.tahoma_7b_dark);
                mFont.tahoma_7_yellow.drawString(g, mResources.achievement_point + ": " + clan.powerPoint, 60, 16, mFont.LEFT, mFont.tahoma_7_grey);
                mFont.tahoma_7_yellow.drawString(g, mResources.clan_point + ": " + clan.clanPoint, 60, 27, mFont.LEFT, mFont.tahoma_7_grey);
                mFont.tahoma_7_yellow.drawString(g, mResources.level + ": " + clan.level, 60, 38, mFont.LEFT, mFont.tahoma_7_grey);
                TextInfo.paint(g, clan.slogan, 60, 38, wScroll - 70, ITEM_HEIGHT, mFont.tahoma_7_yellow);
            }
        }
        else
        {
            Clan clan2 = ((currClan == null) ? Char.myCharz().clan : currClan);
            SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), 25, 50, 0, 33);
            mFont.tahoma_7b_white.drawString(g, clan2.name, 60, 4, mFont.LEFT, mFont.tahoma_7b_dark);
            mFont.tahoma_7_yellow.drawString(g, mResources.member + ": " + clan2.currMember + "/" + clan2.maxMember, 60, 16, mFont.LEFT, mFont.tahoma_7_grey);
            mFont.tahoma_7_yellow.drawString(g, mResources.clan_leader + ": " + clan2.leaderName, 60, 27, mFont.LEFT, mFont.tahoma_7_grey);
            TextInfo.paint(g, clan2.slogan, 60, 38, wScroll - 70, ITEM_HEIGHT, mFont.tahoma_7_yellow);
        }
    }

    private void paintToolInfo(mGraphics g)
    {
        mFont.tahoma_7b_white.drawString(g, mResources.dragon_ball + " " + GameMidlet.VERSION, 60, 4, mFont.LEFT, mFont.tahoma_7b_dark);
        mFont.tahoma_7_yellow.drawString(g, mResources.character + ": " + Char.myCharz().cName, 60, 16, mFont.LEFT, mFont.tahoma_7_grey);
        string text = ((!GameCanvas.loginScr.tfUser.getText().Equals(string.Empty)) ? GameCanvas.loginScr.tfUser.getText() : mResources.not_register_yet);
        mFont.tahoma_7_yellow.drawString(g, mResources.account_server + " " + ServerListScreen.nameServer[ServerListScreen.ipSelect] + ": " + text, 60, 27, mFont.LEFT, mFont.tahoma_7_grey);
    }

    private void paintGiaoDichInfo(mGraphics g)
    {
        mFont.tahoma_7_yellow.drawString(g, mResources.select_item, 60, 4, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.lock_trade, 60, 16, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.wait_opp_lock_trade, 60, 27, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.press_done, 60, 38, mFont.LEFT, mFont.tahoma_7_grey);
    }

    private void paintMyInfo(mGraphics g)
    {
        paintCharInfo(g, Char.myCharz());
    }

    private void paintCharInfo(mGraphics g, Char c)
    {
        mFont.tahoma_7b_white.drawString(g, ((GameScr.isNewMember == 1) ? "       " : string.Empty) + c.cName, X + 60, 4, mFont.LEFT, mFont.tahoma_7b_dark);
        if (GameScr.isNewMember == 1)
        {
            SmallImage.drawSmallImage(g, 5427, X + 55, 4, 0, 0);
        }
        if (c.cMaxStamina > 0)
        {
            mFont.tahoma_7_yellow.drawString(g, mResources.vitality, X + 60, 16, mFont.LEFT, mFont.tahoma_7_grey);
            g.drawImage(GameScr.imgMPLost, X + 95, 19, 0);
            int num = c.cStamina * mGraphics.getImageWidth(GameScr.imgMP) / c.cMaxStamina;
            g.setClip(95, X + 19, num, 20);
            g.drawImage(GameScr.imgMP, X + 95, 19, 0);
        }
        g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
        if (c.cPower > 0)
        {
            mFont.tahoma_7_yellow.drawString(g, (!c.me) ? c.currStrLevel : c.getStrLevel(), X + 60, 27, mFont.LEFT, mFont.tahoma_7_grey);
        }
        mFont.tahoma_7_yellow.drawString(g, mResources.power + ": " + NinjaUtil.getMoneys(c.cPower), X + 60, 38, mFont.LEFT, mFont.tahoma_7_grey);
    }

    private void paintCharInfo(mGraphics g, Char c, int x, int y)
    {
        mFont.tahoma_7b_white.drawString(g, ((GameScr.isNewMember == 1) ? "       " : string.Empty) + c.cName, x + 60, y + 4, mFont.LEFT, mFont.tahoma_7b_dark);
        if (GameScr.isNewMember == 1)
        {
            SmallImage.drawSmallImage(g, 5427, x + 55, y + 4, 0, 0);
        }
        if (c.cMaxStamina > 0)
        {
            mFont.tahoma_7_yellow.drawString(g, mResources.vitality, x + 60, y + 16, mFont.LEFT, mFont.tahoma_7_grey);
            g.drawImage(GameScr.imgMPLost, x + 95, y + 19, 0);
            _ = c.cStamina * mGraphics.getImageWidth(GameScr.imgMP) / c.cMaxStamina;
            g.drawImage(GameScr.imgMP, x + 95, y + 19, 0);
        }
        if (c.cPower > 0)
        {
            mFont.tahoma_7_yellow.drawString(g, (!c.me) ? c.currStrLevel : c.getStrLevel(), x + 60, y + 27, mFont.LEFT, mFont.tahoma_7_grey);
        }
        mFont.tahoma_7_yellow.drawString(g, mResources.power + ": " + NinjaUtil.getMoneys(c.cPower), x + 60, y + 38, mFont.LEFT, mFont.tahoma_7_grey);
    }

    private void paintZoneInfo(mGraphics g)
    {
        mFont.tahoma_7b_white.drawString(g, mResources.zone + " " + TileMap.zoneID, 60, 4, mFont.LEFT, mFont.tahoma_7b_dark);
        mFont.tahoma_7_yellow.drawString(g, TileMap.mapName, 60, 16, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7b_white.drawString(g, TileMap.zoneID + string.Empty, 25, 27, mFont.CENTER);
    }

    public int getCompare(Item item)
    {
        if (item == null)
        {
            return -1;
        }
        if (!item.isTypeBody())
        {
            return 0;
        }
        if (item.itemOption == null)
        {
            return -1;
        }
        ItemOption itemOption = item.itemOption[0];
        if (itemOption.optionTemplate.id == 22)
        {
            itemOption.optionTemplate = GameScr.gI().iOptionTemplates[6];
            itemOption.param *= 1000;
        }
        if (itemOption.optionTemplate.id == 23)
        {
            itemOption.optionTemplate = GameScr.gI().iOptionTemplates[7];
            itemOption.param *= 1000;
        }
        Item item2 = null;
        for (int i = 0; i < Char.myCharz().arrItemBody.Length; i++)
        {
            Item item3 = Char.myCharz().arrItemBody[i];
            if (itemOption.optionTemplate.id == 22)
            {
                itemOption.optionTemplate = GameScr.gI().iOptionTemplates[6];
                itemOption.param *= 1000;
            }
            if (itemOption.optionTemplate.id == 23)
            {
                itemOption.optionTemplate = GameScr.gI().iOptionTemplates[7];
                itemOption.param *= 1000;
            }
            if (item3 != null && item3.itemOption != null && item3.template.type == item.template.type)
            {
                item2 = item3;
                break;
            }
        }
        if (item2 == null)
        {
            isUp = true;
            return itemOption.param;
        }
        int num = ((item2 == null || item2.itemOption == null) ? itemOption.param : (itemOption.param - item2.itemOption[0].param));
        if (num < 0)
        {
            isUp = false;
        }
        else
        {
            isUp = true;
        }
        return num;
    }

    private void paintMapInfo(mGraphics g)
    {
        int planetIdx = Mathf.Clamp(TileMap.planetID, 0, mResources.MENUGENDER.Length - 1);
        mFont.tahoma_7b_white.drawString(g, mResources.MENUGENDER[planetIdx], 60, 4, mFont.LEFT);
        string text = string.Empty;
        if (TileMap.mapID >= 135 && TileMap.mapID <= 138)
        {
            text = " " + mResources.tang + TileMap.zoneID;
        }
        mFont.tahoma_7_yellow.drawString(g, TileMap.mapName + text, 60, 16, mFont.LEFT);
        mFont.tahoma_7b_white.drawString(g, mResources.quest_place + ": ", 60, 27, mFont.LEFT);
        if (GameScr.getTaskMapId() >= 0 && GameScr.getTaskMapId() <= TileMap.mapNames.Length - 1)
        {
            mFont.tahoma_7_yellow.drawString(g, TileMap.mapNames[GameScr.getTaskMapId()], 60, 38, mFont.LEFT);
        }
        else
        {
            mFont.tahoma_7_yellow.drawString(g, mResources.random, 60, 38, mFont.LEFT);
        }
    }

    private void paintShopInfo(mGraphics g)
    {
        if (currentTabIndex == currentTabName.Length - 1 && GameCanvas.panel2 == null)
        {
            paintMyInfo(g);
        }
        else if (selected >= 0)
        {
            if (currentTabIndex < 0 || currentTabIndex > Char.myCharz().arrItemShop.Length - 1 || selected < 0 || selected > Char.myCharz().arrItemShop[currentTabIndex].Length - 1)
            {
                return;
            }
            Item item = Char.myCharz().arrItemShop[currentTabIndex][selected];
            if (item != null)
            {
                if (Equals(GameCanvas.panel) && currentTabIndex <= 3 && typeShop == 2)
                {
                    mFont.tahoma_7b_white.drawString(g, mResources.page + " " + (currPageShop[currentTabIndex] + 1) + "/" + maxPageShop[currentTabIndex], X + 55, 4, 0);
                }
                mFont.tahoma_7b_white.drawString(g, item.template.name, X + 55, 24, 0);
                string st = mResources.pow_request + " " + Res.formatNumber(item.template.strRequire);
                if (item.template.strRequire > Char.myCharz().cPower)
                {
                    mFont.tahoma_7_yellow.drawString(g, st, X + 55, 35, 0);
                }
                else
                {
                    mFont.tahoma_7_green.drawString(g, st, X + 55, 35, 0);
                }
            }
        }
        else if (typeShop != 2)
        {
            mFont.tahoma_7_white.drawString(g, mResources.say_hello, X + 60, 14, 0);
            mFont.tahoma_7_white.drawString(g, strWantToBuy, X + 60, 26, 0);
        }
        else
        {
            mFont.tahoma_7_white.drawString(g, mResources.say_hello, X + 60, 5, 0);
            mFont.tahoma_7_white.drawString(g, strWantToBuy, X + 60, 17, 0);
            mFont.tahoma_7_white.drawString(g, mResources.page + " " + (currPageShop[currentTabIndex] + 1) + "/" + maxPageShop[currentTabIndex], X + 60, 29, 0);
        }
    }

    private void paintItemBoxInfo(mGraphics g)
    {
        string st = mResources.used + ": " + hasUse + "/" + Char.myCharz().arrItemBox.Length + " " + mResources.place;
        mFont.tahoma_7b_white.drawString(g, mResources.chest, 60, 4, 0);
        mFont.tahoma_7_yellow.drawString(g, st, 60, 16, 0);
    }

    private void paintSkillInfo(mGraphics g)
    {
        mFont.tahoma_7_white.drawString(g, "Top " + Char.myCharz().rank, X + 45 + (W - 50) / 2, 2, mFont.CENTER);
        mFont.tahoma_7_yellow.drawString(g, mResources.potential_point, X + 45 + (W - 50) / 2, 14, mFont.CENTER);
        mFont.tahoma_7_white.drawString(g, string.Empty + NinjaUtil.getMoneys(Char.myCharz().cTiemNang), X + ((GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0) + 45 + (W - 50) / 2, 26, mFont.CENTER);
        mFont.tahoma_7_yellow.drawString(g, mResources.active_point + ": " + NinjaUtil.getMoneys(Char.myCharz().cNangdong), X + ((GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0) + 45 + (W - 50) / 2, 38, mFont.CENTER);
    }

    private void paintItemBodyBagInfo(mGraphics g)
    {
        mFont.tahoma_7_yellow.drawString(g, mResources.HP + ": " + Char.myCharz().cHP + " / " + Char.myCharz().cHPFull, X + 60, 2, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.KI + ": " + Char.myCharz().cMP + " / " + Char.myCharz().cMPFull, X + 60, 14, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.hit_point + ": " + Char.myCharz().cDamFull + ", " + mResources.critical + ": " + Char.myCharz().cCriticalFull + "%", X + 60, 26, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.giamsatthuong + ": " + Char.myCharz().cGiamST + "%, " + mResources.critdame + ": " + Char.myCharz().cCritDameFull + "%", X + 60, 38, mFont.LEFT, mFont.tahoma_7_grey);
    }

    private void paintItemBodyBagInfo(mGraphics g, int x, int y)
    {
        mFont.tahoma_7_yellow.drawString(g, mResources.HP + ": " + Char.myCharz().cHP + " / " + Char.myCharz().cHPFull, x, y + 2, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.KI + ": " + Char.myCharz().cMP + " / " + Char.myCharz().cMPFull, x, y + 14, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.hit_point + ": " + Char.myCharz().cDamFull, x, y + 26, mFont.LEFT, mFont.tahoma_7_grey);
        mFont.tahoma_7_yellow.drawString(g, mResources.armor + ": " + Char.myCharz().cDefull + ", " + mResources.critical + ": " + Char.myCharz().cCriticalFull + "%", x, y + 38, mFont.LEFT, mFont.tahoma_7_grey);
    }

    private void paintTopInfo(mGraphics g)
    {
        g.setClip(X + 1, Y, W - 2, yScroll - 2);
        g.setColor(9993045);
        if (type == 4)
        {
            g.setClip(X + 1, Y + 1, W - 2, MapInfoHeight - 1);
            g.fillRect(X + 1, Y + 1, W - 2, MapInfoHeight - 1);
        }
        else g.fillRect(X, Y, W - 2, 50);
        switch (type)
        {
            case 0:
                if (currentTabIndex == 0)
                {
                    SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                    paintMyInfo(g);
                }
                if (currentTabIndex == 1)
                {
                    SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                    {
                        paintItemBodyBagInfo(g);
                    }
                }
                if (currentTabIndex == 2)
                {
                    SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                    paintSkillInfo(g);
                }
                if (currentTabIndex == 3)
                {
                    if (mainTabName.Length == 7)
                    {
                        paintClanInfo(g);
                    }
                    else
                    {
                        SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                        paintToolInfo(g);
                    }
                }
                if (currentTabIndex == 5)
                {
                    SmallImage.drawSmallImage(g, 526, X + 25, 50, 0, 33);
                    paintToolInfo(g);
                }
                else if (currentTabIndex == 6)
                {
                    SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                    paintToolInfo(g);
                }
                break;
            case 1:
                if (currentTabIndex == currentTabName.Length - 1 && GameCanvas.panel2 == null)
                {
                    SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                }
                else if (Char.myCharz().npcFocus != null)
                {
                    SmallImage.drawSmallImage(g, Char.myCharz().npcFocus.avatar, X + 25, 50, 0, 33);
                }
                paintShopInfo(g);
                break;
            case 2:
                if (currentTabIndex == 0)
                {
                    SmallImage.drawSmallImage(g, 526, X + 25, 50, 0, 33);
                    paintItemBoxInfo(g);
                }
                else
                {
                    Item[] bagItems = Char.myCharz().arrItemBag;
                    int bagUsed = 0;
                    int bagTotal = bagItems?.Length ?? 0;
                    for (int i = 0; i < bagTotal; i++) if (bagItems[i] != null) bagUsed++;
                    mFont.tahoma_7b_white.drawString(g, "Hành trang", X + 10, 10, mFont.LEFT, mFont.tahoma_7b_dark);
                    mFont.tahoma_7_yellow.drawString(g, "Đã dùng: " + bagUsed + "/" + bagTotal + " ô", X + 10, 26, mFont.LEFT, mFont.tahoma_7_grey);
                }
                break;
            case 3:
                SmallImage.drawSmallImage(g, 561, X + 25, 50, 0, 33);
                paintZoneInfo(g);
                break;
            case 4:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMapInfo(g);
                break;
            case 7:
                if (GameCanvas.panel != null && (GameCanvas.panel.type == TYPE_BOX || GameCanvas.panel.type == TYPE_SHOP))
                {
                    Item[] bagItems = Char.myCharz().arrItemBag;
                    int bagUsed = 0;
                    int bagTotal = bagItems?.Length ?? 0;
                    for (int i = 0; i < bagTotal; i++) if (bagItems[i] != null) bagUsed++;
                    mFont.tahoma_7b_white.drawString(g, "Hành trang", X + 10, 10, mFont.LEFT, mFont.tahoma_7b_dark);
                    mFont.tahoma_7_yellow.drawString(g, "Đã dùng: " + bagUsed + "/" + bagTotal + " ô", X + 10, 26, mFont.LEFT, mFont.tahoma_7_grey);
                }
                else
                {
                    SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                    paintMyInfo(g);
                }
                break;
            case 17:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMyInfo(g);
                break;
            case 8:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMyInfo(g);
                break;
            case 9:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMyInfo(g);
                break;
            case 10:
                if (charMenu != null)
                {
                    SmallImage.drawSmallImage(g, charMenu.avatarz(), X + 25, 50, 0, 33);
                    paintCharInfo(g, charMenu);
                }
                break;
            case 11:
            case 16:
            case 23:
            case 24:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMyInfo(g);
                break;
            case 12:
                if (currentTabIndex == 0)
                {
                    int id = 1410;
                    for (int i = 0; i < GameScr.vNpc.size(); i++)
                    {
                        Npc npc = (Npc)GameScr.vNpc.elementAt(i);
                        if (npc.template.npcTemplateId == idNPC)
                        {
                            id = npc.avatar;
                        }
                    }
                    SmallImage.drawSmallImage(g, id, X + 25, 50, 0, 33);
                    paintCombineInfo(g);
                }
                if (currentTabIndex == 1)
                {
                    SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                    paintMyInfo(g);
                }
                break;
            case 13:
                if (currentTabIndex == 0 || currentTabIndex == 1)
                {
                    if (Equals(GameCanvas.panel))
                    {
                        SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                        paintGiaoDichInfo(g);
                    }
                    if (Equals(GameCanvas.panel2) && charMenu != null)
                    {
                        SmallImage.drawSmallImage(g, charMenu.avatarz(), X + 25, 50, 0, 33);
                        paintCharInfo(g, charMenu);
                    }
                }
                if (currentTabIndex == 2 && charMenu != null)
                {
                    SmallImage.drawSmallImage(g, charMenu.avatarz(), X + 25, 50, 0, 33);
                    paintCharInfo(g, charMenu);
                }
                break;
            case 14:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMapInfo(g);
                break;
            case 15:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMyInfo(g);
                break;
            case 18:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMyInfo(g);
                break;
            case 20:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintToolInfo(g);
                break;
            case 22:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintToolInfo(g);
                break;
            case 25:
                SmallImage.drawSmallImage(g, Char.myCharz().avatarz(), X + 25, 50, 0, 33);
                paintMyInfo(g);
                break;
            case 5:
            case 6:
                break;
        }
    }

    private void paintChatManager(mGraphics g)
    {
    }

    private void paintChatPlayer(mGraphics g)
    {
    }

    private string getStatus(int status)
    {
        string text = status switch
        {
            0 => mResources.follow,
            1 => mResources.defend,
            2 => mResources.attack,
            3 => mResources.gohome,
            _ => "aaa",
        };
        string text2 = text;
        string result = text2;
        return result;
    }

    private void paintCombineInfo(mGraphics g)
    {
        if (combineTopInfo != null)
        {
            for (int i = 0; i < combineTopInfo.Length; i++)
            {
                mFont.tahoma_7_white.drawString(g, combineTopInfo[i], X + 45 + (W - 50) / 2, 5 + i * 14, mFont.CENTER);
            }
        }
    }

    private void paintInfomation(mGraphics g)
    {
    }

    private void PaintMapMarkerLabel(mGraphics g, string label, int x, int y)
    {
        if (x < cmxMap || x >= cmxMap + wScroll) return;
        mFont font = mFont.tahoma_7b_yellow;
        int margin = (font.getWidth(label) + 1) / 2 + 3;
        int center = Mathf.Clamp(x - cmxMap, margin, wScroll - margin);
        font.drawString(g, label, xScroll + cmxMap + center, yScroll + y, mFont.CENTER, mFont.tahoma_7_grey);
    }

    public void paintMap(mGraphics g)
    {
        g.setClip(xScroll - 1, yScroll - 1, wScroll + 2, MapViewHeight + 2);
        g.setColor(InventoryFrame.Border);
        g.drawRect(xScroll - 1, yScroll - 1, wScroll + 1, MapViewHeight + 1);
        if (inUniverseMap)
        {
            paintUniverseMap(g);
            return;
        }
        WorldMapPlanet planet = GetWorldMapPlanet(viewPlanetIndex);
        if (planet.UsesList)
        {
            PaintDestinations(g, planet);
            return;
        }
        int rightEdge = xScroll + MapContentWidth - 30;
        g.setClip(xScroll, yScroll, wScroll, MapViewHeight);
        PaintWorldMapArtwork(g, planetMapImage);
        g.translate(-cmxMap, -cmyMap);
        if (planet.PlanetId == 0 && FuturePlanetIndex >= 0)
        {
            Vector2Int center = FutureShipCenter;
            PaintMapMarkerLabel(g, worldMapPlanets[FuturePlanetIndex].Name, center.x, center.y + FutureShipHeight / 2);
        }
        int destination = MapDestination;
        int xMap = -1, yMap = -1;
        foreach (Vector3Int point in planet.Points)
        {
            if (point.x == TileMap.mapID)
            {
                xMap = xScroll + MapPixel(point.y);
                yMap = yScroll + MapPixel(point.z);
            }
            if (!IsSpaceshipStationMap(point.x)) continue;
            PaintMapMarkerLabel(g, "Trạm tàu", MapPixel(point.y), MapPixel(point.z) + 12);
        }
        if (xMap >= xScroll)
        {
            int head = Char.myCharz().head;
            Part part = GameScr.parts[head];
            SmallImage.drawSmallImage(g, part.pi[Char.CharInfo[0][0][0]].id, xMap, yMap + 5, 0, 3);
            int align = mFont.CENTER;
            if (xMap <= xScroll + 40)
            {
                align = mFont.LEFT;
            }
            if (xMap >= rightEdge)
            {
                align = mFont.RIGHT;
            }
            mFont.tahoma_7b_yellow.drawString(g, TileMap.mapName, xMap, yMap - 12, align, mFont.tahoma_7_grey);
        }
        int num = -1;
        int taskMapId = GameScr.getTaskMapId();
        if (taskMapId != -1)
        {
            for (int i = 0; i < planet.Points.Length; i++)
            {
                if (planet.Points[i].x == taskMapId)
                {
                    num = i;
                    break;
                }
            }
            if (num != -1 && GameCanvas.gameTick % 4 > 0)
            {
                g.drawImage(ItemMap.imageFlare, xScroll + MapPixel(planet.Points[num].y), yScroll + MapPixel(planet.Points[num].z), 3);
            }
        }
        if (!GameCanvas.isTouch)
        {
            g.drawImage(imgBantay, xMove, yMove, StaticObj.TOP_RIGHT);
            int hover = HitsFutureShip(planet, xMove, yMove) ? -1 : FindNearestMapPoint(planet, xMove, yMove, MapTouchRadius);
            if (hover >= 0)
            {
                int num2 = MapPixel(planet.Points[hover].y) + xScroll;
                int num3 = MapPixel(planet.Points[hover].z) + yScroll;
                int align = mFont.CENTER;
                if (num2 <= xScroll + 30)
                {
                    align = mFont.LEFT;
                }
                if (num2 >= rightEdge)
                {
                    align = mFont.RIGHT;
                }
                mFont.tahoma_7b_yellow.drawString(g, TileMap.mapNames[planet.Points[hover].x], num2, num3 - 12, align, mFont.tahoma_7_grey);
            }
        }
        foreach (Vector3Int point in planet.Points)
        {
            if (point.x != destination || point.x == TileMap.mapID) continue;
            int px = xScroll + MapPixel(point.y);
            int py = yScroll + MapPixel(point.z);
            if (planet.Outlines == null) g.drawImage(ItemMap.imageFlare, px, py, 3);
            g.drawImage(imgBantay, px, py, StaticObj.TOP_RIGHT);
            break;
        }
        g.translate(-g.getTranslateX(), -g.getTranslateY());
        if (num != -1)
        {
            if (MapPixel(planet.Points[num].y) < cmxMap)
            {
                g.drawRegion(Mob.imgHP, 0, 0, 9, 6, 5, xScroll + 5, yScroll + MapViewHeight / 2 - 4, 0);
            }
            if (cmxMap + wScroll < MapPixel(planet.Points[num].y))
            {
                g.drawRegion(Mob.imgHP, 0, 0, 9, 6, 6, xScroll + wScroll - 5, yScroll + MapViewHeight / 2 - 4, StaticObj.TOP_RIGHT);
            }
            if (MapPixel(planet.Points[num].z) < cmyMap)
            {
                g.drawRegion(Mob.imgHP, 0, 0, 9, 6, 1, xScroll + wScroll / 2, yScroll + 5, StaticObj.TOP_CENTER);
            }
            if (MapPixel(planet.Points[num].z) > cmyMap + MapViewHeight)
            {
                g.drawRegion(Mob.imgHP, 0, 0, 9, 6, 0, xScroll + wScroll / 2, yScroll + MapViewHeight - 5, StaticObj.BOTTOM_HCENTER);
            }
        }
        PaintMapBar(g, destination);
    }

    private int MapDestination => selectedMapId >= 0 ? selectedMapId : AutoMap.isXmaping ? AutoMap.IdMapEnd : -1;

    private void PaintDestinations(mGraphics g, WorldMapPlanet planet)
    {
        int rowHeight = DestinationRowHeight;
        int destination = MapDestination;
        g.setClip(xScroll, yScroll, wScroll, MapViewHeight);
        for (int i = cmyMap / rowHeight; i < planet.Points.Length; i++)
        {
            int y = yScroll + i * rowHeight - cmyMap;
            if (y >= yScroll + MapViewHeight) break;
            int id = planet.Points[i].x;
            if (TileMap.mapNames == null || id >= TileMap.mapNames.Length) continue;
            bool current = id == TileMap.mapID;
            bool highlighted = id == destination || (!GameCanvas.isTouch && (yMove - yScroll) / rowHeight == i);
            Rect row = new Rect(xScroll + 3, y + 2, wScroll - 6, rowHeight - 4);
            InventoryFrame.PaintSection(g, row, highlighted ? InventoryFrame.Accent : InventoryFrame.EquipmentBackground);
            mFont font = current ? mFont.tahoma_7b_green2 : mFont.tahoma_7b_dark;
            font.drawString(g, TileMap.mapNames[id], (int)row.center.x, (int)row.center.y - font.getHeight() / 2, mFont.CENTER);
        }
        PaintMapBar(g, destination);
    }

    private void PaintMapBar(mGraphics g, int destination)
    {
        g.setClip(xScroll, yScroll + MapViewHeight + 1, wScroll, MapBarHeight - 1);
        bool showAction = CanTravel || AutoMap.isXmaping;
        Rect button = MapActionBounds;
        int centerY = (int)button.center.y;
        mFont font = mFont.tahoma_7b_dark;
        if (showAction)
        {
            Rect skin = new Rect(button.x, button.y + 4, button.width, button.height - 8);
            InventoryFrame.PaintSection(g, skin, mapActionPressed || CanTravel ? InventoryFrame.Accent : InventoryFrame.EquipmentBackground);
            font.drawString(g, CanTravel ? "Đi tới" : "Dừng", (int)skin.center.x, centerY - font.getHeight() / 2, mFont.CENTER);
        }
        string label = "Chạm để chọn điểm đến";
        if (destination >= 0 && TileMap.mapNames != null && destination < TileMap.mapNames.Length)
        {
            label = TileMap.mapNames[destination] ?? "";
            if (destination == TileMap.mapID) label = "Đang ở " + label;
            else if (AutoMap.isXmaping && destination == AutoMap.IdMapEnd)
                label = (AutoMap.xmapErrr ? "Chưa thể tới " : "Đang tới ") + label;
        }
        int width = wScroll - (showAction ? (int)button.width : 0) - 8;
        int labelX = xScroll + 4 + width / 2;
        if (font.getWidth(label) > width) font = mFont.tahoma_7_grey;
        if (font.getWidth(label) > width)
        {
            string[] lines = font.splitFontArray(label, width);
            int count = Mathf.Min(2, lines.Length);
            for (int i = 0; i < count; i++)
                font.drawString(g, lines[i], labelX, centerY - count * font.getHeight() / 2 + i * font.getHeight(), mFont.CENTER);
        }
        else font.drawString(g, label, labelX, centerY - font.getHeight() / 2, mFont.CENTER);
        g.setClip(xScroll, yScroll, wScroll, hScroll);
    }

    private static Texture2D mapPointGlow;

    private static Texture2D GetMapPointGlow()
    {
        if (mapPointGlow != null) return mapPointGlow;

        // Soft warm-gold core with a slightly deeper amber halo so it stays legible on bright sand and snow without glaring.
        const int size = 96;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            float dy = (2f * y + 1 - size) / size;
            for (int x = 0; x < size; x++)
            {
                float dx = (2f * x + 1 - size) / size;
                float r2 = dx * dx + dy * dy;
                float halo = Mathf.Exp(-5.5f * r2);
                float core = Mathf.Exp(-30f * r2);
                pixels[y * size + x] = new Color(
                    Mathf.Lerp(0.96f, 1f, core),
                    Mathf.Lerp(0.68f, 0.95f, core),
                    Mathf.Lerp(0.10f, 0.55f, core),
                    Mathf.Clamp01(0.44f * halo + 0.24f * core));
            }
        }
        mapPointGlow = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        mapPointGlow.SetPixels32(pixels);
        mapPointGlow.Apply(false, true);
        return mapPointGlow;
    }

    private void PaintWorldMapArtwork(mGraphics g, Texture2D artwork)
    {
        if (artwork == null || wScroll <= 0 || MapViewHeight <= 0) return;
        int zoom = mGraphics.zoomLevel;
        Color color = GUI.color;
        GUI.color = Color.white;
        GUI.BeginGroup(new Rect((xScroll + g.getTranslateX()) * zoom, (yScroll + g.getTranslateY()) * zoom,
            wScroll * zoom, MapViewHeight * zoom));
        try
        {
            float width = inUniverseMap ? MapContentWidth : PlanetWidth;
            float height = artwork.height * width / artwork.width;
            Rect imageRect = new Rect(-cmxMap * zoom, -cmyMap * zoom, width * zoom, height * zoom);
            GUI.DrawTexture(imageRect, artwork);
            if (inUniverseMap) PaintUniverseOverlay(zoom);
            else if (worldMapPlanets[viewPlanetIndex].PlanetId == 0 && FuturePlanetIndex >= 0)
            {
                if (futureShip == null) futureShip = LoadBundledMapArtwork("/mainImage/myTexture2dfutherShip.png");
                if (futureShip != null)
                {
                    Vector2Int center = FutureShipCenter;
                    float h = FutureShipHeight * zoom;
                    float w = h * futureShip.width / futureShip.height;
                    GUI.DrawTexture(new Rect((center.x - cmxMap) * zoom - w / 2,
                        (center.y - cmyMap) * zoom - h / 2, w, h), futureShip);
                }
            }
            else if (worldMapPlanets[viewPlanetIndex].Outlines != null)
            {
                foreach (MapOutline outline in worldMapPlanets[viewPlanetIndex].Outlines.Values)
                    outline.Draw(imageRect);
            }
            else if (worldMapPlanets[viewPlanetIndex].NeedsPointGlows)
            {
                // Original maps already have the idle glows painted into the terrain.
                Texture2D flare = GetMapPointGlow();
                const int glowRadius = 20;
                GUI.color = new Color(1f, 1f, 1f, 0.88f + 0.12f * Mathf.Sin(Time.unscaledTime * 2f));
                foreach (Vector3Int point in worldMapPlanets[viewPlanetIndex].Points)
                {
                    if (point.x == TileMap.mapID || point.x == MapDestination || AutoMap.IsOtherRaceHomeMap(point.x)) continue;
                    GUI.DrawTexture(new Rect((MapPixel(point.y) - cmxMap - glowRadius) * zoom, (MapPixel(point.z) - cmyMap - glowRadius) * zoom,
                        2 * glowRadius * zoom, 2 * glowRadius * zoom), flare);
                }
            }
        }
        finally
        {
            GUI.EndGroup();
            GUI.color = color;
        }
    }

    // Coordinates are local to the clipped artwork group, in physical pixels.
    private void PaintUniverseOverlay(int zoom)
    {
        float scale = MapContentWidth * zoom / 1000f;
        Texture2D star = BackgroudEffect.imgSao?.texture;
        if (star != null)
        {
            for (int i = 0; i < UniverseStars.Length; i++)
            {
                Vector2Int pos = UniverseStars[i];
                float size = (i % 2 == 0 ? 38 : 28) * scale;
                float glow = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 2.5f + i * 2.4f);
                GUI.color = new Color(1, 1, 1, glow);
                GUI.DrawTextureWithTexCoords(new Rect(pos.x * scale - size / 2,
                    pos.y * scale - cmyMap * zoom - size / 2, size, size), star, new Rect(0, 0, 1, 1f / 3));
            }
        }
        GUI.color = Color.white;
        Vector3Int node = worldMapPlanets[FindPlanetIndexForCurrentMap()].UniverseNode;
        if (node.z <= 0) return;
        float radius = (node.z / 2f + 13) * scale;
        float cx = node.x * scale;
        float cy = node.y * scale - cmyMap * zoom;
        Color gold = new Color32(255, 222, 116, 255);
        GUI.DrawTexture(new Rect(cx - radius, cy - radius, radius * 2, radius * 2),
            Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 1f, gold, Mathf.Max(1, 5 * scale), radius);
        GUI.color = gold;
        int arrow = Mathf.Max(4, Mathf.RoundToInt(30 * scale));
        for (int i = 0; i < arrow; i++)
        {
            int half = Mathf.CeilToInt((arrow - i) * 0.67f);
            GUI.DrawTexture(new Rect(cx - half, cy - radius - arrow - 7 * scale + i, 2 * half, 1), Texture2D.whiteTexture);
        }
    }

    private static readonly Vector2Int[] UniverseStars =
    {
        new Vector2Int(425, 346), new Vector2Int(857, 260), new Vector2Int(215, 589),
        new Vector2Int(597, 450), new Vector2Int(575, 819), new Vector2Int(366, 1015),
        new Vector2Int(862, 1050), new Vector2Int(361, 1135), new Vector2Int(728, 1478)
    };

    private void paintUniverseMap(mGraphics g)
    {
        int currentPlanetIdx = FindPlanetIndexForCurrentMap();
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.setColor(0x090f25);
        g.fillRect(xScroll, yScroll, wScroll, hScroll);
        PaintWorldMapArtwork(g, imgUniverseMap);
        g.translate(-cmxMap, -cmyMap);
        for (int i = 0; i < worldMapPlanets.Length; i++)
        {
            WorldMapPlanet planet = worldMapPlanets[i];
            if (planet.UniverseNode.z <= 0) continue;
            Rect node = UniversePlanetBounds(planet);
            mFont font = i == currentPlanetIdx ? mFont.tahoma_7b_yellow : mFont.tahoma_7b_white;
            int margin = font.getWidth(planet.Name) / 2 + 1;
            int cx = Mathf.Clamp(Mathf.RoundToInt(node.center.x), xScroll + margin, xScroll + wScroll - margin);
            font.drawString(g, planet.Name, cx, Mathf.RoundToInt(node.yMax) + 3, mFont.CENTER, mFont.tahoma_7_grey);
        }
        if (!GameCanvas.isTouch)
        {
            g.drawImage(imgBantay, xMove, yMove, StaticObj.TOP_RIGHT);
        }
        g.translate(-g.getTranslateX(), -g.getTranslateY());
    }

    private Rect QuestMapButtonBounds => new Rect(xScroll + wScroll / 2 - 35,
        yScroll + hScroll - (GameCanvas.h <= 300 ? 15 : 20) - 15, 70, 30);

    private bool ShowQuestMapButton => isPaintMap && !GameScr.gI().isMapDocNhan() && (!GameScr.gI().isMapFize() || FindMappedPlanet() >= 0);
    private int QuestScrollHeight => Mathf.Max(0, hScroll - 35);
    private readonly Dictionary<(mFont Font, string Text, int Width), string[]> questWrappedLines = new Dictionary<(mFont, string, int), string[]>();

    public void paintTask(mGraphics g)
    {
        if (ShowQuestMapButton)
        {
            Rect button = QuestMapButtonBounds;
            g.drawImage(keyTouchMapButton != 1 ? GameScr.imgLbtn : GameScr.imgLbtnFocus, (int)button.center.x, (int)button.center.y, 3);
            mFont.tahoma_7b_dark.drawString(g, mResources.map, (int)button.center.x, (int)button.center.y - 5, mFont.CENTER);
        }
        xstart = xScroll + 5;
        ystart = yScroll + 14;
        yPaint = ystart;
        g.setClip(xScroll, yScroll, wScroll, QuestScrollHeight);
        if (scroll != null)
        {
            if (scroll.cmy > 0)
            {
                g.drawRegion(Mob.imgHP, 0, 0, 9, 6, 1, xScroll + wScroll - 12, yScroll + 3, 0);
            }
            if (scroll.cmy < scroll.cmyLim)
            {
                g.drawRegion(Mob.imgHP, 0, 0, 9, 6, 0, xScroll + wScroll - 12, yScroll + QuestScrollHeight - 10, 0);
            }
            g.translate(0, -scroll.cmy);
        }
        void DrawLine(mFont font, string text, int x, int y, int align)
        {
            int width = Mathf.Max(2 * font.getHeight(), align == mFont.CENTER ? wScroll - 20 : xScroll + wScroll - x - 5);
            yPaint = y;
            if (string.IsNullOrEmpty(text)) return;
            if (font.getWidth(text) <= width && text.IndexOf('\n') < 0)
            {
                font.drawString(g, text, x, y, align);
                return;
            }
            var key = (font, text, width);
            if (!questWrappedLines.TryGetValue(key, out string[] lines))
            {
                if (questWrappedLines.Count >= 64) questWrappedLines.Clear();
                lines = font.splitFontArray(text, width);
                questWrappedLines.Add(key, lines);
            }
            for (int line = 0; line < lines.Length; line++)
            {
                yPaint = y + line * 12;
                font.drawString(g, lines[line], x, yPaint, align);
            }
        }

        if (indexMenu == 0)
        {
            bool flag = false;
            if (Char.myCharz().taskMaint != null)
            {
                yPaint -= 5;
                foreach (string name in Char.myCharz().taskMaint.names)
                {
                    DrawLine(mFont.tahoma_7_grey, name, xScroll + wScroll / 2, yPaint, mFont.CENTER);
                    yPaint += 12;
                }
                yPaint -= 7;
                int num2 = 0;
                string empty = string.Empty;
                for (int j = 0; j < Char.myCharz().taskMaint.subNames.Length; j++)
                {
                    if (Char.myCharz().taskMaint.subNames[j] != null)
                    {
                        num2 = j;
                        empty = "- " + Char.myCharz().taskMaint.subNames[j];
                        if (Char.myCharz().taskMaint.counts[j] != -1)
                        {
                            if (Char.myCharz().taskMaint.index == j)
                            {
                                if (Char.myCharz().taskMaint.counts[j] != 1)
                                {
                                    string text = empty;
                                    empty = text + " (" + Char.myCharz().taskMaint.count + "/" + Char.myCharz().taskMaint.counts[j] + ")";
                                }
                                if (Char.myCharz().taskMaint.count == Char.myCharz().taskMaint.counts[j])
                                {
                                    DrawLine(mFont.tahoma_7, empty, xstart + 5, yPaint += 12, 0);
                                }
                                else
                                {
                                    mFont tahoma_7_grey = mFont.tahoma_7_grey;
                                    if (!flag)
                                    {
                                        flag = true;
                                        tahoma_7_grey = mFont.tahoma_7_blue;
                                        DrawLine(tahoma_7_grey, empty, xstart + 5 + ((tahoma_7_grey == mFont.tahoma_7_blue && GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0), yPaint += 12, 0);
                                    }
                                    else
                                    {
                                        DrawLine(tahoma_7_grey, "- ...", xstart + 5 + ((tahoma_7_grey == mFont.tahoma_7_blue && GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0), yPaint += 12, 0);
                                    }
                                }
                            }
                            else if (Char.myCharz().taskMaint.index > j)
                            {
                                if (Char.myCharz().taskMaint.counts[j] != 1)
                                {
                                    string text2 = empty;
                                    empty = text2 + " (" + Char.myCharz().taskMaint.counts[j] + "/" + Char.myCharz().taskMaint.counts[j] + ")";
                                }
                                DrawLine(mFont.tahoma_7_white, empty, xstart + 5, yPaint += 12, 0);
                            }
                            else
                            {
                                if (Char.myCharz().taskMaint.counts[j] != 1)
                                {
                                    empty = empty + " 0/" + Char.myCharz().taskMaint.counts[j];
                                }
                                mFont tahoma_7_grey2 = mFont.tahoma_7_grey;
                                if (!flag)
                                {
                                    flag = true;
                                    tahoma_7_grey2 = mFont.tahoma_7_blue;
                                    DrawLine(tahoma_7_grey2, empty, xstart + 5 + ((tahoma_7_grey2 == mFont.tahoma_7_blue && GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0), yPaint += 12, 0);
                                }
                                else
                                {
                                    DrawLine(tahoma_7_grey2, "- ...", xstart + 5 + ((tahoma_7_grey2 == mFont.tahoma_7_blue && GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0), yPaint += 12, 0);
                                }
                            }
                        }
                        else if (Char.myCharz().taskMaint.index > j)
                        {
                            DrawLine(mFont.tahoma_7_white, empty, xstart + 5, yPaint += 12, 0);
                        }
                        else
                        {
                            mFont tahoma_7_grey3 = mFont.tahoma_7_grey;
                            if (!flag)
                            {
                                flag = true;
                                tahoma_7_grey3 = mFont.tahoma_7_blue;
                                DrawLine(tahoma_7_grey3, empty, xstart + 5 + ((tahoma_7_grey3 == mFont.tahoma_7_blue && GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0), yPaint += 12, 0);
                            }
                            else
                            {
                                DrawLine(tahoma_7_grey3, "- ...", xstart + 5 + ((tahoma_7_grey3 == mFont.tahoma_7_blue && GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0), yPaint += 12, 0);
                            }
                        }

                    }
                    else if (Char.myCharz().taskMaint.index <= j)
                    {
                        empty = "- " + Char.myCharz().taskMaint.subNames[num2];
                        mFont mFont2 = mFont.tahoma_7_grey;
                        if (!flag)
                        {
                            flag = true;
                            mFont2 = mFont.tahoma_7_blue;
                        }
                        DrawLine(mFont2, empty, xstart + 5 + ((mFont2 == mFont.tahoma_7_blue && GameCanvas.gameTick % 20 > 10) ? (GameCanvas.gameTick % 4 / 2) : 0), yPaint += 12, 0);
                    }
                }
                yPaint += 5;
                for (int k = 0; k < Char.myCharz().taskMaint.details.Length; k++)
                {
                    DrawLine(mFont.tahoma_7_green2, Char.myCharz().taskMaint.details[k], xstart + 5, yPaint += 12, 0);

                }
            }
            else
            {
                int taskMapId = GameScr.getTaskMapId();
                sbyte taskNpcId = GameScr.getTaskNpcId();
                string empty2 = string.Empty;
                if (taskMapId == -3 || taskNpcId == -3)
                {
                    empty2 = mResources.DES_TASK[3];
                }
                else if (Char.myCharz().taskMaint == null && Char.myCharz().ctaskId == 9 && Char.myCharz().nClass.classId == 0)
                {
                    empty2 = mResources.TASK_INPUT_CLASS;
                }
                else if (taskNpcId >= 0 && taskMapId >= 0)
                {
                    empty2 = mResources.DES_TASK[0] + Npc.arrNpcTemplate[taskNpcId].name + mResources.DES_TASK[1] + TileMap.mapNames[taskMapId] + mResources.DES_TASK[2];
                }
                DrawLine(mFont.tahoma_7_white, empty2, xstart + 5, ystart, mFont.LEFT);
            }
        }
        else if (indexMenu == 1)
        {
            yPaint = ystart - 12;
            for (int m = 0; m < Char.myCharz().taskOrders.size(); m++)
            {
                TaskOrder taskOrder = (TaskOrder)Char.myCharz().taskOrders.elementAt(m);
                DrawLine(mFont.tahoma_7_white, taskOrder.name, xstart + 5, yPaint += 12, 0);
                if (taskOrder.count == taskOrder.maxCount)
                {
                    DrawLine(mFont.tahoma_7_white, ((taskOrder.taskId != 0) ? mResources.KILLBOSS : mResources.KILL) + " " + Mob.arrMobTemplate[taskOrder.killId].name + " (" + taskOrder.count + "/" + taskOrder.maxCount + ")", xstart + 5, yPaint += 12, 0);
                }
                else
                {
                    DrawLine(mFont.tahoma_7_blue, ((taskOrder.taskId != 0) ? mResources.KILLBOSS : mResources.KILL) + " " + Mob.arrMobTemplate[taskOrder.killId].name + " (" + taskOrder.count + "/" + taskOrder.maxCount + ")", xstart + 5, yPaint += 12, 0);
                }
                DrawLine(mFont.tahoma_7_grey, taskOrder.description, xstart + 5, yPaint += 12, 0);
                yPaint += 12;
            }
        }
        indexRowMax = Mathf.CeilToInt((yPaint - yScroll + 12) / 12f);
        if (scroll == null || scroll.xPos != xScroll || scroll.yPos != yScroll || scroll.width != wScroll
            || scroll.height != QuestScrollHeight || scroll.nITEM != indexRowMax)
        {
            int previousOffset = scroll?.cmy ?? 0;
            scroll = new Scroll();
            scroll.setStyle(indexRowMax, 12, xScroll, yScroll, wScroll, QuestScrollHeight, styleUPDOWN: true, 1);
            scroll.cmy = scroll.cmtoY = Mathf.Clamp(previousOffset, 0, scroll.cmyLim);
        }
    }

    public void paintMultiLine(mGraphics g, mFont f, string[] arr, string str, int x, int y, int align)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            string text = arr[i];
            if (text.StartsWith("c"))
            {
                if (text.StartsWith("c0"))
                {
                    text = text.Substring(2);
                    f = mFont.tahoma_7b_dark;
                }
                else if (text.StartsWith("c1"))
                {
                    text = text.Substring(2);
                    f = mFont.tahoma_7b_yellow;
                }
                else if (text.StartsWith("c2"))
                {
                    text = text.Substring(2);
                    f = mFont.tahoma_7b_green;
                }
            }
            if (i == 0)
            {
                f.drawString(g, text, x, y, align);
                continue;
            }
            if (i < indexRow + 30 && i > indexRow - 30)
            {
                f.drawString(g, text, x, y += 12, align);
            }
            else
            {
                y += 12;
            }
            yPaint += 12;
            indexRowMax++;
        }
    }

    public void paintMultiLine(mGraphics g, mFont f, string str, int x, int y, int align)
    {
        int num = ((!GameCanvas.isTouch || GameCanvas.w < 320) ? 10 : 20);
        string[] array = f.splitFontArray(str, inforW - num);
        for (int i = 0; i < array.Length; i++)
        {
            if (i == 0)
            {
                f.drawString(g, array[i], x, y, align);
                continue;
            }
            if (i < indexRow + 15 && i > indexRow - 15)
            {
                f.drawString(g, array[i], x, y += 12, align);
            }
            else
            {
                y += 12;
            }
            yPaint += 12;
            indexRowMax++;
        }
    }

    public void cleanCombine()
    {
        for (int i = 0; i < vItemCombine.size(); i++)
        {
            ((Item)vItemCombine.elementAt(i)).isSelect = false;
        }
        vItemCombine.removeAllElements();
    }

    public void hideNow()
    {
        if(SkillPanelActive)ClosePotentialEditor();
        if (timeShow > 0)
        {
            isClose = false;
            return;
        }
        cp = null;
        functionsSocialList = false;
        if (isTypeShop() || TileMap.mapID == 45)
        {
            Char.myCharz().resetPartTemp();
        }
        if (chatTField != null && type == 13 && chatTField.isShow)
        {
            chatTField = null;
        }
        if (type == 13 && !isAccept)
        {
            Service.gI().giaodich(3, -1, -1, -1);
        }
        Res.outz("HIDE PANELLLLLLLLLLLLLLLLLLLLLL");
        SoundMn.gI().buttonClose();
        GameScr.isPaint = true;
        planetMapImage = null;
        mSystem.gcc();
        isClanOption = false;
        isClose = true;
        cleanCombine();
        Hint.clickNpc();
        GameCanvas.panel2 = null;
        GameCanvas.clearAllPointerEvent();
        GameCanvas.clearKeyPressed();
        pointerDownTime = (pointerDownFirstX = 0);
        pointerIsDowning = false;
        isShow = false;
        if ((Char.myCharz().cHP <= 0 || Char.myCharz().statusMe == 14 || Char.myCharz().statusMe == 5) && Char.myCharz().meDead)
        {
            Command center = new Command(mResources.DIES[0], 11038, GameScr.gI());
            GameScr.gI().center = center;
            Char.myCharz().cHP = 0L;
        }
    }

    public void hide()
    {
        if(SkillPanelActive)ClosePotentialEditor();
        if (timeShow > 0)
        {
            isClose = false;
            return;
        }
        cp = null;
        if (isTypeShop() || TileMap.mapID == 45)
        {
            Char.myCharz().resetPartTemp();
        }
        if (chatTField != null && type == 13 && chatTField.isShow)
        {
            chatTField = null;
        }
        if (type == 13 && !isAccept)
        {
            Service.gI().giaodich(3, -1, -1, -1);
        }
        if (type == 15)
        {
            Service.gI().sendThachDau(-1);
        }
        SoundMn.gI().buttonClose();
        GameScr.isPaint = true;
        planetMapImage = null;
        mSystem.gcc();
        isClanOption = false;
        if (type == 0) functionsSocialList = false;
        if (type != 4)
        {
            if (type == 24)
            {
                setTypeGameInfo();
            }
            else if (type == 23)
            {
                setTypeMain();
            }
            else if (type == 3 || type == 14)
            {
                if (isChangeZone)
                {
                    isClose = true;
                }
                else
                {
                    setTypeMain();
                    cmx = (cmtoX = 0);
                }
            }
            else if (type == 18 || type == 20)
            {
                setTypeMain();
                cmx = (cmtoX = 0);
            }
            else if (type == 8 || type == 11 || type == 16)
            {
                if (functionsSocialList) SetTypeMain(true);
                else setTypeAccount();
                cmx = (cmtoX = 0);
            }
            else
            {
                isClose = true;
            }
        }
        else
        {
            setTypeMain();
            cmx = (cmtoX = 0);
        }
        Hint.clickNpc();
        GameCanvas.panel2 = null;
        GameCanvas.clearAllPointerEvent();
        GameCanvas.clearKeyPressed();
        GameCanvas.isFocusPanel2 = false;
        pointerDownTime = (pointerDownFirstX = 0);
        pointerIsDowning = false;
        if ((Char.myCharz().cHP <= 0 || Char.myCharz().statusMe == 14 || Char.myCharz().statusMe == 5) && Char.myCharz().meDead)
        {
            Command center = new Command(mResources.DIES[0], 11038, GameScr.gI());
            GameScr.gI().center = center;
            Char.myCharz().cHP = 0L;
        }
    }

    public void update()
    {
        if (chatTField != null && chatTField.isShow)
        {
            chatTField.update();
            return;
        }
        if (isKiguiXu)
        {
            delayKigui++;
            if (delayKigui == 10)
            {
                delayKigui = 0;
                isKiguiXu = false;
                chatTField.tfChat.setText(string.Empty);
                chatTField.strChat = mResources.kiguiXuchat + " ";
                chatTField.tfChat.name = mResources.input_money;
                chatTField.to = string.Empty;
                chatTField.isShow = true;
                chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
                chatTField.tfChat.setMaxTextLenght(10);
                if (GameCanvas.isTouch)
                {
                    chatTField.tfChat.doChangeToTextBox();
                }
                if (Main.isWindowsPhone)
                {
                    chatTField.tfChat.strInfo = chatTField.strChat;
                }
                if (!Main.isPC)
                {
                    chatTField.startChat2(this, string.Empty);
                }
            }
            return;
        }
        if (isKiguiLuong)
        {
            delayKigui++;
            if (delayKigui == 10)
            {
                delayKigui = 0;
                isKiguiLuong = false;
                chatTField.tfChat.setText(string.Empty);
                chatTField.strChat = mResources.kiguiLuongchat + "  ";
                chatTField.tfChat.name = mResources.input_money;
                chatTField.to = string.Empty;
                chatTField.isShow = true;
                chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
                chatTField.tfChat.setMaxTextLenght(10);
                if (GameCanvas.isTouch)
                {
                    chatTField.tfChat.doChangeToTextBox();
                }
                if (Main.isWindowsPhone)
                {
                    chatTField.tfChat.strInfo = chatTField.strChat;
                }
                if (!Main.isPC)
                {
                    chatTField.startChat2(this, string.Empty);
                }
            }
            return;
        }
        if (scroll != null)
        {
            scroll.updatecm();
        }
        if (tabIcon != null && tabIcon.isShow)
        {
            tabIcon.update();
            return;
        }
        moveCamera();

        if (waitToPerform > 0)
        {
            waitToPerform--;
            if (waitToPerform == 0)
            {
                lastSelect[currentTabIndex] = selected;
                switch (type)
                {
                    case 0:
                        doFireMain();
                        break;
                    case 1:
                    case 17:
                        doFireShop();
                        break;
                    case 2:
                        doFireBox();
                        break;
                    case 3:
                        doFireZone();
                        break;
                    case 4:
                        doFireMap();
                        break;
                    case 7:
                        if (Equals(GameCanvas.panel2) && GameCanvas.panel.type == 2)
                        {
                            doFireBox();
                            return;
                        }
                        doFireInventory();
                        break;
                    case 8:
                        doFireLogMessage();
                        break;
                    case 9:
                        doFireArchivement();
                        break;
                    case 10:
                        doFirePlayerMenu();
                        break;
                    case 11:
                        doFireFriend();
                        break;
                    case 12:
                        doFireCombine();
                        break;
                    case 13:
                        doFireGiaoDich();
                        break;
                    case 14:
                        doFireMapTrans();
                        break;
                    case 15:
                        doFireTop();
                        break;
                    case 16:
                        doFireEnemy();
                        break;
                    case 18:
                        doFireChangeFlag();
                        break;
                    case 20:
                        doFireAccount();
                        break;
                    case 22:
                        doFireAuto();
                        break;
                    case 23:
                        doFireGameInfo();
                        break;
                    case 25:
                        doSpeacialSkill();
                        break;
                }
            }
        }
        for (int i = 0; i < ClanMessage.vMessage.size(); i++)
        {
            ((ClanMessage)ClanMessage.vMessage.elementAt(i)).update();
        }
        updateCombineEff();
    }

    private void doSpeacialSkill()
    {
    }

    private void doFireGameInfo()
    {
        if (selected != -1)
        {
            infoSelect = selected;
            ((GameInfo)vGameInfo.elementAt(infoSelect)).hasRead = true;
            Rms.saveRMSInt(((GameInfo)vGameInfo.elementAt(infoSelect)).id + string.Empty, 1);
            setTypeGameSubInfo();
        }
    }

    private void doFireAuto()
    {
    }

    private void doFireTop()
    {
        if (selected >= -1)
        {
            if (isThachDau)
            {
                Service.gI().sendTop(topName, (sbyte)selected);
                return;
            }
            MyVector myVector = new MyVector(string.Empty);
            myVector.addElement(new Command(mResources.CHAR_ORDER[0], this, 9999, (TopInfo)vTop.elementAt(selected)));
            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            addThachDauDetail((TopInfo)vTop.elementAt(selected));
        }
    }

    private void doFireMapTrans()
    {
        doFireZone();
    }

    private void doFireGiaoDich()
    {
        if (TradeBagActive)
        {
            OpenTradeBagItem();
            return;
        }
        if ((currentTabIndex == 0 && Equals(GameCanvas.panel2)) || currentTabIndex == 2)
        {
            if (Equals(GameCanvas.panel2))
            {
                currItem = (Item)GameCanvas.panel2.vFriendGD.elementAt(selected);
            }
            else
            {
                currItem = (Item)GameCanvas.panel.vFriendGD.elementAt(selected);
            }
            MyVector myVector = new MyVector();
            myVector.addElement(new Command(mResources.CLOSE, this, 8000, currItem));
            if (currItem != null)
            {
                GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                addItemDetail(currItem);
            }
            else
            {
                cp = null;
            }
        }
        if (currentTabIndex == 1)
        {
            if (selected == currentListLength - 3)
            {
                if (isLock)
                {
                    return;
                }
                putMoney();
            }
            else if (selected == currentListLength - 2)
            {
                if (!isAccept)
                {
                    isLock = !isLock;
                    if (isLock)
                    {
                        Service.gI().giaodich(5, -1, -1, -1);
                    }
                    else
                    {
                        hide();
                        InfoDlg.showWait();
                        Service.gI().giaodich(3, -1, -1, -1);
                    }
                }
                else
                {
                    isAccept = false;
                }
            }
            else if (selected == currentListLength - 1)
            {
                if (isLock && !isAccept && isFriendLock)
                {
                    GameCanvas.startYesNoDlg(mResources.do_u_sure_to_trade, new Command(mResources.YES, this, 7002, null), new Command(mResources.NO, this, 4005, null));
                }
            }
            else
            {
                if (isLock)
                {
                    return;
                }
                currItem = (Item)GameCanvas.panel.vMyGD.elementAt(selected);
                MyVector myVector2 = new MyVector();
                myVector2.addElement(new Command(mResources.CLOSE, this, 8000, currItem));
                if (currItem != null)
                {
                    GameCanvas.menu.startAt(myVector2, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                    addItemDetail(currItem);
                }
                else
                {
                    cp = null;
                }
            }
        }
        if (GameCanvas.isTouch)
        {
            selected = -1;
        }
    }

    private void doFireCombine()
    {
        if (currentTabIndex == 0)
        {
            if (selected == -1 || vItemCombine.size() == 0)
            {
                return;
            }
            if (selected == vItemCombine.size())
            {
                keyTouchCombine = -1;
                selected = (GameCanvas.isTouch ? (-1) : 0);
                InfoDlg.showWait();
                Service.gI().combine(1, vItemCombine);
                return;
            }
            if (selected > vItemCombine.size() - 1)
            {
                return;
            }
            currItem = (Item)GameCanvas.panel.vItemCombine.elementAt(selected);
            MyVector myVector = new MyVector();
            myVector.addElement(new Command(mResources.GETOUT, this, 6001, currItem));
            if (currItem != null)
            {
                GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                addItemDetail(currItem);
            }
            else
            {
                cp = null;
            }
        }
        if (currentTabIndex == 1)
        {
            doFireInventory();
        }
    }

    private void doFirePlayerMenu()
    {
        if (selected != -1)
        {
            isSelectPlayerMenu = true;
            hide();
        }
    }

    private void doFireShop()
    {
        currItem = null;
        if (selected < 0)
        {
            return;
        }
        MyVector myVector = new MyVector();
        if (currentTabIndex < currentTabName.Length - ((GameCanvas.panel2 == null) ? 1 : 0) && type != 17)
        {
            currItem = Char.myCharz().arrItemShop[currentTabIndex][selected];
            if (currItem != null)
            {
                if (currItem.isBuySpec)
                {
                    if (currItem.buySpec > 0)
                    {
                        myVector.addElement(new Command(mResources.buy_with + "\n" + Res.formatNumber2(currItem.buySpec), this, 3005, currItem));
                    }
                }
                else if (typeShop == 4)
                {
                    myVector.addElement(new Command(mResources.receive_upper, this, 30001, currItem));
                    myVector.addElement(new Command(mResources.DELETE, this, 30002, currItem));
                    myVector.addElement(new Command(mResources.receive_all, this, 30003, currItem));
                }
                else if (currItem.buyCoin == 0 && currItem.buyGold == 0)
                {
                    if (currItem.powerRequire != 0)
                    {
                        myVector.addElement(new Command(mResources.learn_with + "\n" + Res.formatNumber(currItem.powerRequire) + " \n" + mResources.potential, this, 3004, currItem));
                    }
                    else
                    {
                        myVector.addElement(new Command(mResources.receive_upper + "\n" + mResources.free, this, 3000, currItem));
                    }
                }
                else if (typeShop == 8)
                {
                    if (currItem.buyCoin > 0)
                    {
                        myVector.addElement(new Command(mResources.buy_with + "\n" + Res.formatNumber2(currItem.buyCoin) + "\n" + mResources.XU, this, 30001, currItem));
                    }
                    if (currItem.buyGold > 0)
                    {
                        myVector.addElement(new Command(mResources.buy_with + "\n" + Res.formatNumber2(currItem.buyGold) + "\n" + mResources.LUONG, this, 30002, currItem));
                    }
                }
                else if (typeShop != 2)
                {
                    if (currItem.buyCoin > 0)
                    {
                        myVector.addElement(new Command(mResources.buy_with + "\n" + Res.formatNumber2(currItem.buyCoin) + "\n" + mResources.XU, this, 3000, currItem));
                    }
                    if (currItem.buyGold > 0)
                    {
                        myVector.addElement(new Command(mResources.buy_with + "\n" + Res.formatNumber2(currItem.buyGold) + "\n" + mResources.LUONG, this, 3001, currItem));
                    }
                }
                else
                {
                    if (currItem.buyCoin != -1)
                    {
                        myVector.addElement(new Command(mResources.buy_with + "\n" + Res.formatNumber2(currItem.buyCoin) + "\n" + mResources.XU, this, 10016, currItem));
                    }
                    if (currItem.buyGold != -1)
                    {
                        myVector.addElement(new Command(mResources.buy_with + "\n" + Res.formatNumber2(currItem.buyGold) + "\n" + mResources.LUONG, this, 10017, currItem));
                    }
                }
            }
        }
        else if (typeShop == 0)
        {
            if (selected == 0)
            {
                setNewSelected(Char.myCharz().arrItemBody.Length + Char.myCharz().arrItemBag.Length, resetSelect: false);
            }
            else
            {
                currItem = null;
                if (!GetInventorySelect_isbody(selected, newSelected, Char.myCharz().arrItemBody))
                {
                    Item item = Char.myCharz().arrItemBag[GetInventorySelect_bag(selected, newSelected, Char.myCharz().arrItemBody)];
                    if (item != null)
                    {
                        currItem = item;
                    }
                }
                else
                {
                    Item item2 = Char.myCharz().arrItemBody[GetInventorySelect_body(selected, newSelected)];
                    if (item2 != null)
                    {
                        currItem = item2;
                    }
                }
                if (currItem != null)
                {
                    myVector.addElement(new Command(mResources.SALE, this, 3002, currItem));
                }
            }
        }
        else
        {
            if (type == 17)
            {
                currItem = Char.myCharz().arrItemShop[4][selected];
            }
            else
            {
                currItem = Char.myCharz().arrItemShop[currentTabIndex][selected];
            }
            if (currItem.buyType == 0)
            {
                if (currItem.isHaveOption(87))
                {
                    myVector.addElement(new Command(mResources.kiguiLuong, this, 10013, currItem));
                }
                else
                {
                    myVector.addElement(new Command(mResources.kiguiXu, this, 10012, currItem));
                }
            }
            else if (currItem.buyType == 1)
            {
                myVector.addElement(new Command(mResources.huykigui, this, 10014, currItem));
                myVector.addElement(new Command(mResources.upTop, this, 10018, currItem));
            }
            else if (currItem.buyType == 2)
            {
                myVector.addElement(new Command(mResources.nhantien, this, 10015, currItem));
            }
        }
        if (currItem != null)
        {
            Char.myCharz().setPartTemp(currItem.headTemp, currItem.bodyTemp, currItem.legTemp, currItem.bagTemp);
            if (GameCanvas.panel2 != null && GameCanvas.panel2.type == TYPE_BODY)
            {
                GameCanvas.panel2.OpenBoxDetailTab(currItem, myVector);
                return;
            }
            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            addItemDetail(currItem);
        }
        else
        {
            cp = null;
        }
    }

    private void doFireArchivement()
    {
        if (selected >= 0 && Char.myCharz().arrArchive[selected].isFinish && !Char.myCharz().arrArchive[selected].isRecieve)
        {
            if (!GameCanvas.isTouch)
            {
                Service.gI().getArchivemnt(selected);
            }
            else if (GameCanvas.px > xScroll + wScroll - 40)
            {
                Service.gI().getArchivemnt(selected);
            }
        }
    }

    private void doFireInventory(bool detailOnly = false)
    {
        Res.outz("fire inventory");
        if (Char.myCharz().statusMe == 14 && !detailOnly)
        {
            GameCanvas.startOKDlg(mResources.can_not_do_when_die);
        }
        else
        {
            if (selected == -1)
            {
                return;
            }
            currItem = null;
            MyVector myVector = new MyVector();
            Item[] arrItemBody = Char.myCharz().arrItemBody;
            Item item;
            if (selected >= arrItemBody.Length)
            {
                sbyte b = (sbyte)(selected - arrItemBody.Length);
                item = Char.myCharz().arrItemBag[b];
            }
            else
            {
                item = Char.myCharz().arrItemBody[selected];
            }
            if (item != null)
            {
                currItem = item;
                if (GameCanvas.panel.type == 12)
                {
                    myVector.addElement(new Command(mResources.use_for_combine, this, 6000, currItem));
                }
                else if (GetInventorySelect_isbody(selected, newSelected, Char.myCharz().arrItemBody))
                {
                    if (currItem.template.id == 454)
                    {
                        myVector.addElement(new Command(mResources.USE, this, 2001, currItem));
                        if (!BoxBagGridActive)
                        {
                            Hud.MobileQuickItems.AddAssignmentCommands(myVector, currItem);
                        }
                    }
                    else
                    {
                        myVector.addElement(new Command(mResources.GETOUT, this, 2002, currItem));
                    }
                }
                else if (currItem.IsPetItem || currItem.isTypeBody())
                {
                    myVector.addElement(new Command(mResources.USE, this, 2000, currItem));
                    if (CanEquipForDisciple(currItem) && position != 1)
                    {
                        myVector.addElement(new Command(mResources.MOVEFORPET, this, 2005, currItem));
                    }
                }
                else
                {
                    myVector.addElement(new Command(mResources.USE, this, 2001, currItem));
                    if (!BoxBagGridActive)
                    {
                        Hud.MobileQuickItems.AddAssignmentCommands(myVector, currItem);
                    }
                }
                if (currItem.isTypeBody() && Equals(GameCanvas.panel))
                {
                    string fullName = currItem.getFullName();
                    bool flag = AutoItem.set1.Contains(fullName);
                    bool flag2 = AutoItem.set2.Contains(fullName);
                    if (!flag && !flag2)
                    {
                        myVector.addElement(new Command("Thêm Vào\nSet 1", AutoItem.getInstance(), 4, currItem));
                        myVector.addElement(new Command("Thêm Vào\nSet 2", AutoItem.getInstance(), 5, currItem));
                    }
                    else if (flag && !flag2)
                    {
                        myVector.addElement(new Command("Xóa Khỏi\nSet 1", AutoItem.getInstance(), 6, currItem));
                        myVector.addElement(new Command("Thêm Vào\nSet 2", AutoItem.getInstance(), 5, currItem));
                    }
                    else if (!flag && flag2)
                    {
                        myVector.addElement(new Command("Thêm Vào\nSet 1", AutoItem.getInstance(), 4, currItem));
                        myVector.addElement(new Command("Xóa Khỏi\nSet 2", AutoItem.getInstance(), 7, currItem));
                    }
                    else if (flag && flag2)
                    {
                        myVector.addElement(new Command("Xóa Khỏi\nSet 1", AutoItem.getInstance(), 6, currItem));
                        myVector.addElement(new Command("Xóa Khỏi\nSet 2", AutoItem.getInstance(), 7, currItem));
                    }
                }
                else if (currItem.template.id != 457 && position != 1)
                {
                    if (AutoItem.isAutoUse(currItem.template.id))
                    {
                        myVector.addElement(new Command("Ngưng Auto\nSử Dụng", AutoItem.getInstance(), 2, (int)currItem.template.id));
                    }
                    else
                    {
                        myVector.addElement(new Command("Auto\nSử Dụng", AutoItem.getInstance(), 1, new AutoItem.Item(currItem.template.id, currItem.template.name)));
                    }
                    if (AutoVutDo.CanAutoDiscard(currItem.template.id))
                    {
                        if (!AutoVutDo.listVutDo.Contains(currItem.template.id))
                        {
                            myVector.addElement(new Command("Thêm vào\ndanh sách vứt", AutoVutDo.getInstance(), 7, (int)currItem.template.id));
                        }
                        else
                        {
                            myVector.addElement(new Command("Xóa trong\ndanh sách vứt", AutoVutDo.getInstance(), 8, (int)currItem.template.id));
                        }
                    }

                }
                if (GameCanvas.panel.type != 12 && GameCanvas.panel.type != 13)
                {
                    if (position == 0)
                    {
                        myVector.addElement(new Command(mResources.MOVEOUT, this, 2003, currItem));
                    }
                    else if (position == 1 && !currItem.IsPetItem)
                    {
                        myVector.addElement(new Command(mResources.SALE, this, 3002, currItem));
                    }
                }
                if (detailOnly) { inventoryDetailCommands = myVector; return; }
                if (BoxBagGridActive) { OpenBoxDetailTab(currItem, myVector); return; }
                if (InventoryFrameActive && currentTabIndex == 1) { OpenInventoryItemDetail(currItem); return; }
                GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                addItemDetail(currItem);
            }
            else
            {
                cp = null;
            }
        }
    }

    private void doRada()
    {
        hide();
        if (RadarScr.list == null || RadarScr.list.size() == 0)
        {
            Service.gI().SendRada(0, -1);
            RadarScr.gI().switchToMe();
        }
        else
        {
            RadarScr.gI().switchToMe();
        }
    }

    private void doFireTool()
    {
        int visualSelection = selected;
        selected = InventoryToolIndex(selected);
        try { DoFireToolCommand(); } finally { if (InventoryFrameActive && currentTabIndex == 6) selected = visualSelection; }
    }

    private void DoFireToolCommand()
    {
        if (selected < 0)
        {
            return;
        }
        if (selected < strTool.Length && strTool[selected] == mResources.change_account) {
            EmailLinkFlow.Open(); return;
        }
        if (SoundMn.IsDelAcc && selected == strTool.Length - 1)
        {
            AskToDeleteFunctionsAccount();
            return;
        }
        if (!Char.myCharz().havePet)
        {
            switch (selected)
            {
                case 0:
                    hide();
                    doRada();
                    break;
                case 1:
                    Service.gI().openMenu(54);
                    break;
                case 2:
                    setTypeGameInfo();
                    break;
                case 3:
                    Service.gI().getFlag(0, -1);
                    InfoDlg.showWait();
                    break;
                case 4:
                    if (Char.myCharz().statusMe == 14)
                    {
                        GameCanvas.startOKDlg(mResources.can_not_do_when_die);
                    }
                    else
                    {
                        Service.gI().openUIZone();
                    }
                    break;
                case 5:
                    hide();
                    WorldChat.WorldChatHud.Open();
                    break;
                case 6:
                    setTypeAccount();
                    break;
                case 7:
                    setTypeMain();
                    SelectInventoryFrameTab(6);
                    ResetFunctionsPanel(FunctionsPage.Settings);
                    break;
                case 9:
                    if (GameCanvas.loginScr.isLogin2)
                    {
                        SoundMn.gI().backToRegister();
                    }
                    break;
            }
            return;
        }
        switch (selected)
        {
            case 0:
                hide();
                doRada();
                break;
            case 1:
                Service.gI().openMenu(54);
                break;
            case 2:
                setTypeGameInfo();
                break;
            case 3:
                doFirePet();
                break;
            case 4:
                Service.gI().getFlag(0, -1);
                InfoDlg.showWait();
                break;
            case 5:
                if (Char.myCharz().statusMe == 14)
                {
                    GameCanvas.startOKDlg(mResources.can_not_do_when_die);
                }
                else
                {
                    Service.gI().openUIZone();
                }
                break;
            case 6:
                hide();
                WorldChat.WorldChatHud.Open();
                break;
            case 7:
                setTypeAccount();
                break;
            case 8:
                setTypeMain();
                SelectInventoryFrameTab(6);
                ResetFunctionsPanel(FunctionsPage.Settings);
                break;
            case 10:
                if (GameCanvas.loginScr.isLogin2)
                {
                    SoundMn.gI().backToRegister();
                }
                break;
        }
    }

    private void setTypeGameSubInfo()
    {
        string content = ((GameInfo)vGameInfo.elementAt(infoSelect)).content;
        contenInfo = mFont.tahoma_7_grey.splitFontArray(content, wScroll - 40);
        currentListLength = contenInfo.Length;
        ITEM_HEIGHT = 16;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        type = 24;
        setType(0);
    }

    private void setTypeGameInfo()
    {
        currentListLength = vGameInfo.size();
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        type = 23;
        setType(0);
    }

    private void doFirePet()
    {
        if (!Char.myCharz().havePet) return;
        setTypePetMain();
        show();
    }

    private void searchClan()
    {
        chatTField.strChat = mResources.input_clan_name;
        chatTField.tfChat.name = mResources.clan_name;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        chatTField.tfChat.isFocus = true;
        chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
        if (Main.isWindowsPhone)
        {
            chatTField.tfChat.strInfo = chatTField.strChat;
        }
        if (!Main.isPC)
        {
            chatTField.startChat2(this, string.Empty);
        }
    }

    private void chatClan()
    {
        chatTField.strChat = mResources.chat_clan;
        chatTField.tfChat.name = mResources.CHAT;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        chatTField.tfChat.isFocus = true;
        chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
        if (Main.isWindowsPhone)
        {
            chatTField.tfChat.strInfo = chatTField.strChat;
        }
        if (!Main.isPC)
        {
            chatTField.startChat2(this, string.Empty);
        }
    }

    public void creatClan()
    {
        chatTField.strChat = mResources.input_clan_name_to_create;
        chatTField.tfChat.name = mResources.input_clan_name;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
        if (Main.isWindowsPhone)
        {
            chatTField.tfChat.strInfo = chatTField.strChat;
        }
        if (!Main.isPC)
        {
            chatTField.startChat2(this, string.Empty);
        }
    }

    public void putMoney()
    {
        if (chatTField == null)
        {
            chatTField = new ChatTextField();
            chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
            chatTField.initChatTextField();
            chatTField.parentScreen = GameCanvas.panel;
        }
        chatTField.strChat = mResources.input_money_to_trade;
        chatTField.tfChat.name = mResources.input_money;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
        chatTField.tfChat.setMaxTextLenght(10);
        if (GameCanvas.isTouch)
        {
            chatTField.tfChat.doChangeToTextBox();
        }
        if (Main.isWindowsPhone)
        {
            chatTField.tfChat.strInfo = chatTField.strChat;
        }
        if (!Main.isPC)
        {
            chatTField.startChat2(this, string.Empty);
        }
    }

    public void putQuantily()
    {
        if (chatTField == null)
        {
            chatTField = new ChatTextField();
            chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
            chatTField.initChatTextField();
            chatTField.parentScreen = GameCanvas.panel;
        }
        chatTField.strChat = mResources.input_quantity_to_trade;
        chatTField.tfChat.name = mResources.input_quantity;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
        if (GameCanvas.isTouch)
        {
            chatTField.tfChat.doChangeToTextBox();
        }
        if (Main.isWindowsPhone)
        {
            chatTField.tfChat.strInfo = chatTField.strChat;
        }
        if (!Main.isPC)
        {
            chatTField.startChat2(this, string.Empty);
        }
    }

    public void chagenSlogan()
    {
        chatTField.strChat = mResources.input_clan_slogan;
        chatTField.tfChat.name = mResources.input_clan_slogan;
        chatTField.to = string.Empty;
        chatTField.isShow = true;
        chatTField.tfChat.isFocus = true;
        chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
        if (Main.isWindowsPhone)
        {
            chatTField.tfChat.strInfo = chatTField.strChat;
        }
        if (!Main.isPC)
        {
            chatTField.startChat2(this, string.Empty);
        }
    }

    public void changeIcon()
    {
        if (tabIcon == null)
        {
            tabIcon = new TabClanIcon();
        }
        tabIcon.text = chatTField.tfChat.getText();
        tabIcon.show(isGetName: false);
        chatTField.isShow = false;
    }

    private void addFriend(InfoItem info)
    {
        string text = "|0|1|" + info.charInfo.cName;
        text += "\n";
        text = ((!info.isOnline) ? (text + "|3|1|" + mResources.is_offline) : (text + "|4|1|" + mResources.is_online));
        text += "\n--";
        string text2 = text;
        text = text2 + "\n|5|" + mResources.power + ": " + info.s;
        cp = new ChatPopup();
        popUpDetailInit(cp, text);
        charInfo = info.charInfo;
        currItem = null;
    }

    private void doFireEnemy()
    {
        if (selected >= 0 && vEnemy.size() != 0)
        {
            MyVector myVector = new MyVector();
            currInfoItem = selected;
            myVector.addElement(new Command(mResources.REVENGE, this, 10000, (InfoItem)vEnemy.elementAt(currInfoItem)));
            myVector.addElement(new Command(mResources.DELETE, this, 10001, (InfoItem)vEnemy.elementAt(currInfoItem)));
            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            addFriend((InfoItem)vEnemy.elementAt(selected));
        }
    }

    private void doFireFriend()
    {
        if (selected >= 0 && vFriend.size() != 0)
        {
            MyVector myVector = new MyVector();
            currInfoItem = selected;
            myVector.addElement(new Command(mResources.CHAT, this, 8001, (InfoItem)vFriend.elementAt(currInfoItem)));
            myVector.addElement(new Command(mResources.DELETE, this, 8002, (InfoItem)vFriend.elementAt(currInfoItem)));
            myVector.addElement(new Command(mResources.den, this, 8004, (InfoItem)vFriend.elementAt(currInfoItem)));
            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            addFriend((InfoItem)vFriend.elementAt(selected));
        }
    }

    private void doFireChangeFlag()
    {
        if (selected >= 0)
        {
            MyVector myVector = new MyVector();
            currInfoItem = selected;
            myVector.addElement(new Command(mResources.change_flag, this, 10030, null));
            myVector.addElement(new Command(mResources.BACK, this, 10031, null));
            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
        }
    }

    private void doFireLogMessage()
    {
        if (selected == 0)
        {
            isViewChatServer = !isViewChatServer;
            Rms.saveRMSInt("viewchat", (!isViewChatServer) ? 1 : 0);
            if (GameCanvas.isTouch)
            {
                selected = -1;
            }
        }
        else if (selected >= 0 && logChat.size() != 0)
        {
            MyVector myVector = new MyVector();
            currInfoItem = selected - 1;
            myVector.addElement(new Command(mResources.CHAT, this, 8001, (InfoItem)logChat.elementAt(currInfoItem)));
            myVector.addElement(new Command(mResources.make_friend, this, 8003, (InfoItem)logChat.elementAt(currInfoItem)));
            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            addLogMessage((InfoItem)logChat.elementAt(selected - 1));
        }
    }

    private void doFireClanOption()
    {
        try
        {
            partID = null;
            charInfo = null;
            Res.outz("cSelect= " + cSelected);
            if (selected < 0)
            {
                cSelected = -1;
                return;
            }
            if (Char.myCharz().clan == null)
            {
                if (selected == 0)
                {
                    if (cSelected == 0)
                    {
                        searchClan();
                    }
                    else if (cSelected == 1)
                    {
                        InfoDlg.showWait();
                        creatClan();
                        Service.gI().getClan(1, -1, null);
                    }
                }
                else if (selected != -1)
                {
                    if (selected == 1)
                    {
                        if (isSearchClan)
                        {
                            Service.gI().searchClan(string.Empty);
                        }
                        else if (isViewMember && currClan != null)
                        {
                            GameCanvas.startYesNoDlg(mResources.do_u_want_join_clan + currClan.name, new Command(mResources.YES, this, 4000, currClan), new Command(mResources.NO, this, 4005, currClan));
                        }
                    }
                    else if (isSearchClan)
                    {
                        currClan = getCurrClan();
                        if (currClan != null)
                        {
                            MyVector myVector = new MyVector();
                            myVector.addElement(new Command(mResources.request_join_clan, this, 4000, currClan));
                            myVector.addElement(new Command(mResources.view_clan_member, this, 4001, currClan));
                            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                            addClanDetail(getCurrClan());
                        }
                    }
                    else if (isViewMember)
                    {
                        currMem = getCurrMember();
                        if (currMem != null)
                        {
                            MyVector myVector2 = new MyVector();
                            myVector2.addElement(new Command(mResources.CLOSE, this, 8000, currClan));
                            GameCanvas.menu.startAt(myVector2, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                            GameCanvas.menu.startAt(myVector2, 0, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                            addClanMemberDetail(currMem);
                        }
                    }
                }
            }
            else if (selected == 0)
            {
                if (isMessage)
                {
                    if (cSelected == 0)
                    {
                        if (myMember.size() > 1)
                        {
                            chatClan();
                        }
                        else
                        {
                            member = null;
                            isSearchClan = false;
                            isViewMember = true;
                            isMessage = false;
                            currentListLength = myMember.size() + 2;
                            initTabClans();
                        }
                    }
                    if (cSelected == 1)
                    {
                        Service.gI().clanMessage(1, null, -1);
                    }
                    if (cSelected == 2)
                    {
                        member = null;
                        isSearchClan = false;
                        isViewMember = true;
                        isMessage = false;
                        currentListLength = myMember.size() + 2;
                        initTabClans();
                        getCurrClanOtion();
                    }
                }
                else if (isViewMember)
                {
                    if (cSelected == 0)
                    {
                        isSearchClan = false;
                        isViewMember = false;
                        isMessage = true;
                        currentListLength = ClanMessage.vMessage.size() + 2;
                        initTabClans();
                    }
                    if (cSelected == 1)
                    {
                        if (myMember.size() > 1)
                        {
                            Service.gI().leaveClan();
                        }
                        else
                        {
                            chagenSlogan();
                        }
                    }
                    if (cSelected == 2)
                    {
                        if (myMember.size() > 1)
                        {
                            chagenSlogan();
                        }
                        else
                        {
                            Service.gI().getClan(3, -1, null);
                        }
                    }
                    if (cSelected == 3)
                    {
                        Service.gI().getClan(3, -1, null);
                    }
                }
            }
            else if (selected == 1)
            {
                if (isSearchClan)
                {
                    Service.gI().searchClan(string.Empty);
                }
            }
            else if (isSearchClan)
            {
                currClan = getCurrClan();
                if (currClan != null)
                {
                    MyVector myVector3 = new MyVector();
                    myVector3.addElement(new Command(mResources.view_clan_member, this, 4001, currClan));
                    GameCanvas.menu.startAt(myVector3, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                    addClanDetail(getCurrClan());
                }
            }
            else if (isViewMember)
            {
                Res.outz("TOI DAY 1");
                currMem = getCurrMember();
                if (currMem != null)
                {
                    MyVector myVector4 = new MyVector();
                    Res.outz("TOI DAY 2");
                    if (member != null)
                    {
                        myVector4.addElement(new Command(mResources.CLOSE, this, 8000, null));
                        Res.outz("TOI DAY 3");
                    }
                    else if (myMember != null)
                    {
                        Res.outz("TOI DAY 4");
                        Res.outz("my role= " + Char.myCharz().role);
                        if (Char.myCharz().charID == currMem.ID || Char.myCharz().role == 2)
                        {
                            myVector4.addElement(new Command(mResources.CLOSE, this, 8000, currMem));
                        }
                        if (Char.myCharz().role < 2 && Char.myCharz().charID != currMem.ID)
                        {
                            Res.outz("TOI DAY");
                            if (currMem.role == 0 || currMem.role == 1)
                            {
                                myVector4.addElement(new Command(mResources.CLOSE, this, 8000, currMem));
                            }
                            if (currMem.role == 2)
                            {
                                myVector4.addElement(new Command(mResources.create_clan_co_leader, this, 5002, currMem));
                            }
                            if (Char.myCharz().role == 0)
                            {
                                myVector4.addElement(new Command(mResources.create_clan_leader, this, 5001, currMem));
                                if (currMem.role == 1)
                                {
                                    myVector4.addElement(new Command(mResources.disable_clan_mastership, this, 5003, currMem));
                                }
                            }
                        }
                        if (Char.myCharz().role < currMem.role)
                        {
                            myVector4.addElement(new Command(mResources.kick_clan_mem, this, 5004, currMem));
                        }
                    }
                    GameCanvas.menu.startAt(myVector4, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                    addClanMemberDetail(currMem);
                }
            }
            else if (isMessage)
            {
                currMess = getCurrMessage();
                if (currMess != null)
                {
                    if (currMess.type == 0)
                    {
                        MyVector myVector5 = new MyVector();
                        myVector5.addElement(new Command(mResources.CLOSE, this, 8000, currMess));
                        GameCanvas.menu.startAt(myVector5, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
                        addMessageDetail(currMess);
                    }
                    else if (currMess.type == 1)
                    {
                        if (currMess.playerId != Char.myCharz().charID && cSelected != -1)
                        {
                            Service.gI().clanDonate(currMess.id);
                        }
                    }
                    else if (currMess.type == 2 && currMess.option != null)
                    {
                        if (cSelected == 0)
                        {
                            Service.gI().joinClan(currMess.id, 1);
                        }
                        else if (cSelected == 1)
                        {
                            Service.gI().joinClan(currMess.id, 0);
                        }
                    }
                }
            }
            if (GameCanvas.isTouch)
            {
                cSelected = -1;
                selected = -1;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    private void doFireMain()
    {
        try
        {
            if (currentTabIndex == 0)
            {
                setTypeMap();
            }
            if (currentTabIndex == 1)
            {
                doFireInventory();
            }
            if (currentTabIndex == 2)
            {
                doFireSkill();
            }
            if (currentTabIndex == 3)
            {
                if (mainTabName.Length == 4)
                {
                    doFireTool();
                }
                else
                {
                    doFireClanOption();
                }
            }
            if (currentTabIndex == 5)
            {
                doFireBoxInvenTab();
            }
            if (currentTabIndex == 6)
            {
                doFireTool();
            }
        }
        catch (Exception ex)
        {
            Res.outz("Throw ex " + ex.StackTrace);
        }
    }

    private void doFireSkill()
    {
        if(selected==5) {
            if(Char.myCharz().statusMe==14){GameCanvas.startOKDlg(mResources.can_not_do_when_die);return;}
            Service.gI().speacialSkill(0);
        } else if(selected>=6)SelectPanelSkill(selected-6);
    }

    private void addLogMessage(InfoItem info)
    {
        string text = "|0|1|" + info.charInfo.cName;
        text += "\n";
        text += "\n--";
        text = text + "\n|5|" + Res.split(info.s, "|", 0)[2];
        cp = new ChatPopup();
        popUpDetailInit(cp, text);
        charInfo = info.charInfo;
        currItem = null;
    }

    private void doFireClanIcon()
    {
    }

    private void doFireMap()
    {
        planetMapImage = null;
        mSystem.gcc();
        SmallImage.loadBigRMS();
        setTypeMain();
        cmx = (cmtoX = 0);
    }

    private void doFireZone()
    {
        if (selected != -1)
        {
            Res.outz("FIRE ZONE");
            isChangeZone = true;
            GameCanvas.panel.hide();
        }
    }

    public void updateRequest(int recieve, int maxCap)
    {
        cp.says[cp.says.Length - 1] = mResources.received + " " + recieve + "/" + maxCap;
    }

    private void doFireBox()
    {
        if (selected < 0)
        {
            return;
        }
        currItem = null;
        MyVector myVector = new MyVector();
        if (currentTabIndex == 0 && !Equals(GameCanvas.panel2))
        {
            Item item = Char.myCharz().arrItemBox[selected];
            if (item != null)
            {
                if (item.isTypeBody())
                {
                    if (Char.myCharz().arrItemBody[item.itemOption[0].optionTemplate.type] != null)
                    {
                        myVector.addElement(new Command(mResources.GETOUT, this, 1000, item));
                    }
                    else
                    {
                        myVector.addElement(new Command(mResources.GETOUT, this, 1000, item));
                    }
                }
                else
                {
                    myVector.addElement(new Command(mResources.GETOUT, this, 1000, item));
                }
                currItem = item;
            }
        }
        if (currentTabIndex == 1 || Equals(GameCanvas.panel2))
        {
            Item[] arrItemBody = Char.myCharz().arrItemBody;
            if (selected >= arrItemBody.Length)
            {
                sbyte b = (sbyte)(selected - arrItemBody.Length);
                Item item2 = Char.myCharz().arrItemBag[b];
                if (item2 != null)
                {
                    myVector.addElement(new Command(BoxBagGridActive ? "Cất rương" : mResources.move_to_chest, this, 1001, item2));
                    if (item2.IsPetItem || item2.isTypeBody())
                    {
                        myVector.addElement(new Command(mResources.USE, this, 2000, item2));
                    }
                    else
                    {
                        myVector.addElement(new Command(mResources.USE, this, 2001, item2));
                        if (!BoxBagGridActive)
                        {
                            Hud.MobileQuickItems.AddAssignmentCommands(myVector, item2);
                        }
                    }
                    currItem = item2;
                }
            }
            else
            {
                Item item3 = Char.myCharz().arrItemBody[selected];
                if (item3 != null)
                {
                    myVector.addElement(new Command(BoxBagGridActive ? "Cất rương" : mResources.move_to_chest2, this, 1002, item3));
                    currItem = item3;
                }
            }
        }
        if (currItem != null)
        {
            if (BoxChestGridActive || BoxBagGridActive)
            {
                Panel detailOwner = GameCanvas.panel2 != null ? GameCanvas.panel2 : GameCanvas.panel;
                detailOwner.OpenBoxDetailTab(currItem, myVector);
                return;
            }
            myVector.addElement(new Command(mResources.MOVEOUT, this, 2003, currItem));
            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            addItemDetail(currItem);
        }
        else
        {
            cp = null;
        }
    }

    public void itemRequest(sbyte itemAction, string info, sbyte where, sbyte index)
    {
        GameCanvas.endDlg();
        ItemObject itemObject = new ItemObject();
        itemObject.type = itemAction;
        itemObject.id = index;
        itemObject.where = where;
        GameCanvas.startYesNoDlg(info, new Command(mResources.YES, this, 2004, itemObject), new Command(mResources.NO, this, 4005, null));
    }

    public void saleRequest(sbyte type, string info, short id)
    {
        ItemObject itemObject = new ItemObject();
        itemObject.type = type;
        itemObject.id = id;
        GameCanvas.startYesNoDlg(info, new Command(mResources.YES, this, 3003, itemObject), new Command(mResources.NO, this, 4005, null));
    }

    public void perform(int idAction, object p)
    {
        if (idAction == ConfirmFunctionsAccountDeletion)
        {
            GameCanvas.endDlg();
            if (SoundMn.IsDelAcc) Service.gI().sendDelAcc();
            return;
        }
        if (idAction == ConfirmFunctionsFlagChange)
        {
            GameCanvas.endDlg();
            if (p is int flagIndex)
            {
                Service.gI().getFlag(1, (sbyte)flagIndex);
                hideNow();
            }
            return;
        }
        if (idAction == 9999)
        {
            TopInfo topInfo = (TopInfo)p;
            Service.gI().sendThachDau(topInfo.pId);
        }
        if (idAction == 170391)
        {
            if (Rms.loadRMSInt("levelScreenKN") != 1)
            {
                Rms.saveRMSInt("levelScreenKN", 1);
            }
            else
            {
                Rms.saveRMSInt("levelScreenKN", 0);
            }
            GameMidlet.instance.exit();
        }
        if (idAction == 6001)
        {
            Item item = (Item)p;
            item.isSelect = false;
            GameCanvas.panel.vItemCombine.removeElement(item);
            if (GameCanvas.panel.currentTabIndex == 0)
            {
                GameCanvas.panel.setTabCombine();
            }
        }
        if (idAction == 6000)
        {
            Item item2 = (Item)p;
            for (int i = 0; i < GameCanvas.panel.vItemCombine.size(); i++)
            {
                if (((Item)GameCanvas.panel.vItemCombine.elementAt(i)).template.id == item2.template.id)
                {
                    GameCanvas.startOKDlg(mResources.already_has_item);
                    return;
                }
            }
            item2.isSelect = true;
            GameCanvas.panel.vItemCombine.addElement(item2);
            if (GameCanvas.panel.currentTabIndex == 0)
            {
                GameCanvas.panel.setTabCombine();
            }
        }
        if (idAction == 7000)
        {
            if (isLock)
            {
                GameCanvas.startOKDlg(mResources.unlock_item_to_trade);
                return;
            }
            Item item3 = (Item)p;
            if (!CanOfferTradeBagItem(item3)) return;
            for (int j = 0; j < GameCanvas.panel.vMyGD.size(); j++)
            {
                if (((Item)GameCanvas.panel.vMyGD.elementAt(j)).indexUI == item3.indexUI)
                {
                    GameCanvas.startOKDlg(mResources.already_has_item);
                    return;
                }
            }
            if (item3.quantity > 1)
            {
                currItem = item3;
                putQuantily();
                return;
            }
            AddTradeBagOffer(item3, 1);
        }
        if (idAction == 7002)
        {
            isAccept = true;
            GameCanvas.endDlg();
            Service.gI().giaodich(7, -1, -1, -1);
            hide();
        }
        if (idAction == 8003)
        {
            InfoItem infoItem = (InfoItem)p;
            Service.gI().friend(1, infoItem.charInfo.charID);
            _ = type;
        }
        if (idAction == 8002)
        {
            InfoItem infoItem2 = (InfoItem)p;
            Service.gI().friend(2, infoItem2.charInfo.charID);
        }
        if (idAction == 8004)
        {
            InfoItem infoItem3 = (InfoItem)p;
            Service.gI().gotoPlayer(infoItem3.charInfo.charID);
        }
        if (idAction == 8001)
        {
            Res.outz("chat player");
            InfoItem infoItem4 = (InfoItem)p;
            if (chatTField == null)
            {
                chatTField = new ChatTextField();
                chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
                chatTField.initChatTextField();
                chatTField.parentScreen = GameCanvas.panel;
            }
            chatTField.strChat = mResources.chat_player;
            chatTField.tfChat.name = mResources.chat_with + " " + infoItem4.charInfo.cName;
            chatTField.to = string.Empty;
            chatTField.isShow = true;
            chatTField.tfChat.isFocus = true;
            chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
            if (Main.isWindowsPhone)
            {
                chatTField.tfChat.strInfo = chatTField.strChat;
            }
            if (!Main.isPC)
            {
                chatTField.startChat2(this, string.Empty);
            }
        }
        if (idAction == 1000)
        {
            Service.gI().getItem(BOX_BAG, (sbyte)GetInventorySelect_body(selected, newSelected));
        }
        if (idAction == 1001)
        {
            sbyte id = (sbyte)GetInventorySelect_bag(selected, newSelected, Char.myCharz().arrItemBody);
            Service.gI().getItem(BAG_BOX, id);
        }
        if (idAction == 1003)
        {
            hide();
        }
        if (idAction == 1002)
        {
            Service.gI().getItem(BODY_BOX, (sbyte)GetInventorySelect_body(selected, newSelected));
        }
        if (idAction == 2011)
        {
            Service.gI().useItem(1, 2, (sbyte)GetInventorySelect_body(selected, newSelected), -1);
        }
        if (idAction == 2010)
        {
            Service.gI().useItem(0, 2, (sbyte)GetInventorySelect_body(selected, newSelected), -1);
            Item item6 = (Item)p;
            if (item6 != null && (item6.template.id == 193 || item6.template.id == 194))
            {
                GameCanvas.panel.hide();
            }
        }
        if (idAction == 2000)
        {
            Item[] arrItemBody = Char.myCharz().arrItemBody;
            sbyte id2 = (sbyte)GetInventorySelect_bag(selected, newSelected, arrItemBody);

            Service.gI().getItem(BAG_BODY, id2);
        }
        if (idAction == 2001)
        {
            Res.outz("use item");
            Item item7 = (Item)p;
            bool inventorySelect_isbody = GetInventorySelect_isbody(selected, newSelected, Char.myCharz().arrItemBody);
            sbyte index = (inventorySelect_isbody ? ((sbyte)GetInventorySelect_body(selected, newSelected)) : ((sbyte)GetInventorySelect_bag(selected, newSelected, Char.myCharz().arrItemBody)));
            {
                Service.gI().useItem(0, (!inventorySelect_isbody) ? ((sbyte)1) : ((sbyte)0), index, -1);
            }
            if (item7.template.id == 193 || item7.template.id == 194)
            {
                GameCanvas.panel.hide();
            }
        }
        if (idAction == 2002)
        {
            {
                Service.gI().getItem(BODY_BAG, (sbyte)GetInventorySelect_body(selected, newSelected));
            }
        }
        if (idAction == 2003)
        {
            Res.outz("remove item");
            bool inventorySelect_isbody2 = GetInventorySelect_isbody(selected, newSelected, Char.myCharz().arrItemBody);
            sbyte index2 = (inventorySelect_isbody2 ? ((sbyte)GetInventorySelect_body(selected, newSelected)) : ((sbyte)GetInventorySelect_bag(selected, newSelected, Char.myCharz().arrItemBody)));
            Service.gI().useItem(1, (!inventorySelect_isbody2) ? ((sbyte)1) : ((sbyte)0), index2, -1);
        }
        if (idAction == 2004)
        {
            GameCanvas.endDlg();
            ItemObject itemObject = (ItemObject)p;
            sbyte b2 = (sbyte)itemObject.where;
            sbyte index3 = (sbyte)itemObject.id;
            Service.gI().useItem((sbyte)((itemObject.type != 0) ? 2 : 3), b2, index3, -1);
        }
        if (idAction == 2005)
        {
            EquipForDisciple(p as Item);
        }
        if (idAction == 2006)
        {
            if (Char.myCharz().havePet && !DiscipleFused && selected >= 0
                && selected < (Char.myPetz().arrItemBody?.Length ?? 0)) Service.gI().getItem(PET_BAG, (sbyte)selected);
        }
        if (idAction == 30001)
        {
            Res.outz("nhan do");
            Service.gI().buyItem(0, selected, 0);
        }
        if (idAction == 30002)
        {
            Res.outz("xoa do");
            Service.gI().buyItem(1, selected, 0);
        }
        if (idAction == 30003)
        {
            Res.outz("nhan tat");
            Service.gI().buyItem(2, selected, 0);
        }
        if (idAction == 3000)
        {
            Res.outz("mua do");
            Item item8 = (Item)p;
            Service.gI().buyItem(0, item8.template.id, 0);
        }
        if (idAction == 3001)
        {
            Item item9 = (Item)p;
            GameCanvas.msgdlg.pleasewait();
            Service.gI().buyItem(1, item9.template.id, 0);
        }
        if (idAction == 3002)
        {
            GameCanvas.endDlg();
            bool inventorySelect_isbody3 = GetInventorySelect_isbody(selected, newSelected, Char.myCharz().arrItemBody);
            sbyte id5 = (inventorySelect_isbody3 ? ((sbyte)GetInventorySelect_body(selected, newSelected)) : ((sbyte)GetInventorySelect_bag(selected, newSelected, Char.myCharz().arrItemBody)));
            Service.gI().saleItem(0, (!inventorySelect_isbody3) ? ((sbyte)1) : ((sbyte)0), id5);
        }
        if (idAction == 3003)
        {
            GameCanvas.endDlg();
            ItemObject itemObject2 = (ItemObject)p;
            Service.gI().saleItem(1, (sbyte)itemObject2.type, (short)itemObject2.id);
        }
        if (idAction == 3004)
        {
            Item item10 = (Item)p;
            Service.gI().buyItem(3, item10.template.id, 0);
        }
        if (idAction == 3005)
        {
            Res.outz("mua do");
            Item item11 = (Item)p;
            Service.gI().buyItem(3, item11.template.id, 0);
        }
        if (idAction == 4000)
        {
            Clan clan = (Clan)p;
            if (clan != null)
            {
                GameCanvas.endDlg();
                Service.gI().clanMessage(2, null, clan.ID);
            }
        }
        if (idAction == 4001)
        {
            Clan clan2 = (Clan)p;
            if (clan2 != null)
            {
                InfoDlg.showWait();
                clanReport = mResources.PLEASEWAIT;
                Service.gI().clanMember(clan2.ID);
            }
        }
        if (idAction == 4005)
        {
            GameCanvas.endDlg();
        }
        if (idAction == 4007)
        {
            GameCanvas.endDlg();
        }
        if (idAction == 4006)
        {
            ClanMessage clanMessage = (ClanMessage)p;
            Service.gI().clanDonate(clanMessage.id);
        }
        if (idAction == 5001)
        {
            Member member = (Member)p;
            Service.gI().clanRemote(member.ID, 0);
        }
        if (idAction == 5002)
        {
            Member member2 = (Member)p;
            Service.gI().clanRemote(member2.ID, 1);
        }
        if (idAction == 5003)
        {
            Member member3 = (Member)p;
            Service.gI().clanRemote(member3.ID, 2);
        }
        if (idAction == 5004)
        {
            Member member4 = (Member)p;
            Service.gI().clanRemote(member4.ID, -1);
        }






        if (idAction == 10000)
        {
            InfoItem infoItem5 = (InfoItem)p;
            Service.gI().enemy(1, infoItem5.charInfo.charID);
            GameCanvas.panel.hideNow();
        }
        if (idAction == 10001)
        {
            InfoItem infoItem6 = (InfoItem)p;
            Service.gI().enemy(2, infoItem6.charInfo.charID);
            InfoDlg.showWait();
        }
        if (idAction == 10012)
        {
            if (chatTField == null)
            {
                chatTField = new ChatTextField();
                chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
                chatTField.initChatTextField();
                chatTField.parentScreen = ((GameCanvas.panel2 != null) ? GameCanvas.panel2 : GameCanvas.panel);
            }
            chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
            chatTField.tfChat.setText(string.Empty);
            if (currItem.quantity == 1)
            {
                chatTField.strChat = mResources.kiguiXuchat;
                chatTField.tfChat.name = mResources.input_money;
            }
            else
            {
                chatTField.strChat = mResources.input_quantity + " ";
                chatTField.tfChat.name = mResources.input_quantity;
            }
            chatTField.tfChat.setMaxTextLenght(10);
            chatTField.to = string.Empty;
            chatTField.isShow = true;
            chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
            if (GameCanvas.isTouch)
            {
                chatTField.tfChat.doChangeToTextBox();
            }
            if (Main.isWindowsPhone)
            {
                chatTField.tfChat.strInfo = chatTField.strChat;
            }
            if (!Main.isPC)
            {
                chatTField.startChat2(this, string.Empty);
            }
        }
        if (idAction == 10013)
        {
            if (chatTField == null)
            {
                chatTField = new ChatTextField();
                chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
                chatTField.initChatTextField();
                chatTField.parentScreen = ((GameCanvas.panel2 != null) ? GameCanvas.panel2 : GameCanvas.panel);
            }
            chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
            chatTField.tfChat.setText(string.Empty);
            if (currItem.quantity == 1)
            {
                chatTField.strChat = mResources.kiguiLuongchat;
                chatTField.tfChat.name = mResources.input_money;
            }
            else
            {
                chatTField.strChat = mResources.input_quantity + "  ";
                chatTField.tfChat.name = mResources.input_quantity;
            }
            chatTField.to = string.Empty;
            chatTField.isShow = true;
            chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
            if (GameCanvas.isTouch)
            {
                chatTField.tfChat.doChangeToTextBox();
            }
            if (Main.isWindowsPhone)
            {
                chatTField.tfChat.strInfo = chatTField.strChat;
            }
            if (!Main.isPC)
            {
                chatTField.startChat2(this, string.Empty);
            }
        }
        if (idAction == 10014)
        {
            Item item12 = (Item)p;
            Service.gI().kigui(1, item12.itemId, -1, -1, -1);
            InfoDlg.showWait();
        }
        if (idAction == 10015)
        {
            Item item13 = (Item)p;
            Service.gI().kigui(2, item13.itemId, -1, -1, -1);
            InfoDlg.showWait();
        }
        if (idAction == 10016)
        {
            Item item14 = (Item)p;
            Service.gI().kigui(3, item14.itemId, 0, item14.buyCoin, -1);
            InfoDlg.showWait();
        }
        if (idAction == 10017)
        {
            Item item15 = (Item)p;
            Service.gI().kigui(3, item15.itemId, 1, item15.buyGold, -1);
            InfoDlg.showWait();
        }
        if (idAction == 10018)
        {
            Item item16 = (Item)p;
            Service.gI().kigui(5, item16.itemId, -1, -1, -1);
            InfoDlg.showWait();
        }
        if (idAction == 10019)
        {
            GameCanvas.instance.switchAccount();
        }
        if (idAction == 10020)
        {
            GameCanvas.endDlg();
        }
        if (idAction == 10030)
        {
            Service.gI().getFlag(1, (sbyte)selected);
            GameCanvas.panel.hideNow();
        }
        if (idAction == 10031)
        {
            GameCanvas.menu.showMenu = false;
        }
        if (idAction == 11000)
        {
            Service.gI().kigui(0, currItem.itemId, 1, currItem.buyRuby, 1);
            GameCanvas.endDlg();
        }
        if (idAction == 11001)
        {
            Service.gI().kigui(0, currItem.itemId, 1, currItem.buyRuby, currItem.quantilyToBuy);
            GameCanvas.endDlg();
        }
        if (idAction == 11002)
        {
            chatTField.isShow = false;
            GameCanvas.endDlg();
        }
    }

    public void onChatFromMe(string text, string to)
    {
        if (chatTField.tfChat.getText() == null || chatTField.tfChat.getText().Equals(string.Empty) || text.Equals(string.Empty) || text == null)
        {
            chatTField.isShow = false;
        }
        else if (chatTField.strChat.Equals(mResources.input_clan_name))
        {
            InfoDlg.showWait();
            chatTField.isShow = false;
            Service.gI().searchClan(text);
        }
        else if (chatTField.strChat.Equals(mResources.chat_clan))
        {
            InfoDlg.showWait();
            chatTField.isShow = false;
            Service.gI().clanMessage(0, text, -1);
        }
        else if (chatTField.strChat.Equals(mResources.input_clan_name_to_create))
        {
            if (chatTField.tfChat.getText() == string.Empty)
            {
                GameScr.info1.addInfo(mResources.clan_name_blank, 0);
                return;
            }
            if (tabIcon == null)
            {
                tabIcon = new TabClanIcon();
            }
            tabIcon.text = chatTField.tfChat.getText();
            tabIcon.show(isGetName: false);
            chatTField.isShow = false;
        }
        else if (!chatTField.strChat.Equals(mResources.input_clan_slogan))
        {
            if (chatTField.strChat.Equals(mResources.input_Inventory_Pass))
            {
                try
                {
                    int lockInventory = int.Parse(chatTField.tfChat.getText());
                    chatTField.isShow = false;
                    chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
                    hide();
                    if (chatTField.tfChat.getText().Length != 6 || chatTField.tfChat.getText().Equals(string.Empty))
                    {
                        GameCanvas.startOKDlg(mResources.input_Inventory_Pass_wrong);
                    }
                    else
                    {
                        Service.gI().setLockInventory(lockInventory);
                        chatTField.isShow = false;
                        chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
                        hide();
                    }
                    return;
                }
                catch (Exception)
                {
                    GameCanvas.startOKDlg(mResources.ALERT_PRIVATE_PASS_2);
                    return;
                }
            }
            if (chatTField.strChat.Equals(mResources.chat_player))
            {
                chatTField.isShow = false;
                InfoItem infoItem = null;
                if (type == 8)
                {
                    infoItem = (InfoItem)logChat.elementAt(currInfoItem);
                }
                else if (type == 11)
                {
                    infoItem = (InfoItem)vFriend.elementAt(currInfoItem);
                }
                if (infoItem.charInfo.charID != Char.myCharz().charID)
                {
                    Service.gI().chatPlayer(text, infoItem.charInfo.charID);
                }
            }
            else if (chatTField.strChat.Equals(mResources.input_quantity_to_trade))
            {
                int num = 0;
                try
                {
                    num = int.Parse(chatTField.tfChat.getText());
                }
                catch (Exception)
                {
                    GameCanvas.startOKDlg(mResources.input_quantity_wrong);
                    chatTField.isShow = false;
                    chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
                    return;
                }
                if (!CanOfferTradeBagItem(currItem) || num <= 0 || num > currItem.quantity)
                {
                    GameCanvas.startOKDlg(mResources.input_quantity_wrong);
                    chatTField.isShow = false;
                    chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
                    return;
                }
                AddTradeBagOffer(currItem, num);
                chatTField.isShow = false;
                chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
            }
            else if (chatTField.strChat == mResources.input_money_to_trade)
            {
                int num2;
                if (!int.TryParse(chatTField.tfChat.getText(), out num2) || num2 <= 0)
                {
                    GameCanvas.startOKDlg("Số tiền không hợp lệ. Nhập số nguyên lớn hơn 0.");
                    chatTField.isShow = false;
                    chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
                    return;
                }
                if (num2 > Char.myCharz().xu)
                {
                    GameCanvas.startOKDlg(mResources.not_enough_money);
                    chatTField.isShow = false;
                    chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
                }
                else
                {
                    moneyGD = num2;
                    Service.gI().giaodich(2, -1, -1, num2);
                    chatTField.isShow = false;
                    chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
                }
            }
            else if (chatTField.strChat.Equals(mResources.kiguiXuchat))
            {
                try
                {
                    Service.gI().kigui(0, currItem.itemId, 0, int.Parse(chatTField.tfChat.getText()), 1);
                }
                catch (Exception)
                {
                    GameCanvas.startOKDlg(mResources.input_money_wrong);
                }
                chatTField.isShow = false;
            }
            else if (chatTField.strChat.Equals(mResources.kiguiXuchat + " "))
            {
                try
                {
                    Service.gI().kigui(0, currItem.itemId, 0, int.Parse(chatTField.tfChat.getText()), currItem.quantilyToBuy);
                }
                catch (Exception)
                {
                    GameCanvas.startOKDlg(mResources.input_money_wrong);
                }
                chatTField.isShow = false;
            }
            else if (chatTField.strChat.Equals(mResources.kiguiLuongchat))
            {
                doNotiRuby(0);
                chatTField.isShow = false;
            }
            else if (chatTField.strChat.Equals(mResources.kiguiLuongchat + "  "))
            {
                doNotiRuby(1);
                chatTField.isShow = false;
            }
            else if (chatTField.strChat.Equals(mResources.input_quantity + " "))
            {
                int quantity;
                if (!int.TryParse(chatTField.tfChat.getText(), out quantity) || quantity <= 0 || quantity > currItem.quantity)
                {
                    GameCanvas.startOKDlg("Số lượng phải là số nguyên từ 1 đến " + currItem.quantity + ".");
                    return;
                }
                currItem.quantilyToBuy = quantity;
                isKiguiXu = true;
                chatTField.isShow = false;
            }
            else if (chatTField.strChat.Equals(mResources.input_quantity + "  "))
            {
                int quantity;
                if (!int.TryParse(chatTField.tfChat.getText(), out quantity) || quantity <= 0 || quantity > currItem.quantity)
                {
                    GameCanvas.startOKDlg("Số lượng phải là số nguyên từ 1 đến " + currItem.quantity + ".");
                    return;
                }
                currItem.quantilyToBuy = quantity;
                isKiguiLuong = true;
                chatTField.isShow = false;
            }
        }
        else if (chatTField.tfChat.getText() == string.Empty)
        {
            GameScr.info1.addInfo(mResources.clan_slogan_blank, 0);
        }
        else
        {
            Service.gI().getClan(4, (sbyte)Char.myCharz().clan.imgID, chatTField.tfChat.getText());
            chatTField.isShow = false;
        }
    }

    public void onCancelChat()
    {
        chatTField.tfChat.setIputType(TField.INPUT_TYPE_ANY);
    }

    public void setCombineEff(int type)
    {
        typeCombine = type;
        rS = 90;
        if (typeCombine == 0)
        {
            iDotS = 5;
            angleS = (angleO = 90);
            time = 2;
            for (int i = 0; i < vItemCombine.size(); i++)
            {
                Item item = (Item)vItemCombine.elementAt(i);
                if (item != null)
                {
                    if (item.template.type == 14)
                    {
                        iconID2 = item.template.iconID;
                    }
                    else
                    {
                        iconID1 = item.template.iconID;
                    }
                }
            }
        }
        else if (typeCombine == 1)
        {
            iDotS = 2;
            angleS = (angleO = 0);
            time = 1;
            for (int j = 0; j < vItemCombine.size(); j++)
            {
                Item item2 = (Item)vItemCombine.elementAt(j);
                if (item2 != null)
                {
                    if (j == 0)
                    {
                        iconID1 = item2.template.iconID;
                    }
                    else
                    {
                        iconID2 = item2.template.iconID;
                    }
                }
            }
        }
        else if (typeCombine == 2)
        {
            iDotS = 7;
            angleS = (angleO = 25);
            time = 1;
            for (int k = 0; k < vItemCombine.size(); k++)
            {
                Item item3 = (Item)vItemCombine.elementAt(k);
                if (item3 != null)
                {
                    iconID1 = item3.template.iconID;
                }
            }
        }
        else if (typeCombine == 3)
        {
            xS = GameCanvas.hw;
            yS = GameCanvas.hh;
            iDotS = 1;
            angleS = (angleO = 1);
            time = 4;
            for (int l = 0; l < vItemCombine.size(); l++)
            {
                Item item4 = (Item)vItemCombine.elementAt(l);
                if (item4 != null)
                {
                    iconID1 = item4.template.iconID;
                }
            }
        }
        else if (typeCombine == 4)
        {
            iDotS = vItemCombine.size();
            iconID = new short[iDotS];
            angleS = (angleO = 25);
            time = 1;
            for (int m = 0; m < vItemCombine.size(); m++)
            {
                Item item5 = (Item)vItemCombine.elementAt(m);
                if (item5 != null)
                {
                    iconID[m] = item5.template.iconID;
                }
            }
        }
        speed = 1;
        isSpeedCombine = true;
        isDoneCombine = false;
        isCompleteEffCombine = false;
        iAngleS = 360 / iDotS;
        xArgS = new int[iDotS];
        yArgS = new int[iDotS];
        xDotS = new int[iDotS];
        yDotS = new int[iDotS];
        setDotStar();
        isPaintCombine = true;
        countUpdate = 10;
        countR = 30;
        countWait = 10;
        addTextCombineNPC(idNPC, mResources.combineSpell);
    }

    private void updateCombineEff()
    {
        countUpdate--;
        if (countUpdate < 0)
        {
            countUpdate = 0;
        }
        countR--;
        if (countR < 0)
        {
            countR = 0;
        }
        if (countUpdate != 0)
        {
            return;
        }
        if (!isCompleteEffCombine)
        {
            if (time > 0)
            {
                if (combineSuccess != -1)
                {
                    if (typeCombine == 3)
                    {
                        if (GameCanvas.gameTick % 10 == 0)
                        {
                            EffecMn.addEff(new Effect(21, xS - 10, yS + 25, 4, 1, 1));
                            time--;
                        }
                    }
                    else
                    {
                        if (GameCanvas.gameTick % 2 == 0)
                        {
                            if (isSpeedCombine)
                            {
                                if (speed < 40)
                                {
                                    speed += 2;
                                }
                            }
                            else if (speed > 10)
                            {
                                speed -= 2;
                            }
                        }
                        if (countR == 0)
                        {
                            if (isSpeedCombine)
                            {
                                if (rS > 0)
                                {
                                    rS -= 5;
                                }
                                else if (GameCanvas.gameTick % 10 == 0)
                                {
                                    isSpeedCombine = false;
                                    time--;
                                    countR = 5;
                                    countWait = 10;
                                }
                            }
                            else if (rS < 90)
                            {
                                rS += 5;
                            }
                            else if (GameCanvas.gameTick % 10 == 0)
                            {
                                isSpeedCombine = true;
                                countR = 10;
                            }
                        }
                        angleS = angleO;
                        angleS -= speed;
                        if (angleS >= 360)
                        {
                            angleS -= 360;
                        }
                        if (angleS < 0)
                        {
                            angleS = 360 + angleS;
                        }
                        angleO = angleS;
                        setDotStar();
                    }
                }
            }
            else if (GameCanvas.gameTick % 20 == 0)
            {
                isCompleteEffCombine = true;
            }
            if (GameCanvas.gameTick % 20 == 0)
            {
                if (typeCombine != 3)
                {
                    EffectPanel.addServerEffect(132, xS, yS, 2);
                }
                EffectPanel.addServerEffect(114, xS, yS + 20, 2);
            }
        }
        else
        {
            if (!isCompleteEffCombine)
            {
                return;
            }
            if (combineSuccess == 1)
            {
                if (countWait == 10)
                {
                    EffecMn.addEff(new Effect(22, xS - 3, yS + 25, 4, 1, 1));
                }
                countWait--;
                if (countWait < 0)
                {
                    countWait = 0;
                }
                if (rS < 300)
                {
                    rS = Res.abs(rS + 10);
                    if (rS == 20)
                    {
                        addTextCombineNPC(idNPC, mResources.combineFail);
                    }
                }
                else if (GameCanvas.gameTick % 20 == 0)
                {
                    if (GameCanvas.w > 2 * WIDTH_PANEL)
                    {
                        GameCanvas.panel2 = new Panel();
                        GameCanvas.panel2.tabName[7] = new string[1][] { new string[1] { string.Empty } };
                        GameCanvas.panel2.setTypeBodyOnly();
                        GameCanvas.panel2.show();
                    }
                    combineSuccess = -1;
                    isDoneCombine = true;
                    if (typeCombine == 4)
                    {
                        GameCanvas.panel.hideNow();
                    }
                }
                setDotStar();
            }
            else
            {
                if (combineSuccess != 0)
                {
                    return;
                }
                if (countWait == 10)
                {
                    if (typeCombine == 2)
                    {
                        EffecMn.addEff(new Effect(20, xS - 3, yS + 15, 4, 2, 1));
                    }
                    else
                    {
                        EffecMn.addEff(new Effect(21, xS - 10, yS + 25, 4, 1, 1));
                    }
                    addTextCombineNPC(idNPC, mResources.combineSuccess);
                    isPaintCombine = false;
                }
                if (isPaintCombine)
                {
                    return;
                }
                countWait--;
                if (countWait < -50)
                {
                    countWait = -50;
                    if (typeCombine < 3 && GameCanvas.w > 2 * WIDTH_PANEL)
                    {
                        GameCanvas.panel2 = new Panel();
                        GameCanvas.panel2.tabName[7] = new string[1][] { new string[1] { string.Empty } };
                        GameCanvas.panel2.setTypeBodyOnly();
                        GameCanvas.panel2.show();
                    }
                    combineSuccess = -1;
                    isDoneCombine = true;
                    if (typeCombine == 4)
                    {
                        GameCanvas.panel.hideNow();
                    }
                }
            }
        }
    }

    public void paintCombineEff(mGraphics g)
    {
        GameScr.gI().paintBlackSky(g);
        paintCombineNPC(g);
        if (GameCanvas.gameTick % 4 == 0)
        {
            g.drawImage(ItemMap.imageFlare, xS, yS + 15, mGraphics.BOTTOM | mGraphics.HCENTER);
        }
        if (typeCombine == 0)
        {
            for (int i = 0; i < yArgS.Length; i++)
            {
                SmallImage.drawSmallImage(g, iconID1, xS, yS, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                if (isPaintCombine)
                {
                    SmallImage.drawSmallImage(g, iconID2, xDotS[i], yDotS[i], 0, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }
        }
        else if (typeCombine == 1)
        {
            if (!isPaintCombine)
            {
                SmallImage.drawSmallImage(g, iconID3, xS, yS, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                return;
            }
            for (int j = 0; j < yArgS.Length; j++)
            {
                SmallImage.drawSmallImage(g, iconID1, xDotS[0], yDotS[0], 0, mGraphics.VCENTER | mGraphics.HCENTER);
                SmallImage.drawSmallImage(g, iconID2, xDotS[1], yDotS[1], 0, mGraphics.VCENTER | mGraphics.HCENTER);
            }
        }
        else if (typeCombine == 2)
        {
            if (!isPaintCombine)
            {
                SmallImage.drawSmallImage(g, iconID3, xS, yS, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                return;
            }
            for (int k = 0; k < yArgS.Length; k++)
            {
                SmallImage.drawSmallImage(g, iconID1, xDotS[k], yDotS[k], 0, mGraphics.VCENTER | mGraphics.HCENTER);
            }
        }
        else if (typeCombine != 3)
        {
            if (typeCombine != 4)
            {
                return;
            }
            if (!isPaintCombine)
            {
                if (iconID3 != -1)
                {
                    SmallImage.drawSmallImage(g, iconID3, xS, yS, 0, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }
            else
            {
                for (int l = 0; l < iconID.Length; l++)
                {
                    SmallImage.drawSmallImage(g, iconID[l], xDotS[l], yDotS[l], 0, mGraphics.VCENTER | mGraphics.HCENTER);
                }
            }
        }
        else if (!isPaintCombine)
        {
            SmallImage.drawSmallImage(g, iconID3, xS, yS, 0, mGraphics.VCENTER | mGraphics.HCENTER);
        }
        else
        {
            SmallImage.drawSmallImage(g, iconID1, xS, yS, 0, mGraphics.VCENTER | mGraphics.HCENTER);
        }
    }

    private void setDotStar()
    {
        for (int i = 0; i < yArgS.Length; i++)
        {
            if (angleS >= 360)
            {
                angleS -= 360;
            }
            if (angleS < 0)
            {
                angleS = 360 + angleS;
            }
            yArgS[i] = Res.abs(rS * Res.sin(angleS) / 1024);
            xArgS[i] = Res.abs(rS * Res.cos(angleS) / 1024);
            if (angleS < 90)
            {
                xDotS[i] = xS + xArgS[i];
                yDotS[i] = yS - yArgS[i];
            }
            else if (angleS >= 90 && angleS < 180)
            {
                xDotS[i] = xS - xArgS[i];
                yDotS[i] = yS - yArgS[i];
            }
            else if (angleS >= 180 && angleS < 270)
            {
                xDotS[i] = xS - xArgS[i];
                yDotS[i] = yS + yArgS[i];
            }
            else
            {
                xDotS[i] = xS + xArgS[i];
                yDotS[i] = yS + yArgS[i];
            }
            angleS -= iAngleS;
        }
    }

    public void paintCombineNPC(mGraphics g)
    {
        g.translate(-GameScr.cmx, -GameScr.cmy);
        if (typeCombine < 3)
        {
            for (int i = 0; i < GameScr.vNpc.size(); i++)
            {
                Npc npc = (Npc)GameScr.vNpc.elementAt(i);
                if (npc.template.npcTemplateId == idNPC)
                {
                    npc.paint(g);
                    if (npc.chatInfo != null)
                    {
                        npc.chatInfo.paint(g, npc.cx, npc.cy - npc.ch - GameCanvas.transY, npc.cdir);
                    }
                }
            }
        }
        GameCanvas.resetTrans(g);
        if (GameCanvas.gameTick % 4 == 0)
        {
            g.drawImage(ItemMap.imageFlare, xS - 5, yS + 15, mGraphics.BOTTOM | mGraphics.HCENTER);
            g.drawImage(ItemMap.imageFlare, xS + 5, yS + 15, mGraphics.BOTTOM | mGraphics.HCENTER);
            g.drawImage(ItemMap.imageFlare, xS, yS + 15, mGraphics.BOTTOM | mGraphics.HCENTER);
        }
        for (int j = 0; j < Effect2.vEffect3.size(); j++)
        {
            ((Effect2)Effect2.vEffect3.elementAt(j)).paint(g);
        }
    }

    public void addTextCombineNPC(int idNPC, string text)
    {
        if (typeCombine >= 3)
        {
            return;
        }
        for (int i = 0; i < GameScr.vNpc.size(); i++)
        {
            Npc npc = (Npc)GameScr.vNpc.elementAt(i);
            if (npc.template.npcTemplateId == idNPC)
            {
                npc.addInfo(text);
            }
        }
    }

    public void setTypeAccount()
    {
        type = 20;
        setType(0);
        setTabAccount();
        cmx = (cmtoX = 0);
    }

    private void setTabAccount()
    {
        strAccount = Main.IphoneVersionApp
            ? new[] { mResources.inventory_Pass, mResources.friend, mResources.enemy, mResources.msg }
            : new[] { mResources.inventory_Pass, mResources.friend, mResources.enemy, mResources.msg, mResources.charger };
        currentListLength = strAccount.Length;
        ITEM_HEIGHT = 24;
        selected = (GameCanvas.isTouch ? (-1) : 0);
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
    }

    private void paintAccount(mGraphics g)
    {
        g.setClip(xScroll, yScroll, wScroll, hScroll);
        g.translate(0, -cmy);
        for (int i = 0; i < strAccount.Length; i++)
        {
            int x = xScroll;
            int num = yScroll + i * ITEM_HEIGHT;
            int num2 = wScroll - 1;
            int h = ITEM_HEIGHT - 1;
            if (num - cmy <= yScroll + hScroll && num - cmy >= yScroll - ITEM_HEIGHT)
            {
                g.setColor((i != selected) ? 15196114 : 16383818);
                g.fillRect(x, num, num2, h);
                mFont.tahoma_7b_dark.drawString(g, strAccount[i], xScroll + wScroll / 2, num + 6, mFont.CENTER);
            }
        }
        paintScrollArrow(g);
    }

    private void doFireAccount()
    {
        if (selected >= 0 && selected < currentListLength)
        {
            ActivateAccountAction((AccountAction)selected);
        }
    }

    private enum AccountAction { AccessCode, Friends, Enemies, Messages, TopUp }

    private void ActivateAccountAction(AccountAction action)
    {
        switch (action)
        {
            case AccountAction.AccessCode:
                GameCanvas.endDlg();
                if (chatTField == null)
                {
                    chatTField = new ChatTextField();
                    chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
                    chatTField.initChatTextField();
                    chatTField.parentScreen = GameCanvas.panel;
                }
                chatTField.tfChat.setText(string.Empty);
                chatTField.strChat = mResources.input_Inventory_Pass;
                chatTField.tfChat.name = mResources.input_Inventory_Pass;
                chatTField.to = string.Empty;
                chatTField.isShow = true;
                chatTField.tfChat.isFocus = true;
                chatTField.tfChat.setIputType(TField.INPUT_TYPE_NUMERIC);
                if (GameCanvas.isTouch)
                {
                    chatTField.tfChat.doChangeToTextBox();
                }
                if (!Main.isPC)
                {
                    chatTField.startChat2(this, string.Empty);
                }
                if (Main.isWindowsPhone)
                {
                    chatTField.tfChat.strInfo = chatTField.strChat;
                }
                break;
            case AccountAction.Friends:
                Service.gI().friend(0, -1);
                InfoDlg.showWait();
                break;
            case AccountAction.Enemies:
                Service.gI().enemy(0, -1);
                InfoDlg.showWait();
                break;
            case AccountAction.Messages:
                setTypeMessage();
                if (chatTField == null)
                {
                    chatTField = new ChatTextField();
                    chatTField.tfChat.y = GameCanvas.h - 35 - ChatTextField.gI().tfChat.height;
                    chatTField.initChatTextField();
                    chatTField.parentScreen = GameCanvas.panel;
                }
                break;
            case AccountAction.TopUp:
                if (mResources.language == 2)
                {
                    string url = "http://dragonball.indonaga.com/coda/?username=" + GameCanvas.loginScr.tfUser.getText();
                    hideNow();
                    try
                    {
                        GameMidlet.instance.platformRequest(url);
                        break;
                    }
                    catch (Exception ex)
                    {
                        ex.StackTrace.ToString();
                        break;
                    }
                }
                hideNow();
                if (Char.myCharz().taskMaint == null || Char.myCharz().taskMaint.taskId <= 10)
                {
                    GameCanvas.startOKDlg(mResources.finishBomong);
                }
                else
                {
                    MoneyCharge.gI().switchToMe();
                }
                break;
        }
    }

    public void setTypeSpeacialSkill()
    {
        type = 25;
        setType(0);
        setTabSpeacialSkill();
        currentTabIndex = 0;
    }

    private void setTabSpeacialSkill()
    {
        ITEM_HEIGHT = 24;
        currentListLength = Char.myCharz().infoSpeacialSkill[currentTabIndex].Length;
        cmyLim = currentListLength * ITEM_HEIGHT - hScroll;
        if (cmyLim < 0)
        {
            cmyLim = 0;
        }
        cmy = (cmtoY = cmyLast[currentTabIndex]);
        if (cmy < 0)
        {
            cmy = (cmtoY = 0);
        }
        if (cmy > cmyLim)
        {
            cmy = (cmtoY = cmyLim);
        }
        selected = (GameCanvas.isTouch ? (-1) : 0);
    }

    public bool isTypeShop()
    {
        return type == 1;
    }

    private void doNotiRuby(int type)
    {
        try
        {
            currItem.buyRuby = int.Parse(chatTField.tfChat.getText());
        }
        catch (Exception)
        {
            GameCanvas.startOKDlg(mResources.input_money_wrong);
            chatTField.isShow = false;
            return;
        }
        Command cmdYes = new Command(mResources.YES, this, (type != 0) ? 11001 : 11000, null);
        Command cmdNo = new Command(mResources.NO, this, 11002, null);
        GameCanvas.startYesNoDlg(mResources.notiRuby, cmdYes, cmdNo);
    }

    public static void paintUpgradeEffect(int x, int y, int wItem, int hItem, int nline, int cl, mGraphics g)
    {
        try
        {
            int num = ((wItem << 1) + (hItem << 1)) / nline;
            nsize = sizeUpgradeEff.Length;
            if (nline > 4)
            {
                nsize = 2;
            }
            for (int i = 0; i < nline; i++)
            {
                for (int j = 0; j < nsize; j++)
                {
                    int wSize = ((sizeUpgradeEff[j] <= 1) ? 1 : ((sizeUpgradeEff[j] >> 1) + 1));
                    int x2 = x + upgradeEffectX(num * i, GameCanvas.gameTick - j * 4, wItem, hItem, wSize);
                    int y2 = y + upgradeEffectY(num * i, GameCanvas.gameTick - j * 4, wItem, hItem, wSize);
                    g.setColor(colorUpgradeEffect[cl][j]);
                    g.fillRect(x2, y2, sizeUpgradeEff[j], sizeUpgradeEff[j]);
                }
            }
        }
        catch (Exception)
        {
        }
    }

    private static int upgradeEffectX(int dk, int tick, int wItem, int hitem, int wSize)
    {
        int num = (tick + dk) % ((wItem << 1) + (hitem << 1));
        if (0 <= num && num < wItem)
        {
            return num % wItem;
        }
        if (wItem <= num && num < wItem + hitem)
        {
            return wItem - wSize;
        }
        if (wItem + hitem <= num && num < (wItem << 1) + hitem)
        {
            return wItem - (num - hitem) % wItem - wSize;
        }
        return 0;
    }

    private static int upgradeEffectY(int dk, int tick, int wItem, int hitem, int wSize)
    {
        int num = (tick + dk) % ((wItem << 1) + (hitem << 1));
        if (0 <= num && num < wItem)
        {
            return 0;
        }
        if (wItem <= num && num < wItem + hitem)
        {
            return num % wItem;
        }
        if (wItem + hitem <= num && num < (wItem << 1) + hitem)
        {
            return hitem - wSize;
        }
        return hitem - (num - (wItem << 1)) % hitem - wSize;
    }

    public static int GetColor_ItemBg(int id)
    {
        int num = id switch
        {
            1 => 2786816,
            2 => 7078041,
            3 => 12537346,
            4 => 1269146,
            5 => 13279744,
            6 => 11599872,
            _ => -1,
        };
        int num2 = num;
        int result = num2;
        return result;
    }

    public static sbyte GetColor_Item_Upgrade(int lv)
    {
        if (lv < 0)
        {
            return 0;
        }
        switch (lv)
        {
            case 0:
            case 1:
            case 2:
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
            case 8:
                return 0;
            case 9:
                return 4;
            case 10:
                return 1;
            case 11:
                return 5;
            case 12:
                return 3;
            case 13:
                return 2;
            default:
                return 6;
        }
    }

    public static mFont GetFont(int color)
    {
        mFont result = mFont.tahoma_7;
        switch (color)
        {
            case -1:
                result = mFont.tahoma_7;
                break;
            case 0:
                result = mFont.tahoma_7b_dark;
                break;
            case 1:
                result = mFont.tahoma_7b_green;
                break;
            case 2:
                result = mFont.tahoma_7b_blue;
                break;
            case 3:
                result = mFont.tahoma_7_red;
                break;
            case 4:
                result = mFont.tahoma_7_green;
                break;
            case 5:
                result = mFont.tahoma_7_blue;
                break;
            case 7:
                result = mFont.tahoma_7b_red;
                break;
            case 8:
                result = mFont.tahoma_7b_yellow;
                break;
        }
        return result;
    }

    public void paintOptItem(mGraphics g, int idOpt, int param, int x, int y, int w, int h)
    {
        switch (idOpt)
        {
            case 34:
                if (imgo_0 != null)
                {
                    g.drawImage(imgo_0, x, y + h - imgo_0.getHeight());
                }
                else
                {
                    imgo_0 = mSystem.loadImage("/mainImage/o_0.png");
                }
                if (imgo_1 != null)
                {
                    g.drawImage(imgo_1, x, y + h - imgo_1.getHeight());
                }
                else
                {
                    imgo_1 = mSystem.loadImage("/mainImage/o_1.png");
                }
                break;
            case 35:
                if (imgo_0 != null)
                {
                    g.drawImage(imgo_0, x, y + h - imgo_0.getHeight());
                }
                else
                {
                    imgo_0 = mSystem.loadImage("/mainImage/o_0.png");
                }
                if (imgo_2 != null)
                {
                    g.drawImage(imgo_2, x, y + h - imgo_2.getHeight());
                }
                else
                {
                    imgo_2 = mSystem.loadImage("/mainImage/o_2.png");
                }
                break;
            case 36:
                if (imgo_0 != null)
                {
                    g.drawImage(imgo_0, x, y + h - imgo_0.getHeight());
                }
                else
                {
                    imgo_0 = mSystem.loadImage("/mainImage/o_0.png");
                }
                if (imgo_3 != null)
                {
                    g.drawImage(imgo_3, x, y + h - imgo_3.getHeight());
                }
                else
                {
                    imgo_3 = mSystem.loadImage("/mainImage/o_3.png");
                }
                break;
        }
    }

    public void paintOptSlotItem(mGraphics g, int idOpt, int param, int x, int y, int w, int h)
    {
        if (idOpt == 102 && param > ChatPopup.numSlot)
        {
            sbyte color_Item_Upgrade = GetColor_Item_Upgrade(param);
            int nline = param - ChatPopup.numSlot;
            paintUpgradeEffect(x, y, w, h, nline, color_Item_Upgrade, g);
        }
    }

    public static mFont setTextColor(int id, int type)
    {
        mFont mFont2;
        mFont mFont3;
        mFont result;
        if (type == 0)
        {
            mFont2 = id switch
            {
                0 => mFont.bigNumber_While,
                1 => mFont.bigNumber_green,
                3 => mFont.bigNumber_orange,
                4 => mFont.bigNumber_blue,
                5 => mFont.bigNumber_yellow,
                6 => mFont.bigNumber_red,
                _ => mFont.bigNumber_While,
            };
            mFont3 = mFont2;
            result = mFont3;
            return result;
        }
        mFont2 = id switch
        {
            0 => mFont.tahoma_7b_white,
            1 => mFont.tahoma_7b_green,
            3 => mFont.tahoma_7b_yellowSmall2,
            4 => mFont.tahoma_7b_blue,
            5 => mFont.tahoma_7b_yellow,
            6 => mFont.tahoma_7b_red,
            7 => mFont.tahoma_7b_dark,
            _ => mFont.tahoma_7b_white,
        };
        mFont3 = mFont2;
        result = mFont3;
        return result;
    }

    private bool GetInventorySelect_isbody(int select, int subSelect, Item[] arrItem)
    {
        int num = select + subSelect * 20;
        if (subSelect == 0)
        {
            return num < arrItem.Length;
        }
        return false;
    }

    private int GetInventorySelect_body(int select, int subSelect)
    {
        return select + subSelect * 20;
    }

    private int GetInventorySelect_bag(int select, int subSelect, Item[] arrItem)
    {
        return select + subSelect * 20 - arrItem.Length;
    }

    private bool isTabInven()
    {
        if (type != 0 || currentTabIndex != 1)
        {
            if (type == 7)
            {
                return currentTabIndex == 0;
            }
            return false;
        }
        return true;
    }

    private void updateKeyInvenTab()
    {
        if (selected < 0)
        {
            return;
        }
        if (GameCanvas.keyPressed[(!Main.isPC) ? 4 : 23])
        {
            newSelected--;

            if (newSelected < 0)
            {
                newSelected = 0;
                if (GameCanvas.isFocusPanel2)
                {
                    GameCanvas.isFocusPanel2 = false;
                    GameCanvas.panel.selected = 0;
                }
            }
        }
        else
        {
            if (!GameCanvas.keyPressed[(!Main.isPC) ? 6 : 24])
            {
                return;
            }
            newSelected++;

            if (newSelected > size_tab - 1)
            {
                newSelected = size_tab - 1;
                if (GameCanvas.panel2 != null)
                {
                    GameCanvas.isFocusPanel2 = true;
                    GameCanvas.panel2.selected = 0;
                }
            }
        }
    }

    private void updateKeyInventory()
    {
        updateKeyScrollView();
        if (selected == 0)
        {
            updateKeyInvenTab();
        }
    }

    private bool IsTabOption()
    {
        if (size_tab > 0)
        {
            if (currentTabName.Length > 1)
            {
                if (selected == 0)
                {
                    return true;
                }
            }
            else if (selected >= 0)
            {
                return true;
            }
        }
        return false;
    }

    private int checkCurrentListLength(int arrLength)
    {
        int num = 20;
        int num2 = arrLength / 20 + ((arrLength % 20 > 0) ? 1 : 0);
        size_tab = (sbyte)num2;
        if (newSelected > num2 - 1)
        {
            newSelected = num2 - 1;
        }
        if (arrLength % 20 > 0 && newSelected == num2 - 1)
        {
            num = arrLength % 20;
        }
        return num + 1;
    }

    private void setNewSelected(int arrLength, bool resetSelect)
    {
        int num = arrLength / 20 + ((arrLength % 20 > 0) ? 1 : 0);
        int num2 = xScroll;
        newSelected = (GameCanvas.px - num2) / TAB_W_NEW;
        if (newSelected > num - 1)
        {
            newSelected = num - 1;
        }
        if (GameCanvas.px < num2)
        {
            newSelected = 0;
        }
        setTabInventory(resetSelect);
    }

    static Panel()
    {
        strTool = new string[7]
        {
            mResources.gameInfo,
            mResources.change_flag,
            mResources.change_zone,
            mResources.chat_world,
            mResources.account,
            mResources.option,
            mResources.change_account
        };
        strAccount = new string[5]
        {
            mResources.inventory_Pass,
            mResources.friend,
            mResources.enemy,
            mResources.msg,
            mResources.charger
        };
        strAuto = new string[1] { mResources.useGem };
        graphics = 0;
        boxTabName = new string[2][]
        {
            mResources.chestt,
            mResources.inventory
        };
        boxCombine = new string[2][]
        {
            mResources.combine,
            mResources.inventory
        };
        boxZone = new string[1][] { mResources.zonee };
        boxMap = new string[1][] { mResources.mapp };
        boxGD = new string[3][]
        {
            mResources.inventory,
            mResources.item_give,
            mResources.item_receive
        };
        BOX_BAG = 0;
        BAG_BOX = 1;
        BOX_BODY = 2;
        BODY_BOX = 3;
        BAG_BODY = 4;
        BODY_BAG = 5;
        BAG_PET = 6;
        PET_BAG = 7;
        CanNapTien = false;
        WIDTH_PANEL = 240;
        color1 = new int[3] { 2327248, 8982199, 16713222 };
        color2 = new int[3] { 4583423, 16719103, 16714764 };
        strWantToBuy = string.Empty;
        isPaintMap = true;
        vGameInfo = new MyVector(string.Empty);
        sizeUpgradeEff = new int[3] { 2, 1, 1 };
        nsize = 1;
        colorUpgradeEffect = new int[7][]
        {
            new int[6] { 16777215, 15000805, 13487823, 11711155, 9671828, 7895160 },
            new int[6] { 61952, 58624, 52224, 45824, 39168, 32768 },
            new int[6] { 13500671, 12058853, 10682572, 9371827, 7995545, 6684800 },
            new int[6] { 16744192, 15037184, 13395456, 11753728, 10046464, 8404992 },
            new int[6] { 37119, 33509, 28108, 24499, 21145, 17536 },
            new int[6] { 16776192, 15063040, 12635136, 11776256, 10063872, 8290304 },
            new int[6] { 16711680, 15007744, 13369344, 11730944, 10027008, 8388608 }
        };
    }

    private void doFireBoxInvenTab()
    {
        if (selected < 0)
        {
            return;
        }
        currItem = null;
        MyVector myVector = new MyVector();
        Item item = Char.myCharz().arrItemBox[selected];
        if (item != null)
        {
            if (item.isTypeBody())
            {
                if (Char.myCharz().arrItemBody[item.itemOption[0].optionTemplate.type] != null)
                {
                    myVector.addElement(new Command(mResources.GETOUT, this, 1000, item));
                }
                else
                {
                    myVector.addElement(new Command(mResources.GETOUT, this, 1000, item));
                }
            }
            else
            {
                myVector.addElement(new Command(mResources.GETOUT, this, 1000, item));
            }
            currItem = item;
        }
        if (currItem != null)
        {
            if (BoxChestGridActive || BoxBagGridActive)
            {
                Panel detailOwner = GameCanvas.panel2 != null ? GameCanvas.panel2 : GameCanvas.panel;
                detailOwner.OpenBoxDetailTab(currItem, myVector);
                return;
            }
            myVector.addElement(new Command(mResources.MOVEOUT, this, 2003, currItem));
            GameCanvas.menu.startAt(myVector, X, (selected + 1) * ITEM_HEIGHT - cmy + yScroll);
            addItemDetail(currItem);
        }
        else
        {
            cp = null;
        }
    }
}
