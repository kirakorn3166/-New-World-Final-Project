using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;
using static ChartUI;

public class HarborView : MonoBehaviour
{
    GameManager game => GameManager.instance;
    EuropeManager port => EuropeManager.instance;
    UIManager ui => UIManager.instance;
    Faction player => game.PlayerFaction;
    RectTransform stage, board, modal;
    NavalUnit ship;
    static readonly Color Teal = new Color32(110,224,200,255);
    static readonly Color Slate = new Color32(25,52,71,255);
    static readonly Color Muted = new Color32(187,208,212,255);
    string notice;
    int person, route, quantity;
    bool wasOpen, marketIntroduced;

    static TMP_Text Write(Transform p,string s,float x,float y,float w,float size,Color color,bool bold=false)
    {
        var t=ChartUI.Label(p,s,x+w/2,y,w,size,color);
        t.alignment=TextAlignmentOptions.MidlineLeft;
        if(bold) t.fontStyle=FontStyles.Bold;
        return t;
    }

    static Button ButtonAt(Transform p,string s,float x,float y,float w,float h,UnityEngine.Events.UnityAction action,bool gold=false)
    {
        var b=ChartUI.Action(p,s,x,y,w,action,gold);
        ((RectTransform)b.transform).sizeDelta=new Vector2(w,h);
        var label=b.GetComponentInChildren<TMP_Text>();
        label.rectTransform.sizeDelta=new Vector2(w-(gold?66:14),h-4);
        label.fontSizeMax=24;
        return b;
    }

    static void Icon(Transform p,Sprite sprite,float x,float y,float size)
    {
        if(!sprite) return;
        var im=ChartUI.Rect(p,"Illustration",x,y,size,size).gameObject.AddComponent<Image>();
        im.sprite=sprite;
        im.preserveAspect=true;
        im.raycastTarget=false;
    }

    public void Open()
    {
        if(!stage)
        {
            var bg=GetComponent<Image>();
            bg.sprite=null;
            bg.color=Navy;
            foreach(Transform child in transform) child.gameObject.SetActive(false);
            var sea=ChartUI.Rect(transform,"Harbor painting",0,0,1920,1080);
            var image=sea.gameObject.AddComponent<RawImage>();
            image.texture=Resources.Load<Texture2D>("VoyageArt/HarborView");
            var fit=sea.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio=(float)image.texture.width/image.texture.height;
            stage=ChartUI.Rect(transform,"European port",0,0,1920,1080);
        }
        notice=marketIntroduced ? null : "Pick an item below. Buy to Bag delivers instantly. To sell, use the button beside your bag or town.";
        marketIntroduced=true;
        wasOpen=true;
        Refresh();
    }

    void Update()
    {
        if(!stage) return;
        var size=((RectTransform)transform).rect.size;
        stage.localScale=Vector3.one*Mathf.Min(size.x/1920f,size.y/1080f);
        if(Keyboard.current?.escapeKey.wasPressedThisFrame==true)
        {
            if(modal) CloseModal();
            else ui.ToggleEuropePanel(false);
        }
    }

    void OnDisable()
    {
        if(wasOpen) CloseModal();
    }

    void CloseModal()
    {
        if(modal) { modal.gameObject.SetActive(false); Destroy(modal.gameObject); }
        modal=null;
    }

    RectTransform Window(string title,float width,float height)
    {
        CloseModal();
        modal=Panel(stage,"Shade",0,0,6000,5000,new Color32(3,12,24,208));
        modal.GetComponent<Image>().raycastTarget=true;
        var r=Panel(modal,title,0,0,width,height,Navy);
        Panel(r,"Edge",0,height/2,width,4,Gold);
        Write(r,title,36-width/2,height/2-54,width-245,35,Gold,true);
        ButtonAt(r,"Back",width/2-103,height/2-54,146,54,CloseModal);
        return r;
    }

