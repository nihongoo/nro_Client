using System;
using System.Collections.Generic;
using Hud;
using UnityEngine;

public partial class Panel
{
    private readonly List<int> inventoryBagMap = new List<int>();
    private readonly InventoryBagDoubleTap inventoryBagDoubleTap = new InventoryBagDoubleTap();
    private readonly InventoryBagDoubleTap inventoryEquipmentDoubleTap = new InventoryBagDoubleTap();
    private readonly List<int> inventoryBagKeyboardSlots = new List<int>();
    private InventoryBagFilter inventoryBagFilter;
    private int inventoryDragX, inventoryDetailDragScroll;
    private bool inventoryBagDetailOpen;
    private Item inventoryBagDetailItem;
    private int inventoryBagDetailQuantity;
    private static readonly string[] inventoryBagFilters = { "Tất cả", "Trang bị", "Tiêu hao", "Nguyên liệu" };
    internal int InventoryBagCellCount => inventoryBagMap.Count;
    internal bool InventoryBagDetailOpen => inventoryBagDetailOpen && (currentTabIndex == 1 || DisciplePanelActive) && inventoryBagDetailItem?.template != null;
    private bool TradeBagActive => type == TYPE_GIAODICH && currentTabIndex == 0 && Equals(GameCanvas.panel);
    private bool IsPairedBagPanel => type == TYPE_BODY && Equals(GameCanvas.panel2)
        && GameCanvas.panel != null && (GameCanvas.panel.type == TYPE_BOX || GameCanvas.panel.type == TYPE_SHOP);
    private bool BoxChestGridActive => type == TYPE_BOX && currentTabIndex == 0;
    private bool BoxBagGridActive => (type == TYPE_BOX && currentTabIndex == 1)
        || (IsPairedBagPanel && currentTabIndex == 0);
    private bool BoxDetailTabActive => (type == TYPE_BOX && GameCanvas.panel2 == null && currentTabIndex == 2)
        || (IsPairedBagPanel && currentTabIndex == 1);
    private bool AnyGridPanelActive => TradeBagActive || BoxChestGridActive || BoxBagGridActive;
    private Item boxDetailItem;
    private readonly List<Command> boxDetailButtons = new List<Command>();
    private readonly List<KeyValuePair<string, mFont>> boxDetailLines = new List<KeyValuePair<string, mFont>>();
    private float boxDetailLinesWidth;
    private int boxDetailScroll, boxDetailScrollMax;
    private int boxDetailPressedBtn = -1;
    private bool boxDetailDragging;
    private int boxDetailDragY, boxDetailDragScroll;

    private void OpenBoxDetailTab(Item item, MyVector commands)
    {
        boxDetailItem = item;
        boxDetailButtons.Clear();
        if (commands != null)
        {
            for (int i = 0; i < commands.size(); i++)
            {
                if (commands.elementAt(i) is Command cmd) boxDetailButtons.Add(cmd);
            }
        }
        boxDetailLines.Clear();
        boxDetailLinesWidth = 0;
        boxDetailScroll = boxDetailScrollMax = 0;
        boxDetailPressedBtn = -1;
        boxDetailDragging = false;
        currentTabIndex = (type == 7) ? 1 : 2;
        if (lastTabIndex != null && type >= 0 && type < lastTabIndex.Length) lastTabIndex[type] = currentTabIndex;
        cp = null;
    }

    private Rect BoxDetailContainerRect => new Rect(xScroll + 1, yScroll, Mathf.Max(0, wScroll - 2), hScroll);

    private Rect BoxDetailButtonRect(Rect container, int index, int count)
    {
        int rows = (count + 1) / 2;
        float buttonsTop = container.yMax - 4 - rows * 26;
        bool fullRow = count % 2 == 1 && index == count - 1;
        float width = Mathf.Max(0, fullRow ? container.width - 10 : (container.width - 14) / 2f);
        float x = container.x + 5 + (fullRow ? 0 : (index % 2) * (width + 4));
        float y = buttonsTop + (index / 2) * 26;
        return new Rect(Mathf.Round(x), Mathf.Round(y), Mathf.Floor(width), 24);
    }

