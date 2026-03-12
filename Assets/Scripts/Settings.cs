using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class Settings : MonoBehaviour
{
    [SerializeField]
    private GameObject[] canvasesToEnable;
    public bool OrientPortrait { get; private set; } = false;
    public bool FireButtonRight { get; private set; } = true;
    public int NumLeftRightChanged { get; private set; } = 0;
    public bool MusicOn { get; private set; } = true;
    public bool FxOn { get; private set; } = true;
    public bool Paused { get; private set; } = false;
    private GamePlay gamePlay;
    //private bool gameStarted = false; //flag used because OnApplicationFocus(bool focus) runs when the game first starts, need to skip doing anything on this call
    [SerializeField]
    private GameObject pausePanel; //the pause menu so that it can be displayed when the app loses focus

    private void Awake()
    {
        if (canvasesToEnable.Length != 0)
        {
            for (int i = 0; i < canvasesToEnable.Length; i++)
            {
                canvasesToEnable[i].SetActive(true);
                if (canvasesToEnable[i].name == "CanvasMenu")
                {
                    pausePanel = canvasesToEnable[i].transform.Find("Panel").gameObject;
                }
            }
        }
        InitOptions();
    }
    // Start is called before the first frame update
    void Start()
    {
        if (GetComponent<GamePlay>())
        {
            gamePlay = GetComponent<GamePlay>();
        }
        if (PlayerPrefs.HasKey("fireButtonRight") && PlayerPrefs.GetInt("fireButtonRight") == 0)
        {
            GameObject goTmp = GameObject.Find("CanvasMenu/Panel/Panel/ButtonFireLoc").gameObject;
            goTmp = goTmp.transform.Find("Text (TMP)").gameObject;
            goTmp.GetComponent<TextMeshProUGUI>().text = "Fire Button: Left";
            FireButtonRight = false;
        }
    }

    private void OnApplicationFocus(bool focus)
    { //pauses the game when the app doesn't have focus
        if(gamePlay && gamePlay.GameState.Name != "ShowingAd" && !focus && !Paused)
        //if(gamePlay && !focus && !Paused)
        {
            Paused = true;
            AudioListener.pause = true;
            //show the menuPanel without the animation from Toggle()
            pausePanel.SetActive(true);
            pausePanel.GetComponent<AnimateMenu>().TurnOn();
        }
        //else if(gamePlay && gamePlay.GameState.Name == "ShowingAd" && focus)
        //{
        //    //focus is back from showing an interstitial ad
        //    //sometimes the IronSourceInterstitialEvents.onAdClosedEvent doesn't fire after the ad has been viewed for a long time
        //    gamePlay.OnFocusFromInterstitialAd();
        //}
    }

    public void Pause(GameObject menuPanel)
    {
        Paused = !Paused;
        AudioListener.pause = Paused;
        menuPanel.GetComponent<AnimateMenu>().Toggle();
        if(Paused && gamePlay)
        {
            gamePlay.Trophies.CheckPause();
        }
    }

    public void Toggle(GameObject textIn)
    {
        string[] arrTmp = textIn.GetComponent<TextMeshProUGUI>().text.Split(":");
        string val = "";
        switch (arrTmp[0])
        {
            case "Orientation":
                OrientPortrait = !OrientPortrait;
                val = OrientPortrait ? "Portrait" : "Landscape";
                PlayerPrefs.SetInt("orientPortrait", OrientPortrait ? 1 : 0);
                break;
            case "Fire Button":
                FireButtonRight = !FireButtonRight;
                val = FireButtonRight ? "Right" : "Left";
                PlayerPrefs.SetInt("fireButtonRight", FireButtonRight ? 1 : 0);
                if (gamePlay)
                {
                    gamePlay.Interface.SwapFireButtonLocation();
                }
                break;
            case "Music":
                MusicOn = !MusicOn;
                val = MusicOn ? "On" : "Off";
                PlayerPrefs.SetInt("musicOn", MusicOn ? 1 : 0);
                if (gameObject.GetComponent<AudioSource>())
                {
                    gameObject.GetComponent<AudioSource>().mute = !MusicOn;
                }
                if (GameObject.Find("BossMusic(Clone)") && GameObject.Find("BossMusic(Clone)").GetComponent<AudioSource>())
                {
                    GameObject.Find("BossMusic(Clone)").GetComponent<AudioSource>().mute = !MusicOn;
                }
                break;
            case "Sound Effects":
                FxOn = !FxOn;
                val = FxOn ? "On" : "Off";
                PlayerPrefs.SetInt("fxOn", FxOn ? 1 : 0);
                if(gamePlay && !FxOn)
                {
                    gamePlay.Power.DestroySound();
                }
                break;
        }
        textIn.GetComponent<TextMeshProUGUI>().text = arrTmp[0] + ": " + val;
    }

    private void InitOptions()
    {
        Transform panel = transform;
        foreach(GameObject go in canvasesToEnable)
        {
            if(go.name == "CanvasMenu")
            {
                panel = go.transform.Find("Panel/Panel").transform;
            }
        }

        if (PlayerPrefs.HasKey("orientPortrait") && PlayerPrefs.GetInt("orientPortrait") == 1)
        {
            Transform transTmp = panel.Find("ButtonOrient");
            if(transTmp != null)
            {
                Toggle(transTmp.Find("Text (TMP)").gameObject);
            }
        }
        if (PlayerPrefs.HasKey("fireButtonLeft") && PlayerPrefs.GetInt("fireButtonLeft") == 0)
        {
            Toggle(panel.Find("ButtonFireLoc").transform.Find("Text (TMP)").gameObject);
        }
        if (PlayerPrefs.HasKey("musicOn") && PlayerPrefs.GetInt("musicOn") == 0 )
        {
            Toggle(panel.Find("ButtonMusic").transform.Find("Text (TMP)").gameObject);
        }
        if (PlayerPrefs.HasKey("fxOn") && PlayerPrefs.GetInt("fxOn") == 0)
        {
            Toggle(panel.Find("ButtonFx").transform.Find("Text (TMP)").gameObject);
        }
    }
}

