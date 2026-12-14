public class MsgDlg : Dialog
{
	public string[] info;

	public bool isWait;

	private int h;

	private int padLeft;
	private string message;
	private int messageWidth = -1;
	private int MessagePadding => System.Math.Max(padLeft, System.Math.Max(mScreen.LeftSoftKeyEdge, GameCanvas.w - mScreen.RightSoftKeyEdge));

	private long time = -1L;

	public MsgDlg()
	{
		padLeft = 35;
		if (GameCanvas.w <= 176)
		{
			padLeft = 10;
		}
		if (GameCanvas.w > 320)
		{
			padLeft = 80;
		}
	}

	public void pleasewait()
	{
		setInfo(mResources.PLEASEWAIT, null, null, null);
		GameCanvas.currentDialog = this;
		time = mSystem.currentTimeMillis() + 5000;
	}

	public override void show()
	{
		GameCanvas.currentDialog = this;
		time = -1L;
	}

	public void setInfo(string info)
	{
		message = info;
		messageWidth = -1;
		LayoutMessage();
	}

	private void LayoutMessage()
	{
		int width = System.Math.Max(2 * mFont.tahoma_8b.getHeight(), GameCanvas.w - (MessagePadding * 2 + 20));
		if (width == messageWidth) return;
		messageWidth = width;
		info = mFont.tahoma_8b.splitFontArray(message ?? string.Empty, width);
		h = 80;
		if (this.info.Length >= 5)
		{
			h = this.info.Length * mFont.tahoma_8b.getHeight() + 20;
		}
	}

	public void setInfo(string info, Command left, Command center, Command right)
	{
		setInfo(info);
		base.left = left;
		base.center = center;
		base.right = right;
		if (GameCanvas.isTouch)
		{
			if (left != null)
			{
				base.left.x = GameCanvas.w / 2 - 68 - 5;
				base.left.y = GameCanvas.h - 50;
			}
			if (right != null)
			{
				base.right.x = GameCanvas.w / 2 + 5;
				base.right.y = GameCanvas.h - 50;
			}
			if (center != null)
			{
				base.center.x = GameCanvas.w / 2 - 35;
				base.center.y = GameCanvas.h - 50;
			}
		}
		isWait = false;
		time = -1L;
	}

	public override void paint(mGraphics g)
	{
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		if (!LoginScr.isContinueToLogin)
		{
			LayoutMessage();
			int num = GameCanvas.h - h - 38;
			int padding = MessagePadding;
			int w = GameCanvas.w - padding * 2;
			GameCanvas.paintz.paintPopUp(padding, num, w, h, g);
			int num2 = num + (h - info.Length * mFont.tahoma_8b.getHeight()) / 2 - 2;
			if (isWait)
			{
				num2 += 8;
				GameCanvas.paintShukiren(GameCanvas.hw, num2 - 12, g);
			}
			int num3 = 0;
			int num4 = num2;
			while (num3 < info.Length)
			{
				mFont.tahoma_7b_dark.drawString(g, info[num3], GameCanvas.hw, num4, 2);
				num3++;
				num4 += mFont.tahoma_8b.getHeight();
			}
			base.paint(g);
		}
	}

	public override void update()
	{
		base.update();
		if (time != -1 && mSystem.currentTimeMillis() > time)
		{
			GameCanvas.endDlg();
		}
	}
}
