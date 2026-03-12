using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HiScoresDisplay : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Transform content = gameObject.transform.Find("ScrollViewTrophies/Viewport/Content").transform;

        AddLine(content, "Hi Scores", 45, true);

        List<HiScore> hiScores = HiScore.Parse("hiScores");
        if(hiScores.Count == 0)
        {
            AddLine(content, "There are currently no hi scores.", 36);
        }
        else
        {
            AddLine(content, new string[] { "Rank", "Score", "Level", "Date"}, 36, true);
            int rank = 1;
            foreach(HiScore hi in hiScores)
            {
                AddLine(content, new string[] { "#" + rank, hi.Score.ToString(), hi.Level.ToString(), hi.Date}, 30);
                rank++;
            }
        }

        AddLine(content, " ", 45);
        AddLine(content, "Hi Accuracies", 45, true);

        List<HiScore> hiAcc = HiScore.Parse("hiAccuracy");
        if(hiAcc.Count == 0)
        {
            AddLine(content, "There are currently no hi accuracies.", 36);
        }
        else
        {
            AddLine(content, new string[] { "Rank", "Percentage", "Level", "Date"}, 36, true);
            int rank = 1;
            foreach(HiScore hi in hiAcc)
            {
                AddLine(content, new string[] { "#" + rank, hi.Score.ToString(), hi.Level.ToString(), hi.Date}, 30);
                rank++;
            }
        }
    }

    private void AddLine(Transform parent, string text, int fontSize, bool isBold = false)
    {
        AddLine(parent, new string[] { text }, fontSize, isBold);
    }

    private void AddLine(Transform parent, string[] text, int fontSize, bool isBold = false)
    {
        GameObject goTmp = new GameObject();
        goTmp.AddComponent<HorizontalLayoutGroup>();
        goTmp.GetComponent<HorizontalLayoutGroup>().childControlWidth = true;
        GameObject rowParent = (GameObject)Instantiate(goTmp, parent);
        Destroy(goTmp); //if the temporary gameObject isn't destroyed, it appears in the scene
        rowParent.name = "RowParent";
        rowParent.GetComponent<RectTransform>().sizeDelta = new Vector2(rowParent.GetComponent<RectTransform>().sizeDelta.x, 50);

        GameObject wrapper;
        for(int i = 0;i < text.Length;i++)
        {
            goTmp = new GameObject();
            wrapper = (GameObject)Instantiate(goTmp, rowParent.transform);
            Destroy(goTmp); //if the temporary gameObject isn't destroyed, it appears in the scene
            wrapper.AddComponent<RectTransform>();
            wrapper.GetComponent<RectTransform>().sizeDelta = new Vector2(wrapper.GetComponent<RectTransform>().sizeDelta.y, 50);
            wrapper.name = "wrapper";
            goTmp = new GameObject();
            goTmp.AddComponent<TextMeshProUGUI>();
            goTmp.GetComponent<TextMeshProUGUI>().text = text[i];
            goTmp.GetComponent<TextMeshProUGUI>().fontSize = fontSize;
            goTmp.GetComponent<TextMeshProUGUI>().horizontalAlignment = HorizontalAlignmentOptions.Center;
            goTmp.GetComponent<TextMeshProUGUI>().enableWordWrapping = false;
            if (isBold)
            {
                goTmp.GetComponent<TextMeshProUGUI>().fontStyle = TMPro.FontStyles.Bold;
            }
            Instantiate(goTmp, wrapper.transform);
            Destroy(goTmp); //if the temporary gameObject isn't destroyed, it appears in the scene
        }
    }
}
