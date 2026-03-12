using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GamePlay : MonoBehaviour
{
    [SerializeField]
    private GameObject shipSpawn; //the ship spawning prefab
    [SerializeField]
    private GameObject gameWon; //the model displayed when the game has been won
    public Defaults Defaults { get; private set; }
    public Settings Settings { get; private set; }
    private bool gameInitialized = false;
    public Interface Interface { get; private set; }
    public Score Score { get; private set; }
    public TrophyController Trophies{ get; private set; }
    public ScreenMessage ScreenMessage { get; private set; }
    [SerializeField]
    private GameObject powerSound; //the power dound prefab
    public BaddiesController Baddies { get; private set; }
    [SerializeField]
    private GameObject[] baddyParents; //the collection of baddy parents
    [SerializeField]
    private GameObject[] bossParents;  //the collection of boss parents
    [SerializeField]
    private GameObject bossMusicPrefab; //the background music prefab
    private GameObject bossMusic; //the instance of boss music
    public int[] NumBosses; //the number of bosses that appear on each level
    public GameObject BaddyShot; //the prefab for the baddy shot
    public GameObject[] PowerUps; //the powerUp packet prefabs
    public GameObject PowerUpEnergy; //the energy packet prefab
    private GameObject explode; //the current explode Object
    private AudioSource effects; //the audioSource for playing effects
    [SerializeField]
    private AudioClip baddySplat; //the baddy explosion sound
    [SerializeField]
    private AudioClip tada; //the tada sound (message display or new life)
    public bool FirePressed { get; private set; } = false; //is the fire button pressed?
    public bool LeftPressed { get; private set; } = false; //is the left button pressed?
    public bool RightPressed { get; private set; } = false; //is the right button pressed?
    public GameObject gameOverPanel; //the panel that is displayed when the game is over
    [SerializeField]
    private GameObject loading; //shows when showing an interstitial ad
    [SerializeField]
    private GameObject noNetwork; //shows when an interstitial ad cound not be displayed
    //private AdController adController;//removed for noads
    private bool ShowingInterstitial = false;
    private bool ShowInterstitialSuccess;
    public int LevelAdFrequency
    {
        get
        {
            //return adController.LevelAdFrequency;
            return 0; //removed for noads
        }
    }

    public Power Power { get; private set; }
    public GameStateBase GameState; //this is public so that it is possible to get the name of the current state GameState.Name
    private List<GameStateBase> gameStates = new List<GameStateBase>
    {
        new GameStateWon(),
        new GameStateOver(),
        new GameStateLevelEnd(),
        new GameStateLevelStart(),
        new GameStatePlaying(),
        new GameStateShowingAd()
    };

    private void Awake()
    {
        Defaults = new Defaults();
        Trophies = new TrophyController(Resources.Load("trophies").ToString(), this);
        Settings = GetComponent<Settings>();
        Interface = GetComponent<Interface>();
        effects = transform.Find("effectsSound").GetComponent<AudioSource>();
        AudioListener.pause = false;
        loading.SetActive(false);
        noNetwork.SetActive(false);
        //adController = new AdController(this); //removed for noads
    }

    // Update is called once per frame
    void Update()
    {
        if (gameInitialized)
        {
            GameState.UpdateState(this);
        }
        else if(Interface.PlayArea != Rect.zero)
        {
            Score = new Score(this);
            ScreenMessage = new ScreenMessage(this);
            Power = new Power(this, powerSound);
            //Baddies = new BaddiesController(this, bossParents, numBosses, baddyParents);
            Baddies = new BaddiesController(this, bossParents, baddyParents);
            gameInitialized = true;

            GameState = gameStates.Single(s => s.GetType().Name == typeof(GameStateLevelStart).Name);
            GameState.EnterState(this);
        }
    }

    public void SwitchState(Type gameStateType)
    {
        if(typeof(GameStateBase).IsAssignableFrom(gameStateType))
        {
            //if(typeof(GameStateLevelStart).IsAssignableFrom(gameStateType) && Score.Level == 2)
            //{ //remove this if statement when done testing gamewon
            //    GameState = gameStates.Single(s => s.GetType().Name == typeof(GameStateWon).Name);
            //    GameState.EnterState(this);
            //}
            //else
            //{
                GameState = gameStates.Single(s => s.GetType().Name == gameStateType.Name);
                GameState.EnterState(this);
            //}
            
            
        }
        else
        {
            Debug.Log("argument, " + gameStateType.ToString() + ",  was not a valid GameStateBase. GameState not changed!");
        }
    }

    public void BossMusicVolume(float newVol, bool fadingIn)
    {
        if (fadingIn)
        {
            if (Settings.MusicOn)
            {
                if (!bossMusic)
                {
                    bossMusic = (GameObject)Instantiate(bossMusicPrefab, transform);
                    bossMusic.GetComponent<AudioSource>().mute = !Settings.MusicOn;
                }
                GetComponent<AudioSource>().volume = .5f - newVol;
                bossMusic.GetComponent<AudioSource>().volume = newVol;
            }
        }
        else
        {
            GetComponent<AudioSource>().volume = newVol;
            if (bossMusic)
            {
                bossMusic.GetComponent<AudioSource>().volume = .5f - newVol;
                if (newVol <= 0)
                {
                    Destroy(bossMusic);
                }
            }
        }
    }

    public void SpawnShip()
    {
        GameObject.Instantiate(shipSpawn, new Vector3(Interface.PlayArea.x, Interface.PlayArea.y + .5f, 0), Quaternion.Euler(0, 180, 0));
    }

    public void Save(GameObject okayPanel)
    {
        Defaults.Save(this);
        GameObject goTmp = okayPanel.transform.Find("Panel").gameObject;
        TextMeshProUGUI text = goTmp.transform.Find("Text (TMP)").GetComponent<TextMeshProUGUI>();
        text.text = "Save Successful!";
        okayPanel.GetComponent<AnimateMenu>().Toggle();
    }

    public void Quit(GameObject confirmPanel)
    {
        if(confirmPanel.GetComponent<AnimateMenu>() != null)
        {
            confirmPanel.GetComponent<AnimateMenu>().Toggle();
        }
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("home");
        }
    }

    public void QuitAfterNetworkFail()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("home");
    }

    public void PlayAgain()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("main");
    }

    public GameObject ExplodeBaddy(Vector3 position)
    {
        GameObject retVal = (GameObject)Instantiate(explode, position, Quaternion.Euler(0, 180, 0));
        PlayExplodeSound();
        return retVal;
    }

    public void SetExplode(GameObject go)
    {
        explode = go;
    }

    private void PlayExplodeSound()
    {
        if (Settings.FxOn)
        {
            effects.PlayOneShot(baddySplat, 1f);
        }
    }

    public void PlayTadaSound()
    {
        if (Settings.FxOn)
        {
            effects.PlayOneShot(tada, 1f);
        }
    }

    public void ButtonDown(GameObject go)
    {
        switch (go.name)
        {
            case "ButtonFire":
                if (GameState.Name == "Playing")
                { //prevents firing unless the GameState is Playing
                    FirePressed = true;
                }  
                break;
            case "ButtonLeft":
                LeftPressed = true;
                break;
            case "ButtonRight":
                RightPressed = true;
                break;
        }
    }

    public void ButtonUp(GameObject go)
    {
        switch (go.name)
        {
            case "ButtonFire":
                FirePressed = false;
                break;
            case "ButtonLeft":
                LeftPressed = false;
                break;
            case "ButtonRight":
                RightPressed = false;
                break;
        }
    }

    public void FireButtonUp()
    {
        FirePressed = false;
    }

    /*public void ShowInterstitial()
    {
        ShowInterstitialSuccess = false;
        ShowingInterstitial = true;
        loading.SetActive(true);
        StartCoroutine(TryShowInterstitial());
    }

    public void RetryInterstitial()
    {
        noNetwork.SetActive(false);
        ShowInterstitial();
    }

    IEnumerator TryShowInterstitial()
    {
        int cnt = 1;
        bool success = false;
        while (cnt <= 5 && success == false)
        {
            Debug.Log("ShowInterstitial attempt = " + cnt + ", Time = " + Time.time);
            if (adController.ShowInterstitial(cnt))
            {
                success = true;
                ShowInterstitialSuccess = true;
            }
            //yield return new WaitForSeconds(1);
            yield return new WaitForSecondsRealtime(1);
            cnt++;
        }
        if (!success)
        {
            loading.SetActive(false);
            noNetwork.SetActive(true);
        }
    }*/  //removed for noads

    public void OnFocusFromInterstitialAd()
    {
        if (ShowInterstitialSuccess)
        {
            ShowingInterstitial = false;
            ShowInterstitialSuccess = false;
            loading.SetActive(false);
            SwitchState(typeof(GameStateLevelStart));
        }
    }

    /*public void InterstitialAdClosed(IronSourceAdInfo info = null)
    {
        ShowingInterstitial = false;
        //if (loading)
        //{
        //    loading.SetActive(false);
        //}
        //else //got an error in log-cat that there was a null reference
        //{ //if it got lost some how, find it again
        //    loading = GameObject.Find("CanvasFull/ImageLoading").gameObject;
        //    if (loading)
        //    {
        //        loading.SetActive(false);
        //    }
        //    //if it can't be found, then it's not active and doesn't need to be hidden
        //}
        loading = GameObject.Find("CanvasFull/ImageLoading");
        if (loading)
        {
            loading.SetActive(false);
        }
        
        SwitchState(typeof(GameStateLevelStart));
    }*/

    public GameObject SpawnGameWon()
    {
        GameObject goTmp = (GameObject)Instantiate(gameWon);
        return goTmp;
    }
}
