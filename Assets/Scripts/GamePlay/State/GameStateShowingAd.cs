using UnityEngine;

public class GameStateShowingAd : GameStateBase
{
    public override string Name { get; } = "ShowingAd";
    public override void EnterState(GamePlay gamePlay)
    {
        //gamePlay.ShowInterstitial(); //removed for noads
        gamePlay.SwitchState(typeof(GameStateLevelStart));
    }

    public override void UpdateState(GamePlay gamePlay)
    {
        gamePlay.SwitchState(typeof(GameStateLevelStart));
    }
}
