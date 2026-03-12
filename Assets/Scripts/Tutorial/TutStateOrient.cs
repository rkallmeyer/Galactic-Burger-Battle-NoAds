using UnityEngine;

public class TutStateOrient : TutStateBase
{
    private int step = 1;
    public override string Name { get; } = "Orient";

    //have player rotate phone to other orientation
    private ScreenOrientation lastOrienation;
    private GameObject spaceBak;
    private float lastSpaceBakWidth;

    public override void EnterState(Tutorial tutorial)
    {
        spaceBak = GameObject.Find("spaceBakQuad");
        lastSpaceBakWidth = spaceBak.GetComponent<MeshRenderer>().bounds.size.x;
        Screen.orientation = ScreenOrientation.AutoRotation;
        lastOrienation = Screen.orientation;
        tutorial.ShowMessage("This game can be played in either orientation, but once it starts, the orientation is locked.");
    }

    public override void UpdateState(Tutorial tutorial)
    {
        if (Screen.orientation != lastOrienation && spaceBak.GetComponent<MeshRenderer>().bounds.size.x != lastSpaceBakWidth)
        {
            tutorial.Interface.ResetPlayArea(spaceBak);
            Screen.orientation = ScreenOrientation.AutoRotation;
            lastOrienation = Screen.orientation;
            lastSpaceBakWidth = spaceBak.GetComponent<MeshRenderer>().bounds.size.x;
            if(step == 2)
            {
                tutorial.Next();
            }
        }
    }

    public override void NextStep(Tutorial tutorial)
    {
        step++;
        switch (step)
        {
            case 2:
                if (Screen.orientation == ScreenOrientation.Portrait || Screen.orientation == ScreenOrientation.PortraitUpsideDown)
                {
                    tutorial.ShowMessage("Rotate your device so that it is in landscape orientation", false);
                }
                else
                {
                    tutorial.ShowMessage("Rotate your device so that it is in portrait orientation", false);
                }
                break;
            case 3:
                tutorial.ShowMessage("Great job!\r\nNow rotate your device to your preferred orientation and click Confirm. This can always be changed from the options on the home screen.", "Confirm");
                break;
            case 4:
                //lock screen orientation
                if(Screen.orientation == ScreenOrientation.Portrait)
                {
                    Screen.orientation = ScreenOrientation.Portrait;
                }
                else if(Screen.orientation == ScreenOrientation.PortraitUpsideDown)
                {
                    Screen.orientation = ScreenOrientation.PortraitUpsideDown;
                }
                else if(Screen.orientation == ScreenOrientation.LandscapeRight)
                {
                    Screen.orientation = ScreenOrientation.LandscapeRight;
                }
                else if(Screen.orientation == ScreenOrientation.LandscapeLeft)
                {
                    Screen.orientation = ScreenOrientation.LandscapeLeft;
                }
                tutorial.SwitchState(typeof(TutStateMoveLeft));
                break;
        }
    }
}
