using UnityEngine;
using UnityEngine.InputSystem;

public enum LandUnitType
{
    FreeColonists,
    VeteranSoldiers,
    HardyPioneers,
    PlainIndians,
    TropicalIndians,
    SeasonedScouts,
    Farmers,
    Fishermen,
    Lumberjacks,
    Carpenters,
    OreMiners,
    Blacksmiths,
    SugarPlanters,
    TobaccoPlanters,
    CottonPlanters,
    FurTrappers,
    SilverMiners,
    Ranchers,
    RumDistillers,
    Tobacconists,
    CottonWeavers,
    FurTraders,
    Missionaries,
    FirebrandPreachers,
    Statesmen,
    Gunsmiths,
    PettyCriminals
}

public class LandUnit : Unit
{
    [SerializeField]
    private LandUnitType landUnitType;
    public LandUnitType LandUnitType { get { return landUnitType; } set { landUnitType = value; } }

    [SerializeField]
    private int toolsNum; //max 100
    public int ToolsNum { get { return toolsNum; } set { toolsNum = value; } }

    [SerializeField]
    private int musketsNum; //max 50
    public int MusketsNum { get { return musketsNum; } set { musketsNum = value; } }

    [SerializeField]
    private int horseNum; //max 50
    public int HorseNum { get { return horseNum; } set { horseNum = value; } }

    [SerializeField]
    private bool armed = false;
    public bool Armed { get { return armed; } set { armed = value; } }

    [SerializeField]
    private bool hasMusket = false;
    public bool HasMusket { get { return hasMusket; } set { hasMusket = value; } }

    [SerializeField]
    private bool hasHorse = false;
    public bool HasHorse { get { return hasHorse; } set { hasHorse = value; } }

