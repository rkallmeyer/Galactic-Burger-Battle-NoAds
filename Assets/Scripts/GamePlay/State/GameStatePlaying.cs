
using UnityEngine;
using UnityEngine.UIElements;

public class GameStatePlaying : GameStateBase
{
    //decrement power meter with time

    private const float duration = 45; //how long does the power meter take to get to 0?
    private const float blinkSpeed = 2f; //how fast does the meter flash when it's low?
    private float timer = 0; //timer used to count the power down during normal game play
    private bool lastPoweringUp = false; //the poweringUp value from the last frame
    private const float lifeBlinkDuration = 3; //how long does little ship blink when it's been added?
    private float lifeBlinkTime; //when to stop blinking
    private bool lastNewLife = false; //the Score.NewLife value from the last frame
    private const float lifeBlinkSpeed = 7; //how fast does the life blink when it has been added

    public override string Name { get;} = "Playing";
    public override void EnterState(GamePlay gamePlay)
    {
        timer = 0; //need to reset this so that the power starts full every level
    }

    public override void UpdateState(GamePlay gamePlay)
    {
        if (!gamePlay.Settings.Paused)
        {
            if(!lastPoweringUp && gamePlay.Power.PoweringUp)
            { //meter has finished powering up, can start depleting power
                timer = 0;
                lastPoweringUp = true;
            }

            if (!gamePlay.Power.PoweringUp)
            {
                if (gamePlay.Power.AddEnergy)
                {
                    timer -= .2f;
                    if(timer < 0)
                    {
                        timer = 0;
                    }
                    if(timer < .75f)
                    { //it's been pushed out of the zone where it's flashing, make sure it's displayed normally again
                        gamePlay.Power.ShowNormal();
                    }
                }
                gamePlay.Power.Set(Mathf.Lerp(100, 0, timer), gamePlay.Power.AddEnergy);
                timer += Time.deltaTime / duration;
                if (timer >= 1) //out of power
                {
                    gamePlay.Power.DestroySound();
                    //kill the ship
                    ShipCtrl ship = (ShipCtrl)Object.FindAnyObjectByType(typeof(ShipCtrl));
                    if (ship != null)
                    {
                        gamePlay.Trophies.Award(40); //Burnin' Daylight
                        ship.Kill();
                    }
                }
                else if (timer >= .75f) //only 25% left
                {
                    gamePlay.Power.Flash(Mathf.PingPong(Time.time * blinkSpeed, 1f));
                }
            }
            
            lastPoweringUp = gamePlay.Power.PoweringUp;

            if (gamePlay.Score.NewLife)
            {
                if(lastNewLife == false)
                {
                    lifeBlinkTime = Time.time + lifeBlinkDuration;
                }
                else if(Time.time >= lifeBlinkTime)
                {
                    gamePlay.Score.DoneBlinkingLife();
                }
                else
                {
                    gamePlay.Score.FlashNewLife(Mathf.PingPong(Time.time * lifeBlinkSpeed, 1f));
                }
            }

            lastNewLife = gamePlay.Score.NewLife;
            gamePlay.ScreenMessage.Manage();
        }
    }

    public void AddEnergy()
    {
        timer -= .1f;
        if (timer < 0)
        {
            timer = 0;
        }
    }
}
