using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaddiesController
{
    private const int powerUpScore = 5000; //how many points need to be earned to generate each powerUp
    public int NextPowerUpScore { get; private set; } //the score needed to generate the next powerUp packet
    public float ShotSpeed { get; private set; } //how fast are the baddy shots moving?
    public float ShotInterval { get; private set; } //how often do the baddies shoot?
    private const int baddiesToEnergy = 5; //how many boss baddies need to be hit before an energy powerUp is dropped?
    public int NextBaddyEnergy { get; private set; } //the next boss baddies to drop an energy powerUp
    //public int Num { get; private set; } //the number of baddies that are currently in play
    private GamePlay gamePlay;
    private GameObject curParent; //the parent object of the current level of baddies
    private GameObject secondBoss; //if it's a boss level and there is a second boss
    public int Points { get; private set; } = 0; //home many points for each baddy shot?
    private bool fromSaved = false; //are the values coming from a saved game?
    private GameObject[] bossParents; //the collection of boss parents
    private GameObject[] baddyParents; //the collection of baddy parents
    //private int[] numBosses; //the number of bosses that appear on each level
    private List<GameObject> baddies = new List<GameObject>();
    public int Count
    {
        get
        {
            return baddies.Count;
        }
    }

    public BaddiesController(GamePlay _gamePlay, GameObject[] _bossParents, GameObject[] _baddyParents)
    {
        gamePlay = _gamePlay;
        bossParents = _bossParents;
        //numBosses = _numBosses;
        baddyParents = _baddyParents;
        if (gamePlay.Defaults.NextPowerUpScore == 0)
        {
            NextPowerUpScore = powerUpScore;
        }
        else
        {
            NextPowerUpScore = gamePlay.Defaults.NextPowerUpScore;
            fromSaved = true;
        }
        ShotSpeed = gamePlay.Defaults.ShotSpeed;
        ShotInterval = gamePlay.Defaults.ShotInterval;
        Points = gamePlay.Defaults.Points;
    }

    //public void DecrementBaddies()
    //{
    //    Num--;
    //}
    public void Remove(GameObject baddy)
    {
        for(int i = 0;i < baddies.Count; i++)
        {
            if (baddies[i] == baddy)
            {
                baddies.RemoveAt(i);
                break;
            }
        }
    }

    //public void SetNextPowerUpScore(int _score)
    //{
    //    NextPowerUpScore = _score + powerUpScore;
    //}

    public bool CheckNextPowerUpScore(int _score)
    {
        bool retVal = false;
        if(_score > NextPowerUpScore)
        {
            //Debug.Log("drop powerup - score = " + _score + ", NextPowerUpScore = " + NextPowerUpScore);
            NextPowerUpScore = _score + powerUpScore;
            //Debug.Log(" - new NextPowerUpScore = " + NextPowerUpScore);
            retVal = true;
        }
        return retVal;
    }

    public void SetNextBaddyEnergy()
    {
        NextBaddyEnergy = gamePlay.Score.BaddiesHit + baddiesToEnergy;
    }

    public void Spawn()
    {
        if(curParent != null)
        {
            GameObject.Destroy(curParent);
        }
        if(secondBoss != null)
        {
            GameObject.Destroy(secondBoss);
        }

        if (fromSaved)
        {
            Points = gamePlay.Defaults.Points;

            fromSaved = false;
        }
        else
        {
            if(gamePlay.Score.Level % 9 == 0)
            { //boss minion baddies are worth 150 each
                Points = 150;
            }
            else if(gamePlay.Score.Level > 9)
            { //baddies are worth 90 points each after the first boss level
                Points = 90;
            }
            else
            { //increase points per baddy for the first level loop by 5 starting at 50
                Points = 50 + ((gamePlay.Score.Level - 1) * 5); 
            }

            //starts at 4 and increase .2 at every 5th level
            ShotSpeed = 4 + (.04f * gamePlay.Score.Level);

            //every 8th level, decrease shot interval
            ShotInterval = 1f - Mathf.Min(Mathf.Floor(gamePlay.Score.Level / 8) * .02f, .5f);
        }

        if(gamePlay.Score.Level % 9 == 0)
        { //it's a boss level
            curParent = (GameObject)GameObject.Instantiate(bossParents[gamePlay.Score.Level / 9 - 1], gamePlay.transform.position, Quaternion.identity);
            if (gamePlay.NumBosses[(gamePlay.Score.Level / 9 - 1)] == 2)
            {
                secondBoss = (GameObject)GameObject.Instantiate(bossParents[gamePlay.Score.Level / 9 - 1], gamePlay.transform.position, Quaternion.identity);
                secondBoss.name = secondBoss.name + "secondBoss";
            }

            NextBaddyEnergy = gamePlay.Score.BaddiesHit + baddiesToEnergy;
        }
        else
        {
            //Num = 15;
            curParent = GameObject.Instantiate(baddyParents[gamePlay.Score.Level % 9 - 1], gamePlay.transform.position, Quaternion.Euler(0, 180, 0));
        }
    }

    //public void SetNum(int _num)
    //{
    //    Num = _num;
    //}

    public void Add(GameObject baddy)
    {
        baddies.Add(baddy);
    }
}
