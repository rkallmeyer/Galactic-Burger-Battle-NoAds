using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using System.Text;
using System.Net.Sockets;

public class HiScore
{
    private const string itemSeparator = "|";
    private const string valueSeparator = "_";
    public int Score { get; private set; }
    public string Date { get; private set; }
    public int Level { get; private set; }

    public HiScore(string[] vals)
    {
        Score = Convert.ToInt32(vals[0]);
        Date = vals[1];
        Level = Convert.ToInt32(vals[2]);
    }

    public HiScore(int _score, string _date, int _level)
    {
        Score = _score;
        Date = _date;
        Level = _level;
    }

    public static List<HiScore> Parse(string key)
    {
        List<HiScore> retVal = new();
        if (PlayerPrefs.HasKey(key))
        {
            string[] arrItems = PlayerPrefs.GetString(key).Split(itemSeparator);
            for(int i = 0;i < arrItems.Length; i++)
            {
                //retVal.Add(new HiScore(arrItems[i].Split(valueSeparator)));
                //won't add items that aren't in the correct format
                //score_date_level
                string[] arrVals = arrItems[i].Split(valueSeparator);
                if (arrVals.Length == 3 && int.TryParse(arrVals[0], out _) && int.TryParse(arrVals[2], out _))
                {
                    retVal.Add(new HiScore(arrVals));
                }
            }
        }
        return retVal;
    }

    public static void Commit(string key, List<HiScore> scores)
    {
        StringBuilder sb = new StringBuilder();
        int cnt = 0;
        scores = scores.OrderBy(s => s.Score).Reverse().ToList();
        foreach(HiScore score in scores)
        {
            if(cnt != 0)
            {
                sb.Append(itemSeparator);
            }
            sb.Append(score.Score + valueSeparator + score.Date + valueSeparator + score.Level);
            cnt++;
        }
        PlayerPrefs.SetString(key, sb.ToString());
    }
}