    private void RebuildBoxDetailLines(float width)
    {
        if (boxDetailItem?.template == null) return;
        if (Mathf.Abs(boxDetailLinesWidth - width) < 0.5f && boxDetailLines.Count > 0) return;
        boxDetailLinesWidth = width;
        boxDetailLines.Clear();
        int wrapW = Mathf.Max(24, Mathf.FloorToInt(width - 4));
        Item item = boxDetailItem;
        if (item.template.gender >= 0 && item.template.gender <= 2 && item.template.gender != Char.myCharz().cgender)
        {
            string gText = item.template.gender == 0 ? mResources.from_earth
                : item.template.gender == 1 ? mResources.from_namec : mResources.from_sayda;
            foreach (string s in mFont.tahoma_7_red.splitFontArray(gText, wrapW))
                boxDetailLines.Add(new KeyValuePair<string, mFont>(s, mFont.tahoma_7_red));
        }
        if (item.template.strRequire > 0)
        {
            mFont reqFont = Char.myCharz().cPower >= item.template.strRequire ? mFont.tahoma_7_grey : mFont.tahoma_7_red;
            string req = mResources.pow_request + ": " + NinjaUtil.getMoneys(item.template.strRequire);
            foreach (string s in reqFont.splitFontArray(req, wrapW))
                boxDetailLines.Add(new KeyValuePair<string, mFont>(s, reqFont));
        }
        if (item.itemOption != null)
        {
            for (int i = 0; i < item.itemOption.Length; i++)
            {
                ItemOption opt = item.itemOption[i];
                if (opt?.optionTemplate == null) continue;
                int id = opt.optionTemplate.id;
                if (id == 72 || id == 102 || id == 107) continue;
                string text = opt.getOptionString();
                if (string.IsNullOrEmpty(text)) continue;
                mFont font = id == 30 || id == 93 || id == 174 ? mFont.tahoma_7_red
                    : (id >= 127 && id <= 135) || id == 233 || id == 237 || id == 241 || id == 245 ? mFont.tahoma_7_green2
                    : mFont.tahoma_7_blue;
                foreach (string s in font.splitFontArray(text, wrapW))
                    boxDetailLines.Add(new KeyValuePair<string, mFont>(s, font));
            }
        }
        if (!string.IsNullOrEmpty(item.template.description))
        {
            if (boxDetailLines.Count > 0) boxDetailLines.Add(new KeyValuePair<string, mFont>(string.Empty, mFont.tahoma_7_grey));
            foreach (string s in mFont.tahoma_7_grey.splitFontArray(item.template.description, wrapW))
                boxDetailLines.Add(new KeyValuePair<string, mFont>(s, mFont.tahoma_7_grey));
        }
    }

    private void UpdateBoxDetailTabInput()
    {
        if (!BoxDetailTabActive) return;
        Rect container = BoxDetailContainerRect;
        int btnCount = boxDetailButtons.Count;
        int btnRows = (btnCount + 1) / 2;
        float textTop = container.y + 40;
        float textBottom = container.yMax - 6 - btnRows * 26;
        Rect textViewport = new Rect(container.x + 5, textTop, Mathf.Max(0, container.width - 10), Mathf.Max(0, textBottom - textTop));

        if (GameCanvas.isPointerJustDown)
        {
            Vector2 p = new Vector2(GameCanvas.px, GameCanvas.py);
            boxDetailPressedBtn = -1;
            for (int i = 0; i < btnCount; i++)
            {
                if (BoxDetailButtonRect(container, i, btnCount).Contains(p))
                {
                    boxDetailPressedBtn = i;
                    break;
                }
            }
            boxDetailDragging = false;
            boxDetailDragY = GameCanvas.py;
            boxDetailDragScroll = boxDetailScroll;
        }
        if (GameCanvas.isPointerDown && boxDetailPressedBtn < 0 && textViewport.Contains(new Vector2(GameCanvas.px, GameCanvas.py)))
        {
            int delta = GameCanvas.py - boxDetailDragY;
            if (Mathf.Abs(delta) > 4) boxDetailDragging = true;
            if (boxDetailDragging)
                boxDetailScroll = Mathf.Clamp(boxDetailDragScroll - delta, 0, boxDetailScrollMax);
        }
        if (GameCanvas.isPointerJustRelease)
        {
            Vector2 p = new Vector2(GameCanvas.px, GameCanvas.py);
            int pressed = boxDetailPressedBtn;
            bool wasDragging = boxDetailDragging;
            boxDetailPressedBtn = -1;
            boxDetailDragging = false;
            if (!wasDragging && pressed >= 0 && pressed < btnCount && BoxDetailButtonRect(container, pressed, btnCount).Contains(p))
            {
                Command cmd = boxDetailButtons[pressed];
                GameCanvas.clearAllPointerEvent();
                if (cmd != null)
                {
                    int act = cmd.idAction;
                    cmd.performAction();
                    if (act == 1000 || act == 1001 || act == 1002 || act == 2003)
                    {
                        boxDetailItem = null;
                        boxDetailButtons.Clear();
                        currentTabIndex = 0;
                    }
                }
            }
        }
    }

    private static void PaintSyncedToGraphicsTranslate(mGraphics g, System.Action draw)
    {
        int tx = g.getTranslateX();
        int ty = g.getTranslateY();
        if (tx == 0 && ty == 0)
        {
            draw();
            return;
        }
        Matrix4x4 previous = GUI.matrix;
        int zoom = Mathf.Max(1, mGraphics.zoomLevel);
        g.translate(-tx, -ty);
        GUI.matrix = previous * Matrix4x4.Translate(new Vector3(tx * zoom, ty * zoom, 0));
        try { draw(); }
        finally
        {
            GUI.matrix = previous;
            g.translate(tx, ty);
        }
    }

