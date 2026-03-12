using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using UnityEngine;

public class Defaults
{
    //enter defaults for each value here
    
    public int Level { get; private set; } = 1; //starting level 28 = patty, 28 2 cheeseburgers
    public int Score { get; private set; } = 0; //current score
    public int Lives { get; private set; } = 3; //number of lives
    public int BaddiesHit { get; private set; } = 0; //number of baddies hit in the saved game
    public int ShotsFired { get; private set; } = 0; //number of shots fired in the saved game
    public int NextPowerUpScore { get; private set; } = 0; //score when next baddy drops a power up packet
    public float ShotInterval { get; private set; } = 1f; //baddy shot interval
    public float ShotSpeed { get; private set; } = 4f; //speed of baddy shots
    public int Points { get; private set; } = 0; //how much is a baddy worth?
    public int WeaponType { get; private set; } = 0; //what weapon is on the ship? 0 = ketchup, 1 = mayo, 2 = mustard, 3 = relish
    public int WeaponNumber { get; private set; } = 1; //how many of that weapon is on the ship?

    public Defaults()
    {
        if (PlayerPrefs.HasKey("savedGame") && PlayerPrefs.HasKey("resumeSaved") && PlayerPrefs.GetInt("resumeSaved") == 1)
        {
            string[] arrSaved = PlayerPrefs.GetString("savedGame").Split("|");
            //savedGame = 2 | 575 | 2 | 20 | 43 | 5000 | 1 | 4 | 20 | 0 | 1
            //0 - level
            //1 - level beginning score
            //2 - lives
            //3 - baddies hit
            //4 - shots
            //5 - next powerUp score
            //6 - shot interval
            //7 - shot speed
            //8 - how much are baddies worth?
            //9 - weaponType
            //10 - weaponNumber
            Level = Convert.ToInt32(arrSaved[0]);
            Score = Convert.ToInt32(arrSaved[1]);
            Lives = Convert.ToInt32(arrSaved[2]);
            BaddiesHit = Convert.ToInt32(arrSaved[3]);
            ShotsFired = Convert.ToInt32(arrSaved[4]);
            NextPowerUpScore = Convert.ToInt32(arrSaved[5]);
            ShotInterval = Convert.ToInt32(arrSaved[6]);
            ShotSpeed = Convert.ToInt32(arrSaved[7]);
            Points = Convert.ToInt32(arrSaved[8]);
            WeaponType = Convert.ToInt32(arrSaved[9]);
            WeaponNumber = Convert.ToInt32(arrSaved[10]);
            PlayerPrefs.DeleteKey("savedGame");
            PlayerPrefs.DeleteKey("resumeSaved");
        }
    }

    public void Save(GamePlay gamePlay)
    {
        //Save the game programming here
        string strSave = gamePlay.Score.Level + "|" +
             gamePlay.Score.BeginningScore + "|" +
             gamePlay.Score.Lives + "|" +
             gamePlay.Score.BaddiesHit + "|" +
             gamePlay.Score.Shots + "|" +
             gamePlay.Baddies.NextPowerUpScore + "|" +
             gamePlay.Baddies.ShotInterval + "|" +
             gamePlay.Baddies.ShotSpeed + "|" +
             gamePlay.Baddies.Points + "|";
        
        string shipSave = "0|1";
        ShipCtrl ship = (ShipCtrl)UnityEngine.Object.FindObjectOfType(typeof(ShipCtrl)); //destroy ship
        if (ship)
        {
            shipSave = ship.WeaponType + "|" + ship.WeaponNumber;
        }
        PlayerPrefs.SetString("savedGame", strSave + shipSave);
    }
}