    void Refresh()
    {
        CloseModal();
        if(board) {board.gameObject.SetActive(false);Destroy(board.gameObject);}
        board=ChartUI.Rect(stage,"Port overview",0,0,1920,1080);
        if(!ship || !port.ShipsInEurope.Contains(ship))
            ship=port.ShipsInEurope.Count>0?port.ShipsInEurope[0]:null;
        var top=Panel(board,"Port authority",0,489,1920,102,Navy);
        Panel(top,"Rail",0,-50,1920,3,Gold);
        Icon(top,player.ShieldIcon,-888,0,74);
        Write(top,"European Harbor",-824,8,475,38,Ivory,true);
        Write(top,player.Nation+"    /    "+game.Year+"    /    Turn "+game.GameTurn,-822,-27,475,20,Gold);
        Write(top,"TREASURY",-186,17,305,18,Gold);
        Write(top,player.Money.ToString("N0")+" gold",-186,-15,321,30,Ivory,true);
        ButtonAt(top,"Buy Ship",263,0,218,62,()=>Shop(true),true);
        ButtonAt(top,"Hire Crew",517,0,236,62,()=>Shop(false));
        ButtonAt(top,"Map   [E]",791,0,250,62,()=>ui.ToggleEuropePanel(false));
        Panel(board,"Quayside",0,-240,1920,600,Navy);
        Panel(board,"Rule",0,60,1920,3,Gold);
        string tip=ship?"Select goods below to trade. Choose crew before setting sail.":
            port.ShipsToEurope.Count>0?"Your ship is on its way. End turns on the map until it arrives.":
            "Buy goods instantly below. New ships appear on the map.";
        var strip=Panel(board,"Harbormaster",0,101,1860,64,Navy);
        Write(strip,"PORT GUIDE",-901,0,205,21,Gold,true);
        Write(strip,notice??tip,-676,0,1560,25,Ivory);
        Routes();
        Dock();
        Crew();
        Market();
    }

    RectTransform Card(string title,float x,float w)
    {
        var r=Panel(board,title,x,-91,w,264,Slate);
        Write(r,title,22-w/2,96,w-44,26,Gold,true);
        Panel(r,"Divider",0,66,w-42,1,new Color32(90,115,122,255));
        return r;
    }

    void Routes()
    {
        var r=Card("At sea",-670,520);
        var list=new List<string>();
        foreach(var a in port.ShipsToEurope) list.Add(a.Ship.UnitName+" to Europe   /   "+a.TurnLeft+" turns");
        foreach(var a in port.ShipsFromEurope) list.Add(a.Ship.UnitName+" to New World   /   "+a.TurnLeft+" turns");
        if(list.Count==0)
        {
            Write(r,"No ships in transit",-237,16,465,27,Ivory);
            Write(r,"Each crossing takes 3 turns.",-237,-43,464,22,Muted);
            return;
        }
        if(route>=list.Count) route=0;
        for(int i=0;i<3 && route+i<list.Count;i++) Write(r,list[route+i],-237,38-i*44,475,22,Ivory);
        if(list.Count>3) ButtonAt(r,"More voyages",0,-96,410,43,()=>{route=(route+3)%list.Count;Refresh();});
    }

    int Free => ship ? ship.CargoHoldNum-ship.CargoList.Count-ship.Passengers.Count : 0;
    int Ready => port.LandUnitsInEurope.FindAll(u=>u && u.UnitStatus==UnitStatus.ToBoard).Count;

    void Dock()
    {
        var r=Card("Docked   /   "+port.ShipsInEurope.Count,0,780);
        if(!ship)
        {
            if(port.ShipsToEurope.Count>0 || port.ShipsFromEurope.Count>0)
            {
                bool inbound=port.ShipsToEurope.Count>0;
                var trips=inbound?port.ShipsToEurope:port.ShipsFromEurope;
                var next=trips[0];
                foreach(var trip in trips) if(trip.TurnLeft<next.TurnLeft) next=trip;
                Write(r,game.ShipName(next.Ship)+(inbound?" to Europe":" to map"),-365,27,440,25,Ivory,true);
                Write(r,next.TurnLeft+(next.TurnLeft==1?" turn left":" turns left"),-365,-16,435,25,Teal);
                ButtonAt(r,"Set Sail",236,9,250,65,()=>{}).interactable=false;
                Write(r,inbound?"End turns on the map. Set Sail unlocks at arrival.":"End turns on the map. Your ship returns automatically.",-365,-83,731,23,Gold);
                return;
            }
            Write(r,"No ship at the dock",-365,10,720,28,Ivory);
            Write(r,"New ships launch on the map. Press E to see them.",-365,-47,720,23,Muted);
            return;
        }
        if(port.ShipsInEurope.Count>1)
            ButtonAt(r,"Next ship",272,98,182,48,()=>{
                ship=port.ShipsInEurope[(port.ShipsInEurope.IndexOf(ship)+1)%port.ShipsInEurope.Count];
                notice=marketIntroduced ? null : "Pick an item below. Buy to Bag delivers instantly. To sell, use the button beside your bag or town.";
        marketIntroduced=true;Refresh();});
        Icon(r,ship.UnitSprite.sprite,-315,7,96);
        Write(r,game.ShipName(ship),-250,28,345,29,Ivory,true);
        Write(r,Free+" free holds   /   "+ship.CargoHoldNum+" total",-250,-12,359,21,Muted);
        ButtonAt(r,"Set Sail",236,9,250,65,Departure,true);
        if(ship.CargoList.Count==0) Write(r,"Empty cargo   /   Select goods to buy.",-362,-82,726,22,Teal);
        for(int i=0;i<ship.CargoList.Count;i++)
        {
            var item=ship.CargoList[i];
            int id=item.ProductID;
            float x=-309+i*119;
            var b=ButtonAt(r,"",x,-81,113,70,()=>Trade(id));
            Icon(b.transform,game.ProductData[id].icons[0],-24,0,49);
            Write(b.transform,item.Quantity.ToString(),3,0,51,22,Ivory);
        }
    }

