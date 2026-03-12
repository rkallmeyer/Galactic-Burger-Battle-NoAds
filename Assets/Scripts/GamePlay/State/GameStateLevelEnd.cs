using UnityEngine;

public class GameStateLevelEnd : GameStateBase
{
    //count the remaing power

    private float powerValue = 0; //timer used to count the power down during normal game play

    public override string Name { get; } = "LevelEnd";
    public override void EnterState(GamePlay gamePlay)
    {
        //Debug.Log("GameStateLevelEnd.EnterState runs");
        powerValue = gamePlay.Power.Value;
    }

    public override void UpdateState(GamePlay gamePlay)
    {
        //5 points for every percent left
        //gamePlay.Score.Add(1);
        //powerValue -= .2f;
        gamePlay.Score.Add(5);
        powerValue -= 1f;
        gamePlay.Power.PowerUpOrDown(powerValue);
        if (powerValue < 0)
        {
            gamePlay.Power.PowerUpDone(true);
            gamePlay.Power.DestroySound();
            bool unity_editor = false;
            //#if UNITY_EDITOR
            //            //skip checking for interstitial ads in the editor
            //            gamePlay.SwitchState(typeof(GameStateLevelStart));
            //            unity_editor = true;
            //#endif
            //            if (!unity_editor && gamePlay.Score.Level % gamePlay.LevelAdFrequency == 0)
            //            {
            //                gamePlay.SwitchState(typeof(GameStateShowingAd));
            //            }
            //            else if(!unity_editor)
            //            {
            //                gamePlay.SwitchState(typeof(GameStateLevelStart));
            //            }
#if UNITY_EDITOR
            unity_editor = true;
#endif
            //Debug.Log("GameStateLevelEnd.UpdateState Level = " + gamePlay.Score.Level);
            if(!unity_editor && gamePlay.Score.Level % gamePlay.LevelAdFrequency == 0)
            {
                //gamePlay.SwitchState(typeof(GameStateShowingAd)); //uncomment to show interstitial ads
                gamePlay.SwitchState(typeof(GameStateLevelStart));
            }
            else if(gamePlay.Score.Level == 100)
            {
                gamePlay.SwitchState(typeof(GameStateWon));
            }
            else
            {
                gamePlay.SwitchState(typeof(GameStateLevelStart));
            }
        }
    }
}