    [SerializeField]
    private NavalUnit transportShip;
    public NavalUnit TransportShip { get { return transportShip; } set { transportShip = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    protected override void Update()
    {
        if (Time.timeScale==0) return;
        base.Update();

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                BuildSettlement();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (this == gameMgr.CurUnit)
                ClearingLand();
        }
    }

    public void UnitInit(GameManager gameMgr, UIManager uiMgr, Faction fact, LandUnitData data)
    {
        base.gameMgr = gameMgr;
        base.uiMgr = uiMgr;
        faction = fact;
        flagSprite.sprite = fact.ShieldIcon;

        unitName = data.unitName;
        movePointMax = data.movePointMax;
        movePoint = data.movePointMax;
        strength = data.strength;
        visualRange = data.visualRange;
        unitSprite.sprite = data.unitIcon;
        unitStatus = UnitStatus.None;

        landUnitType = data.landUnitType;
        if (landUnitType == LandUnitType.HardyPioneers)
            toolsNum = 100;

        armed = data.armed;

        hasMusket = data.hasMusket;
        if (hasMusket)
            musketsNum = 50;

        hasHorse = data.hasHorse;
        if (hasHorse)
            horseNum = 50;
    }

    private void MakeLandFall()
    {
        unitStatus = UnitStatus.None;
        gameObject.transform.parent = faction.UnitParent.transform;
        if (transportShip) transportShip.Passengers.Remove(this);
        transportShip = null;
        gameObject.SetActive(true);
        ShowHideSprite(true);
    }

    public void ClearingLand()
    {
        if (unitStatus == UnitStatus.Clearing)
            return;

        if (landUnitType != LandUnitType.HardyPioneers)
            return;

        if (curHex.HexType == HexType.Ocean || curHex.HexType == HexType.Mountains
            || curHex.HexType == HexType.Hills || !curHex.HasForest)
        {
            //warning has to be cleared land
            Debug.Log("Must be on Forest");
        }
        else if (toolsNum < 20)
        {
            //warning not enough tools
            Debug.Log("Not enough tools");
            uiMgr.ShowColonyNotEnoughToolsText(toolsNum);
        }
        else
        {
            Debug.Log("Clearing");
            unitStatus = UnitStatus.Clearing;
            toolsNum -= 20;
            ChangeStatusIcon();
        }
    }

    public void BuildSettlement()
    {
        if (unitStatus == UnitStatus.Building || curHex.HasTown)
            return;

        if (landUnitType != LandUnitType.HardyPioneers)
            return;

        Debug.Log("Build Settlement");

        if (curHex.HexType == HexType.Ocean || curHex.HexType == HexType.Mountains || curHex.HasForest)
        {
            //warning has to be cleared land
            Debug.Log("Must be on Cleared Land");
            uiMgr.ShowColonyClearLandText();
        }
        else if (toolsNum < 20)
        {
            //warning not enough tools
            Debug.Log("Not enough tools");
            uiMgr.ShowColonyNotEnoughToolsText(toolsNum);
        }
        else if (gameMgr.CheckIfAroundHexHasTown(curHex))
        {
            Debug.Log("Must not be next to another town or village");
            uiMgr.ShowColonyHasOtherTownAroundText();
        }
        else
        {
            Debug.Log("Building");
            unitStatus = UnitStatus.Building;
            toolsNum -= 20;
            ChangeStatusIcon();
        }
    }

    public override void PrepareMoveToHex(Hex targetHex) //Begin to move by RC or AI auto movement
    {
        if (!targetHex || !curHex || targetHex.MoveCost>movePoint || isMoving) return;
        if (unitStatus==UnitStatus.OnBoard)
        {
            if (!transportShip || transportShip.IsMoving || !transportShip.CurHex ||
                targetHex.HexType==HexType.Ocean || !gameMgr.CheckIfHexIsAdjacent(transportShip.CurHex,targetHex)) return;
            SyncWithShip();
        }
        //Debug.Log($"{unitName}:walks");

        if (targetHex.HexType != HexType.Ocean)
        {
            base.PrepareMoveToHex(targetHex);

            if (unitStatus == UnitStatus.OnBoard)
                MakeLandFall();
        }
        else if (gameMgr.CheckIfHexHasOurShipToBoard(targetHex))
        {
            base.PrepareMoveToHex(targetHex);
        }
    }

    public void BoardingShip(NavalUnit ship)
    {
        if (transportShip && transportShip!=ship) transportShip.Passengers.Remove(this);
        if (!ship.Passengers.Contains(this)) ship.Passengers.Add(this);
        transportShip = ship;
        unitStatus = UnitStatus.OnBoard;
        transform.SetParent(ship.PassengerParent.transform,true);
        SyncWithShip();
    }

    public void SyncWithShip()
    {
        if (!transportShip) return;
        // The ship alone occupies the map tile. Passengers use its tile for landing.
        if (curHex) curHex.UnitsInHex.Remove(this);
        curHex=transportShip.CurHex;
        CurPos=transportShip.CurPos;
        transform.position=transportShip.transform.position;
        gameObject.SetActive(false);
    }

    public void LeaveShipAt(Hex port)
    {
        transform.SetParent(faction.UnitParent.transform,true);
        transportShip=null;
        unitStatus=UnitStatus.None;
        curHex=port;
        if (!port) {gameObject.SetActive(false); return;}
        SetupPosition(port);
        transform.position=port.transform.position;
        if(!port.UnitsInHex.Contains(this)) port.UnitsInHex.Add(this);
        gameObject.SetActive(true);
        ShowHideSprite(true);
        ChangeStatusIcon();
    }

    public override void StayOnHex(Hex hex)
    {
        base.StayOnHex(hex);

        if (destinationHex != null)
            CheckMoveToDestination();

        gameMgr.CheckUnmetFaction(this);

        if (faction == gameMgr.PlayerFaction)
            gameMgr.CheckIfFirstTimeMakeLandfall(curHex);

        if (hex.HexType != HexType.Ocean)
            return; //after this will be boarding ship process

        //Check again if this ship can be boarded
        NavalUnit ship = gameMgr.CheckIfHexHasOurShipToBoard(hex);

        if (ship != null)
        {
            BoardingShip(ship);
            if(gameMgr.CurUnit==this) gameMgr.SelectPlayerUnit(ship);
        }
    }
}
