using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField]
    private GameObject townPanel;
    public GameObject TownPanel { get { return townPanel; } set { townPanel = value; } }

    [SerializeField]
    private TerrainSlot centerSlot;

    [SerializeField]
    private TerrainSlot[] areaSlots;

    [SerializeField]
    private GameObject unitDragPrefab;

    [SerializeField]
    private GameObject outsideTownParent;

    [SerializeField]
    private GameObject yieldIconPrefab;
    public GameObject YieldIconPrefab { get { return yieldIconPrefab; } }

    [SerializeField]
    private List<GameObject> allUnitDrags;
    public List<GameObject> AllUnitDrags { get { return allUnitDrags; } set { allUnitDrags = value; } }

    [SerializeField]
    private TerrainSlot currentSlot;

    [SerializeField]
    private GameObject blockImage;

    [SerializeField]
    private GameObject professionPanel;

    [SerializeField]
    private TMP_Text labelQuestionText;

    [SerializeField]
    private TMP_Text[] btnYieldTexts;

    [SerializeField]
    private Transform foodParent;

    [SerializeField]
    private TMP_Text foodText;

    [SerializeField]
    private List<GameObject> foodIconList = new List<GameObject>();

    [SerializeField]
    private StockSlot[] stockSlots;

    [SerializeField]
    private CargoSlot[] cargoSlots;
    public CargoSlot[] CargoSlots { get { return cargoSlots; } }

    [SerializeField]
    private List<GameObject> allShipIcons;
    public List<GameObject> AllShipIcons { get { return allShipIcons; } set { allShipIcons = value; } }

    [SerializeField]
    private ShipInPort currentShipIcon; //current ship icon a player has selected

    [SerializeField]
    private GameObject shipInPortPrefab;

    [SerializeField]
    private GameObject portShipsParent;

    [SerializeField]
    private GameObject stockDragPrefab;
    public GameObject StockDragPrefab { get { return stockDragPrefab; } }

    [SerializeField]
    private GameObject cargoDragPrefab; //icon dragged from ship's cargo
    public GameObject CargoDragPrefab { get { return cargoDragPrefab; } }

    [SerializeField]
    private TMP_Text moneyText;

    [SerializeField]
    private TMP_Text moneyEuropeText;

    [Header("Europe")]
    [SerializeField]
    private GameObject europePanel;

    [SerializeField]
    private GameObject toEuropeShipsParent;

    [SerializeField]
    private GameObject fromEuropeShipsParent;

    [SerializeField]
    private List<GameObject> allShipToEuropeIcons;

    [SerializeField]
    private List<GameObject> allShipFromEuropeIcons;

    [SerializeField]
    private List<GameObject> allShipInEuropeIcons;
    public List<GameObject> AllShipInEuropeIcons { get { return allShipInEuropeIcons; } }

    [SerializeField]
    private GameObject europePortShipsParent;

    [SerializeField]
    private CargoSlot[] cargoSlotsEurope; //ship's cargo hold (Europe)
    public CargoSlot[] CargoSlotsEurope { get { return cargoSlotsEurope; } }

    [SerializeField]
    private StockSlot[] stockSlotsEurope; //Europe's port slot

    [SerializeField]
    private bool inEurope;
    public bool InEurope { get { return inEurope; } }

    [SerializeField]
    private GameObject shipDragPrefab; //ship icon drag
    public GameObject ShipDragPrefab { get { return shipDragPrefab; } }

    [SerializeField]
    private GameObject purchaseShipPanel;
    public GameObject PurchaseShipPanel { get { return purchaseShipPanel; } }

    [SerializeField]
    private LandUnit curLandUnit;
    public LandUnit CurLandUnit { get { return curLandUnit; } set { curLandUnit = value; } }

    [SerializeField]
    private GameObject orderPanel;
    public GameObject OrderPanel { get { return orderPanel; } set { orderPanel = value; } }

    [SerializeField]
    private GameObject trainUnitPanel;
    public GameObject TrainUnitPanel { get { return trainUnitPanel; } }

    [SerializeField]
    private GameObject europePortUnitParent;

    [SerializeField]
    private List<GameObject> waitingLandUnitsInEuropeIcons; //icons of people waiting at the port
    public List<GameObject> WaitingLandUnitsInEuropeIcons { get { return waitingLandUnitsInEuropeIcons; } }

    [SerializeField]
    private UnitDrag curUnitIcon; //current land Unit icon a player has selected
    public UnitDrag CurUnitIcon { get { return curUnitIcon; } set { curUnitIcon = value; } }

    public static UIManager instance;

    void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    TMP_Text cityTitle,cityDate,cityFood,cityRate,cityWorkers,cityIdle,cityShips,cityOutput,workerHint,portHint;
    float cityRefresh;
    static readonly Color CityBase=new Color32(10,29,44,255);
    static readonly Color CityBlue=new Color32(21,49,67,255);
    static readonly Color CityGreen=new Color32(114,224,201,255);

    static RectTransform Fit(Transform node,float x,float y,float width,float height)
    {
        var r=(RectTransform)node;
        r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;
        r.localScale=Vector3.one;
        r.sizeDelta=new Vector2(width,height);
        r.anchoredPosition=new Vector2(x,y);
        return r;
    }

    static void Tint(Transform node,Color color)
    {
        if(!node.TryGetComponent<Image>(out var image)) return;
        image.sprite=null;
        image.type=Image.Type.Simple;
        image.color=color;
    }

    static TMP_Text CityLabel(Transform p,string text,float x,float y,float width,float size,Color color)
    {
        var label=ChartUI.Label(p,text,x,y,width,size,color);
        label.fontStyle=FontStyles.Bold;
        return label;
    }

    void BuildCity()
    {
        var t=townPanel.transform;
        var gold=ChartUI.Gold;
        var ivory=ChartUI.Ivory;
        Tint(t,CityBase);
        var top=Fit(t.Find("NamePanel"),0,494,1920,92);
        Tint(top,CityBase);
        cityTitle=CityLabel(top,"Town", -793,0,286,42,ivory);
        cityDate=CityLabel(top,"Nation",-428,0,418,25,gold);
        cityWorkers=CityLabel(top,"Workers",8,0,404,25,CityGreen);
        moneyText.gameObject.SetActive(false);
        CityLabel(top,"TREASURY",440,19,288,17,gold);
        var cash=CityLabel(top,"Gold",440,-12,288,30,ivory);
        moneyText=cash;
        var exit=Fit(top.Find("ExitButton"),784,0,270,62);
        Tint(exit,gold);
        var caption=exit.GetComponentInChildren<TMP_Text>(true);
        if(caption) caption.gameObject.SetActive(false);
        CityLabel(exit,"Back to map",0,0,250,25,ChartUI.Ink);
        ChartUI.Panel(top,"Trim",0,-45,1920,2,gold);

        var content=Fit(t.Find("ContentPanel"),0,144,1920,606);
        Tint(content,CityBase);
        var view=Fit(content.Find("BuildingPanel"),-400,0,1120,606);
        Tint(view,CityBase);
        var art=ChartUI.Rect(view,"Town panorama",0,0,1120,606).gameObject.AddComponent<RawImage>();
        art.texture=Resources.Load<Texture2D>("VoyageArt/TownView");
        art.raycastTarget=false;
        var strip=ChartUI.Panel(view,"Town figures",0,-248,1120,110,ChartUI.Navy);
        CityLabel(strip,"FOOD IN STORE",-300,24,460,20,gold);
        cityFood=CityLabel(strip,"0",-300,-17,460,36,ivory);
        ChartUI.Panel(strip,"Divider",0,0,2,66,gold);
        CityLabel(strip,"FOOD PER TURN",273,24,490,20,gold);
        cityRate=CityLabel(strip,"+0",273,-17,490,36,CityGreen);
        var map=Fit(content.Find("TerrainPanel"),560,0,790,650);
        map.localScale=Vector3.one*.90f;
        Tint(map,CityBase);
        ChartUI.Panel(content,"Seam",160,0,3,606,gold);

        var row=Fit(t.Find("UnitPanel"),0,-281,1920,242);
        Tint(row,CityBlue);
        var workers=Fit(row.Find("OutsidePanel"),-602,-23,708,178);
        Tint(workers,CityBase);
        var port=Fit(row.Find("PortPanel"),16,-23,510,265);
        port.localScale=Vector3.one*.67f;
        Tint(port,CityBase);
        Tint(port.Find("ShipPanel"),CityBase);
        Tint(port.Find("CargoHoldPanel"),CityBase);
        var extra=Fit(row.Find("SpecialPanel"),613,-23,670,178);
        Tint(extra,CityBase);
        if(extra.TryGetComponent<OutsideSlot>(out var drop)) drop.enabled=false;
        foodParent.gameObject.SetActive(false);
        foodText.gameObject.SetActive(false);
        cityIdle=CityLabel(row,"Workers",-602,92,688,24,gold);
        cityShips=CityLabel(row,"Port",16,92,498,24,gold);
        workerHint=CityLabel(row,"Market > Hire Crew > Choose this town",-602,-23,678,23,ivory);
        portHint=CityLabel(row,"No ships docked",16,-23,428,23,ivory);
        CityLabel(row,"WORKER ASSIGNMENTS   /   PER TURN",613,92,650,23,gold);
        cityOutput=CityLabel(row,"",613,-21,632,26,CityGreen);
        cityOutput.textWrappingMode=TextWrappingModes.Normal;
        cityOutput.rectTransform.sizeDelta=new Vector2(632,166);
        var hint=ChartUI.Panel(view,"Instructions",0,273,1120,60,ChartUI.Navy);
        CityLabel(hint,"Drag a worker to a tile, then choose goods. Drag back to Workers to stop.",0,0,1080,25,ivory);

        var stock=Fit(t.Find("ProductPanel"),0,-471,1920,138);
        Tint(stock,CityBase);
        var layout=stock.GetComponent<HorizontalLayoutGroup>();
        if(layout) layout.enabled=false;
        for(int i=0;i<stockSlots.Length;i++)
        {
            var slot=stockSlots[i];
            var cell=Fit(slot.transform,-900+120*i,0,118,136);
            Tint(cell,i%2==0?CityBlue:CityBase);
            Fit(slot.Image.transform,0,0,56,56);
            Fit(slot.StockText.transform,0,-45,112,36);
            var number=slot.StockText;
            number.font=TMP_Settings.defaultFontAsset;
            number.enableAutoSizing=true;
            number.fontSize=number.fontSizeMax=29;
            number.fontSizeMin=14;
            number.color=ivory;
            number.alignment=TextAlignmentOptions.Center;
            number.raycastTarget=false;
            CityLabel(cell,GameManager.instance.ProductData[i].productName,0,48,111,20,gold);
        }
        var jobs=t.Find("ProfessionalPanel");
        Tint(jobs,CityBase);
        Tint(jobs.Find("LabelPanel"),CityBlue);
        Tint(jobs.Find("SelectPanel"),CityBase);
        foreach(var b in jobs.GetComponentsInChildren<Button>(true)) Tint(b.transform,CityBlue);
        foreach(var text in jobs.GetComponentsInChildren<TMP_Text>(true))
        {
            text.color=text.name.StartsWith("Yield")?CityGreen:ivory;
            text.enableAutoSizing=true;
            text.fontSizeMax=28;
            text.fontSizeMin=16;
        }
    }

    void RefreshCity()
    {
        var game=GameManager.instance;
        var town=game.CurTown;
        if(!town || !cityTitle) return;
        cityTitle.text=town.DisplayName;
        cityDate.text=game.PlayerFaction.Nation+"   /   AD "+game.Year+"   /   Turn "+game.GameTurn;
        moneyText.text=game.PlayerFaction.Money.ToString("N0")+" gold";
        cityFood.text=town.Warehouse[0].ToString("N0");
        cityRate.text="+"+town.TotalYieldThisTurn[0];
        int working=0;
        foreach(var slot in areaSlots) if(slot.Hex!=null && slot.Hex.Labor!=null) working++;
        int idle=outsideTownParent.transform.childCount;
        cityWorkers.text=working+" working   /   "+idle+" available";
        cityIdle.text="WORKERS   /   "+idle+" available";
        workerHint.gameObject.SetActive(idle==0);
        workerHint.text=working>0?"Drag a worker here to stop working.":"Market > Hire Crew > Choose this town";
        portHint.gameObject.SetActive(portShipsParent.transform.childCount==0);
        cityShips.text="PORT";
        string output="Town center   /   "+game.ProductData[0].productName+" +"+centerSlot.ActualYield[0];
        foreach(var slot in areaSlots)
        {
            if(!slot.Hex || !slot.Hex.Labor) continue;
            var pos=slot.transform.position-centerSlot.transform.position;
            string direction=Mathf.Abs(pos.y)<1 ? (pos.x<0?"W":"E") :
                (pos.y>0?"N":"S")+(pos.x<0?"W":"E");
            int id=slot.Hex.YieldID;
            string job=id<0?"Choose goods":game.ProductData[id].productName+" +"+slot.ActualYield[id];
            output+="\n"+direction+"   /   "+slot.Hex.Labor.UnitName+"   /   "+job;
        }
        if(working==0) output+="\nNo field workers assigned";
        cityOutput.text=output;
        cityRefresh=Time.unscaledTime+.2f;
    }

    void Update()
    {
        if(townPanel && townPanel.activeInHierarchy && Time.unscaledTime>=cityRefresh) RefreshCity();
    }

    public void SetupHexSlots(Hex centerHex, Hex[] aroundHexes)
    {
        centerSlot.HexSlotInit(centerHex);

        //Setup auto Food production on CenterSlot
        if (centerSlot.Hex.YieldID == -1)
            centerSlot.SelectYield(0); //Change to Food
        else
            centerSlot.AdjustActualYield(); //Already Food

        for (int i = 0; i < areaSlots.Length; i++)
        {
            areaSlots[i].HexSlotInit(aroundHexes[i]);
        }
    }

    public void DestroyOldUnitDrag()
    {
        if (inEurope)
        {
            foreach (GameObject obj in waitingLandUnitsInEuropeIcons)
            {
                Destroy(obj);
            }
            waitingLandUnitsInEuropeIcons.Clear();
        }
        else
        {
            foreach (GameObject obj in allUnitDrags)
            {
                Destroy(obj);
            }
            allUnitDrags.Clear();
        }
    }

    private void HideUnitWorkInTown(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitStatus == UnitStatus.WorkInField)
                unit.gameObject.SetActive(false);
        }
    }

    public void SetupUnitDragOutsideTown(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Land && unit.UnitStatus == UnitStatus.None)
            {
                GameObject unitObj = Instantiate(unitDragPrefab, outsideTownParent.transform);
                allUnitDrags.Add(unitObj);

                UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                unitDrag.UnitInit((LandUnit)unit);
            }
        }
    }

    public void SetupUnitDragWorkingInTerrain()
    {
        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot.Hex == null)
                continue;

            if (terrainSlot.Hex.Labor != null)
            {
                GameObject unitObj = Instantiate(unitDragPrefab, terrainSlot.LaborParent);
                allUnitDrags.Add(unitObj);

                UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                unitDrag.UnitInit((LandUnit)terrainSlot.Hex.Labor);

                unitDrag.IconParent = terrainSlot.LaborParent;
                unitDrag.WorkAtNewTerrainSlot(terrainSlot);
            }
        }
    }

    public void ToggleTownPanel(bool show)
    {
        if (show == false)
        {
            DestroyOldUnitDrag();
            RemoveAllYieldIcons();
            HideUnitWorkInTown(GameManager.instance.CurTown.CurHex);
            DestroyAllShipIcons();
            DisableAllCargoSlots(cargoSlots);
            DeleteAllCargoDragsInSlots(cargoSlots);
        }
        townPanel.SetActive(show);
    }

    public void SetupCurrentTown(Hex curHex, Hex[] aroundHexes)
    {
        if(!cityTitle) BuildCity();
        //Terrain
        SetupHexSlots(curHex, aroundHexes);

        //Check passenger units arrived
        CheckShipArriveWithPassenger(curHex);

        //Available Workers
        SetupUnitDragOutsideTown(curHex);

        //Working Workers
        SetupUnitDragWorkingInTerrain();
        SetupYieldInTerrain();

        //Town Info
        UpdateTotalFoodIcons();
        SetupStockSlots(curHex);

        //Ship
        SetupShipsInPort(curHex);
        SetupShipsCargoSlot(curHex);

        //Text
        UpdateMoneyText();
        RefreshCity();
    }

    private void SetupYieldInTerrain()
    {
        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot.Hex == null)
                continue;

            if (terrainSlot.Hex.Labor != null && terrainSlot.Hex.YieldID != -1)
            {
                terrainSlot.AdjustActualYield();
            }
        }
    }

    public void RemoveAllYieldIcons()
    {
        centerSlot.RemoveYieldIcons();

        foreach (TerrainSlot terrainSlot in areaSlots)
        {
            if (terrainSlot == null)
                continue;

            terrainSlot.RemoveYieldIcons();
        }
    }

    public void UpdateLabelQuestionText()
    {
        if (currentSlot == null)
            return;

        string s = "Choose production per turn for " + currentSlot.Hex.Labor.UnitName;
        labelQuestionText.text = s;
    }

    public void UpdateButtonTextsYield()
    {
        if (currentSlot == null)
            return;

        for (int i = 0; i < btnYieldTexts.Length; i++)
        {
            int id = GameManager.instance.GetIfProductIDDoubledFromExpert(currentSlot.Hex);
            int n = 0;

            if (i == id)
                n = currentSlot.NormalYield[i] * 2;
            else
                n = currentSlot.NormalYield[i];

            string s = string.Format("{0} {1}",
                n, GameManager.instance.ProductData[i].productName);

            btnYieldTexts[i].text = s;
            btnYieldTexts[i].color=n>0?CityGreen:new Color32(152,166,175,255);
        }
    }

    public void SelectProfession(TerrainSlot slot)
    {
        currentSlot = slot;

        UpdateLabelQuestionText();
        UpdateButtonTextsYield();

        blockImage.SetActive(true);
        professionPanel.SetActive(true);
    }

    public void SelectYield(int i)//Link to Select Profession Button on UI
    {
        Debug.Log($"Select: {i}");

        if (currentSlot != null)
            currentSlot.SelectYield(i);

        blockImage.SetActive(false);
        professionPanel.SetActive(false);

        if (currentSlot.Hex.YieldID == 0)
            UpdateTotalFoodIcons();
    }

    public void SetupParentSpacing(int n, Transform parent, int iconWidth, int parentWidth)
    {
        if (n <= 1)
            return;

        HorizontalLayoutGroup layout = parent.GetComponent<HorizontalLayoutGroup>();

        int totalWidth = iconWidth * n;
        int excessWidth = totalWidth - parentWidth;

        if (excessWidth <= 0)
            return;

        int result = excessWidth / (n - 1);
        layout.spacing = -result;
    }

    public GameObject GenerateFoodIcon()
    {
        GameObject foodObj = Instantiate(yieldIconPrefab, foodParent);
        Image iconImg = foodObj.GetComponent<Image>();

        iconImg.sprite = GameManager.instance.ProductData[0].icons[0];

        return foodObj;
    }

    public void UpdateTotalFoodIcons()
    {
        if(cityTitle){RefreshCity();return;}
        foreach (GameObject obj in foodIconList)
            Destroy(obj);

        foodIconList.Clear();

        foodText.text = GameManager.instance.CurTown.TotalYieldThisTurn[0].ToString();
        foodText.gameObject.SetActive(true);

        for (int i = 0; i < GameManager.instance.CurTown.TotalYieldThisTurn[0]; i++)
        {
            GameObject iconobj = GenerateFoodIcon();
            foodIconList.Add(iconobj);
        }
        SetupParentSpacing(GameManager.instance.CurTown.TotalYieldThisTurn[0], foodParent, 64, 300);
    }

    public void CheckActiveUIPanel()
    {
        if (townPanel.activeInHierarchy)
            ToggleTownPanel(false);

        if (europePanel.activeInHierarchy)
            ToggleEuropePanel(false);
    }

    public void SetupStockSlots(Hex hex)
    {
        for (int i = 0; i < stockSlots.Length; i++)
        {
            stockSlots[i].StockInit(i, hex.Town, inEurope);
        }
    }

    private void SetupShipsInPort(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                GameObject unitObj = Instantiate(shipInPortPrefab, portShipsParent.transform);
                allShipIcons.Add(unitObj);

                ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
                shipIcon.UnitInit((NavalUnit)unit, false);
            }
        }
    }

    public void SetupCargoSlot(NavalUnit ship, CargoSlot[] cargoSlots)
    {
        for (int i = 0; i < cargoSlots.Length; i++)
        {
            if (i < ship.CargoHoldNum)
            {
                cargoSlots[i].gameObject.SetActive(true);
                cargoSlots[i].SlotInit(ship, i);
            }
            else
                cargoSlots[i].gameObject.SetActive(false);
        }
    }

    private void SetupShipsCargoSlot(Hex hex)
    {
        foreach (Unit unit in hex.UnitsInHex)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                //first ship
                NavalUnit firstShip = unit.gameObject.GetComponent<NavalUnit>();
                SetupCargoSlot(firstShip, cargoSlots);
                UpdateCargoSlots(firstShip, cargoSlots);

                break;
            }
        }
    }

    private void SetupShipsCargoSlotEurope(List<NavalUnit> ships)
    {
        foreach (Unit unit in ships)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                //first ship
                NavalUnit firstShip = unit.gameObject.GetComponent<NavalUnit>();
                SetupCargoSlot(firstShip, cargoSlotsEurope);
                UpdateCargoSlots(firstShip, cargoSlotsEurope);

                break;
            }
        }
    }

    public void SetupStockSlotsEurope()
    {
        for (int i = 0; i < stockSlotsEurope.Length; i++)
        {
            stockSlotsEurope[i].StockInitEurope(i);
        }
    }

    private void DestroyAllShipIcons()
    {
        foreach (GameObject obj in allShipIcons)
        {
            Destroy(obj);
        }
        allShipIcons.Clear();
    }

    private void DisableAllCargoSlots(CargoSlot[] cargoSlots)
    {
        foreach (CargoSlot slot in cargoSlots)
        {
            slot.gameObject.SetActive(false);
        }
    }

    public void ToggleStockDragRaycast(bool flag)
    {
        foreach (StockSlot slot in stockSlots)
        {
            slot.ToggleRayCastStockDrag(flag);
        }
    }

    private void DeleteAllCargoDragsInSlots(CargoSlot[] cargoSlots)
    {
        foreach (CargoSlot slot in cargoSlots)
        {
            if (slot.CargoDrag != null)
            {
                Destroy(slot.CargoDrag.gameObject);
                slot.CargoDrag = null;
            }
        }
    }

    public void UpdateCargoSlots(NavalUnit ship, CargoSlot[] cargoSlots) //Update icon in ship's hold
    {
        DeleteAllCargoDragsInSlots(cargoSlots);

        for (int i = 0; i < ship.CargoList.Count; i++)
        {
            GameObject cargoDragObj =
                Instantiate(cargoDragPrefab, cargoSlots[i].transform.position, Quaternion.identity, cargoSlots[i].transform);

            CargoDrag cargoDrag = cargoDragObj.GetComponent<CargoDrag>();
            cargoSlots[i].CargoDrag = cargoDrag;

            int productId = ship.CargoList[i].ProductID;
            Sprite icon = GameManager.instance.ProductData[productId].icons[0];

            cargoDrag.CargoDragInit(ship, icon, i);
        }
    }

    public void ToggleEuropePanel(bool flag)
    {
        if (flag == false)
        {
            DestroyAllShipsEuropeIcons();
            DisableAllCargoSlots(cargoSlotsEurope);
            europePanel.SetActive(false);
            inEurope = false;
        }
        else
        {
            townPanel.SetActive(false);
            europePanel.SetActive(true);
            inEurope = true;

            DestroyOldUnitDrag();
            var harbor = europePanel.GetComponent<HarborView>();
            if (!harbor) harbor = europePanel.AddComponent<HarborView>();
            harbor.Open();
        }
    }

    public void CheckEuropePanel()
    {
        if (europePanel.activeInHierarchy)
            ToggleEuropePanel(false);
        else
            ToggleEuropePanel(true);
    }

    private void SetupShipsToEurope(List<ShipInTransit> shipsToEU)
    {
        foreach (ShipInTransit shipInTransit in shipsToEU)
        {
            GameObject unitObj = Instantiate(shipInPortPrefab, toEuropeShipsParent.transform);
            allShipToEuropeIcons.Add(unitObj);

            ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
            shipIcon.UnitInit(shipInTransit.Ship, false);
            shipIcon.UpdateTurnText(shipInTransit.TurnLeft);
        }
    }

    public void DestroyShipIcons(List<GameObject> shipList)
    {
        foreach (GameObject obj in shipList)
        {
            Destroy(obj);
        }
        shipList.Clear();
    }

    private void DestroyAllShipsEuropeIcons()
    {
        DestroyShipIcons(allShipToEuropeIcons);
        DestroyShipIcons(allShipFromEuropeIcons);
        DestroyShipIcons(allShipInEuropeIcons);
    }

    public void SetupShipsInEurope(List<NavalUnit> ships)
    {
        foreach (Unit unit in ships)
        {
            if (unit.UnitType == UnitType.Naval)
            {
                GameObject unitObj = Instantiate(shipInPortPrefab, europePortShipsParent.transform);
                allShipInEuropeIcons.Add(unitObj);

                ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
                shipIcon.UnitInit((NavalUnit)unit, true);
            }
        }
    }

    public void UpdateMoneyText()
    {
        moneyText.text = $"{GameManager.instance.PlayerFaction.Money}";
    }

    public void UpdateMoneyEuropeText()
    {
        moneyEuropeText.text = $"{GameManager.instance.PlayerFaction.Money}";
    }

    private void SetupShipsFromEurope(List<ShipInTransit> shipsToEU)
    {
        foreach (ShipInTransit shipInTransit in shipsToEU)
        {
            GameObject unitObj = Instantiate(shipInPortPrefab, fromEuropeShipsParent.transform);
            allShipFromEuropeIcons.Add(unitObj);

            ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
            shipIcon.UnitInit(shipInTransit.Ship, false);
            shipIcon.UpdateTurnText(shipInTransit.TurnLeft);
        }
    }

    public void UpdateIconsFromEuropeToNewWorld()
    {
        if (europePanel.GetComponent<HarborView>()) return;
        DestroyShipIcons(allShipFromEuropeIcons);
        SetupShipsFromEurope(EuropeManager.instance.ShipsFromEurope);

        DestroyShipIcons(AllShipInEuropeIcons);
        SetupShipsInEurope(EuropeManager.instance.ShipsInEurope);

        DeleteAllCargoDragsInSlots(cargoSlotsEurope);
        DisableAllCargoSlots(cargoSlotsEurope);
        SetupShipsCargoSlotEurope(EuropeManager.instance.ShipsInEurope);
    }

    public void ShowColonyClearLandText()
    {
        DialogManager.instance.ShowColonyClearLandText();
    }

    public void ShowColonyNotEnoughToolsText(int n)
    {
        DialogManager.instance.ShowColonyNotEnoughToolsText(n);
    }

    public void ShowColonyHasOtherTownAroundText()
    {
        DialogManager.instance.ShowColonyHasOtherTownAround();
    }

    //Setup selected ship's cargo slot in New World
    public void SetupSelectedShipsCargoSlot(NavalUnit ship)
    {
        SetupCargoSlot(ship, cargoSlots);
        UpdateCargoSlots(ship, cargoSlots);
    }

    //Setup selected ship's cargo slot in Europe
    public void SetupSelectedShipsCargoSlotEurope(NavalUnit ship)
    {
        SetupCargoSlot(ship, cargoSlotsEurope);
        UpdateCargoSlots(ship, cargoSlotsEurope);
    }

    public void TogglePurchasePanel(bool flag)
    {
        purchaseShipPanel.SetActive(flag);
    }

    public void AddNewShipInEurope(int i)
    {
        if (!GameManager.instance.CheckShipPriceAndMoney(i))
            return;

        NavalUnit ship = GameManager.instance.GenerateHiddenShip(i);
        EuropeManager.instance.ShipsInEurope.Add(ship);

        //Hide ship game object in map01
        ship.gameObject.SetActive(false);

        if (europePanel.GetComponent<HarborView>())
        {
            GameManager.instance.PayShipPrice(i);
            return;
        }

        GameObject unitObj = Instantiate(shipInPortPrefab, europePortShipsParent.transform);
        allShipInEuropeIcons.Add(unitObj);

        ShipInPort shipIcon = unitObj.GetComponent<ShipInPort>();
        shipIcon.UnitInit(ship, true);

        GameManager.instance.PayShipPrice(i);
        UpdateMoneyEuropeText();
        TogglePurchasePanel(false);

        SetupSelectedShipsCargoSlotEurope(ship);
    }

    public void ToggleOrderPanel(bool flag)
    {
        blockImage.SetActive(flag);
        orderPanel.SetActive(flag);
    }

    public void CheckShipArriveWithPassenger(Hex hex)
    {
        foreach (Unit unit in new List<Unit>(hex.UnitsInHex))
        {
            if (unit.UnitType == UnitType.Naval)
            {
                NavalUnit ship = (NavalUnit)unit;
                GameManager.instance.CheckPassengerArriving(ship, hex, ship.Faction);
            }
        }
    }

    private void SwapUnitMemberInTownToTheFront(List<Unit> unitList)
    {
        if (curLandUnit == null)
            return;

        int i = unitList.IndexOf(curLandUnit);

        if (i == -1)
            return;

        Unit unit = unitList[i];

        unitList.RemoveAt(i);
        unitList.Insert(0, unit);
    }

    private void SwapUnitMemberInEuropeToTheFront(List<LandUnit> landUnitList)
    {
        if (curLandUnit == null)
            return;

        int i = landUnitList.IndexOf(curLandUnit);

        if (i == -1)
            return;

        LandUnit landUnit = landUnitList[i];

        landUnitList.RemoveAt(i);
        landUnitList.Insert(0, landUnit);
    }

    private void MoveToTheFront()
    {
        if (inEurope)
            SwapUnitMemberInEuropeToTheFront(EuropeManager.instance.LandUnitsInEurope);
        else
            SwapUnitMemberInTownToTheFront(GameManager.instance.CurTown.CurHex.UnitsInHex);
    }

    public void SetOrderForLandUnit(int i) //Map with Order Button
    {
        if (curLandUnit == null)
            return;

        switch (i)
        {
            case 0:
                curLandUnit.UnitStatus = UnitStatus.None;
                curUnitIcon.CheckStatusIcon();
                break;
            case 1:
                curLandUnit.UnitStatus = UnitStatus.ToBoard;
                curUnitIcon.CheckStatusIcon();
                break;
            case 2:
                MoveToTheFront();
                DestroyOldUnitDrag();

                if (inEurope)
                    SetupUnitDragInEuropePort();
                else
                {
                    SetupUnitDragOutsideTown(GameManager.instance.CurTown.CurHex);
                    SetupUnitDragWorkingInTerrain();
                }
                break;
        }
        ToggleOrderPanel(false);
    }

    public void ToggleTrainPanel(bool flag)
    {
        trainUnitPanel.SetActive(flag);
    }

    public void CreateUnitDragInEuropePort(int i) //Map with Train Each Unit Button
    {
        if (!GameManager.instance.CheckLandUnitPriceAndMoney(i))
            return;

        LandUnit landUnit = GameManager.instance.GenerateHiddenLandUnit(i);
        EuropeManager.instance.LandUnitsInEurope.Add(landUnit);

        //Hide unit's game object in map01
        landUnit.gameObject.SetActive(false);
        if (europePanel.GetComponent<HarborView>())
        {
            GameManager.instance.PayUnitPrice(i);
            return;
        }

        GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
        waitingLandUnitsInEuropeIcons.Add(unitObj);

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        unitDrag.UnitInit(landUnit);

        GameManager.instance.PayUnitPrice(i);
        UpdateMoneyEuropeText();
        ToggleTrainPanel(false);
    }

    public void SetupUnitDragInEuropePort()
    {
        foreach (LandUnit unit in EuropeManager.instance.LandUnitsInEurope)
        {
            if (unit.UnitType == UnitType.Land)
            {
                if (unit.UnitStatus == UnitStatus.None || unit.UnitStatus == UnitStatus.ToBoard
                    || unit.UnitStatus == UnitStatus.Hidden)
                {
                    GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
                    waitingLandUnitsInEuropeIcons.Add(unitObj);

                    UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
                    unitDrag.UnitInit(unit);
                    unitDrag.CheckStatusIcon();
                }
            }
        }
    }

    public void CreateRandomImmigrantsUnitDragInEuropePort(int i) //Create random immigrants to new world
    {
        LandUnit landUnit = GameManager.instance.GenerateHiddenLandUnit(i);
        EuropeManager.instance.LandUnitsInEurope.Add(landUnit);

        //Hide unit's game object in map01
        landUnit.gameObject.SetActive(false);

        GameObject unitObj = Instantiate(unitDragPrefab, europePortUnitParent.transform);
        waitingLandUnitsInEuropeIcons.Add(unitObj);

        UnitDrag unitDrag = unitObj.GetComponent<UnitDrag>();
        unitDrag.UnitInit(landUnit);
    }
}

