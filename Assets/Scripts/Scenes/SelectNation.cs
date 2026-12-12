using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectNation : MonoBehaviour
{
    [SerializeField]
    private Sprite[] leaderSprites;

    [SerializeField]
    private Image leaderImage;

    [SerializeField]
    private string nextScene = "Map01";

    [SerializeField]
    private int index = 0;

    [SerializeField]
    private GameObject blackPanel;

    [SerializeField]
    private GameObject[] panels;

    private CanvasGroup intro;
    private bool loading;
    private int chapter;
    private float elapsed;
    private float fade;
    private bool changing;
    private RawImage art;
    private Image curtain;
    private Texture2D paper;
    private TMPro.TMP_Text heading, body, marker, actionText;
    private string[] passages;
    private readonly string[] paintings = { "RoyalDecree", "Harbor", "DawnVoyage", "LandAhead" };
    private readonly string[] titles = { "The Royal Decree", "The Preparation", "The Voyage", "Land Ahead!" };
    private readonly string[] nations = { "England", "France", "Spain", "the Netherlands", "Portugal" };

    readonly Sprite[] faces = new Sprite[5];
    void Start()
    {
        // Centre and size in the original 768 x 1024 paintings, measured from the top.
        Vector3[] crops = {new(395,150,166),new(373,209,222),new(372,163,178),
            new(364,181,211),new(404,182,219)};
        foreach(var card in GetComponentsInChildren<RectTransform>(true))
        {
            if(!card.name.StartsWith("NationCard")) continue;
            var title=card.Find("NationText (TMP)")?.GetComponent<TMPro.TMP_Text>();
            var icon=card.Find("LeaderImage")?.GetComponent<Image>();
            if(!title || !icon) continue;
            int i=System.Array.FindIndex(nations,n=>n.EndsWith(title.text.Trim(),System.StringComparison.OrdinalIgnoreCase));
            if(title.text.Trim()=="Netherland") i=3;
            if(i<0 || !leaderSprites[i]) continue;
            var t=leaderSprites[i].texture;
            var c=crops[i];
            float k=t.width/768f, side=c.z*k;
            faces[i]=Sprite.Create(t,new Rect(c.x*k-side/2,t.height-c.y*k-side/2,side,side),
                Vector2.one*.5f,100,0,SpriteMeshType.FullRect);
            icon.sprite=faces[i];
            icon.color=Color.white;
            icon.preserveAspect=true;
        }
        SelectEuropeNation(index);
    }

    void Update()
    {
        if (!intro || loading) return;
        var keys = UnityEngine.InputSystem.Keyboard.current;
        if (keys?.escapeKey.wasPressedThisFrame == true) { StartGame(); return; }
        float dt = Time.unscaledDeltaTime;
        intro.alpha = Mathf.MoveTowards(intro.alpha, 1, dt * 3);
        fade = Mathf.MoveTowards(fade, changing ? 1 : 0, dt * 3.5f);
        curtain.color = new Color(.015f, .04f, .065f, fade);
        if (changing && fade >= 1)
        {
            changing = false;
            ShowChapter(chapter + 1);
        }
        if (changing) return;
        elapsed += dt;
        float zoom = Mathf.SmoothStep(0, .045f, Mathf.Clamp01(elapsed / 13));
        art.rectTransform.localScale = Vector3.one * (1 + zoom);
        body.maxVisibleCharacters = Mathf.Min(body.text.Length, (int)(elapsed * 42));
        if (keys?.spaceKey.wasPressedThisFrame == true) Advance();
    }

    void Advance()
    {
        if (loading || changing || fade > 0) return;
        if (chapter == titles.Length - 1) StartGame();
        else changing = true;
    }

    void ShowChapter(int number)
    {
        chapter = number;
        elapsed = 0;
        var texture = Resources.Load<Texture2D>("VoyageArt/" + paintings[number]);
        if (!texture) texture = Resources.Load<Texture2D>("VoyageArt/DawnVoyage");
        art.texture = texture;
        art.GetComponent<AspectRatioFitter>().aspectRatio = (float)texture.width / texture.height;
        marker.text = $"CHAPTER  {number + 1}  /  4      •      {nations[index].ToUpperInvariant()}      •      1600";
        heading.text = titles[number];
        body.text = passages[number];
        body.maxVisibleCharacters = 0;
        actionText.text = number == 3 ? "Begin Voyage" : "Next";
    }

    public void SelectEuropeNation(int i)
    {
        if (intro || i < 0 || i >= nations.Length) return;
        index = i;
        Settings.playerNationId = index;
        if (leaderSprites[index]) leaderImage.sprite = leaderSprites[index];
    }

    public void StartGame()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadSceneAsync(nextScene);
    }

    private Texture2D MakePaper()
    {
        const int width = 512, height = 96;
        var texture = new Texture2D(width,height,TextureFormat.RGBA32,false);
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[width*height];
        var random = new System.Random(1600);
        for (int y=0; y<height; y++)
        for (int x=0; x<width; x++)
        {
            int d = Mathf.Min(Mathf.Min(x,width-1-x), Mathf.Min(y,height-1-y));
            float wear = .68f*Mathf.Exp(-d*.32f) + .3f*Mathf.PerlinNoise(.05f*x,.08f*y)
                + .13f*(float)random.NextDouble();
            pixels[y*width+x] = Color.Lerp(new Color32(255,239,200,255), new Color32(154,95,44,255), wear);
        }
        texture.SetPixels32(pixels);
        texture.Apply(false,true);
        return texture;
    }

    void OnDestroy() { if (paper) Destroy(paper); foreach(var face in faces) if(face) Destroy(face); }

    public void ShowKingsCommand()
    {
        if (intro || loading) return;
        passages = new[] {
            $"\"For the glory of {nations[index]}, I name you Viceroy of the New World.\nSail west, chart the coast and build a home for your people.\"",
            "By dusk, the last sacks of grain are aboard. A carpenter hands you a ring\nof iron keys. One day, he says, they will open the doors of a town.",
            "At dawn the lighthouse slips behind us. For weeks we sail by the stars,\nmarking each day with a fresh notch in the rail.",
            "\"Land ahead!\" Beyond the reef, a river runs into a sheltered bay.\nGuide your ship to shore, found a town and store 30 food."
        };
        var page = new GameObject("Voyage chronicle",typeof(RectTransform),typeof(Canvas),
            typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(CanvasGroup));
        var canvas = page.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = page.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        intro = page.GetComponent<CanvasGroup>();
        intro.alpha = 0;
        art = ChartUI.Rect(page.transform,"Painting",0,0,1920,1080).gameObject.AddComponent<RawImage>();
        art.gameObject.AddComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        var frame = ChartUI.Panel(page.transform,"Gilt frame",0,0,1776,276,ChartUI.Gold);
        frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(.5f,0);
        frame.anchoredPosition = new Vector2(0,32);
        ChartUI.Panel(frame,"Binding",0,0,1770,270,ChartUI.Navy);
        paper = MakePaper();
        var sheet = ChartUI.Rect(frame,"Parchment",-195,0,1360,250).gameObject.AddComponent<RawImage>();
        sheet.texture = paper;
        marker = ChartUI.Label(sheet.transform,"Chapter",0,84,1266,22,new Color32(112,57,30,255));
        marker.characterSpacing = 4;
        heading = ChartUI.Label(sheet.transform,"Title",0,28,1266,50,ChartUI.Ink);
        heading.fontStyle = TMPro.FontStyles.Bold;
        body = ChartUI.Label(sheet.transform,"Narration",0,-56,1266,32,ChartUI.Ink);
        body.rectTransform.sizeDelta = new Vector2(1266,100);
        marker.alignment = heading.alignment = body.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
        var next = ChartUI.Action(frame,"Next",684,55,320,Advance,true);
        actionText = next.GetComponentInChildren<TMPro.TMP_Text>();
        ChartUI.Action(frame,"Skip Intro",684,-43,320,StartGame);
        ChartUI.Label(frame,"SPACE  Next      ESC  Skip",684,-105,340,18,ChartUI.Gold);
        curtain = ChartUI.Panel(page.transform,"Fade",0,0,0,0,Color.clear).GetComponent<Image>();
        curtain.rectTransform.anchorMin = Vector2.zero;
        curtain.rectTransform.anchorMax = Vector2.one;
        curtain.rectTransform.offsetMin = curtain.rectTransform.offsetMax = Vector2.zero;
        var events = UnityEngine.EventSystems.EventSystem.current;
        if (events) events.SetSelectedGameObject(null);
        leaderImage.canvas.rootCanvas.enabled = false;
        ShowChapter(0);
    }

    public void ShowPrepareToLeave()
    {
        panels[0].SetActive(false);
        panels[1].SetActive(true);
    }

    public void ShowLeftThePort()
    {
        panels[1].SetActive(false);
        panels[2].SetActive(true);
    }
}
