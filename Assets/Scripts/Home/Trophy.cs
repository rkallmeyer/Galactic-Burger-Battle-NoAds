using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Trophy
{
    //write some getters and setters

    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    private Sprite _sprite;
    public bool Awarded { get; private set; } = false;
    private UnityEngine.UI.Image _targetImage;
    private TrophyController _trophyController;
    //private string url = "https://brainboxdev.com/gbb/images/";

    public Trophy(TrophyController controller, string[] parsed, int isAwarded)
    {
        //string[] parsed = strIn.Split('\t');
        if(parsed.Length < 4)
        {
            Debug.Log("MALFORMED LINE IN trophies.txt - " + parsed[0] + " - length = " + parsed.Length);
        }
        Id = System.Convert.ToInt32(parsed[0]);
        Name = parsed[1];
        Description = parsed[2];
        string picUrl = parsed[3];
        if(isAwarded == 1)
        {
            Awarded = true;
        }
        _trophyController = controller;
        if(picUrl.Length != 0)
        {
            //get image from the web
        }
    }

    public void Award()
    {
        if (PlayerPrefs.HasKey("trophiesAwarded") && !Awarded)
        {
            PlayerPrefs.SetString("trophiesAwarded", PlayerPrefs.GetString("trophiesAwarded") + "|" + Id + "-1");
            Awarded = true;
        }
        else
        {
            PlayerPrefs.SetString("trophiesAwarded", Id + "-1");
        }
        Awarded = true;
    }
}
