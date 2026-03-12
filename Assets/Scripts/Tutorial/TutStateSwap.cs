using UnityEngine;

public class TutStateSwap : TutStateBase
{
    //demo buttons can be swapped
    private int step = 1;
    private GameObject fireButton;
    private GameObject leftButton;
    private GameObject rightButton;
    private GameObject powerMeter;
    private Vector3 origScale; //the original scale of the button
    private Vector3 bigScale; //the bigger scale of the button while pulsing
    private int scaleDirection = 1; //0 not scaling, 1 = scaling up, -1 = scaling back down
    private const float scaleDuration = .1f;
    private float timer = 0;

    private TrophyController trophies;

    public override string Name { get; } = "Swap";
    public override void EnterState(Tutorial tutorial)
    {
        if (tutorial.Interface.Canvas.name == "CanvasPortrait" || tutorial.Interface.Canvas.name == "CanvasPortraitSquare")
        {
            fireButton = tutorial.Interface.Canvas.transform.Find("PanelBot/ButtonFire").gameObject;
            rightButton = tutorial.Interface.Canvas.transform.Find("PanelBot/ButtonRight").gameObject;
            leftButton = tutorial.Interface.Canvas.transform.Find("PanelBot/ButtonLeft").gameObject;
            if(tutorial.Interface.Canvas.name == "CanvasPortrait")
            {
                powerMeter = tutorial.Interface.Canvas.transform.Find("PanelTop/Slider").gameObject;
            }
            else
            {
                powerMeter = tutorial.Interface.Canvas.transform.Find("Slider").gameObject;
            }
        }
        else
        {
            fireButton = tutorial.Interface.Canvas.transform.Find("PanelRight/ButtonFire").gameObject;
            rightButton = tutorial.Interface.Canvas.transform.Find("PanelLeft/ButtonRight").gameObject;
            leftButton = tutorial.Interface.Canvas.transform.Find("PanelLeft/ButtonLeft").gameObject;
            powerMeter = tutorial.Interface.Canvas.transform.Find("PanelRight/Slider").gameObject;
        }
        origScale = fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale;
        bigScale = new Vector3(origScale.x * 1.1f, origScale.y * 1.1f, origScale.z * 1.1f);

        tutorial.ShowMessage("Great Job!\r\n\r\nThe fire button can be moved to the left and the arrows to the right.");

        trophies = new TrophyController(Resources.Load("trophies").ToString());
    }

    public override void UpdateState(Tutorial tutorial)
    {
        if(step == 2)
        { //pulse buttons
            if (scaleDirection == 1)
            {
                timer += Time.deltaTime;
                fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(origScale, bigScale, timer / scaleDuration);
                rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(origScale, bigScale, timer / scaleDuration);
                leftButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(origScale, bigScale, timer / scaleDuration);
                if (fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale == bigScale)
                {
                    scaleDirection = -1;
                    timer = 0;
                }
            }
            else if (scaleDirection == -1)
            {
                timer += Time.deltaTime;
                fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(bigScale, origScale, timer / scaleDuration);
                rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(bigScale, origScale, timer / scaleDuration);
                leftButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(bigScale, origScale, timer / scaleDuration);
                if (fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale == origScale)
                {
                    scaleDirection = 1;
                    timer = 0;
                }
            }
        }
        else if(step == 3)
        { //pulse power meter
            if(scaleDirection == 1)
            {
                timer += Time.deltaTime;
                powerMeter.GetComponent<RectTransform>().localScale = Vector3.Lerp(origScale, bigScale, timer / scaleDuration);
                if(powerMeter.GetComponent<RectTransform>().localScale == bigScale)
                {
                    scaleDirection = -1;
                    timer = 0;
                }
            }
            else if(scaleDirection == -1)
            {
                timer += Time.deltaTime;
                powerMeter.GetComponent<RectTransform>().localScale = Vector3.Lerp(bigScale, origScale, timer / scaleDuration);
                if (powerMeter.GetComponent<RectTransform>().localScale == origScale)
                {
                    scaleDirection = 1;
                    timer = 0;
                }
            }
        }
    }

    public override void NextStep(Tutorial tutorial)
    {
        step++;
        switch (step)
        {
            case 2:
                if(PlayerPrefs.HasKey("fireButtonRight")  && PlayerPrefs.GetInt("fireButtonRight") == 0) 
                {
                    PlayerPrefs.SetInt("fireButtonRight", 1);
                }
                else
                {
                    PlayerPrefs.SetInt("fireButtonRight", 0);
                }
                tutorial.Interface.SwapFireButtonLocation();
                tutorial.ShowMessage("This can be done from the home screen or any time during the game");
                break;
            case 3:
                fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = origScale;
                rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = origScale;
                leftButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = origScale;
                if (PlayerPrefs.HasKey("fireButtonRight") && PlayerPrefs.GetInt("fireButtonRight") == 0)
                {
                    PlayerPrefs.SetInt("fireButtonRight", 1);
                }
                else
                {
                    PlayerPrefs.SetInt("fireButtonRight", 0);
                }
                tutorial.Interface.SwapFireButtonLocation();
                scaleDirection = 1;
                timer = 0;
                powerMeter.GetComponent<UnityEngine.UI.Slider>().value = 50;
                tutorial.ShowMessage("Make sure you eliminate all the enemies before your power runs out!");
                break;
            case 4:
                tutorial.ShowMessage("That concludes the tutorial.\r\n\r\nGood luck!");
                break;
            case 5:
                if(PlayerPrefs.HasKey("tutorialCompleted") && PlayerPrefs.GetInt("tutorialAttempted") == 1)
                {
                    trophies.Award(33);
                    PlayerPrefs.SetInt("tutorialCompleted", 2);
                }
                else if (!PlayerPrefs.HasKey("tutorialCompleted"))
                {
                    PlayerPrefs.SetInt("tutorialCompleted", 1);
                }
                tutorial.Skip();
                break;
        }
    }
}