    private void PaintBoxDetailTab(mGraphics g)
    {
        PaintSyncedToGraphicsTranslate(g, () => PaintBoxDetailTabCore(g));
        InventoryFrame.Clip(g, HudLayout.ScreenBounds);
    }

    private void PaintBoxDetailTabCore(mGraphics g)
    {
        Rect container = BoxDetailContainerRect;
        InventoryFrame.Clip(g, container);
        InventoryFrame.PaintSection(g, container, InventoryFrame.EquipmentBackground);

        if (boxDetailItem?.template == null)
        {
            mFont.tahoma_7_grey.drawString(g, "Chọn vật phẩm để xem chi tiết",
                (int)container.center.x, (int)container.center.y - 6, mFont.CENTER);
            InventoryFrame.Clip(g, HudLayout.ScreenBounds);
            return;
        }

        Item item = boxDetailItem;
        Rect iconBox = new Rect(container.x + 6, container.y + 6, 26, 26);
        InventoryFrame.Rounded(g, iconBox, InventoryFrame.SlotBackground);
        InventoryItemVisuals.PaintInventoryIcon(g, item.template.iconID, iconBox, container);

        string title = item.template.name ?? string.Empty;
        int level = InventoryFrame.Option(item, Item.OPT_LVITEM);
        if (level > 0) title += " [+" + level + "]";
        float titleX = iconBox.xMax + 5;
        float titleW = Mathf.Max(10, container.xMax - 6 - titleX);
        string[] titleLines = mFont.tahoma_7b_dark.splitFontArray(title, Mathf.FloorToInt(titleW));
        for (int i = 0; i < Mathf.Min(2, titleLines.Length); i++)
        {
            mFont.tahoma_7b_dark.drawString(g, titleLines[i], (int)titleX, (int)container.y + 6 + i * 11, mFont.LEFT);
        }

        int starSlots = InventoryFrame.StarSlots(item);
        if (starSlots > 0)
        {
            InventoryItemVisuals.PaintStars(new Rect(titleX, container.y + 24, Mathf.Min(titleW, 60), 0), container, item);
        }

        float dividerY = container.y + 36;
        g.setColor(InventoryFrame.Border);
        g.fillRect((int)container.x + 5, (int)dividerY, (int)container.width - 10, 1);

        int btnCount = boxDetailButtons.Count;
        int btnRows = (btnCount + 1) / 2;
        float textTop = dividerY + 4;
        float textBottom = container.yMax - 6 - btnRows * 26;
        Rect textViewport = new Rect(container.x + 5, textTop, Mathf.Max(0, container.width - 10), Mathf.Max(0, textBottom - textTop));
        RebuildBoxDetailLines(textViewport.width);

        int contentH = boxDetailLines.Count * 12;
        boxDetailScrollMax = Mathf.Max(0, Mathf.CeilToInt(contentH - textViewport.height));
        boxDetailScroll = Mathf.Clamp(boxDetailScroll, 0, boxDetailScrollMax);

        InventoryFrame.Clip(g, textViewport);
        for (int i = 0; i < boxDetailLines.Count; i++)
        {
            int y = (int)textViewport.y + i * 12 - boxDetailScroll;
            if (y + 12 < textViewport.y || y > textViewport.yMax) continue;
            if (!string.IsNullOrEmpty(boxDetailLines[i].Key))
                boxDetailLines[i].Value.drawString(g, boxDetailLines[i].Key, (int)textViewport.x + 2, y, mFont.LEFT);
        }

        for (int i = 0; i < btnCount; i++)
        {
            Rect btn = BoxDetailButtonRect(container, i, btnCount);
            Command cmd = boxDetailButtons[i];
            InventoryFrame.Clip(g, btn);
            bool focused = boxDetailPressedBtn == i && GameCanvas.isPointerDown && !boxDetailDragging;
            Command.paintOngMau(focused ? Command.btn1left : Command.btn0left,
                focused ? Command.btn1mid : Command.btn0mid, focused ? Command.btn1right : Command.btn0right,
                (int)btn.x, (int)btn.y, (int)btn.width, g);
            mFont font = focused ? mFont.tahoma_7b_green2 : mFont.tahoma_7b_dark;
            string caption = (cmd.caption ?? string.Empty).Replace("\n", " ").Replace("  ", " ").Trim();
            font.drawString(g, caption, (int)btn.center.x, (int)btn.center.y - 5, mFont.CENTER);
        }
        InventoryFrame.Clip(g, HudLayout.ScreenBounds);
    }
    private Rect TradeBagViewport => new Rect(xScroll + 3, yScroll, Mathf.Max(0, wScroll - 6), hScroll);
    private Rect GridPanelViewport => TradeBagActive
        ? TradeBagViewport
        : new Rect(xScroll + 3, yScroll + 2, Mathf.Max(0, wScroll - 6), Mathf.Max(0, hScroll - 4));

    private int BoxBagBodyCount => BoxBagGridActive ? (Char.myCharz().arrItemBody?.Length ?? 0) : 0;

