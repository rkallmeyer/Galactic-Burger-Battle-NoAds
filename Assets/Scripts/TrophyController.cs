using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using UnityEngine.XR;

public class TrophyController
{
    public List<Trophy> Trophies { get; private set; } = new List<Trophy>();
    private GamePlay gamePlay;

    //variables for packet trophies
    private int ketchup = 0;
    private int mustard = 0;
    private int mayo = 0;
    private int relish = 0;
    private int energy = 0;

    private int levelPause = 0; //number of times player has paused on level
    private int levelDeath = 0; //number of times player died on level
    private float levelTime = 0; //amount of time spent on the level
    private int gameDeath = 0; //number of times player died in one game
    private int fireButtonSwap = 0; //number of times player swap fire button from left to right

    public TrophyController(string strIn, GamePlay _gamePlay = null)
    {
        gamePlay = _gamePlay;
        string[] arrTrophies = strIn.Split(new string[] { "\n", "\r\n" }, System.StringSplitOptions.RemoveEmptyEntries);
        Dictionary<string, int> dictAwarded = new Dictionary<string, int>();
        if (PlayerPrefs.HasKey("trophiesAwarded"))
        {
            string[] arrAwarded = PlayerPrefs.GetString("trophiesAwarded").Split("|");
            foreach (string str in arrAwarded)
            {
                string[] arrTmp = str.Split("-");
                dictAwarded.Add(arrTmp[0], System.Convert.ToInt32(arrTmp[1]));
            }
        }
        Trophies = new List<Trophy>();
        Trophy trophyTmp;
        for (int i = 0; i < arrTrophies.Length; i++)
        {
            string[] arrTmp = arrTrophies[i].Split('\t');
            if (dictAwarded.ContainsKey(arrTmp[0]))
            {
                trophyTmp = new Trophy(this, arrTmp, dictAwarded[arrTmp[0]]);
            }
            else
            {
                trophyTmp = new Trophy(this, arrTmp, 0);
            }
            Trophies.Add(trophyTmp);
        }
        Trophies = Trophies.OrderBy(x => x.Id).ToList();
    }

    public void Award(int trophyId)
    {
        Trophy thisTrophy = Trophies.First(x => x.Id == trophyId);
        if (!thisTrophy.Awarded)
        {
            thisTrophy.Award();
            if (gamePlay)
            {
                gamePlay.ScreenMessage.Add("Achievement Awarded\r\n<b>" + thisTrophy.Name + "</b>");
            }
        }
    }

    public void CheckPackets(string packetName)
    {
        packetName = packetName.ToLower().Replace("(clone)", "").Replace("packet", "");
        switch (packetName)
        {
            case "ketchup":
                ketchup++;
                break;
            case "mustard":
                mustard++;
                break;
            case "mayo":
                mayo++;
                break;
            case "relish":
                relish++;
                break;
            case "energy":
                energy++;
                break;
        }

        if(ketchup > 0 && mustard > 0 && mayo > 0 && relish > 0)
        {
            Award(24); //Condiment Connoisseur
        }
        if (packetName == "mayo" && mayo == 5)
        {
            Award(20); //Cinco de Mayo
        }
        else if (packetName == "ketchup" && ketchup == 1)
        {
            Award(16); //Catch Up
        }
        else if (packetName == "mustard" && mustard == 1)
        {
            Award(17); //Mustard? Don't let's be silly
        }
        else if (packetName == "energy" && energy == 1)
        {
            Award(18); //Going Green
        }
        else if (packetName == "relish" && relish == 1)
        {
            Award(19); //Relish the Thought
        }
    }

    public void CheckEndGame()
    {
        //time related
        if(Time.time >= 600){
            Award(45); //600000 Milliseconds
        }

        //hit ratio related
        if(gamePlay.Score.Shots != 0 && Mathf.Round(100 * gamePlay.Score.BaddiesHit / gamePlay.Score.Shots) > 25)
        {
            Award(1); //Gunner
        }
        if (gamePlay.Score.Shots != 0 && Mathf.Round(100 * gamePlay.Score.BaddiesHit / gamePlay.Score.Shots) > 50)
        {
            Award(2); //Marksman
        }
        if (gamePlay.Score.Shots != 0 && Mathf.Round(100 * gamePlay.Score.BaddiesHit / gamePlay.Score.Shots) > 75)
        {
            Award(3); //Sharpshooter
        }
        if (gamePlay.Score.Shots != 0 && Mathf.Round(100 * gamePlay.Score.BaddiesHit / gamePlay.Score.Shots) > 95)
        {
            Award(4); //Sniper
        }

        if(gamePlay.Score.Value == 0)
        {
            Award(39); //Pathetic
        }

        if(gamePlay.Score.Level < 3)
        {
            Award(37); //You Suck
        }

        if(!gamePlay.Settings.FireButtonRight && gamePlay.Settings.NumLeftRightChanged == 1)
        { //numLeftRightChanged == 1, because this is incremented 1 when switching to fireButton on the left
            Award(28); //Lefty
        } 
    }

    public void CheckLevel()
    {
        switch(gamePlay.Score.Level) {
            case 17:
                Award(5); //Little Gherkin
                break;
            case 27:
                Award(6); //BArium, CObalt & Nitrogen
                break;
            case 38:
                Award(7); //Beat your Meat
                break;
            case 48:
                Award(8); //Lettuce Prey
                break;
            case 58:
                Award(9); //Where's the beef?
                break;
            case 68:
                Award(10); //Big Cheese
                break;
            case 78:
                Award(11); //Don't Cry
                break;
            case 88:
                Award(12); //French Fried Maters
                break;
            case 98:
                Award(13); //Big Dill
                break;
            case 100:
                Award(14); //The Big Trophy
                break;
        }

        if(Time.time <= levelTime + 15)
        {
            Award(46); //Swifty
        }

        if(gamePlay.Score.Level == 21 && gameDeath == 0)
        {
            Award(44); //Stayin' Alive
        }

        if(gamePlay.Score.Level % 9 == 1 && Time.time <= levelTime + 30)
        {
            Award(47); //Sandwich Slayer
        }

        levelTime = Time.time;
        levelDeath = 0;
        levelPause = 0;
    }

    public void CheckPause()
    {
        levelPause++;
        Award(31); //Pause for the Cause
        if(levelPause == 3)
        {
            Award(32); //Stop Go Stop Go Stop
        }
    }

    public void CheckFireButtonSwap()
    {
        fireButtonSwap++;
        if(fireButtonSwap == 2) 
        {
            Award(29);
        }
    }

    public void CheckDeath()
    {
        levelDeath++;
        gameDeath++;
        if(levelDeath >= 2)
        {
            Award(41); //Glutton for Punishment
        }
        if(levelDeath >= 4)
        {
            Award(42); //Masochist 
        }
        if(Time.time < 30)
        {
            Award(38); //You Really Suck
        }
    }
}
