using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class TrophyDisplay : MonoBehaviour
{
    private List<GameObject> displayedTrophies = new List<GameObject>();
    [SerializeField]
    private GameObject TrophyPrefab;
    private TrophyController trophyController;

    private void Awake()
    {
        trophyController = new TrophyController(Resources.Load("trophies").ToString());
    }

    // Update is called once per frame
    void Update()
    {
        if(displayedTrophies.Count == 0)
        {
            DisplayTrophies();
        }
    }

    private void DisplayTrophies()
    {
        GameObject goTmp;
        UnityEngine.UI.Image imgTmp;
        int cntAwarded = 0;
        int cnt = 0;
        Transform content = gameObject.transform.Find("ScrollViewTrophies/Viewport/Content");
        foreach (Trophy trophy in trophyController.Trophies)
        {
            goTmp = (GameObject)Instantiate(TrophyPrefab, content);
            goTmp.transform.Find("TextTitle").gameObject.GetComponent<TextMeshProUGUI>().text = trophy.Name;
            if (trophy.Awarded)
            {
                goTmp.transform.Find("TextDescription").gameObject.GetComponent<TextMeshProUGUI>().text = trophy.Description;
                imgTmp = goTmp.transform.Find("Image/Image").gameObject.GetComponent<UnityEngine.UI.Image>();
                imgTmp.color = Color.white;
                cntAwarded++;
            }
            else
            {
                goTmp.transform.Find("TextTitle").gameObject.GetComponent<TextMeshProUGUI>().color = Color.gray;
                goTmp.transform.Find("TextDescription").gameObject.SetActive(false);
            }
            cnt++;
            if (cnt == trophyController.Trophies.Count)
            {
                goTmp.transform.Find("borderBot").gameObject.SetActive(false);
            }
            displayedTrophies.Add(goTmp);
        }
        //set text at top of screen
        TextMeshProUGUI textTrophies = gameObject.transform.Find("TextTrophies").GetComponent<TextMeshProUGUI>();
        textTrophies.text = cntAwarded + " of " + cnt + " Achievements Earned";
    }
}