    private float BoxBagSectionOffset(Rect viewport)
    {
        int bodyLen = BoxBagBodyCount;
        if (bodyLen <= 0) return 0f;
        float bodyHeight = InventoryFrame.BagCellBounds(bodyLen - 1, new Rect(viewport.x, 0, viewport.width, viewport.height), 0).yMax;
        return 14f + bodyHeight + 20f;
    }

    private Rect BoxBodyGridOrigin(Rect viewport) => new Rect(viewport.x, viewport.y + 14f, viewport.width, viewport.height);

    private Rect BoxBagGridOrigin(Rect viewport) => new Rect(viewport.x, viewport.y + BoxBagSectionOffset(viewport), viewport.width, viewport.height);

    private int GridPanelSlotCount
    {
        get
        {
            if (BoxChestGridActive) return Char.myCharz().arrItemBox?.Length ?? 0;
            return Char.myCharz().arrItemBag?.Length ?? 0;
        }
    }

    private int GridPanelSelectedOffset => BoxBagBodyCount;

    private void RefreshGridPanelBounds()
    {
        int count = GridPanelSlotCount;
        currentListLength = GridPanelSelectedOffset + count;
        int last = InventoryBag.DisplaySlots(count, InventoryBagFilter.All) - 1;
        Rect viewport = GridPanelViewport;
        Rect bagOrigin = BoxBagGridOrigin(viewport);
        cmyLim = Mathf.Max(0, Mathf.CeilToInt(InventoryFrame.BagCellBounds(last, bagOrigin, 0).yMax + 3 - viewport.yMax));
        if (selected >= currentListLength) selected = -1;
        cmtoY = Mathf.Clamp(cmtoY, 0, cmyLim);
        cmy = Mathf.Clamp(cmy, 0, cmyLim);
    }

    private int GridPanelSlotAt(int x, int y)
    {
        Rect viewport = GridPanelViewport;
        var point = new Vector2(x, y);
        if (!viewport.Contains(point)) return -1;
        int bodyLen = BoxBagBodyCount;
        if (bodyLen > 0)
        {
            Rect bodyOrigin = BoxBodyGridOrigin(viewport);
            for (int i = 0; i < bodyLen; i++)
            {
                if (InventoryFrame.BagCellBounds(i, bodyOrigin, cmy).Contains(point))
                    return i;
            }
        }
        int count = GridPanelSlotCount;
        Rect bagOrigin = BoxBagGridOrigin(viewport);
        for (int slot = 0; slot < count; slot++) {
            if (InventoryFrame.BagCellBounds(slot, bagOrigin, cmy).Contains(point))
                return bodyLen + slot;
        }
        return -1;
    }

    private void MoveGridPanelSelection()
    {
        int bodyLen = BoxBagBodyCount;
        int count = GridPanelSlotCount;
        int total = bodyLen + count;
        if (total <= 0) return;
        int offset;
        if (GameCanvas.keyPressed[Main.isPC ? 21 : 2]) offset = -InventoryBag.Columns;
        else if (GameCanvas.keyPressed[Main.isPC ? 22 : 8]) offset = InventoryBag.Columns;
        else if (GameCanvas.keyPressed[Main.isPC ? 23 : 4]) offset = -1;
        else if (GameCanvas.keyPressed[Main.isPC ? 24 : 6]) offset = 1;
        else return;
        selected = selected < 0 ? 0 : Mathf.Clamp(selected + offset, 0, total - 1);
        lastSelect[currentTabIndex] = selected;
        Rect viewport = GridPanelViewport;
        Rect cell = selected < bodyLen
            ? InventoryFrame.BagCellBounds(selected, BoxBodyGridOrigin(viewport), cmy)
            : InventoryFrame.BagCellBounds(selected - bodyLen, BoxBagGridOrigin(viewport), cmy);
        if (cell.yMin < viewport.yMin) cmy -= Mathf.CeilToInt(viewport.yMin - cell.yMin);
        else if (cell.yMax > viewport.yMax) cmy += Mathf.CeilToInt(cell.yMax - viewport.yMax);
        cmy = cmtoY = Mathf.Clamp(cmy, 0, cmyLim);
    }

    private void PaintBoxChestGrid(mGraphics g)
    {
        PaintGridPanel(g, null, Char.myCharz().arrItemBox, selected);
    }

    private void PaintBoxBagGrid(mGraphics g)
    {
        PaintGridPanel(g, Char.myCharz().arrItemBody, Char.myCharz().arrItemBag, selected);
    }

