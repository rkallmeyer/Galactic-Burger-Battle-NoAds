using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameStateLevelStart : GameStateBase
{
    //* show and fade level title (TextWave) -- currently done in score
    //* move Score.DrawLevels() in here because this is the only time it needs to run
    //* power up meter
    //* spawn baddies
    //* check if there is an extra life awarded from PlayerPrefs

    private TextMeshProUGUI textLevelTitle; //the title text displayed at the beginning of each level
    private const float titleFadeSpeed = .75f; //speed it takes textLevelTitle to fade out?
    private const float titleShowTime = 2; //how long is textLevelTitle displayed before it fades?
    private float titleTimer = -1; //timer used to display and fade textLevelTitle
    private bool titleFading; //is the title fading out?
    private List<UnityEngine.UI.Image> imgLevels = new List<UnityEngine.UI.Image>();
    private List<Sprite> lvlSprites = new List<Sprite>(); //holds the sprints for levels 1, 2, 10, 50
    private bool initialized = false; //have we already populated the variable based on the GameObjects from the scene?
    private ShipCtrl ship; //the ship if it's present when the level first begins
    private float bossMusiceFadeTimer = 0; //timer used to fade in or out boss music
    private const float fadeDuration = 2; //how many seconds it takes to fade the music in or out

    public override string Name { get; } = "LevelStart"; 
    public override void EnterState(GamePlay gamePlay)
    {
        if (!initialized)
        {
            textLevelTitle = GameObject.Find("CanvasFull/TextWave").gameObject.GetComponent<TextMeshProUGUI>();
            Transform transformTmp = GameObject.Find("CanvasFull/PanelInfo").transform;
            for (int i = 1; i <= 10; i++)
            {
                imgLevels.Add(transformTmp.Find("Lvl" + i).GetComponent<UnityEngine.UI.Image>());
                if (i <= 4)
                {
                    lvlSprites.Add(transformTmp.Find("Lvl" + i).GetComponent<UnityEngine.UI.Image>().sprite);
                }
            }
            if(PlayerPrefs.HasKey("StartExtraLife") && PlayerPrefs.GetInt("StartExtraLife") == 1)
            {
                gamePlay.Score.AddLife();
                PlayerPrefs.DeleteKey("StartExtraLife");
            }

            gamePlay.SpawnShip();

            initialized = true;
        }
        else
        {
            ship = (ShipCtrl)Object.FindAnyObjectByType(typeof(ShipCtrl));
        }

        if (gamePlay.Score.Level % 9 == 0)
        {

        }

        DrawLevels(gamePlay.Score.Level);
        textLevelTitle.text = "Level " + gamePlay.Score.Level;
        textLevelTitle.alpha = 1;
        titleTimer = Time.time + titleShowTime;
        titleFading = false;
        bossMusiceFadeTimer = 0;
    }

    public override void UpdateState(GamePlay gamePlay)
    {
        if (!gamePlay.Settings.Paused)
        {
            if (!titleFading && Time.time > titleTimer)
            {
                titleFading = true;
                titleTimer = 0;
                gamePlay.Baddies.Spawn();
            }
            else if (titleFading)
            {
                titleTimer += Time.deltaTime * titleFadeSpeed;
                textLevelTitle.alpha = Mathf.Lerp(1, 0, titleTimer);
                if (ship && titleTimer <= .5f)
                {
                    gamePlay.Power.PowerUpOrDown(Mathf.Lerp(0, 100, titleTimer * 2)); //meter fills up twice as fast as level title fades
                }
                else if(ship && gamePlay.Power.PoweringUp){
                    gamePlay.Power.PowerUpDone();
                }
            }

            if(gamePlay.Score.Level % 9 == 0 || (gamePlay.Score.Level - 1) % 9 == 0)
            {
                bossMusiceFadeTimer += Time.deltaTime;
                gamePlay.BossMusicVolume(Mathf.Lerp(0, .5f, bossMusiceFadeTimer / fadeDuration), (gamePlay.Score.Level % 9 == 0));
            }


            if (textLevelTitle.alpha == 0)
            {
                gamePlay.SwitchState(typeof(GameStatePlaying));
            }
        }
    }

    private void DrawLevels(int currentLevel)
    {
        int lvl = currentLevel;
        Sprite imgTmp;
        Color clrTmp;
        for (int i = 1; i <= 10; i++)
        {
            clrTmp = Color.white;
            imgTmp = lvlSprites[0]; //1
            if (lvl >= 50)
            {
                imgTmp = lvlSprites[3]; //50
                lvl -= 50;
            }
            else if (lvl >= 10)
            {
                imgTmp = lvlSprites[2]; //10
                lvl -= 10;
            }
            else if (lvl >= 5)
            {
                imgTmp = lvlSprites[1]; //5
                lvl -= 5;
            }
            else if (lvl > 0)
            {
                lvl -= 1;
            }
            else
            {
                clrTmp = Color.clear;
            }
            imgLevels[i - 1].sprite = imgTmp;
            imgLevels[i - 1].color = clrTmp;
        }
    }




}