    void Crew()
    {
        var r=Card("Waiting crew   /   "+port.LandUnitsInEurope.Count,670,520);
        var people=port.LandUnitsInEurope;
        if(people.Count==0)
        {
            Write(r,"No one waiting",-238,16,470,26,Ivory);
            Write(r,"New hires join you on the map.",-238,-43,470,22,Muted);
            return;
        }
        person=Mathf.Clamp(person,0,people.Count-1);
        var u=people[person];
        Icon(r,u.UnitSprite.sprite,-194,7,90);
        Write(r,u.UnitName,-129,27,354,26,Ivory,true);
        Write(r,Ready+" selected for the next ship",-129,-11,358,20,Teal);
        bool ready=u.UnitStatus==UnitStatus.ToBoard;
        ButtonAt(r,ready?"Deselect":"Board next",-103,-78,246,57,()=>{
            u.UnitStatus=ready?UnitStatus.None:UnitStatus.ToBoard;
            notice=marketIntroduced ? null : "Pick an item below. Buy to Bag delivers instantly. To sell, use the button beside your bag or town.";
        marketIntroduced=true;Refresh();});
        ButtonAt(r,"Next  "+(person+1)+"/"+people.Count,132,-78,192,57,()=>{
            person=(person+1)%people.Count; Refresh();}).interactable=people.Count>1;
    }

    void Departure()
    {
        var r=Window("Sail to the New World",930,410);
        Write(r,ship.UnitName+"   /   3 turns at sea",-421,50,835,28,Ivory,true);
        Write(r,Ready+" crew selected   /   "+Free+" spaces available",-421,-8,834,25,Muted);
        bool enough=Ready<=Free;
        Write(r,enough?"Cargo and selected crew will travel together.":"Deselect crew or sell cargo to make room.",-421,-57,840,23,Gold);
        ButtonAt(r,"Confirm departure",0,-135,510,67,()=>{
            if(!ship || !port.ShipsInEurope.Contains(ship) || Ready>Free) return;
            port.CheckIfPassengerInEuropeReadyToBoardShip(ship);
            port.AllowToGoToNewWorld(ship);
            notice="Ship departed. Return to the map and end 3 turns.";
            ship=null;Refresh();
        },true).interactable=enough;
    }

    void Market()
    {
        Write(board,"Goods market",-923,-269,353,31,Gold,true);
        Write(board,"Choose goods below   /   Buy to Bag or sell directly from a town   /   G on the map opens your bag",-536,-269,1410,23,Muted);
        for(int i=0;i<16;i++)
        {
            int id=i;
            var data=game.ProductData[id];
            var stock=port.EuropeStocks[id];
            var b=ButtonAt(board,"",-815.5f+(i%8)*233,-360-(i/8)*112,224,103,()=>Trade(id));
            Icon(b.transform,data.icons[0],-72,0,65);
            Write(b.transform,data.productName,-31,29,137,21,Ivory,true);
            Write(b.transform,"Buy   "+stock.AskPrice,-31,-1,135,20,Gold);
            Write(b.transform,"Sell    "+stock.BidPrice,-31,-28,135,20,Teal);
        }
    }

