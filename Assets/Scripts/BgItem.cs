public class BgItem
{
	public int id;

	public int trans;

	public short idImage;

	public int x;

	public int y;

	public int dx;

	public int dy;

	public sbyte layer;

	public int nTilenotMove;

	public int[] tileX;

	public int[] tileY;

	public static MyHashTable imgNew = new MyHashTable();

	public static MyVector vKeysNew = new MyVector();

	public static MyVector vKeysLast = new MyVector();

	private static readonly UnityEngine.Texture2D[] towerHalfTextures = new UnityEngine.Texture2D[2];
	private static readonly Image[] joinedTowerImages = new Image[2];

	private bool isBlur;

	public int transX;

	public int transY;

	public static int[] idNotBlend = new int[61]
	{
		79, 80, 81, 82, 83, 84, 85, 86, 87, 88,
		89, 90, 91, 92, 95, 144, 99, 100, 101, 102,
		103, 104, 105, 106, 107, 108, 109, 110, 111, 112,
		113, 114, 115, 117, 118, 119, 120, 121, 122, 123,
		124, 125, 126, 127, 132, 133, 134, 139, 140, 141,
		142, 143, 144, 145, 146, 147, 171, 121, 122, 229,
		218
	};

	public static int[] isMiniBgz = new int[18]
	{
		79, 80, 81, 85, 86, 90, 91, 92, 99, 100,
		101, 102, 103, 104, 105, 106, 107, 108
	};

	public static sbyte[] newSmallVersion;

	public static void clearHashTable()
	{
	}

	public static bool isExistKeyNews(string keyNew)
	{
		for (int i = 0; i < vKeysNew.size(); i++)
		{
			string text = (string)vKeysNew.elementAt(i);
			if (text.Equals(keyNew))
			{
				return true;
			}
		}
		return false;
	}

	public static bool isExistKeyLast(string keyLast)
	{
		for (int i = 0; i < vKeysLast.size(); i++)
		{
			string text = (string)vKeysLast.elementAt(i);
			if (text.Equals(keyLast))
			{
				return true;
			}
		}
		return false;
	}

	public bool isNotBlend()
	{
		if (mGraphics.zoomLevel == 1)
		{
			return true;
		}
		if (TileMap.isInAirMap())
		{
			return true;
		}
		for (int i = 0; i < idNotBlend.Length; i++)
		{
			if (idImage == idNotBlend[i])
			{
				return true;
			}
		}
		return false;
	}

	public bool isMiniBg()
	{
		for (int i = 0; i < isMiniBgz.Length; i++)
		{
			if (idImage == isMiniBgz[i])
			{
				return true;
			}
		}
		return false;
	}

	public void changeColor()
	{
		if (isNotBlend() || layer == 2 || layer == 4 || imgNew.containsKey(idImage + "blend" + layer))
		{
			return;
		}
		Image image = (Image)imgNew.get(idImage + string.Empty);
		if (image != null && image.getRealImageWidth() > 4)
		{
			sbyte[] array = Rms.loadRMS("x" + mGraphics.zoomLevel + "blend" + idImage + "layer" + layer);
			if (array == null)
			{
				imgNew.put(idImage + "blend" + layer, BgItemMn.blendImage(image, layer, idImage));
				return;
			}
			Image v = Image.createImage(array, 0, array.Length);
			imgNew.put(idImage + "blend" + layer, v);
		}
	}

	public void paint(mGraphics g)
	{
		if (Char.isLoadingMap || (idImage == 279 && GameScr.gI().tMabuEff >= 110))
		{
			return;
		}
		int cmx = GameScr.cmx;
		int cmy = GameScr.cmy;
		Image image = null;
		image = ((layer == 2 || layer == 4) ? ((Image)imgNew.get(idImage + string.Empty)) : (isNotBlend() ? ((Image)imgNew.get(idImage + string.Empty)) : ((Image)imgNew.get(idImage + "blend" + layer))));
		if (image == null || idImage == 96)
		{
			return;
		}
		if (layer == 4)
		{
			transX = -cmx / 2 + 100;
		}
		if (idImage == 28 && layer == 3)
		{
			transX = -cmx / 3 + 200;
		}
		if ((idImage == 67 || idImage == 68 || idImage == 69 || idImage == 70) && layer == 3)
		{
			transX = -cmx / 3 + 200;
		}
		if (isMiniBg() && layer < 4)
		{
			transX = -(cmx >> 4) + 50;
			transY = (cmy >> 5) - 15;
		}
		int num = x + dx + transX;
		int num2 = y + dy + transY;
		if (PaintJoinedTowerPart(g, image, num, num2)) return;
		if (x + dx + image.getWidth() + transX >= cmx && x + dx + transX <= cmx + GameCanvas.w && y + dy + transY + image.getHeight() >= cmy && y + dy + transY <= cmy + GameCanvas.h)
		{
			g.drawRegion(image, 0, 0, mGraphics.getImageWidth(image), mGraphics.getImageHeight(image), trans, x + dx + transX, y + dy + transY, 0);
			if (idImage == 11 && TileMap.mapID != 122)
			{
				g.setClip(num, num2 + 24, 48, 14);
				for (int i = 0; i < 2; i++)
				{
					g.drawRegion(TileMap.imgWaterflow, 0, (GameCanvas.gameTick % 8 >> 2) * 24, 24, 24, 0, num + i * 24, num2 + 24, 0);
				}
				g.setClip(GameScr.cmx, GameScr.cmy, GameScr.gW, GameScr.gH);
			}
		}
		if (TileMap.isDoubleMap() && idImage > 137 && idImage != 156 && idImage != 159 && idImage != 157 && idImage != 165 && idImage != 167 && idImage != 168 && idImage != 169 && idImage != 170 && idImage != 238 && TileMap.pxw - (x + dx + transX) >= cmx && TileMap.pxw - (x + dx + transX + image.getWidth()) <= cmx + GameCanvas.w && y + dy + transY + image.getHeight() >= cmy && y + dy + transY <= cmy + GameCanvas.h && (idImage < 241 || idImage >= 266))
		{
			g.drawRegion(image, 0, 0, mGraphics.getImageWidth(image), mGraphics.getImageHeight(image), 2, TileMap.pxw - (x + dx + transX), y + dy + transY, StaticObj.TOP_RIGHT);
		}
	}

	private bool PaintJoinedTowerPart(mGraphics g, Image half, int left, int top)
	{
		if ((TileMap.mapID != 45 && TileMap.mapID != 46) || (idImage != 148 && idImage != 163)
			|| trans != 0 || !Hud.HudLayout.IsMobileLayout) return false;

		UnityEngine.Texture2D source = half.texture;
		int halfWidth = half.getWidth();
		int height = half.getHeight();
		if (source == null || halfWidth <= 0 || height <= 0 || 2 * (left + halfWidth) != TileMap.pxw
			|| source.width != halfWidth * mGraphics.zoomLevel || source.height != height * mGraphics.zoomLevel)
			return false;

		int width = 2 * halfWidth;
		if (left + width <= GameScr.cmx || left >= GameScr.cmx + GameCanvas.w
			|| top + height <= GameScr.cmy || top >= GameScr.cmy + GameCanvas.h)
			return true;

		int slot = idImage == 148 ? 0 : 1;
		Image joined = joinedTowerImages[slot];
		if (joined == null || joined.texture == null || towerHalfTextures[slot] != source)
		{
			if (!source.isReadable) return false;

			// Mirror the texels before scaling so the safe-area transform sees a single quad.
			int sourceWidth = source.width;
			int joinedWidth = 2 * sourceWidth;
			UnityEngine.Color32[] pixels = source.GetPixels32();
			var joinedPixels = new UnityEngine.Color32[joinedWidth * source.height];
			for (int row = 0; row < source.height; row++)
			{
				int from = row * sourceWidth;
				int to = row * joinedWidth;
				System.Array.Copy(pixels, from, joinedPixels, to, sourceWidth);
				for (int column = 0; column < sourceWidth; column++)
					joinedPixels[to + joinedWidth - 1 - column] = pixels[from + column];
			}

			if (joined != null) UnityEngine.Object.Destroy(joined.texture);
			joined = Image.createImage(joinedWidth, source.height);
			joined.texture.SetPixels32(joinedPixels);
			joined.texture.Apply(false, true);
			towerHalfTextures[slot] = source;
			joinedTowerImages[slot] = joined;
		}

		g.drawImage(joined, left, top, 0);
		return true;
	}
}