    private void PaintGridPanel(mGraphics g, Item[] bodyItems, Item[] items, int selectedIndex)
    {
        PaintSyncedToGraphicsTranslate(g, () =>
        {
            Rect container = new Rect(xScroll + 1, yScroll, Mathf.Max(0, wScroll - 2), hScroll);
            InventoryFrame.Clip(g, container);
            InventoryFrame.PaintSection(g, container, InventoryFrame.EquipmentBackground);

            Rect viewport = GridPanelViewport;
            int bodyLen = bodyItems?.Length ?? 0;
            if (bodyLen > 0)
            {
                InventoryFrame.Clip(g, viewport);
                int titleY = Mathf.RoundToInt(viewport.y + 2 - cmy);
                if (titleY + 12 >= viewport.y && titleY <= viewport.yMax)
                    mFont.tahoma_7b_dark.drawString(g, "Trang bị", (int)viewport.center.x, titleY, mFont.CENTER);

                Rect bodyOrigin = BoxBodyGridOrigin(viewport);
                for (int i = 0; i < bodyLen; i++)
                {
                    Rect cell = InventoryFrame.BagCellBounds(i, bodyOrigin, cmy);
                    PaintBagCell(g, cell, viewport, bodyItems[i], true, i == selectedIndex, false);
                }

                float bagOffset = BoxBagSectionOffset(viewport);
                int dividerY = Mathf.RoundToInt(viewport.y + bagOffset - 16 - cmy);
                InventoryFrame.Clip(g, viewport);
                if (dividerY >= viewport.y && dividerY <= viewport.yMax)
                {
                    g.setColor(InventoryFrame.Border);
                    g.fillRect((int)viewport.x + 2, dividerY, (int)viewport.width - 4, 1);
                }
                int bagTitleY = dividerY + 4;
                if (bagTitleY + 12 >= viewport.y && bagTitleY <= viewport.yMax)
                    mFont.tahoma_7b_dark.drawString(g, "Túi đồ", (int)viewport.center.x, bagTitleY, mFont.CENTER);
            }

            int length = items?.Length ?? 0;
            Rect bagOrigin = bodyLen > 0 ? BoxBagGridOrigin(viewport) : viewport;
            int cells = InventoryBag.DisplaySlots(length, InventoryBagFilter.All);
            for (int slot = 0; slot < cells; slot++) {
                Rect cell = InventoryFrame.BagCellBounds(slot, bagOrigin, cmy);
                bool allocated = slot < length;
                PaintBagCell(g, cell, viewport, allocated ? items[slot] : null, allocated, (bodyLen + slot) == selectedIndex, items != null);
            }
            PaintModernScrollRail(g, undoScrollTranslate: false);
        });
        InventoryFrame.Clip(g, HudLayout.ScreenBounds);
    }

    private void SetTradeBag()
    {
        RefreshTradeBagBounds();
        cmy = cmtoY = Mathf.Clamp(cmyLast[currentTabIndex], 0, cmyLim);
        selected = !GameCanvas.isTouch && currentListLength > 0 ? 0 : -1;
    }

    private void RefreshTradeBagBounds()
    {
        currentListLength = Char.myCharz().arrItemBag?.Length ?? 0;
        int last = InventoryBag.DisplaySlots(currentListLength, InventoryBagFilter.All) - 1;
        Rect viewport = TradeBagViewport;
        cmyLim = Mathf.Max(0, Mathf.CeilToInt(InventoryFrame.BagCellBounds(last, viewport, 0).yMax + 3 - viewport.yMax));
        if (selected >= currentListLength) selected = -1;
        cmtoY = Mathf.Clamp(cmtoY, 0, cmyLim);
    }

    private int TradeBagSlotAt(int x, int y)
    {
        Rect viewport = TradeBagViewport;
        var point = new Vector2(x, y);
        if (!viewport.Contains(point)) return -1;
        for (int slot = 0; slot < currentListLength; slot++) {
            if (InventoryFrame.BagCellBounds(slot, viewport, cmy).Contains(point)) return slot;
        }
        return -1;
    }

    private void MoveTradeBagSelection()
    {
        int offset;
        if (GameCanvas.keyPressed[Main.isPC ? 21 : 2]) offset = -InventoryBag.Columns;
        else if (GameCanvas.keyPressed[Main.isPC ? 22 : 8]) offset = InventoryBag.Columns;
        else if (GameCanvas.keyPressed[Main.isPC ? 23 : 4]) offset = -1;
        else if (GameCanvas.keyPressed[Main.isPC ? 24 : 6]) offset = 1;
        else return;
        selected = selected < 0 ? 0 : Mathf.Clamp(selected + offset, 0, currentListLength - 1);
        lastSelect[currentTabIndex] = selected;
        Rect viewport = TradeBagViewport;
        Rect cell = InventoryFrame.BagCellBounds(selected, viewport, cmy);
        if (cell.yMin < viewport.yMin) cmy -= Mathf.CeilToInt(viewport.yMin - cell.yMin);
        else if (cell.yMax > viewport.yMax) cmy += Mathf.CeilToInt(cell.yMax - viewport.yMax);
        cmy = cmtoY = Mathf.Clamp(cmy, 0, cmyLim);
    }