    void Shop(bool ships,int destination=-1)
    {
        var r=Window(ships?"Buy a ship":"Hire crew",1090,900);
        var ids=ships?new[]{0,1,2,3,4}:new[]{1,2,6,7,8,9,10};
        Town town=null;
        NavalUnit target=null;
        string dest="";
        bool available=ships;
        if(!ships)
        {
            var choices=new List<(Town town,NavalUnit ship,int free)>();
            foreach(var t in player.Towns)
                if(t && t.Faction==player && t.CurHex!=null) choices.Add((t,null,1));
            foreach(var u in player.Units)
                if(u is NavalUnit s && game.OnMap(s))
                    choices.Add((null,s,s.CargoHoldNum-s.Passengers.Count-s.CargoList.Count));
            int count=choices.Count;
            if(count>0)
            {
                if(destination<0)
                {
                    var current=game.CurUnit;
                    destination=choices.FindIndex(c=>c.free>0 && current &&
                        (c.ship ? c.ship==current : c.town.CurHex==current.CurHex));
                    if(destination<0) destination=choices.FindIndex(c=>c.town && c.town==game.CurTown);
                    if(destination<0) destination=choices.FindIndex(c=>c.free>0);
                }
                destination=Mathf.Clamp(destination,0,count-1);
                var choice=choices[destination];
                town=choice.town;
                target=choice.ship;
                dest=town?town.DisplayName:game.ShipName(target);
                available=choice.free>0;
                string room=town?"":available?"   /   "+choice.free+" free":"   /   FULL";
                ChartUI.Label(r,"Send to   "+dest+room+"     ("+(destination+1)+"/"+count+")",0,307,650,27,available?Teal:Gold);
                ButtonAt(r,"< Prev",-427,307,154,54,()=>Shop(false,(destination+count-1)%count)).interactable=count>1;
                ButtonAt(r,"Next >",427,307,154,54,()=>Shop(false,(destination+1)%count)).interactable=count>1;
            }
            else ChartUI.Label(r,"Found a town or launch a ship to hire crew.",0,307,960,27,Gold);
        }
        Write(r,player.Money.ToString("N0")+" gold",110,396,230,24,Gold,true);
        if(ships) Write(r,"Launch immediately on the map",-503,304,990,23,Teal);
        for(int row=0;row<ids.Length;row++)
        {
            int id=ids[row];
            var vessel=ships?game.NavalUnitData[id]:null;
            var worker=ships?null:game.LandUnitData[id];
            int price=ships?vessel.price:worker.price;
            string name=ships?vessel.unitName:worker.unitName;
            var line=Panel(r,name,0,225-row*93,1010,85,Slate);
            Icon(line,ships?vessel.shipIcon:worker.unitIcon,-453,0,76);
            Write(line,name,-390,0,336,26,Ivory,true);
            Write(line,ships?vessel.cargoHoldNum+" holds":worker.movePointMax+" moves",-42,0,176,21,Muted);
            bool can=available && player.Money>=price;
            ButtonAt(line,(ships?"Buy  ":"Hire  ")+price+" gold",322,0,323,62,()=>{
                if(player.Money<price) return;
                if(ships){
                    var launched=game.BuyShipOnMap(id);
                    if(launched){ui.ToggleEuropePanel(false);return;}
                    notice="Launch unavailable. No gold spent.";
                    Refresh();return;
                }
                else if(!game.HireNow(id,town,target)){Shop(false);return;}
                notice=name+" joined at "+dest+". Press E to return to the map.";
                Refresh();
            },true).interactable=can;
        }
    }

