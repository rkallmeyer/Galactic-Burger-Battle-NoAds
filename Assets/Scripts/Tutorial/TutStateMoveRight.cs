using UnityEngine;

public class TutStateMoveRight : TutStateBase
{
    //demo move right
    private int step = 1;
    private GameObject rightButton;
    private GameObject leftButton;
    private GameObject fireButton;
    private Vector3 origScale; //the original scale of the button
    private Vector3 bigScale; //the bigger scale of the button while pulsing
    private int scaleDirection = 0; //0 not scaling, 1 = scaling up, -1 = scaling back down
    private const float scaleDuration = .1f;
    private const float moveDuration = .5f;
    private float timer = 0;
    private float moveTime = -1;
    private float origShipX; //the original position of the ship
    private float targetX; //where does the player have to move the ship to go to the next step
    private GameObject ship;
    public override string Name { get; } = "MoveRight";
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
        origScale = rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale;
        bigScale = new Vector3(origScale.x * 1.1f, origScale.y * 1.1f, origScale.z * 1.1f);

        tutorial.ShowMessage("Great job!\r\n\r\nThe right button moves your ship to the right.");
    }

    public override void UpdateState(Tutorial tutorial)
    {
        if (scaleDirection == 1)
        {
            timer += Time.deltaTime;
            rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(origScale, bigScale, timer / scaleDuration);
            if (rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale == bigScale)
            {
                scaleDirection = -1;
                timer = 0;
            }
        }
        else if (scaleDirection == -1)
        {
            timer += Time.deltaTime;
            rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = Vector3.Lerp(bigScale, origScale, timer / scaleDuration);
            if (rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale == origScale)
            {
                scaleDirection = 1;
                timer = 0;
            }
        }
        if (moveTime != -1 && Time.time >= moveTime)
        {
            scaleDirection = 0;
            rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = origScale;
            moveTime = -1;
            tutorial.ShowButtonUp("ButtonRight");
            float xDistance = ship.transform.position.x - origShipX;
            targetX = ship.transform.position.x + xDistance;
            NextStep(tutorial);
        }
        else if (step == 5 && ship.transform.position.x >= targetX)
        {
            tutorial.AllowPlayerToUseButtons(false);
            tutorial.ShowButtonUp("ButtonRight");
            NextStep(tutorial);
        }
    }

    public override void NextStep(Tutorial tutorial)
    {
        if (!(tutorial.RightPressed && step == 5)) //so step isn't incremented every time the player hits the left button
        {
            step++;
            switch (step)
            {
                case 2:
                    moveTime = Time.time + moveDuration;
                    scaleDirection = 1;
                    timer = 0;
                    ship = GameObject.Find("ShipTut(Clone)").gameObject;
                    origShipX = ship.transform.position.x;
                    leftButton.transform.GetChild(0).gameObject.GetComponent<UnityEngine.UI.Image>().color = new Color(1, 1, 1, .25f);
                    fireButton.transform.GetChild(0).gameObject.GetComponent<UnityEngine.UI.Image>().color = new Color(1, 1, 1, .25f);
                    tutorial.ShowButtonPressed("ButtonRight");
                    break;
                case 3:
                    tutorial.ShowMessage("Now you try it!\r\n\r\nTap and hold the right button to move the ship.");
                    break;
                case 4:
                    tutorial.AllowPlayerToUseButtons(true);
                    scaleDirection = 1;
                    timer = 0;
                    break;
                case 5:
                    scaleDirection = 0;
                    rightButton.transform.GetChild(0).GetComponent<RectTransform>().localScale = origScale;
                    break;
                case 6:
                    leftButton.transform.GetChild(0).gameObject.GetComponent<UnityEngine.UI.Image>().color = Color.white;
                    fireButton.transform.GetChild(0).gameObject.GetComponent<UnityEngine.UI.Image>().color = Color.white;
                    tutorial.SwitchState(typeof(TutStateFire));
                    break;
            }
        }
    }
}