    private void PaintTradeBag(mGraphics g)
    {
        PaintSyncedToGraphicsTranslate(g, () =>
        {
            Item[] bag = Char.myCharz().arrItemBag;
            int length = bag?.Length ?? 0;
            Rect viewport = TradeBagViewport;
            int cells = InventoryBag.DisplaySlots(length, InventoryBagFilter.All);
            for (int slot = 0; slot < cells; slot++) {
                Rect cell = InventoryFrame.BagCellBounds(slot, viewport, cmy);
                bool allocated = slot < length;
                PaintBagCell(g, cell, viewport, allocated ? bag[slot] : null, allocated, slot == selected, bag != null);
            }
            InventoryFrame.Clip(g, viewport);
            paintScrollArrow(g);
        });
        InventoryFrame.Clip(g, HudLayout.ScreenBounds);
    }

    private Item GetTradeBagItem(int slot)
    {
        Item[] bag = Char.myCharz().arrItemBag;
        return bag != null && slot >= 0 && slot < bag.Length ? bag[slot] : null;
    }

    private bool CanOfferTradeBagItem(Item item)
        => TradeBagActive && !isLock && item?.template != null && !item.IsPetItem
            && ReferenceEquals(item, GetTradeBagItem(item.indexUI));

    private void AddTradeBagOffer(Item source, int quantity)
    {
        var offer = new Item {
            template = source.template, itemOption = source.itemOption,
            indexUI = source.indexUI, quantity = quantity
        };
        vMyGD.addElement(offer);
        Service.gI().giaodich(2, -1, (sbyte)offer.indexUI, quantity);
    }

    internal void RejectTradeBagOffer(int slot)
    {
        if (type != TYPE_GIAODICH) return;
        for (int i = 0; i < vMyGD.size(); i++) {
            var offer = (Item)vMyGD.elementAt(i);
            if (offer.indexUI != slot) continue;
            vMyGD.removeElement(offer);
            if (currentTabIndex == 1) setTabGiaoDich(isMe: true);
            return;
        }
    }

    private void OpenTradeBagItem()
    {
        currItem = GetTradeBagItem(selected);
        if (currItem?.template == null) { cp = null; return; }
        if (Char.myCharz().statusMe == 14) {
            GameCanvas.startOKDlg(mResources.can_not_do_when_die);
            return;
        }
        var commands = new MyVector();
        if (!currItem.IsPetItem)
            commands.addElement(new Command(mResources.use_for_trade, this, 7000, currItem));
        if (commands.size() == 0)
            commands.addElement(new Command(mResources.CLOSE, this, 8000, currItem));
        Rect cell = InventoryFrame.BagCellBounds(selected, TradeBagViewport, cmy);
        GameCanvas.menu.startAt(commands, X, (int)cell.yMax);
        addItemDetail(currItem);
    }

    private void SyncInventoryBag()
    {
        if (mSystem.currentTimeMillis() >= discipleNextRequest) RequestDiscipleInfo();
        Item[] bag = Char.myCharz().arrItemBag;
        InventoryBag.Map(bag, inventoryBagFilter, inventoryBagMap);
        if (inventoryBagDetailOpen) {
            Item[] body = Char.myCharz().arrItemBody;
            int bodyLength = body?.Length ?? 0;
            int index = selected - bodyLength;
            Item current = selected >= 0 && selected < bodyLength ? body[selected]
                : bag != null && index >= 0 && index < bag.Length ? bag[index] : null;
            if (!ReferenceEquals(current, inventoryBagDetailItem)) {
                if (!InventoryBag.SameDetailItem(inventoryBagDetailItem, current)) { CloseInventoryBagDetail(); return; }
                inventoryBagDetailItem = currItem = current;
                inventoryBagDoubleTap.Reset(); inventoryEquipmentDoubleTap.Reset();
                int top = inventoryDetailTopScroll, bottom = inventoryDetailBottomScroll;
                BuildInventoryDetail(); // Rebind commands to the refreshed server item.
                inventoryDetailTopScroll = top; inventoryDetailBottomScroll = bottom;
            } else if (current != null && inventoryBagDetailQuantity != current.quantity) PrepareInventoryBagDetail();
            inventoryBagDetailQuantity = current?.quantity ?? 0;
        }
    }
    private void CloseInventoryBagDetail()
    {
        inventoryBagDetailOpen = false; inventoryBagDetailItem = null; cp = null;
        ClearInventoryDetail();
        inventoryBagDoubleTap.Reset(); HudLayout.Invalidate();
        inventoryEquipmentDoubleTap.Reset();
    }
    private bool IsInventoryBagDragTarget(string hit) => currentTabIndex == 1 && hit != null
        && (hit == InventoryFrame.Bag || hit.StartsWith("inventory.bag.cell.")
            || hit.StartsWith("inventory.equipment.") || hit.StartsWith("inventory.filter."));