    void Trade(int id)
    {
        var data=game.ProductData[id];
        var stock=port.EuropeStocks[id];
        var r=Window(data.productName,1140,970);
        var towns=player.Towns.FindAll(t=>t && t.Faction==player);
        int bag=game.PersonalStock[id],total=bag,largest=bag,aboard=0;
        foreach(var town in towns)
        {
            total+=town.Warehouse[id];
            largest=Mathf.Max(largest,town.Warehouse[id]);
        }
        if(ship) foreach(var item in ship.CargoList) if(item.ProductID==id) aboard+=item.Quantity;
        var partial=ship?ship.CargoList.Find(c=>c.ProductID==id && c.Quantity<100):null;
        int room=partial!=null?100-partial.Quantity:(Free>0?100:0);
        int maxBuy=Mathf.Min(100,Mathf.Min(stock.Quantity,player.Money/Mathf.Max(1,stock.AskPrice)));
        int limit=Mathf.Clamp(Mathf.Max(largest,aboard,maxBuy),1,100);
        Icon(r,data.icons[0],-479,331,96);
        Write(r,$"Market stock  {stock.Quantity}     /     Your gold  {player.Money:N0}",-399,358,896,25,Ivory,true);
        Write(r,$"Per unit     Buy  {stock.AskPrice} gold     /     Sell  {stock.BidPrice} gold",-399,312,896,23,Gold);
        Panel(r,"Divider",0,272,1060,2,Slate);
        Write(r,"QUANTITY",-526,221,165,21,Gold,true);
        var amount=ChartUI.Label(r,"1",-159,221,78,33,Ivory);
        var instant=ButtonAt(r,"Buy to Bag",322,221,412,64,()=>TradeStock(null,id,quantity,true),true);
        var hint=ChartUI.Label(r,"",0,161,1060,22,Muted);
        var rows=new List<System.Action>();
        Button minusTen=null,minus=null,plus=null,plusTen=null;
        minusTen=ButtonAt(r,"-10",-310,221,94,54,()=>Change(quantity-10));
        minus=ButtonAt(r,"-1",-216,221,72,54,()=>Change(quantity-1));
        plus=ButtonAt(r,"+1",-102,221,72,54,()=>Change(quantity+1));
        plusTen=ButtonAt(r,"+10",-8,221,94,54,()=>Change(quantity+10));
        Write(r,$"BAG + TOWNS     {total:N0} units",-525,100,455,23,Gold,true);
        Write(r,"Sell from one location at a time.",-28,100,555,22,Muted);
        const int perPage=4;
        int page=0;
        int pages=Mathf.Max(1,(towns.Count+perPage-1)/perPage);

        void AddRow(int row)
        {
            var line=Panel(r,"Storage",0,44-row*65,1060,60,row==0?Slate:new Color32(16,40,56,255));
            var location=Write(line,"",-510,0,249,23,row==0?Gold:Ivory,true);
            var balance=Write(line,"",-250,0,318,22,Teal);
            Town town=null;
            var sell=ButtonAt(line,"Sell",303,0,430,52,()=>TradeStock(town,id,quantity,false));
            rows.Add(()=>{
                int i=page*perPage+row-1;
                bool shown=row==0 || i<towns.Count;
                line.gameObject.SetActive(shown);
                if(!shown)return;
                town=row==0?null:towns[i];
                string name=town?town.DisplayName:"Bag";
                int held=town?town.Warehouse[id]:bag;
                location.text=name;
                balance.text=held+" units"+(held>=quantity?"   /   "+(held-quantity)+" left after sale":"");
                sell.interactable=held>=quantity && stock.BidPrice>0;
                sell.GetComponentInChildren<TMP_Text>().text=held==0?"Empty":held<quantity?"Reduce quantity to "+held+" or less":
                    stock.BidPrice<=0?"No buyers":$"Sell from {name}   +{quantity*stock.BidPrice} gold";
            });
        }
        for(int i=0;i<=Mathf.Min(perPage,towns.Count);i++) AddRow(i);
        if(towns.Count==0) ChartUI.Label(r,"Found a town to sell its harvest here.",0,-50,1010,24,Muted);
        if(pages>1)
        {
            var counter=ChartUI.Label(r,"",0,-278,360,22,Ivory);
            var prev=ButtonAt(r,"< Previous",-371,-278,291,46,()=>{page--;Change(quantity);});
            var next=ButtonAt(r,"More towns >",371,-278,291,46,()=>{page++;Change(quantity);});
            rows.Add(()=>{counter.text=$"Towns   {page+1} / {pages}";prev.interactable=page>0;next.interactable=page+1<pages;});
        }
        Panel(r,"Divider",0,-319,1060,2,Slate);
        if(ship)
        {
            var cargo=ChartUI.Label(r,"",0,-356,1050,22,Gold);
            var buyShip=ButtonAt(r,"Buy to ship",-264,-423,494,60,()=>Execute(id,quantity,true));
            var sellShip=ButtonAt(r,"Sell from ship",264,-423,494,60,()=>Execute(id,quantity,false));
            rows.Add(()=>{
                cargo.text=$"Separate cargo   /   {game.ShipName(ship)}   /   {aboard} aboard   /   Room for {room} this trade";
                buyShip.interactable=quantity<=maxBuy && quantity<=room;
                sellShip.interactable=quantity<=aboard && stock.BidPrice>0;
                buyShip.GetComponentInChildren<TMP_Text>().text=$"Buy to ship   -{quantity*stock.AskPrice} gold";
                sellShip.GetComponentInChildren<TMP_Text>().text=$"Sell from ship   +{quantity*stock.BidPrice} gold";
            });
        }
        else
        {
            ChartUI.Label(r,"No ship needed for bag or town trades.",0,-367,1050,25,Gold);
            ChartUI.Label(r,"On the map, press G to move goods between your bag and towns.",0,-421,1050,23,Ivory);
        }
        void Change(int n)
        {
            quantity=Mathf.Clamp(n,1,limit);
            amount.text=quantity.ToString();
            minus.interactable=minusTen.interactable=quantity>1;
            plus.interactable=plusTen.interactable=quantity<limit;
            instant.interactable=quantity<=maxBuy;
            instant.GetComponentInChildren<TMP_Text>().text=$"Buy to Bag   -{quantity*stock.AskPrice} gold";
            hint.text=quantity>stock.Quantity?"Market stock is too low to buy this amount.":quantity>maxBuy?"Not enough gold to buy this amount.":
                $"Delivered instantly to your bag.   {bag} now   /   {bag+quantity} after buying.   Press G on the map to view.";
            foreach(var update in rows) update();
        }
        Change(1);
    }

