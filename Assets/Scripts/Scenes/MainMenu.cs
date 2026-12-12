using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ChartUI
{
    public static readonly Color Navy = new Color32(10,30,45,246);
    public static readonly Color Gold = new Color32(241,198,120,255);
    public static readonly Color Ivory = new Color32(255,241,207,255);
    public static readonly Color Ink = new Color32(51,33,18,255);

    public static RectTransform Rect(Transform p,string name,float x,float y,float w,float h)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(p,false);
        r.anchoredPosition=new Vector2(x,y);
        r.sizeDelta=new Vector2(w,h);
        return r;
    }

    public static RectTransform Panel(Transform p,string id,float x,float y,float w,float h,Color tint)
    {
        var r=Rect(p,id,x,y,w,h);
        var image=r.gameObject.AddComponent<Image>();
        image.color=tint;
        image.raycastTarget=false;
        return r;
    }

    public static TMP_Text Label(Transform p,string value,float x,float y,float w,float size,Color tint)
    {
        var t=Rect(p,value,x,y,w,size*1.5f).gameObject.AddComponent<TextMeshProUGUI>();
        t.text=value;
        t.fontSize=t.fontSizeMax=size;
        t.fontSizeMin=14;
        t.enableAutoSizing=true;
        t.textWrappingMode=TextWrappingModes.NoWrap;
        t.alignment=TextAlignmentOptions.Center;
        t.color=tint;
        t.raycastTarget=false;
        return t;
    }

    public static Button Action(Transform p,string text,float x,float y,float w,UnityAction callback,bool primary=false)
    {
        var r=Panel(p,text,x,y,w,76,Color.white);
        var b=r.gameObject.AddComponent<Button>();
        b.targetGraphic=r.GetComponent<Image>();
        b.targetGraphic.raycastTarget=true;
        var c=b.colors;
        c.normalColor=primary?Gold:new Color32(29,57,72,255);
        c.highlightedColor=c.selectedColor=primary?Ivory:new Color32(47,92,103,255);
        c.pressedColor=new Color32(166,128,79,255);
        b.colors=c;
        var ink=primary?Ink:Ivory;
        Label(r,text,0,0,w-46,28,ink).fontStyle=FontStyles.Bold;
        if(primary) foreach(int side in new[]{-1,1})
            Panel(r,"Diamond",side*(w/2-25),0,10,10,Ink).localRotation=Quaternion.Euler(0,0,45);
        b.onClick.AddListener(callback);
        return b;
    }

    public static void Rule(Transform p,float y,float width)
    {
        foreach(int side in new[]{-1,1})
            Panel(p,"Rule",side*(width/4+8),y,width/2-16,2,Gold);
        Panel(p,"Inlay",0,y,12,12,Gold).localRotation=Quaternion.Euler(0,0,45);
    }

    public static RectTransform Guide(Transform parent,UnityAction back)
    {
        var page=Panel(parent,"Captain's guide",0,0,1920,1080,new Color32(4,15,24,205));
        page.GetComponent<Image>().raycastTarget=true;
        Panel(page,"Gold edge",0,0,1446,882,Gold);
        Panel(page,"Paper",0,0,1440,876,Navy);
        Label(page,"Captain's Guide",0,366,900,52,Ivory).fontStyle=FontStyles.Bold;
        Rule(page,311,1300);
        void Section(float x,float y,string heading,params string[] lines)
        {
            Label(page,heading,x,y,608,30,Gold).alignment=TextAlignmentOptions.MidlineLeft;
            for(int i=0;i<lines.Length;i++)
                Label(page,lines[i],x,y-49-i*40,608,24,Ivory).alignment=TextAlignmentOptions.MidlineLeft;
        }
        Section(-334,256,"01   /   Reach the coast",
            "Right-click a nearby sea tile to sail west.",
            "Tab selects the next unit. Choose a pioneer.",
            "Right-click nearby land to go ashore.",
            "Drag with the middle button. Scroll to zoom.",
            "Backspace ends your turn. Esc pauses the map.");
        Section(-334,-20,"02   /   Found a town",
            "Press P to clear forest, then end the turn.",
            "On clear land press B, then end the turn.",
            "Each job costs a pioneer 20 tools.",
            "Click a town to assign workers to food.",
            "H shows or hides your voyage log.");
        Section(334,256,"03   /   Market and crew",
            "E opens the market. Buy to bag is instant.",
            "Sell from > switches between bag and towns.",
            "Buy Ship launches a ship on the map.",
            "Hire Crew: use Prev / Next to pick a destination.",
            "A full ship cannot receive new recruits.");
        Section(334,-20,"04   /   Inventory and victory",
            "G opens inventory. Select an item and amount.",
            "Deposit to a town or Withdraw to your bag.",
            "Transfer moves goods between two towns.",
            "Win with 30 food in towns. Bag food is excluded.",
            "Lose all towns and units and the voyage ends.");
        Action(page,"Back",0,-351,366,back,true);
        return page;
    }
}

