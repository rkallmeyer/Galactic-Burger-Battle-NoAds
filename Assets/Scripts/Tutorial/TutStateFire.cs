using UnityEngine;

public class TutStateFire : TutStateBase
{
    //demo fire
    private int step = 1;
    private GameObject fireButton;
    private GameObject leftButton;
    private GameObject rightButton;
    private Vector3 origScale; //the original scale of the button
    private Vector3 bigScale; //the bigger scale of the button while pulsing
    private int scaleDirection = 0; //0 not scaling, 1 = scaling up, -1 = scaling back down
    private const float scaleDuration = .1f;
    private const float fireDelay = .5f;
    private float timer = 0;
    private float fireTime = -1;
    public override string Name { get; } = "Fire";
    public override void EnterState(Tutorial tutorial)
    {
        if (tutorial.Interface.Canvas.name == "CanvasPortrait" || tutorial.Interface.Canvas.name == "CanvasPortraitSquare")
        {
            leftButton = tutorial.Interface.Canvas.transform.Find("PanelBot/ButtonLeft").gameObject;
            rightButton = tutorial.Interface.Canvas.transform.Find("PanelBot/ButtonRight").gameObject;
            fireButton = tutorial.Interface.Canvas.transform.Find("PanelBot/ButtonFire").gameObject;
        }
        else
        {
            leftButton = tutorial.Interface.Canvas.transform.Find("PanelLeft/ButtonLeft").gameObject;
            rightButton = tutorial.Interface.Canvas.transform.Find("PanelLeft/ButtonRight").gameObject;
            fireButton = tutorial.Interface.Canvas.transform.Find("PanelRight/ButtonFire").gameObject;
        }
        origScale = fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale;
        bigScale = new Vector3(origScale.x * 1.1f, origScale.y * 1.1f, origScale.z * 1.1f);

        tutorial.ShowMessage("Great job!\r\n\r\nThe fire button makes your ship shoot.");
    }

    public override void UpdateState(Tutorial tutorial)
    {
        if (scaleDirection == 1)
        {
            timer += Time.deltaTime;
            fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(origScale, bigScale, timer / scaleDuration);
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
            if (fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale == origScale)
            {
                scaleDirection = 1;
                timer = 0;
            }
        }
        if (step == 2)
        {
            if (fireTime != -1 && Time.time > fireTime && tutorial.FirePressed)
            {
                tutorial.ShowButtonUp("ButtonFire");
                fireTime = Time.time + fireDelay;
            }
            else if (fireTime != -1 && Time.time > fireTime && !tutorial.FirePressed)
            {
                tutorial.ShowButtonPressed("ButtonFire");
                fireTime = Time.time + fireDelay;
            }
        }
        
        
    }

    public override void NextStep(Tutorial tutorial)
    {
        if (!(tutorial.FirePressed && step == 5)) //so step isn't incremented every time the player hits the left button
        {
            step++;
            switch (step)
            {
                case 2:
                    tutorial.ShowButtonPressed("ButtonFire");
                    fireTime = Time.time + fireDelay;
                    scaleDirection = 1;
                    timer = 0;
                    leftButton.transform.GetChild(0).gameObject.GetComponent<UnityEngine.UI.Image>().color = new Color(1, 1, 1, .25f);
                    rightButton.transform.GetChild(0).gameObject.GetComponent<UnityEngine.UI.Image>().color = new Color(1, 1, 1, .25f);
                    break;
                case 3:
                    fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = origScale;
                    scaleDirection = 0;
                    rightButton.transform.GetChild(0).gameObject.GetComponent<UnityEngine.UI.Image>().color = Color.white;
                    leftButton.transform.GetChild(0).gameObject.GetComponent<UnityEngine.UI.Image>().color = Color.white;
                    tutorial.ShowMessage("Now you try it!\r\n\r\nTap the fire button to shoot and eliminate the enemy.");
                    break;
                case 4:
                    scaleDirection = 1;
                    timer = 0;
                    tutorial.AllowPlayerToUseButtons(true);
                    break;
                case 5:
                    fireButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = origScale;
                    scaleDirection = 0;
                    break;
                case 6:
                    tutorial.SwitchState(typeof(TutStateSwap));
                    break;
            }
        }
    }
}
