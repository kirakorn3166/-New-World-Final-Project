using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{
    [SerializeField]
    private TMP_Text notiText;
    public TMP_Text NotiText { get { return notiText; } set { notiText = value; } }

    [SerializeField]
    private TMP_Text yesText;

    [SerializeField]
    private TMP_Text noText;

    [SerializeField]
    private Button btnYes;

    [SerializeField]
    private Button btnNo;

    [SerializeField]
    private Button btnOkay;

    [SerializeField]
    private TMP_Text okayText;

    [SerializeField]
    private Image charImage;

    [Header("Combat Dialog")]

    //Attacker
    [SerializeField]
    private Image attackerFactionImage;

    [SerializeField]
    private Image[] attackerImage;

    [SerializeField]
    private TMP_Text[] attackerNameText;

    [SerializeField]
    private TMP_Text[] attackerStrText;

    //Defender
    [SerializeField]
    private Image defenderFactionImage;

    [SerializeField]
    private Image[] defenderImage;

    [SerializeField]
    private TMP_Text[] defenderNameText;

    [SerializeField]
    private TMP_Text[] defenderStrText;

    private DialogManager dialogMgr;
    static void Place(Transform t,float x,float y,float w,float h)
    {
        var r=(RectTransform)t;
        r.localScale=Vector3.one;
        r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;
        r.anchoredPosition=new Vector2(x,y);
        r.sizeDelta=new Vector2(w,h);
    }

    static void StyleText(TMP_Text t,float size,Color color)
    {
        if(!t) return;
        t.font=TMPro.TMP_Settings.defaultFontAsset;
        t.color=color;
        t.fontStyle=FontStyles.Normal;
        t.enableAutoSizing=true;
        t.fontSize=t.fontSizeMax=size;
        t.fontSizeMin=16;
        t.alignment=TextAlignmentOptions.Center;
        t.textWrappingMode=TextWrappingModes.Normal;
        t.margin=Vector4.zero;
        t.raycastTarget=false;
    }

    static void Choice(Button b,float x,string label,bool primary)
    {
        if(!b) return;
        Place(b.transform,x,0,304,68);
        b.transition=Selectable.Transition.ColorTint;
        b.colors=ColorBlock.defaultColorBlock;
        b.image.sprite=null;
        b.image.color=primary?ChartUI.Gold:new Color32(42,77,93,255);
        var text=b.GetComponentInChildren<TMP_Text>(true);
        if(!text) return;
        Place(text.transform,0,0,288,60);
        StyleText(text,26,primary?ChartUI.Ink:ChartUI.Ivory);
        text.text=label;
    }

    public void Dress(int role,Texture2D sheet)
    {
        var bg=GetComponent<Image>();
        if(bg){bg.sprite=null;bg.color=ChartUI.Navy;}
        if(role==9)
        {
            foreach(var t in GetComponentsInChildren<TMP_Text>(true))
            {
                if(t.text=="Combat Analysis") t.text="Field report";
                StyleText(t,29,ChartUI.Ivory);
            }
            foreach(var im in GetComponentsInChildren<Image>(true))
                if(im.name.EndsWith("Panel") || im.name.StartsWith("UnitPanel"))
                {im.sprite=null;im.color=im==bg?ChartUI.Navy:new Color32(40,77,90,140);}
            return;
        }
        bool wait=role==1;
        Place(transform,0,0,wait?560:1100,wait?158:430);
        var panel=transform.Find("NotiPanel");
        if(!panel || !notiText) return;
        Place(panel,wait?0:165,wait?0:36,wait?540:700,wait?140:210);
        if(panel.TryGetComponent<Image>(out var backing)) backing.enabled=false;
        Place(notiText.transform,0,0,wait?520:680,wait?130:205);
        StyleText(notiText,wait?28:32,ChartUI.Ivory);
        if(wait) return;
        notiText.alignment=TextAlignmentOptions.MidlineLeft;
        if(charImage) charImage.gameObject.SetActive(false);
        string[] titles={"The Captain","","Field Command","The Envoy","The Scout","The Crown","The Builder","Market News","Port Chaplain"};
        int[] cells={0,8,1,7,2,3,4,5,6};
        ChartUI.Panel(transform,"Gold rail",0,213,1100,4,ChartUI.Gold);
        ChartUI.Label(transform,titles[role],165,161,680,35,ChartUI.Gold).alignment=TextAlignmentOptions.MidlineLeft;
        ChartUI.Panel(transform,"Portrait frame",-360,0,322,322,ChartUI.Gold);
        var face=ChartUI.Rect(transform,"Speaker",-360,0,314,314).gameObject.AddComponent<RawImage>();
        face.texture=sheet;
        face.raycastTarget=false;
        int n=cells[role];
        face.uvRect=new Rect(n%3/3f+.003f,(2-n/3)/3f+.003f,1f/3-.006f,1f/3-.006f);
        var answers=transform.Find("AnswerPanel");
        if(!answers) return;
        Place(answers,165,-135,680,78);
        if(answers.TryGetComponent<Image>(out var bar)) bar.enabled=false;
        if(answers.TryGetComponent<LayoutGroup>(out var layout)) layout.enabled=false;
        Choice(btnYes,-170,role==3?"Accept peace":"Yes",true);
        Choice(btnNo,170,role==3?"Refuse":"No",false);
        Choice(btnOkay,0,"Continue",true);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogMgr = DialogManager.instance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DialogGoToEuropeInit(DialogData data)
    {
        if (notiText != null)
            notiText.text = "The coast is behind us. Shall we set a course for Europe? The crossing takes three turns.";

        if (yesText != null)
            yesText.text = "Sail to Europe";

        if (noText != null)
            noText.text = "Stay here";
    }

    public void DialogCombatAnalysisInit(Unit attacker, Unit defender)
    {
        //Debug.Log(attackerFactionImage);
        attackerFactionImage.sprite = attacker.Faction.ShieldIcon;
        attackerImage[0].sprite = attacker.UnitSprite.sprite;
        attackerNameText[0].text = attacker.UnitName;
        attackerStrText[0].text = attacker.Strength.ToString();

        defenderFactionImage.sprite = defender.Faction.ShieldIcon;
        defenderImage[0].sprite = defender.UnitSprite.sprite;
        defenderNameText[0].text = defender.UnitName;
        defenderStrText[0].text = defender.Strength.ToString();
    }

    public void DialogCombatResultInit(Unit winner, Unit loser)
    {
        if (notiText != null)
            notiText.text =
                ($"<color=#F1C678>{winner.Faction.Nation} {winner.UnitName}</color> defeats " +
                $"<color=#F1C678>{loser.Faction.Nation} {loser.UnitName}</color> ");

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            // Replace the scene's persistent declaration callback as well.
            btnOkay.onClick = new Button.ButtonClickedEvent();
            btnOkay.onClick.AddListener(() => gameObject.SetActive(false));
        }
    }

    public void DialogFactionIntroInit(Faction faction)
    {
        var speaker=transform.Find("Speaker")?.GetComponent<RawImage>();
        if(speaker)
        {
            if(!faction.IsEuropean && faction.LeaderSprite)
            {
                speaker.texture=faction.LeaderSprite.texture;
                speaker.uvRect=new Rect(0,0,1,1);
            }
            else
            {
                speaker.texture=Resources.Load<Texture2D>("VoyageArt/Council");
                speaker.uvRect=faction.IsEuropean
                    ? new Rect(.3363f,.6696f,.3273f,.3273f) : new Rect(.3363f,.003f,.3273f,.3273f);
            }
        }
        if(notiText) notiText.text=$"I speak for <color=#F1C678>{faction.Nation}</color>. Our people share this coast. Will you agree to keep the peace?";

        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void ShowNotiText(string s)
    {
        notiText.text = s;

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(true);
    }

    public void ThisMeansWar(Faction faction)
    {
        if(notiText) notiText.text=$"Then there is no treaty. You are now at war with {faction.Nation}.";

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.AttackAfterDeclareWar());
        }
    }

    public void ToDeclareWarQuestion(Faction faction)
    {
        if (notiText != null)
        {
            notiText.text =
                ($"We have a truce with <color=#F1C678>{faction.Nation}</color>. " +
                $"Attacking will break it. Proceed?");
        }

        if (yesText != null)
            yesText.text = ($"Declare war");

        if (noText != null)
            noText.text = ($"Stand down");

        if (btnYes != null)
            btnYes.gameObject.SetActive(true);

        if (btnNo != null)
            btnNo.gameObject.SetActive(true);

        if (btnOkay != null)
            btnOkay.gameObject.SetActive(false);
    }

    public void YouHaveDeclaredWarByAttack(Faction faction)
    {
        if (notiText != null)
        {
            notiText.text =
                ($"The truce with {faction.Nation} has ended. Continue to launch the attack.");
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.onClick = new Button.ButtonClickedEvent();
            btnOkay.onClick.AddListener(DialogManager.instance.AttackAfterDeclareWar);
            btnOkay.gameObject.SetActive(true);
        }
    }

    public void PriceInEuropeChange(string productName, string newPrice)
    {
        if (notiText != null)
        {
            notiText.text = 
                $"<color=#F1C678>{productName}</color> now trades in Europe for <color=#F1C678>{newPrice}</color>.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleTradeDialog(false));
        }
    }

    public void NotifyAboutImmigrantsWaiting(string unitName)
    {
        if (notiText != null)
        {
            notiText.text =
                $"{unitName} is waiting at the harbor. Press E, choose Board next and send a ship.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleReligiousDialog(false));
        }
    }

    public void NotifyAboutMakingLandFall()
    {
        if (notiText != null)
        {
            notiText.text =
                $"Press <color=#F1C678>Tab</color> to select a passenger. Right-click a neighboring shore to disembark.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
        }
    }

    public void NotifyAboutBuildingSettlement()
    {
        if (notiText != null)
        {
            notiText.text =
                $"Choose open ground and press <color=#F1C678>B</color> to settle. In a forest, press <color=#F1C678>P</color> to clear it first.";
        }

        if (btnYes != null)
            btnYes.gameObject.SetActive(false);

        if (btnNo != null)
            btnNo.gameObject.SetActive(false);

        if (btnOkay != null)
        {
            btnOkay.gameObject.SetActive(true);
            btnOkay.onClick.RemoveAllListeners();
            btnOkay.onClick.AddListener(() => dialogMgr.ToggleColonyDialog(false));
        }
    }
}


