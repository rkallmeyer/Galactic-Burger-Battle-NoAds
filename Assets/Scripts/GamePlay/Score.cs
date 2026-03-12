using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class Score
{
    private int nextLife = 10000; //the score another life is awarded
    private const int maxLives = 6; //the max number of lives that can be had at one time
    private GamePlay gamePlay; //the current GamePlay object
    public int Value { get; private set; } //current score
    public int Lives { get; private set; } //current number of lives
    public int Shots { get; private set; } //number of shots fired in the game
    public int Level { get; private set; } //current level
    public int BeginningScore { get; private set; } = 0; //the score at the beginning of the level
    public int BaddiesHit { get; private set; } = 0; //number of baddies hit in the game
    private int lastLives = 3; //the number of lives last checked, used for blinking when the number of lives changes
    public UnityEngine.UI.Image NewLife; //the current blinking life
    private TextMeshProUGUI text; //the score text on the screen
    private List<GameObject> energyPackets = new List<GameObject>(); //holds the GameObjects of energy packets
    private List<UnityEngine.UI.Image> imgLives = new List<UnityEngine.UI.Image>();
    private List<UnityEngine.UI.Image> imgLevels = new List<UnityEngine.UI.Image>();

    public Score(GamePlay _gamePlay)
    {
        gamePlay = _gamePlay;

        GameObject goTmp = GameObject.Find("CanvasFull/PanelInfo").gameObject;
        
        text = goTmp.transform.Find("TextScore").GetComponent<TextMeshProUGUI>();
        text.text = "0";

        for(int i = 1;i <= 10; i++)
        {
            imgLevels.Add(goTmp.transform.Find("Lvl" + i).GetComponent<UnityEngine.UI.Image>());
            if (i <= maxLives)
            {
                imgLives.Add(goTmp.transform.Find("Life" + i).GetComponent<UnityEngine.UI.Image>());
            }
        }

        for(int i = 0;i <= 3; i++)
        {
            
        }
        Level = gamePlay.Defaults.Level;
        Value = gamePlay.Defaults.Score;
        Shots = gamePlay.Defaults.ShotsFired;
        Lives = gamePlay.Defaults.Lives;
        text.text = Value.ToString();

        DrawLives();
    }

    public void Add(int points, bool setLevelStartScore = false)
    {
        Value += points;
        text.text = Value.ToString();
        if(Value >= nextLife)
        {
            AddLife();
        }
        if (setLevelStartScore)
        {
            BeginningScore = Value;
        }
    }

    //public void Add(Vector3 baddyPosition, bool isBoss)
    //{
    //    Add(baddyPosition, isBoss, gamePlay.Baddies.Points);
    //}
    public void Add(GameObject baddy, bool isBoss)
    {
        Add(baddy, isBoss, gamePlay.Baddies.Points);
    }

    //public void Add(Vector3 baddyPosition, bool isBoss, int points)
    public void Add(GameObject baddy, bool isBoss, int points)
    {
        gamePlay.Score.BaddiesHit++;
        if (!isBoss)
        {
            Add(points);
            if (gamePlay.Baddies.CheckNextPowerUpScore(Value))
            {
                int powerUpIndex;
                if(Level > 16)
                { //keeps relish from showing up until after level 16
                    powerUpIndex = UnityEngine.Random.RandomRange(0, gamePlay.PowerUps.Length);
                }
                else
                {
                    powerUpIndex = UnityEngine.Random.RandomRange(0, gamePlay.PowerUps.Length - 1);
                }
                //GameObject.Instantiate(gamePlay.PowerUps[powerUpIndex], baddyPosition, Quaternion.Euler(0, 180, 0)); //Drop PowerUp
                GameObject.Instantiate(gamePlay.PowerUps[powerUpIndex], baddy.transform.position, Quaternion.Euler(0, 180, 0)); //Drop PowerUp
            }
            //gamePlay.Baddies.DecrementBaddies();
            gamePlay.Baddies.Remove(baddy);

        }
        else
        { //it's a regular baddy spawned by a boss - 5 points each
            Add(5);
            if (BaddiesHit >= gamePlay.Baddies.NextBaddyEnergy)
            {
                //GameObject goTmp = (GameObject)GameObject.Instantiate(gamePlay.PowerUpEnergy, baddyPosition, Quaternion.Euler(9, 180, 0));
                GameObject goTmp = (GameObject)GameObject.Instantiate(gamePlay.PowerUpEnergy, baddy.transform.position, Quaternion.Euler(0, 180, 0));
                energyPackets.Add(goTmp);
                gamePlay.Baddies.SetNextBaddyEnergy();
            }
        }

        //a better way to do this would be to put all baddies in a collection and end the level when the collection has reached 0
        if(gamePlay.Baddies.Count == 0)
        {
            Level++;
            gamePlay.Trophies.CheckLevel();
            gamePlay.SwitchState(typeof(GameStateLevelEnd));
        }

        //if (gamePlay.Baddies.Num == 0)
        //{ //all baddies have been destroyed, new level
        //    Level++;
        //    gamePlay.Trophies.CheckLevel();
        //    //Debug.Log("Calling SwitchState for GameStateLevelEnd");
        //    gamePlay.SwitchState(typeof(GameStateLevelEnd));

        //    //make sure that without a doubt all of the baddies have been destroyed before moving on
        //    //BossParent[] bossParents = GameObject.FindObjectsOfType<BossParent>();
        //    //foreach(BossParent pt in bossParents)
        //    //{
        //    //    for(int i = 0;i < pt.transform.childCount - 1; i++)
        //    //    {
        //    //        GameObject.Destroy(pt.transform.GetChild(i).gameObject);
        //    //    }
        //    //    GameObject.Destroy(pt.gameObject);
        //    //}
        //    //Baddy[] baddies = GameObject.FindObjectsOfType<Baddy>();
        //    //foreach(Baddy bd in baddies)
        //    //{
        //    //    GameObject.Destroy(bd.gameObject);
        //    //}
        //}
    }

    public void DestroyEnergyPackets(GameObject energyPacket = null)
    {
        if(energyPacket == null)
        {
            for (int i = energyPackets.Count - 1; i >= 0; i--)
            {
                GameObject.Destroy(energyPackets[i]);
                energyPackets.RemoveAt(i);
            }
        }
        else
        {
            energyPackets.Remove(energyPacket);
        }
    }

    public void AddLife()
    {
        Lives++;
        if (Lives == 6)
        {
            gamePlay.Trophies.Award(43); //Little Ship Collector
        }
        else if (Lives <= maxLives) 
        {
            DrawLives();
            if (gamePlay.Settings.FxOn)
            {
                gamePlay.PlayTadaSound();
            }
        }
        else
        {
            Lives = maxLives;
        }
        switch (nextLife)
        {
            case 10000:
                nextLife = 25000;
                break;
            case 25000:
                nextLife = 50000;
                break;
            case 50000:
                nextLife = 100000;
                break;
            default:
                nextLife += 100000;
                break;
        }
    }

    private void DrawLives()
    {
        for(int i = 1;i <= maxLives; i++)
        {
            if(i > Lives - 1) //show additional lives... Lives includes the current life
            {
                imgLives[i - 1].color = Color.clear;
            }
            else
            {
                imgLives[i - 1].color = Color.white;
            }
        }
        if(Lives != 0 && Lives != lastLives)
        {
            if(Lives > lastLives)
            { //new life, make it blink
                NewLife = imgLives[Lives - 2];
            }
            lastLives = Lives;
        }
    }

    public void DoneBlinkingLife()
    {
        NewLife.color = Color.white;
        NewLife = null;
    }

    public void FlashNewLife(float val)
    {
        NewLife.color = Color.Lerp(Color.white, Color.clear, val);
    }

    public void IncrementShots()
    {
        Shots++;
        if(Shots > 5000)
        {
            gamePlay.Trophies.Award(48); //Ammo Hog
        }
    }

    public void DecrementLives()
    {
        Lives--;
        gamePlay.Trophies.CheckDeath();
        if(Lives == 0)
        {
            gamePlay.SwitchState(typeof(GameStateOver));
        }
        else
        {
            DrawLives();
            gamePlay.SpawnShip();
        }
    }

    public string CheckHiValues()
    {
        StringBuilder sb = new StringBuilder();
        int accuracy = 0;
        if (Shots != 0 && BaddiesHit != 0)
        {
            accuracy = (int)Mathf.Round(100 * BaddiesHit / Shots);
        }
        string now = DateTime.Now.Month + "/" + DateTime.Now.Day + "/" + DateTime.Now.Year;
        List<HiScore> hiScores = HiScore.Parse("hiScores");
        List<HiScore> scoresGreaterThan = hiScores.Where(s => s.Score > Value).ToList();

        if(scoresGreaterThan.Count < 10)
        {
            List<HiScore> newScores;
            if(scoresGreaterThan.Count == 0)
            {
                sb.Append(Value + " is a new hi score!");
                newScores = new List<HiScore> { new (Value, now, Level) };
                newScores.AddRange(hiScores.Take(9));
            }
            else
            {
                newScores = scoresGreaterThan;
                newScores.Add(new HiScore(Value, now, Level));
                int rank = newScores.Count;
                if(rank < 10)
                {
                    newScores.AddRange(hiScores.Where(s => s.Score <= Value).Take(10 - rank));
                }
                sb.Append(Value + " ranks #" + rank + ".");
            }

            HiScore.Commit("hiScores", newScores);
        }
        else
        {
            sb.Append("Final Score: " + Value);
        }

        sb.Append("\r\n\r\n");

        List<HiScore> hiAcc = HiScore.Parse("hiAccuracy");
        List<HiScore> accGreaterThan = hiAcc.Where(s => s.Score > accuracy).ToList();

        if(accGreaterThan.Count < 10)
        {
            List<HiScore> newAcc;
            if(accGreaterThan.Count == 0)
            {
                sb.Append(accuracy + "% is a new record for accuracy!");
                newAcc = new List<HiScore> { new(accuracy, now, Level) };
                newAcc.AddRange(hiAcc.Take(9));
            }
            else
            {
                newAcc = accGreaterThan;
                newAcc.Add(new HiScore(accuracy, now, Level));
                int rank = newAcc.Count;
                if(rank < 10)
                {
                    newAcc.AddRange(hiAcc.Where(s => s.Score <= accuracy).Take(10 - rank));
                }
                sb.Append(accuracy + "% ranks #" + rank + " in accuracy.");
            }

            HiScore.Commit("hiAccuracy", newAcc);
        }
        else
        {
            sb.Append("Shot Accuracy: " + accuracy + "%");
        }

        return sb.ToString();
    }
}