public class MainMenu : MonoBehaviour
{
    [SerializeField] string nextScene;
    RectTransform stage, home, guide, options, current;

    RectTransform Page(string caption)
    {
        var r=ChartUI.Panel(stage,caption,470,-135,506,586,ChartUI.Gold);
        ChartUI.Panel(r,"Enamel",0,0,500,580,ChartUI.Navy);
        ChartUI.Label(r,caption,0,221,445,24,ChartUI.Gold).characterSpacing=9;
        ChartUI.Rule(r,178,410);
        r.gameObject.SetActive(false);
        return r;
    }

    void Show(RectTransform page)
    {
        if(current) current.gameObject.SetActive(false);
        current=page;
        page.gameObject.SetActive(true);
    }

    void Start()
    {
        foreach(Transform child in transform) child.gameObject.SetActive(false);
        stage=ChartUI.Rect(transform,"New World",0,0,1920,1080);
        var title=ChartUI.Label(stage,"NEW WORLD",0,378,1200,116,ChartUI.Ivory);
        ChartUI.Rule(stage,285,675);
        var shade=title.gameObject.AddComponent<UnityEngine.UI.Shadow>();
        shade.effectDistance=new Vector2(2,-4);
        shade.effectColor=new Color32(3,14,30,175);
        backdrop=GameObject.Find("Background")?.GetComponent<SpriteRenderer>();
        title.fontStyle=FontStyles.Bold;
        title.characterSpacing=7;
        home=Page("AGE OF DISCOVERY");
        ChartUI.Action(home,"New Game",0,98,406,LoadNextScene,true);
        ChartUI.Action(home,"How to Play",0,3,406,()=>Show(guide));
        ChartUI.Action(home,"Options",0,-92,406,()=>Show(options));
        ChartUI.Action(home,"Exit",0,-203,406,Exit);
        guide=ChartUI.Guide(stage,()=>Show(home));
        guide.gameObject.SetActive(false);
        options=Page("OPTIONS");
        ChartUI.Label(options,"Game volume",0,114,435,29,ChartUI.Ivory);
        var volume=ChartUI.Label(options,"",0,35,160,34,ChartUI.Gold);
        void Adjust(int steps)
        {
            AudioListener.volume=Mathf.Clamp01(AudioListener.volume+steps*.1f);
            volume.text=Mathf.RoundToInt(AudioListener.volume*100)+"%";
        }
        Adjust(0);
        ChartUI.Action(options,"-",-145,35,92,()=>Adjust(-1));
        ChartUI.Action(options,"+",145,35,92,()=>Adjust(1));
        ChartUI.Label(options,"Applies to this session",0,-65,445,23,ChartUI.Ivory);
        ChartUI.Action(options,"Back",0,-208,406,()=>Show(home),true);
        Show(home);
        Update();
    }

    SpriteRenderer backdrop;
    void Update()
    {
        var size=((RectTransform)transform).rect.size;
        if(backdrop && backdrop.sprite && Camera.main)
        {
            var camera=Camera.main;
            var bounds=backdrop.sprite.bounds.size;
            float scale=2f*camera.orthographicSize*Mathf.Max(camera.aspect/bounds.x,1f/bounds.y);
            backdrop.transform.localScale=new Vector3(scale,scale,1);
        }
        stage.localScale=Vector3.one*Mathf.Min(size.x/1920,size.y/1080);
        if(Keyboard.current?.escapeKey.wasPressedThisFrame==true && current!=home) Show(home);
    }

    public void LoadNextScene() => SceneManager.LoadScene(nextScene);
    void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
#else
        Application.Quit();
#endif
    }
}