    void TradeStock(Town town,int id,int count,bool buy)
    {
        if(!ReferenceEquals(town,null) && (!town || town.Faction!=player || !player.Towns.Contains(town) || buy)) return;
        var inventory=town?town.Warehouse:game.PersonalStock;
        var stock=port.EuropeStocks[id];
        if(count<1 || count>100) return;
        int gold=count*(buy?stock.AskPrice:stock.BidPrice);
        if(buy ? stock.Quantity<count || gold>player.Money || gold<0 : inventory[id]<count || gold<=0) return;
        inventory[id]+=buy?count:-count;
        player.Money+=buy?-gold:gold;
        stock.Quantity+=buy?-count:count;
        port.UpdateEuropePrice(id);
        string place=town?town.DisplayName:"Bag";
        notice=(buy?"Bought ":"Sold ")+count+" "+game.ProductData[id].productName+(buy?" into ":" from ")+place+"   /   "+(buy?"-":"+")+gold+" gold   /   "+place+" now holds "+inventory[id]+".";
        Refresh();
    }

    void Execute(int id,int count,bool buy)
    {
        if(!ship || !port.ShipsInEurope.Contains(ship) || count<1 || count>100) return;
        var stock=port.EuropeStocks[id];
        int cost=count*(buy?stock.AskPrice:stock.BidPrice);
        var cargo=ship.CargoList;
        if(buy)
        {
            var slot=cargo.Find(c=>c.ProductID==id && c.Quantity<100);
            if(cost>player.Money || count>stock.Quantity || (slot==null?Free<1:slot.Quantity+count>100)) return;
            if(slot==null) cargo.Add(new Cargo(id,count));
            else slot.Quantity+=count;
        }
        else
        {
            int total=0;
            foreach(var c in cargo) if(c.ProductID==id) total+=c.Quantity;
            if(total<count) return;
            int left=count;
            for(int i=cargo.Count-1;i>=0 && left>0;i--)
            {
                if(cargo[i].ProductID!=id) continue;
                int take=Mathf.Min(cargo[i].Quantity,left);
                cargo[i].Quantity-=take;
                left-=take;
                if(cargo[i].Quantity==0) cargo.RemoveAt(i);
            }
        }
        player.Money+=buy?-cost:cost;
        stock.Quantity+=buy?-count:count;
        port.UpdateEuropePrice(id);
        notice=(buy?"Bought ":"Sold ")+count+" "+game.ProductData[id].productName+(buy?" to ":" from ")+game.ShipName(ship)+"   /   "+(buy?"-":"+")+cost+" gold.";
        Refresh();
    }
}


