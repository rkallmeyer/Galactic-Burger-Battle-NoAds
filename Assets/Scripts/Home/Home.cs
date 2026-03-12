using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Home : MonoBehaviour
{
    private Motd motd;
    //private string motdUrl = "https://www.brainboxdev.com/gbb/motd.aspx"; //need to get a secure cert to use this
    [SerializeField]
    private GameObject canvasPortrait;
    [SerializeField]
    private GameObject canvasLandscape;
    private bool playClicked = false;
    private bool wrongOrientation = false;
    [SerializeField]
    private GameObject flipArrows;
    [SerializeField]
    private GameObject countdown;
    private float startTime = -1;
    //private AdController adController; //removed for noads
   // [SerializeField]
    private GameObject lifeAwardedPanel;
    [SerializeField]
    private GameObject lifeAwardedPanelPrefab;
    //[SerializeField]
    private GameObject loading;
    //[SerializeField]
    private GameObject noNetwork;
    private const float noNetworkFadeSpeed = .5F; //lower numbers are slower
    private float noNetworkFadeTimer = 0;
    private const float noNetworkShowTime = 2;
    private float noNetworkShowTimer = -1;
    private TrophyController trophies;

    private void Awake()
    {
        Screen.orientation = ScreenOrientation.AutoRotation;
        
        flipArrows.SetActive(false);
        countdown.SetActive(false);
        //loading.SetActive(false);
        //noNetwork.SetActive(false);
        motd = new Motd();

        ManageInterface();

        //adController = new AdController(this); //removed for noads

        trophies = new TrophyController(Resources.Load("trophies").ToString());
    }

    private void Start()
    {
        loading = GameObject.Find("CanvasFull/ImageLoading");
        loading.SetActive(false);
        noNetwork = GameObject.Find("CanvasFull/ImageNoNetwork");
        noNetwork.SetActive(false);
        //Debug.Log("loading = " + loading.name);
        //Debug.Log("lifeAwardedPanel = " + lifeAwardedPanel);
        //Debug.Log("noNetwork = " + noNetwork.name);
    }

    // Update is called once per frame
    void Update()
    {
        if (playClicked)
        {
            if ((PlayerPrefs.HasKey("orientPortrait") && PlayerPrefs.GetInt("orientPortrait") == 1 && (Screen.orientation == ScreenOrientation.Portrait || 
                Screen.orientation == ScreenOrientation.PortraitUpsideDown)) || ((!PlayerPrefs.HasKey("orientPortrait") || PlayerPrefs.GetInt("orientPortrait") == 0)
                    && (Screen.orientation == ScreenOrientation.LandscapeLeft || Screen.orientation == ScreenOrientation.LandscapeRight))
            )
            {
                if (wrongOrientation)
                {
                    if (startTime == -1)
                    {
                        countdown.SetActive(true);
                        flipArrows.SetActive(false);
                        startTime = Time.time + 3;
                    }
                    else if (Time.time > startTime)
                    {
                        UnityEngine.SceneManagement.SceneManager.LoadScene("main");
                    }
                    else
                    { //show countdown
                        int intTmp = (int)Mathf.Round(startTime - Time.time);
                        countdown.transform.Find("Panel").Find("Text (TMP)").GetComponent<TextMeshProUGUI>().text = "Game Begins in " + intTmp;
                    }
                }
                else
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene("main");
                }
            }
            else
            {
                flipArrows.SetActive(true);
                wrongOrientation = true;
            }
        }
        else
        {
            ManageInterface();
        }
        if(noNetworkShowTimer != -1 && Time.time > noNetworkShowTimer)
        {
            noNetworkFadeTimer += Time.deltaTime * noNetworkFadeSpeed;
            noNetwork.GetComponent<UnityEngine.UI.Image>().color = Color.Lerp(Color.white, Color.clear, noNetworkFadeTimer);
            if(noNetwork.GetComponent<UnityEngine.UI.Image>().color == Color.clear)
            {
                noNetwork.SetActive(false);
                noNetwork.GetComponent<UnityEngine.UI.Image>().color = Color.white;
                noNetworkFadeTimer = 0;
                noNetworkShowTimer = 0;
            }
        }
    }

    //public void AdRewarded(IronSourcePlacement placement, IronSourceAdInfo info)
    //{
    //    Debug.Log("AdRewarded - loading.SetActive");
    //    //loading = GameObject.Find("CanvasFull/ImageLoading");
    //    //if (loading)
    //    //{
    //    //    loading.SetActive(false);
    //    //}
    //    loading.SetActive(false);

    //    Debug.Log("AdRewarded - trophies.Award");
    //    trophies.Award(50);
    //    Debug.Log("AdRewarded - lifeAwardedPanel.Toggle");
    //    lifeAwardedPanel.SetActive(true);

    //    Debug.Log("AdRewarded - Find CanvasLandscape/PanelButtons/ButtonExtra");
    //    //GameObject goTmp = GameObject.Find("CanvasLandscape/PanelButtons/ButtonExtra");
    //    //if (goTmp)
    //    //{
    //    //    goTmp.GetComponent<Button>().interactable = false;
    //    //}
    //    //Debug.Log("AdRewarded - Find CanvasPortrait/PanelButtons/ButtonExtra");
    //    //goTmp = GameObject.Find("CanvasPortrait/PanelButtons/ButtonExtra");
    //    //if (goTmp)
    //    //{
    //    //    goTmp.GetComponent<Button>().interactable = false;
    //    //}
    //    GameObject goTmp = GameObject.Find("CanvasLandscape");
    //    if (goTmp)
    //    {
    //        CheckExtraLifeButtonActive("CanvasLandscape");
    //    }
    //    goTmp = GameObject.Find("CanvasPortrait");
    //    if (goTmp)
    //    {
    //        CheckExtraLifeButtonActive("CanvasLandscape");
    //    }

    //    //ad rewarded, add life in PlayerPrefs
    //    PlayerPrefs.SetInt("StartExtraLife", 1);
    //}

    public void AdRewarded()
    {
        Debug.Log("Home.AdRewarded - loading.SetActive(false);");
        loading = GameObject.Find("CanvasFull/ImageLoading");
        if (loading)
        {
            loading.SetActive(false);
        }
        Debug.Log("Home.AdRewarded - lifeAwardedPanel = (GameObject)Instantiate(lifeAwardedPanelPrefab, goTmp.transform);");
        GameObject goTmp = GameObject.Find("CanvasFull");
        if(lifeAwardedPanel == null && GameObject.Find("CanvasFull/PanelLifeAwarded(Clone)") == null)
        {
            Debug.Log("Home.AdRewarded - instantiating panel");
            lifeAwardedPanel = (GameObject)Instantiate(lifeAwardedPanelPrefab, goTmp.transform);
        }
        else
        {
            Debug.Log("Home.AdRewarded - attempted to instantiate, but panel already exists");
        }
        
        Debug.Log("Home.AdRewarded - finding CheckExtraLifeButtonActive");
        goTmp = GameObject.Find("CanvasLandscape");
        if (goTmp)
        {
            CheckExtraLifeButtonActive("CanvasLandscape");
        }
        goTmp = GameObject.Find("CanvasPortrait");
        if (goTmp)
        {
            CheckExtraLifeButtonActive("CanvasLandscape");
        }
        PlayerPrefs.SetInt("StartExtraLife", 1);
    }

    public void TestShowRewardPanel()
    {
        GameObject goTmp = GameObject.Find("CanvasFull");
        lifeAwardedPanel = (GameObject)Instantiate(lifeAwardedPanelPrefab, goTmp.transform);
    }

    public void AdClosed()
    {
        loading = GameObject.Find("CanvasFull/ImageLoading");
        if (loading)
        {
            loading.SetActive(false);
        }
    }

    /*public void ShowRewardedVideo()
    {
        loading.SetActive(true);
        StartCoroutine(TryShowRewardedVideo());
    }

    IEnumerator TryShowRewardedVideo()
    {
        int cnt = 1;
        bool success = false;
        while(cnt <= 5 && success == false)
        {
            if (adController.ShowRewardVideo())
            {
                success = true;
            }
            yield return new WaitForSeconds(1);
            cnt++;
        }
        if(!success)
        {
            loading.SetActive(false);
            noNetwork.SetActive(true);
            noNetworkShowTimer = Time.time + noNetworkShowTime;
        }
    }*/ //removed for noads

    public void Play()
    {
        //if this is the first time every clicking "Play", load the tutorial
        if (PlayerPrefs.HasKey("tutorialAttempted"))
        {
            playClicked = true;
        }
        else
        {
            PlayerPrefs.SetInt("tutorialAttempted", 1);
            UnityEngine.SceneManagement.SceneManager.LoadScene("tutorial");
        }
    }

    public void Resume()
    {
        PlayerPrefs.SetInt("resumeSaved", 1);
        playClicked = true;
        trophies.Award(30); // To Be Continued
    }

    public void Tutorial()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("tutorial");
    }

    public void ToggleOrientation()
    {
        if(PlayerPrefs.GetInt("orientPortrait") == 1)
        {
            PlayerPrefs.SetInt("orientPortrait", 0);
        }
        else
        {
            PlayerPrefs.SetInt("orientPortrait", 1);
        }
        //wrongOrientation = false;
    }

    void CheckExtraLifeButtonActive(string canvasName)
    {
        if (PlayerPrefs.HasKey("StartExtraLife") && PlayerPrefs.GetInt("StartExtraLife") == 1)
        {
            GameObject goTmp = GameObject.Find(canvasName + "/PanelButtons/ButtonExtra");
            if (goTmp)
            {
                goTmp.GetComponent<Button>().interactable = false;
            }
        }
    }

    void ManageInterface()
    {
        if (Screen.width > Screen.height)
        {
            canvasPortrait.SetActive(false);
            canvasLandscape.SetActive(true);
            motd.Show(canvasLandscape);
            CheckExtraLifeButtonActive("CanvasLandscape");
        }
        else
        {
            canvasLandscape.SetActive(false);
            canvasPortrait.SetActive(true);
            motd.Show(canvasPortrait);
            CheckExtraLifeButtonActive("CanvasPortrait");
        }
        

        //turn play/resume buttons off on the home screen if there is a saved game
        if (PlayerPrefs.HasKey("savedGame") && PlayerPrefs.GetString("savedGame").Length != 0)
        {
            GameObject goTmp = GameObject.Find("ButtonPlay");
            if (goTmp != null)
            {
                goTmp.SetActive(false);
            }
            goTmp = GameObject.Find("ButtonResPlay");
            if (goTmp != null)
            {
                goTmp.SetActive(true);
            }
            goTmp = GameObject.Find("ButtonResResume");
            if (goTmp != null)
            {
                goTmp.SetActive(true);
            }
        }
        else
        {
            GameObject goTmp = GameObject.Find("ButtonPlay");
            if (goTmp != null)
            {
                goTmp.SetActive(true);
            }
            goTmp = GameObject.Find("ButtonResPlay");
            if (goTmp != null)
            {
                goTmp.SetActive(false);
            }
            goTmp = GameObject.Find("ButtonResResume");
            if (goTmp != null)
            {
                goTmp.SetActive(false);
            }
        }
    }
}