    private bool HandleInventoryBagClick(string hit)
    {
        if (currentTabIndex != 1 || hit == null) return false;
        if (hit == InventoryFrame.DetailClose) { CloseInventoryBagDetail(); return true; }
        if (HandleInventoryDetailButton(hit)) return true;
        if (hit.StartsWith("inventory.filter.")) {
            inventoryBagFilter = (InventoryBagFilter)int.Parse(hit.Substring("inventory.filter.".Length));
            CloseInventoryBagDetail(); selected = -1; waitToPerform = -1;
            SyncInventoryBag(); HudLayout.Invalidate(); return true;
        }
        if (!hit.StartsWith("inventory.bag.cell.")) return false;
        int visual = int.Parse(hit.Substring("inventory.bag.cell.".Length));
        if (visual < 0 || visual >= inventoryBagMap.Count) return true;
        int index = inventoryBagMap[visual];
        Item[] bag = Char.myCharz().arrItemBag;
        if (bag == null || index >= bag.Length) return true;
        Item item = bag[index];
        selected = (Char.myCharz().arrItemBody?.Length ?? 0) + index; waitToPerform = -1;
        if (item?.template == null) { CloseInventoryBagDetail(); return true; }
        bool equip = inventoryBagDoubleTap.Tap(index, item, mSystem.currentTimeMillis());
        if (equip) {
            if (Char.myCharz().statusMe == 14) GameCanvas.startOKDlg(mResources.can_not_do_when_die);
            else { currItem = item; perform(2000, item); }
            return true;
        }
        OpenInventoryItemDetail(item); return true;
    }

    private void HandleInventoryEquipmentClick(int slot)
    {
        Item[] body = Char.myCharz().arrItemBody;
        selected = inventoryBodySlots[slot];
        if (selected < 0 || selected >= (body?.Length ?? 0)) { selected = -1; return; }
        Item item = body[selected];
        if (selected == InventoryBag.EquippedPorataIndex(body)) {
            if (inventoryEquipmentDoubleTap.Tap(selected, item, mSystem.currentTimeMillis())) {
                if (Char.myCharz().statusMe == 14) GameCanvas.startOKDlg(mResources.can_not_do_when_die);
                else { currItem = item; perform(2001, item); }
            } else OpenInventoryItemDetail(item);
            return;
        }
        if (item != null) OpenInventoryItemDetail(item); else CloseInventoryBagDetail();
    }

    private void OpenInventoryItemDetail(Item item)
    {
        currItem = item; inventoryBagDetailItem = item; inventoryBagDetailOpen = true;
        inventoryBagDetailQuantity = item.quantity;
        cp = null; // Detail C replaces the legacy popup, including its mutating getCompare().
        BuildInventoryDetail(); HudLayout.Invalidate();
    }

    private void ScrollInventoryBagIntoView(Rect cell)
    {
        Rect viewport = HudLayout.GetRect(InventoryFrame.Bag);
        if (cell.y < viewport.y) cmy -= (int)(viewport.y - cell.y);
        else if (cell.yMax + 4 > viewport.yMax) cmy += (int)(cell.yMax + 4 - viewport.yMax);
        cmy = cmtoY = Mathf.Clamp(cmy, 0, cmyLim); HudLayout.Invalidate();
    }
    private void MoveInventoryBagSelection(int direction)
    {
        inventoryBagDoubleTap.Reset();
        inventoryEquipmentDoubleTap.Reset();
        inventoryBagKeyboardSlots.Clear();
        int bodyLength = Char.myCharz().arrItemBody?.Length ?? 0;
        foreach (int index in inventoryBodySlots)
            if (index >= 0 && index < bodyLength) inventoryBagKeyboardSlots.Add(index);
        foreach (int index in inventoryBagMap) inventoryBagKeyboardSlots.Add(bodyLength + index);
        if (inventoryBagKeyboardSlots.Count == 0) return;
        int old = inventoryBagKeyboardSlots.IndexOf(selected);
        int next = old < 0 ? (direction > 0 ? 0 : inventoryBagKeyboardSlots.Count - 1)
            : (old + direction + inventoryBagKeyboardSlots.Count) % inventoryBagKeyboardSlots.Count;
        selected = inventoryBagKeyboardSlots[next];
        if (inventoryBagDetailOpen) CloseInventoryBagDetail();
    }
    private bool ScrollInventoryBagMouse(int amount)
    {
        if (!InventoryFrameActive || (currentTabIndex != 1 && !DisciplePanelActive)) return false;
        if (amount == 0 || GameCanvas.menu.showMenu || GameCanvas.currentDialog != null) return true;
        Vector2 point = new Vector2(GameCanvas.pxMouse, GameCanvas.pyMouse);
        if (InventoryBagDetailOpen && HudLayout.GetRect(InventoryFrame.Detail).Contains(point))
            ScrollInventoryDetail(point, -amount * 24);
        else if (DiscipleSkillOpen && HudLayout.GetRect(InventoryFrame.Detail).Contains(point)) {
            discipleSkillScroll = System.Math.Max(0, discipleSkillScroll - amount * 24);
        }
        else if (currentTabIndex == 1 && HudLayout.GetRect(InventoryFrame.Bag).Contains(point)) {
            inventoryBagDoubleTap.Reset();
            inventoryEquipmentDoubleTap.Reset();
            cmy = cmtoY = Mathf.Clamp(cmy - amount * 24, 0, cmyLim); HudLayout.Invalidate();
        }
        return true;
    }

