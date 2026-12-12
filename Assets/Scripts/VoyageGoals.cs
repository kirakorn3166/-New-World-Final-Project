using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class VoyageGoals : MonoBehaviour
{
    const int Target = 30;
    static readonly Color Navy = new Color32(12,32,48,249);
    static readonly Color Gold = new Color32(243,201,125,255);
    static readonly Color Brass = new Color32(166,119,62,255);
    static readonly Color Ink = new Color32(57,36,24,255);
    static readonly Color Ivory = new Color32(255,244,213,255);
    static readonly Color Sea = new Color32(86,199,181,255);
    GameManager game;
    RectTransform root, hud, journal, progress, movement, header, footer;
    TMP_Text calendar, treasury, food, timber, tools, towns, mission, advice, tally, logLabel;
    TMP_Text unitName, unitInfo, unitType, turnLabel;
    Image portrait;
    Button end;
    bool collapsed;
    int wonOn;
    float nextCheck;
    Texture2D paper;
    RectTransform goodsPanel, goodsButton;
    readonly TMP_Text[] quantities = new TMP_Text[16], sources = new TMP_Text[16];
    readonly int[] inTown = new int[16], aboard = new int[16];
    readonly System.Collections.Generic.HashSet<NavalUnit> counted = new System.Collections.Generic.HashSet<NavalUnit>();

    int itemId, moveAmount=1;
    Town primary, other;
    TMP_Text itemTitle, bagCount, townCount, otherCount, result;
    Button deposit, withdraw, transfer, pickTown, pickOther;
    readonly Image[] cells=new Image[16];
    readonly Button[] amounts=new Button[4];
    readonly int[] steps={1,10,100,-1};

    Button Control(Transform parent,string caption,int x,int y,int w,int h,UnityEngine.Events.UnityAction click)
    {
        var rect=Block(parent,caption,x,y,w,h,new Color32(36,78,95,255));
        var b=rect.gameObject.AddComponent<Button>();
        b.targetGraphic=rect.GetComponent<Image>();
        b.targetGraphic.raycastTarget=true;
        b.navigation=new Navigation{mode=Navigation.Mode.None};
        b.onClick.AddListener(click);
        var text=TextAt(rect,"Caption",6,(h-32)/2,w-12,23,Ivory,caption);
        text.alignment=TextAlignmentOptions.Center;
        return b;
    }

    void BuildTransfers()
    {
        var p=Block(goodsPanel,"Manage stock",-574,0,560,740,Navy);
        p.GetComponent<Image>().raycastTarget=true;
        Block(p,"Trim",0,0,560,3,Gold);
        itemTitle=TextAt(p,"Item",25,20,505,34,Gold);
        itemTitle.fontStyle=FontStyles.Bold;
        bagCount=TextAt(p,"Bag",25,79,505,26,Sea);
        townCount=TextAt(p,"Town",25,146,310,26,Ivory);
        otherCount=TextAt(p,"Destination",25,216,310,26,Ivory);
        pickTown=Control(p,"Next town",346,136,188,54,()=>Cycle(false));
        pickOther=Control(p,"Next target",346,206,188,54,()=>Cycle(true));
        TextAt(p,"Amount",25,290,510,21,Gold,"QUANTITY   /   All moves the entire source stack");
        for(int i=0;i<steps.Length;i++)
        {
            int n=steps[i];
            amounts[i]=Control(p,n<0?"All":n.ToString(),25+i*130,337,119,55,()=>{
                moveAmount=n; result.text=""; nextCheck=0;
            });
        }
        deposit=Control(p,"Deposit",25,427,509,61,()=>MoveStock(null,primary));
        withdraw=Control(p,"Withdraw",25,503,509,61,()=>MoveStock(primary,null));
        transfer=Control(p,"Transfer",25,579,509,61,()=>MoveStock(primary,other));
        result=TextAt(p,"Result",25,670,510,23,Sea);
    }

    void Cycle(bool target)
    {
        var owner=game.PlayerFaction;
        var list=owner.Towns.FindAll(t=>t && t.Faction==owner && (!target || t!=primary));
        if(list.Count==0) return;
        var next=list[(list.IndexOf(target?other:primary)+1)%list.Count];
        if(target) other=next;
        else { if(next==other) other=primary; primary=next; }
        result.text=""; nextCheck=0;
    }

    void MoveStock(Town from,Town to)
    {
        int n=moveAmount<0?(from?from.Warehouse:game.PersonalStock)[itemId]:moveAmount;
        result.text=game.MoveGoods(itemId,n,from,to)
            ? $"Moved {n} from {(from?from.DisplayName:"Bag")} to {(to?to.DisplayName:"Bag")}."
            : "Cannot move this amount. Check available stock.";
        nextCheck=0;
    }

    void UpdateTransfers(Faction owner)
    {
        bool Owned(Town t)=>t && t.Faction==owner && owner.Towns.Contains(t);
        if(!Owned(primary)) primary=Owned(game.CurTown)?game.CurTown:owner.Towns.Find(t=>t && t.Faction==owner);
        if(!Owned(other) || other==primary) other=owner.Towns.Find(t=>t && t.Faction==owner && t!=primary);
        int bag=game.PersonalStock[itemId], stored=primary?primary.Warehouse[itemId]:0;
        itemTitle.text=game.ProductData[itemId].productName;
        bagCount.text="Personal bag     "+bag;
        townCount.text=primary?primary.DisplayName+"     "+stored:"No town yet";
        otherCount.text=other?"To "+other.DisplayName+"     "+other.Warehouse[itemId]:"No second town";
        pickTown.interactable=other!=null;
        pickOther.interactable=owner.Towns.Exists(t=>t && t.Faction==owner && t!=primary && t!=other);
        for(int i=0;i<steps.Length;i++)
            amounts[i].image.color=steps[i]==moveAmount?new Color32(19,124,116,255):new Color32(36,78,95,255);
        void ActionState(Button b,string caption,int stock,bool ready)
        {
            b.interactable=ready && game.PlayerTurn && stock>=Mathf.Max(1,moveAmount);
            var label=b.GetComponentInChildren<TMP_Text>();
            label.color=b.interactable?Ivory:new Color32(159,177,183,255);
            label.text=caption;
        }
        string name=primary?primary.DisplayName:"town";
        ActionState(deposit,"Deposit    /    Bag to "+name,bag,primary);
        ActionState(withdraw,"Withdraw    /    "+name+" to Bag",stored,primary);
        ActionState(transfer,other?"Transfer    /    "+name+" to "+other.DisplayName:"Transfer    /    Requires two towns",stored,other);
        if(!primary) result.text="Found a town to deposit or withdraw goods.";
    }

    void ToggleGoods()
    {
        goodsPanel.gameObject.SetActive(!goodsPanel.gameObject.activeSelf);
        moveAmount=1;
        result.text="";
        nextCheck=0;
    }

    void BuildGoods()
    {
        goodsButton=Block(hud,"Inventory",0,108,285,62,Navy);
        goodsButton.anchorMin=goodsButton.anchorMax=goodsButton.pivot=Vector2.one;
        goodsButton.anchoredPosition=new Vector2(-24,-108);
        var hit=Block(goodsButton,"Toggle",0,0,285,62,Color.clear);
        var image=hit.GetComponent<Image>();
        image.raycastTarget=true;
        var button=hit.gameObject.AddComponent<Button>();
        button.targetGraphic=image;
        button.navigation=new Navigation{mode=Navigation.Mode.None};
        button.onClick.AddListener(ToggleGoods);
        var market=Block(goodsButton,"Market",-226,0,214,62,Navy);
        var marketButton=market.gameObject.AddComponent<Button>();
        marketButton.targetGraphic=market.GetComponent<Image>();
        marketButton.targetGraphic.raycastTarget=true;
        marketButton.navigation=new Navigation{mode=Navigation.Mode.None};
        marketButton.onClick.AddListener(()=>{if(game.PlayerTurn) game.EuropePanel();});
        Block(market,"Trim",0,59,214,3,Gold);
        TextAt(market,"Market",18,13,184,24,Gold,"MARKET   [E]").fontStyle=FontStyles.Bold;
        Block(goodsButton,"Trim",0,59,285,3,Gold);
        Diamond(goodsButton,24,30,11,Sea);
        TextAt(goodsButton,"Open goods",46,13,230,24,Gold,"INVENTORY   [G]").fontStyle=FontStyles.Bold;

        goodsPanel=Block(goodsButton,"Goods ledger",-355,70,640,740,Navy);
        goodsPanel.GetComponent<Image>().raycastTarget=true;
        TextAt(goodsPanel,"Title",20,12,600,27,Gold,"Goods in storage").fontStyle=FontStyles.Bold;
        TextAt(goodsPanel,"Key",20,51,602,20,Ivory,"Select an item to manage your bag and town stores.");
        BuildTransfers();
        for(int i=0;i<16;i++)
        {
            var item=game.ProductData[i];
            var cell=Block(goodsPanel,item.productName,16+308*(i%2),92+80*(i/2),300,72,new Color32(27,56,74,255));
            int id=i;
            cells[i]=cell.GetComponent<Image>();
            cells[i].raycastTarget=true;
            var select=cell.gameObject.AddComponent<Button>();
            select.targetGraphic=cells[i];
            select.navigation=new Navigation{mode=Navigation.Mode.None};
            select.onClick.AddListener(()=>{itemId=id; moveAmount=1; result.text=""; nextCheck=0;});
            Paint(Box(cell,"Icon",8,9,54,54),Color.white,item.icons[0]);
            TextAt(cell,"Name",70,5,144,22,Ivory,item.productName);
            quantities[i]=TextAt(cell,"Total",213,1,77,29,Gold);
            quantities[i].alignment=TextAlignmentOptions.MidlineRight;
            quantities[i].fontStyle=FontStyles.Bold;
            sources[i]=TextAt(cell,"Location",70,37,220,18,Sea);
        }
        goodsPanel.gameObject.SetActive(false);
    }

    void UpdateGoods(Faction owner)
    {
        System.Array.Clear(inTown,0,16);
        System.Array.Clear(aboard,0,16);
        counted.Clear();
        foreach(var town in owner.Towns)
            if(town && town.Faction==owner)
                for(int i=0;i<16;i++) inTown[i]+=town.Warehouse[i];
        void CountShip(NavalUnit ship)
        {
            if(!ship || ship.Faction!=owner || !counted.Add(ship)) return;
            foreach(var c in ship.CargoList)
                if(c.ProductID>=0 && c.ProductID<16) aboard[c.ProductID]+=c.Quantity;
        }
        foreach(var unit in owner.Units) if(unit is NavalUnit ship) CountShip(ship);
        var port=EuropeManager.instance;
        if(port)
        {
            foreach(var vessel in port.ShipsInEurope) CountShip(vessel);
            foreach(var trip in port.ShipsToEurope) CountShip(trip.Ship);
            foreach(var trip in port.ShipsFromEurope) CountShip(trip.Ship);
        }
        for(int i=0;i<16;i++)
        {
            int total=game.PersonalStock[i]+inTown[i]+aboard[i];
            cells[i].color=i==itemId?new Color32(26,96,101,255):new Color32(27,56,74,255);
            quantities[i].text=total.ToString("N0");
            quantities[i].color=total>0?Gold:new Color32(152,174,185,255);
            sources[i].text=$"Bag {game.PersonalStock[i]}   Town {inTown[i]}   Ship {aboard[i]}";
        }
        UpdateTransfers(owner);
    }

    static RectTransform Box(Transform parent, string id, float x, float y, float w, float h)
    {
        var r = new GameObject(id, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = r.pivot = Vector2.up;
        r.anchoredPosition = new Vector2(x, -y);
        r.sizeDelta = new Vector2(w, h);
        return r;
    }

    static Image Paint(RectTransform r, Color c, Sprite sprite = null)
    {
        var i = r.gameObject.AddComponent<Image>();
        i.color = c;
        i.sprite = sprite;
        i.preserveAspect = true;
        i.raycastTarget = false;
        return i;
    }

    static RectTransform Block(Transform p, string id, float x,float y,float w,float h,Color c)
    {
        var r = Box(p,id,x,y,w,h);
        Paint(r,c);
        return r;
    }

    static TMP_Text TextAt(Transform p, string id, float x,float y,float w,float size,Color color,string value="")
    {
        var t = Box(p,id,x,y,w,size+9).gameObject.AddComponent<TextMeshProUGUI>();
        t.fontSize = t.fontSizeMax = size;
        t.fontSizeMin = 14;
        t.enableAutoSizing = true;
        t.alignment = TextAlignmentOptions.MidlineLeft;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.color = color;
        t.raycastTarget = false;
        t.text = value;
        return t;
    }

    static void Diamond(Transform p,float x,float y,float size,Color c)
    {
        var r = Block(p,"Inlay",x,y,size,size,c);
        r.pivot = new Vector2(.5f,.5f);
        r.localRotation = Quaternion.Euler(0,0,45);
    }

    void Parchment(RectTransform r)
    {
        const int w=256, h=96;
        paper = new Texture2D(w,h,TextureFormat.RGBA32,false);
        paper.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[w*h];
        var rng = new System.Random(184);
        for(int y=0; y<h; y++)
        for(int x=0; x<w; x++)
        {
            int edge = Mathf.Min(Mathf.Min(x,w-1-x),Mathf.Min(y,h-1-y));
            float shade = Mathf.PerlinNoise(.055f*x,.09f*y)*.29f + (float)rng.NextDouble()*.12f
                + .59f*Mathf.Exp(-edge*.29f);
            pixels[y*w+x] = Color.Lerp(new Color32(255,239,197,255),new Color32(166,104,47,255),shade);
        }
        paper.SetPixels32(pixels);
        paper.Apply(false,true);
        var bg = r.gameObject.AddComponent<RawImage>();
        bg.texture = paper;
        bg.raycastTarget = false;
    }

    RectTransform veil,card;
    float priorSpeed;
    bool priorAudio, frozen;
    string currentPage, returnPage;
    int dismissedFrame=-1;
    void OnDestroy()
    {
        if(frozen) Unfreeze();
        if(paper) Destroy(paper);
    }

    void Unfreeze()
    {
        Time.timeScale=priorSpeed;
        AudioListener.pause=priorAudio;
        frozen=false;
        dismissedFrame=Time.frameCount;
        if(veil) veil.gameObject.SetActive(false);
        nextCheck=0;
    }

    void Leave(string scene)
    {
        Unfreeze();
        UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
    }

    void Back()
    {
        if(currentPage=="Pause") Unfreeze();
        else if(currentPage=="Guide") ShowMenu("Pause");
        else if(currentPage=="Restart" || currentPage=="Home") ShowMenu(returnPage);
    }

    void PauseMap()
    {
        if(game.PlayerTurn && !frozen && dismissedFrame!=Time.frameCount) ShowMenu("Pause");
    }

    void ShowMenu(string page)
    {
        if(!frozen)
        {
            priorSpeed=Time.timeScale;
            priorAudio=AudioListener.pause;
            Time.timeScale=0;
            AudioListener.pause=true;
            frozen=true;
            goodsPanel.gameObject.SetActive(false);
        }
        if(!veil)
        {
            veil=ChartUI.Panel(root,"Voyage menu",0,0,1920,1080,new Color32(3,13,24,201));
            veil.GetComponent<Image>().raycastTarget=true;
        }
        veil.gameObject.SetActive(true);
        veil.SetAsLastSibling();
        ResizeMenu();
        if(card){card.gameObject.SetActive(false); Destroy(card.gameObject);}
        currentPage=page;
        if(page=="Guide"){card=ChartUI.Guide(veil,Back);return;}
        bool confirm=page=="Restart" || page=="Home";
        bool pause=page=="Pause";
        bool win=page=="Victory";
        float height=confirm?438:798;
        card=ChartUI.Panel(veil,"Report",0,0,886,height,Gold);
        ChartUI.Panel(card,"Binding",0,0,880,height-6,new Color32(11,32,48,255));
        var faction=game.PlayerFaction;
        string title=confirm?(page=="Home"?"Return to menu?":"Restart voyage?"):
            pause?"Voyage paused":win?"Victory  /  "+Target+" food secured":"Defeat";
        ChartUI.Label(card,title,0,height/2-82,806,55,Ivory).fontStyle=FontStyles.Bold;
        ChartUI.Rule(card,height/2-143,746);
        if(confirm)
        {
            ChartUI.Label(card,"Your current voyage will be lost.",0,6,780,31,Ivory);
            ChartUI.Action(card,"Cancel",-190,-112,334,Back,true);
            ChartUI.Action(card,page=="Home"?"Main Menu":"Restart",190,-112,334,
                ()=>Leave(page=="Home"?"MainMenu":"Map01"));
            return;
        }
        returnPage=page;
        ChartUI.Label(card,$"{faction.Nation}     /     AD {game.Year}     /     TURN {game.GameTurn}",0,207,796,26,Gold);
        int count=0,foodStock=0;
        foreach(var t in faction.Towns)
            if(t && t.Faction==faction){count++;foodStock+=t.Warehouse[0];}
        ChartUI.Label(card,$"{count} towns       /       {foodStock} food in towns       /       {faction.Money:N0} gold",0,146,802,29,Ivory);
        if(pause)
        {
            ChartUI.Action(card,"Resume",0,38,548,Unfreeze,true);
            ChartUI.Action(card,"How to Play",0,-58,548,()=>ShowMenu("Guide"));
        }
        else
        {
            long score=count*100L+foodStock*10L+faction.Money;
            ChartUI.Label(card,$"SCORE    {score:N0}",0,66,792,43,Gold).fontStyle=FontStyles.Bold;
            ChartUI.Label(card,"100 per town   +   10 per stored food   +   1 per gold",0,8,800,22,Ivory);
            if(win) ChartUI.Action(card,"Keep Playing",0,-78,548,Unfreeze,true);
            else ChartUI.Label(card,"No towns, ships or field units remain.",0,-71,780,29,Ivory);
        }
        ChartUI.Action(card,pause?"Restart":"Play Again",0,-178,548,()=>ShowMenu("Restart"),page=="Defeat");
        ChartUI.Action(card,"Main Menu",0,-278,548,()=>ShowMenu("Home"));
    }

    void ResizeMenu()
    {
        float scale=Mathf.Min(root.rect.width/1920f,root.rect.height/1080f);
        if(scale<=0) return;
        veil.localScale=Vector3.one*scale;
        veil.sizeDelta=root.rect.size/scale;
    }

    TMP_Text Stock(int x, string label, Sprite icon = null)
    {
        Block(header,label+" divider",x,19,1,50,Brass);
        if (icon) Paint(Box(header,label+" icon",x+20,18,52,52),Color.white,icon);
        int left = x+(icon ? 82 : 25);
        TextAt(header,label,left,11,136,17,Gold,label).characterSpacing = 4;
        return TextAt(header,label+" value",left,33,139,31,Ivory);
    }

    void Start()
    {
        game = GetComponent<GameManager>();
        root = (RectTransform)UIManager.instance.TownPanel.GetComponentInParent<Canvas>(true).rootCanvas.transform;
        hud = Box(root,"Voyage HUD",0,0,0,0);
        hud.anchorMin = Vector2.zero;
        hud.anchorMax = Vector2.one;
        hud.SetAsFirstSibling();
        header = Block(hud,"Admiralty",0,0,1920,87,Navy);
        header.pivot = header.anchorMin = header.anchorMax = new Vector2(.5f,1);
        Block(header,"Gilt edge",0,84,1920,3,Brass);
        Block(header,"Light",0,83,1920,1,Gold);
        Paint(Box(header,"Arms",30,6,72,72),Color.white,game.PlayerFaction.ShieldIcon);
        TextAt(header,"Nation",120,18,219,34,Ivory,game.PlayerFaction.Nation.ToString()).fontStyle=FontStyles.Bold;
        treasury = Stock(354,"TREASURY");
        towns = Stock(555,"TOWNS",game.PlayerFaction.TownIcon);
        food = Stock(802,"FOOD",game.ProductData[0].icons[0]);
        timber = Stock(1050,"LUMBER",game.ProductData[5].icons[0]);
        tools = Stock(1300,"TOOLS",game.ProductData[14].icons[0]);
        Block(header,"Date divider",1560,19,1,50,Brass);
        calendar = TextAt(header,"Date",1570,22,315,27,Gold);
        calendar.alignment = TextAlignmentOptions.MidlineRight;
        BuildGoods();
        Control(goodsButton,"PAUSE   [ESC]",-466,0,228,62,PauseMap);

        var log = Block(hud,"Voyage log",24,110,458,44,Navy);
        Diamond(log,23,22,10,Gold);
        logLabel = TextAt(log,"Log heading",44,8,394,19,Gold);
        journal = Box(log,"Chart paper",0,44,458,139);
        Parchment(journal);
        mission = TextAt(journal,"Objective",21,9,414,30,Ink);
        mission.fontStyle = FontStyles.Bold;
        advice = TextAt(journal,"Next step",21,51,414,21,Ink);
        tally = TextAt(journal,"Harvest",21,85,414,18,Ink);
        tally.fontStyle = FontStyles.Bold;
        Block(journal,"Goal track",21,116,414,6,new Color32(168,134,89,255));
        progress = Block(journal,"Food stored",21,116,0,6,new Color32(17,102,101,255));

        footer = Block(hud,"Selected unit",24,0,530,153,Navy);
        footer.anchorMin = footer.anchorMax = footer.pivot = Vector2.zero;
        footer.anchoredPosition = new Vector2(24,24);
        Block(footer,"Brass rail",0,0,530,3,Gold);
        Block(footer,"Portrait surround",15,16,121,121,Brass);
        Block(footer,"Portrait ground",17,18,117,117,new Color32(225,200,148,255));
        portrait = Paint(Box(footer,"Unit portrait",18,18,115,115),Color.white);
        unitType = TextAt(footer,"Class",155,12,348,17,Gold);
        unitName = TextAt(footer,"Name",155,38,350,31,Ivory);
        unitName.fontStyle=FontStyles.Bold;
        unitInfo = TextAt(footer,"Details",155,84,354,21,Ivory);
        Block(footer,"Move track",155,123,352,6,new Color32(52,76,88,255));
        movement = Block(footer,"Moves",155,123,0,6,Sea);

        // Keep the scene button and its existing Endturn callback intact.
        end = root.Find("EndTurnButton").GetComponent<Button>();
        var button = (RectTransform)end.transform;
        button.SetSiblingIndex(1);
        button.sizeDelta = new Vector2(278,88);
        button.anchoredPosition = new Vector2(-24,24);
        end.image.sprite = null;
        end.image.color = Color.white;
        var colors = end.colors;
        colors.normalColor = Gold;
        colors.highlightedColor = Ivory;
        colors.pressedColor = Brass;
        colors.selectedColor = Gold;
        colors.disabledColor = new Color32(145,147,140,255);
        end.colors = colors;
        foreach(var g in end.GetComponentsInChildren<Graphic>(true))
            if(g.transform!=button) g.enabled=false;
        Block(button,"Top rule",8,7,262,2,Brass);
        Block(button,"Bottom rule",8,79,262,2,Brass);
        Diamond(button,26,44,10,Ink);
        Diamond(button,252,44,10,Ink);
        turnLabel = TextAt(button,"Turn action",37,22,204,30,Ink);
        turnLabel.alignment=TextAlignmentOptions.Center;
        turnLabel.fontStyle=FontStyles.Bold;
    }

    readonly System.Collections.Generic.List<RectTransform> townTags = new System.Collections.Generic.List<RectTransform>();
    void PositionTownTags()
    {
        var camera=Camera.main;
        int used=0;
        if(camera)
        foreach(var town in game.PlayerFaction.Towns)
        {
            if(!town || town.Faction!=game.PlayerFaction || !town.gameObject.activeInHierarchy) continue;
            var screen=camera.WorldToScreenPoint(town.transform.position);
            if(screen.z<=0 || screen.x<0 || screen.x>Screen.width || screen.y<0 || screen.y>Screen.height) continue;
            if(used==townTags.Count)
            {
                var tag=Block(hud,"Town label",0,0,142,40,Navy);
                tag.pivot=new Vector2(.5f,.5f);
                tag.SetAsFirstSibling();
                var label=TextAt(tag,"Town",4,3,134,24,Gold);
                label.alignment=TextAlignmentOptions.Center;
                label.fontStyle=FontStyles.Bold;
                Block(tag,"Trim",0,38,142,2,Gold);
                townTags.Add(tag);
            }
            var view=townTags[used++];
            view.gameObject.SetActive(true);
            view.GetComponentInChildren<TMP_Text>().text=town.DisplayName;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(hud,screen,null,out var point);
            view.localPosition=new Vector3(point.x,point.y-Mathf.Clamp(hud.rect.height*.51f/camera.orthographicSize,40,122),0);
        }
        for(int i=used;i<townTags.Count;i++) townTags[i].gameObject.SetActive(false);
    }

    void UpdateGuide(Faction owner,int cities,int stored,int rate)
    {
        void Step(string title,string hint)
        {
            mission.text=title;
            advice.text=hint;
        }
        if(wonOn>0) Step("Voyage complete",$"Won on turn {wonOn}. Keep exploring!");
        else if(cities>0)
        {
            if(game.PersonalStock[0]>0 && (rate==0 || stored+game.PersonalStock[0]>=Target))
                Step("4 / 4   Deposit food","G: Move food from your bag to a town.");
            else if(rate>0)
                Step("4 / 4   Store "+Target+" food",$"End Turn to harvest. About {Mathf.CeilToInt((Target-stored)/(float)rate)} turns left.");
            else Step("3 / 4   Produce food","Open town. Drag a worker to a tile and choose Food.");
        }
        else
        {
            var pioneer=owner.Units.Find(u=>u && u.Faction==owner && u is LandUnit l &&
                l.LandUnitType==LandUnitType.HardyPioneers && l.UnitStatus==UnitStatus.Building);
            if(pioneer) Step("2 / 4   Building town","End Turn to finish your settlement.");
            else if(game.CurUnit is LandUnit p && p.LandUnitType==LandUnitType.HardyPioneers && p.CurHex && !p.TransportShip)
            {
                if(p.UnitStatus==UnitStatus.Clearing) Step("2 / 4   Clearing land","End Turn to finish clearing the forest.");
                else if(p.ToolsNum<20) Step("2 / 4   Need tools","Use a pioneer with at least 20 tools.");
                else if(p.CurHex.HasForest) Step("2 / 4   Clear land","Press P, then End Turn, or move to open land.");
                else if(p.CurHex.HasTown || p.CurHex.HexType==HexType.Mountains || game.CheckIfAroundHexHasTown(p.CurHex))
                    Step("2 / 4   Find open land","Avoid mountains, towns and adjacent tiles.");
                else Step("2 / 4   Found a town","Press B to build here. Costs 20 tools.");
            }
            else if(game.CurUnit is LandUnit rider && rider.TransportShip && rider.CurHex && game.CheckIfHexAroundHasLand(rider.CurHex))
                Step("1 / 4   Go ashore","Right-click adjacent land to disembark.");
            else if(game.CurUnit is NavalUnit ship && ship.CurHex && ship.Passengers.Exists(x=>x && x.LandUnitType==LandUnitType.HardyPioneers) && game.CheckIfHexAroundHasLand(ship.CurHex))
                Step("1 / 4   Go ashore","Tab to Hardy Pioneers, then right-click land.");
            else if(game.FirstTimeMakeLandfall) Step("2 / 4   Select a pioneer","Tab to Hardy Pioneers on clear land.");
            else if(game.CurUnit && game.CurUnit.MovePoint<=0) Step("1 / 4   Recover moves","End Turn to move again.");
            else if(game.CurUnit is LandUnit) Step("1 / 4   Select your ship","Tab to the ship. Sail west to the coast.");
            else Step("1 / 4   Reach the coast","Sail west. Right-click an adjacent sea tile.");
        }
    }

    void LateUpdate()
    {
        if(frozen)
        {
            ResizeMenu();
            if(Keyboard.current?.escapeKey.wasPressedThisFrame==true) Back();
            return;
        }
        if(dismissedFrame==Time.frameCount) return;
        var ui = UIManager.instance;
        bool visible = !ui.InEurope && !ui.TownPanel.activeInHierarchy;
        bool returning=visible && !hud.gameObject.activeSelf;
        if (hud.gameObject.activeSelf != visible) hud.gameObject.SetActive(visible);
        end.interactable = visible && game.PlayerTurn;
        if(end.gameObject.activeSelf != visible) end.gameObject.SetActive(visible);
        if(!visible) { goodsPanel.gameObject.SetActive(false); return; }
        if(!returning && !goodsPanel.gameObject.activeSelf && Keyboard.current?.escapeKey.wasPressedThisFrame==true)
        {
            PauseMap();
            return;
        }
        PositionTownTags();
        if(Keyboard.current?.gKey.wasPressedThisFrame==true ||
            (goodsPanel.gameObject.activeSelf && Keyboard.current?.escapeKey.wasPressedThisFrame==true)) ToggleGoods();
        if(Keyboard.current?.hKey.wasPressedThisFrame == true) { collapsed=!collapsed; nextCheck=0; }
        if(Time.unscaledTime < nextCheck) return;
        nextCheck = Time.unscaledTime + .15f;
        float scale = Mathf.Min(1f,root.rect.width/1920f);
        header.localScale = Vector3.one * scale;
        goodsButton.localScale=Vector3.one*Mathf.Min(scale,Mathf.Max(.1f,(root.rect.height-240)/810f));
        if(goodsPanel.gameObject.activeSelf) UpdateGoods(game.PlayerFaction);
        header.sizeDelta = new Vector2(Mathf.Max(1920,root.rect.width),87);
        calendar.rectTransform.anchoredPosition = new Vector2(header.sizeDelta.x-350,-22);
        turnLabel.text = game.PlayerTurn ? "END TURN" : "WAITING";
        var faction = game.PlayerFaction;
        int stored=0, rate=0, cities=0, wood=0, gear=0;
        foreach(var t in faction.Towns)
        {
            if(!t || t.Faction!=faction) continue;
            cities++;
            stored+=t.Warehouse[0];
            rate+=t.TotalYieldThisTurn[0];
            wood+=t.Warehouse[5];
            gear+=t.Warehouse[14];
        }
        if(game.PlayerTurn && cities==0 && !faction.Units.Exists(u=>u && u.Faction==faction &&
            (u is NavalUnit || (u is LandUnit land && !EuropeManager.instance.LandUnitsInEurope.Contains(land)))))
        {
            ShowMenu("Defeat");
            return;
        }
        if(wonOn==0 && game.PlayerTurn && cities>0 && stored>=Target)
        {
            wonOn=game.GameTurn;
            collapsed=false;
            ShowMenu("Victory");
            return;
        }
        calendar.text=$"AD {game.Year}    /    TURN {game.GameTurn}";
        treasury.text=faction.Money.ToString("N0");
        towns.text=cities.ToString();
        food.text=(stored+game.PersonalStock[0]).ToString();
        timber.text=(wood+game.PersonalStock[5]).ToString();
        tools.text=(gear+game.PersonalStock[14]).ToString();
        logLabel.text=collapsed ? "VOYAGE LOG                         [H]  SHOW" : "VOYAGE LOG                           [H]  HIDE";
        journal.gameObject.SetActive(!collapsed);
        UpdateGuide(faction,cities,stored,rate);
        tally.text=$"TOWN FOOD   {stored} / {Target}          {rate:+0;-0;0} PER TURN";
        progress.sizeDelta=new Vector2(414*(wonOn>0 ? 1 : Mathf.Clamp01((float)stored/Target)),6);
        var u=game.CurUnit;
        bool selected = u && u.Faction==faction && u.UnitSprite && game.PlayerTurn;
        footer.gameObject.SetActive(selected);
        if(!selected) return;
        portrait.sprite=u.UnitSprite.sprite;
        unitName.text=u is NavalUnit selectedShip?game.ShipName(selectedShip):u.UnitName;
        unitType.text=(u is NavalUnit ship ? $"NAVAL   /   {ship.Passengers.Count} ABOARD" : $"LAND   /   {u.UnitStatus}")+"      [TAB] NEXT";
        if(u is LandUnit rider && rider.UnitStatus==UnitStatus.OnBoard && rider.TransportShip)
            unitType.text="ABOARD "+game.ShipName(rider.TransportShip)+"    [TAB] NEXT";
        unitInfo.text=$"Moves  {Mathf.Max(0,u.MovePoint)}/{u.MovePointMax}       Strength  {u.Strength}";
        movement.sizeDelta=new Vector2(352*Mathf.Clamp01((float)u.MovePoint/Mathf.Max(1,u.MovePointMax)),6);
    }
}


