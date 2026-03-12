using TMPro;
using UnityEngine;

public class GameStateOver : GameStateBase
{
    //bring in all the game over stuff from gamePlay.GameOver

    public override string Name { get; } = "Over";
    public override void EnterState(GamePlay gamePlay)
    {
        gamePlay.gameObject.GetComponent<AudioSource>().mute = true;
        gamePlay.gameOverPanel.GetComponent<AnimateMenu>().Toggle(); //show gameOverPanel
        gamePlay.gameOverPanel.transform.Find("Panel/TextMessage").gameObject.GetComponent<TextMeshProUGUI>().text = gamePlay.Score.CheckHiValues();
    }

    public override void UpdateState(GamePlay gamePlay)
    {

    }
}