    private void PaintInventoryBag(mGraphics g)
    {
        Rect viewport = HudLayout.GetRect(InventoryFrame.Bag), filter = InventoryFrame.FilterBounds(0);
        InventoryFrame.Clip(g, viewport);
        mFont.tahoma_7b_dark.drawString(g, "Túi đồ (" + (Char.myCharz().arrItemBag?.Length ?? 0) + " ô)",
            X + W / 2, (int)filter.y - 13, mFont.CENTER);
        for (int i = 0; i < inventoryBagFilters.Length; i++) {
            Rect chip = InventoryFrame.FilterBounds(i);
            if (chip.yMax < viewport.y || chip.y > viewport.yMax) continue;
            InventoryItemVisuals.PaintNativeTab(g, chip, viewport, i == (int)inventoryBagFilter);
            mFont font = i == (int)inventoryBagFilter ? mFont.tahoma_7_green2 : mFont.tahoma_7_grey;
            string label = inventoryBagFilters[i];
            if (font.getWidth(label) + 4 <= chip.width)
                font.drawString(g, label, (int)chip.center.x, (int)chip.y + 5, mFont.CENTER);
            else {
                string[] words = label.Split(' ');
                font.drawString(g, words[0], (int)chip.center.x, (int)chip.y + 1, mFont.CENTER);
                font.drawString(g, string.Join(" ", words, 1, words.Length - 1), (int)chip.center.x, (int)chip.y + 11, mFont.CENTER);
            }
        }
        if (viewport.height <= 0) return;
        int cells = InventoryBag.DisplaySlots(inventoryBagMap.Count, inventoryBagFilter);
        Item[] bag = Char.myCharz().arrItemBag;
        for (int visual = 0; visual < cells; visual++) {
            Rect cell = InventoryFrame.BagCellBounds(visual);
            bool allocated = visual < inventoryBagMap.Count;
            int index = allocated ? inventoryBagMap[visual] : -1;
            Item item = index >= 0 && bag != null && index < bag.Length ? bag[index] : null;
            bool chosen = allocated && selected == (Char.myCharz().arrItemBody?.Length ?? 0) + index;
            PaintBagCell(g, cell, viewport, item, allocated, chosen, inventoryBagFilter == InventoryBagFilter.All && bag != null);
        }
        InventoryFrame.Clip(g, viewport);
    }

    private static void PaintBagCell(mGraphics g, Rect cell, Rect viewport, Item item, bool allocated, bool chosen, bool showLock)
    {
        if (cell.yMax + 4 < viewport.y || cell.y > viewport.yMax) return;
        InventoryFrame.Clip(g, viewport);
        InventoryFrame.Rounded(g, cell, allocated ? (chosen ? InventoryFrame.Accent : InventoryFrame.SlotBackground) : InventoryFrame.MoneyBackground,
            allocated ? (byte)255 : (byte)100);
        if (!allocated) {
            if (showLock) {
                InventoryFrame.Clip(g, InventoryFrame.Intersection(cell, viewport));
                PaintClosedBagSlot(g, cell);
            }
            return;
        }
        if (item?.template == null) return;
        if (item.template.type >= 0 && item.template.type <= 4) {
            int setColor = InventoryFrame.SetColor(item);
            if (setColor != InventoryFrame.Border) InventoryItemVisuals.PaintAura(cell, viewport, setColor);
        }
        InventoryFrame.Clip(g, InventoryFrame.Intersection(cell, viewport));
        SmallImage.drawSmallImage(g, item.template.iconID, (int)cell.center.x, (int)cell.center.y, 0,
            mGraphics.HCENTER | mGraphics.VCENTER);
        InventoryFrame.Clip(g, viewport);
        if (InventoryBag.HasLevel(item))
            InventoryItemVisuals.PaintLevel(g, cell, viewport, InventoryFrame.Option(item, Item.OPT_LVITEM), true);
        if (item.quantity > 1) InventoryBagBadge.Paint(g, cell, viewport, item.quantity);
    }

    private static void PaintClosedBagSlot(mGraphics g, Rect cell)
    {
        mFont font = mFont.tahoma_7_grey;
        int line = font.getHeight();
        if (font.getWidth("Chưa") + 2 <= cell.width && 2 * line <= cell.height) {
            font.drawString(g, "Chưa", (int)cell.center.x, (int)cell.center.y - line, mFont.CENTER);
            font.drawString(g, "mở", (int)cell.center.x, (int)cell.center.y, mFont.CENTER);
        } else {
            // Keep the locked state recognizable on small logical cells.
            int size = (int)Mathf.Max(4, Mathf.Min(10, cell.width - 4));
            int x = (int)cell.center.x - size / 2, y = (int)cell.center.y - size / 2;
            g.setColor(InventoryFrame.Border);
            g.drawRect(x + size / 4, y - size / 4, size / 2, size / 2);
            g.fillRect(x, y, size, size * 3 / 4);
        }
    }
}
