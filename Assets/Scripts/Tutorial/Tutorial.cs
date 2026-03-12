using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public Settings Settings { get; private set; }
    private bool gameInitialized = false;
    public Interface Interface { get; private set; }
    public bool FirePressed { get; private set; } = false; //is the fire button pressed?
    public bool LeftPressed { get; private set; } = false; //is the left button pressed?
    public bool RightPressed { get; private set; } = false; //is the right button pressed?
    public bool BaddyMove { get; private set; } = true; //can the baddy move?
    private bool playerUseButtons = false; //can the player use the buttons?
    [SerializeField]
    private GameObject messagePanelObject;
    private TextMeshProUGUI messageText;
    private AnimateMenu messagePanel;
    private GameObject nextButton;
    private TextMeshProUGUI nextButtonText;
    private GameObject nextButtonArrow;
    [SerializeField]
    private GameObject shipSpawn; //the ship spawning prefab
    public GameObject baddy; //the baddy prefab
    [SerializeField]
    private GameObject explode;
    [SerializeField]
    private AudioClip baddySplat; //the baddy explosion sound
    private AudioSource effects; //the audioSource for playing effects
    private int origFireButtonRight; //the PlayerPrefs("fireButtonRight") entering the tutorial, this is here so it can be reset upon exiting

    public TutStateBase TutState; //the current state
    private List<TutStateBase> tutStates = new List<TutStateBase>
    {
        new TutStateOrient(),
        new TutStateMoveLeft(),
        new TutStateMoveRight(),
        new TutStateFire(),
        new TutStateSwap(),
    };

    private void Awake()
    {
        if (PlayerPrefs.HasKey("fireButtonRight") && PlayerPrefs.GetInt("fireButtonRight") == 0)
        {
            origFireButtonRight = 0;
            PlayerPrefs.SetInt("fireButtonRight", 1);
        }
        else
        {
            origFireButtonRight = 1;
        }
        Settings = GetComponent<Settings>();
        Interface = GetComponent<Interface>();
        effects = transform.Find("effectsSound").GetComponent<AudioSource>();
        AudioListener.pause = false;
        if (Screen.orientation == ScreenOrientation.Portrait || Screen.orientation == ScreenOrientation.PortraitUpsideDown)
        {
            PlayerPrefs.SetInt("orientPortrait", 1);
        }
        else
        {
            PlayerPrefs.SetInt("orientPortrait", 0);
        }

        messagePanel = messagePanelObject.GetComponent<AnimateMenu>();
        messageText = messagePanelObject.transform.Find("Panel/Text").gameObject.GetComponent<TextMeshProUGUI>();
        nextButton = messagePanelObject.transform.Find("Panel/ButtonNext").gameObject;
        nextButtonText = nextButton.transform.Find("Text").gameObject.GetComponent<TextMeshProUGUI>();
        nextButtonArrow = nextButton.transform.Find("Image").gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameInitialized)
        {
            TutState.UpdateState(this);
        }
        else if (Interface.PlayArea != Rect.zero)
        {
            gameInitialized = true;

            TutState = tutStates.Single(s => s.GetType().Name == typeof(TutStateOrient).Name);
            TutState.EnterState(this);
        }
    }

    public void SwitchState(Type tutStateType)
    {
        if (typeof(TutStateBase).IsAssignableFrom(tutStateType))
        {
            TutState = tutStates.Single(s => s.GetType().Name == tutStateType.Name);
            TutState.EnterState(this);
        }
        else
        {
            Debug.Log("Tutorial.SwitchState did not have a valid TutStateBase. TutState not changed!");
        }
    }

    public void ShowMessage(string text, bool showButton = true)
    {
        if (messagePanel.Moving)
        {
            StartCoroutine(WaitForMessageAnimation(text, showButton));
        }
        else
        {
            if (showButton)
            {
                nextButtonText.text = "Next >";
                nextButtonArrow.SetActive(true);
                nextButton.SetActive(true);
            }
            else
            {
                nextButton.SetActive(false);
            }
            messageText.text = text;
            messagePanel.Toggle();
        }
    }

    public void ShowMessage(string text, string buttonText)
    {
        if (messagePanel.Moving)
        {
            StartCoroutine(WaitForMessageAnimation(text, buttonText));
        }
        else
        {
            nextButtonText.text = buttonText;
            nextButtonArrow.SetActive(false);
            nextButton.SetActive(true);
            messageText.text = text;
            messagePanel.Toggle();
        }
    }

    private IEnumerator WaitForMessageAnimation(string text, string buttonText)
    {
        yield return new WaitForSeconds(1);
        ShowMessage(text, buttonText);

    }

    private IEnumerator WaitForMessageAnimation(string text, bool showButton)
    {
        yield return new WaitForSeconds(1);
        ShowMessage(text, showButton);
    }

    public void Skip()
    {
        PlayerPrefs.SetInt("tutorialAttempted", 1);
        PlayerPrefs.SetInt("fireButtonRight", origFireButtonRight);
        UnityEngine.SceneManagement.SceneManager.LoadScene("home");
    }

    public void Next()
    {
        messagePanel.Toggle();
        TutState.NextStep(this);
    }

    public void SpawnShip()
    {
        GameObject.Instantiate(shipSpawn, new Vector3(Interface.PlayArea.x, Interface.PlayArea.y + .5f, 0), Quaternion.Euler(0, 180, 0));
        //spawn baddy
        float baddyX = Interface.PlayArea.min.x - Interface.PlayArea.width;
        float baddyY = Interface.PlayArea.y + Interface.PlayArea.height * .7f; //half screen
        float xSpace = Interface.PlayArea.width / 5f;
        GameObject.Instantiate(baddy, new Vector3(baddyX, baddyY, 0), Quaternion.Euler(0, 180, 0));
        baddyX += xSpace;
        baddyX += xSpace;
        GameObject.Instantiate(baddy, new Vector3(baddyX, baddyY, 0), Quaternion.Euler(0, 180, 0));
    }

    public void FireButtonUp()
    {
        FirePressed = false;
    }

    public void ButtonDown(GameObject go)
    {
        if (playerUseButtons)
        {
            switch (go.name)
            {
                case "ButtonFire":
                    if(TutState.Name == "Fire")
                    {
                        FirePressed = true;
                        TutState.NextStep(this);
                    }
                    break;
                case "ButtonLeft":
                    if(TutState.Name == "MoveLeft" || TutState.Name == "Fire")
                    {
                        LeftPressed = true;
                        if (TutState.Name == "MoveLeft")
                        {
                            TutState.NextStep(this);
                        }
                    }
                    break;
                case "ButtonRight":
                    if(TutState.Name == "MoveRight" || TutState.Name == "Fire")
                    {
                        RightPressed = true;
                        if (TutState.Name == "MoveRight")
                        {
                            TutState.NextStep(this);
                        }
                    }
                    break;
            }
        }
    }

    public void ButtonUp(GameObject go)
    {
        if (playerUseButtons)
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
    }

    public void ShowButtonPressed(string buttonName)
    {
        switch (buttonName)
        {
            case "ButtonFire":
                FirePressed = true;
                break;
            case "ButtonLeft":
                LeftPressed = true;
                break;
            case "ButtonRight":
                RightPressed = true;
                break;
        }
    }

    public void ShowButtonUp(string buttonName)
    {
        switch (buttonName)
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

    public void AllowPlayerToUseButtons(bool val)
    {
        playerUseButtons = val;
    }

    public void RegisterShot(Transform baddyTransform)
    {
        Instantiate(explode, baddyTransform.position, Quaternion.Euler(0, 180, 0));
        effects.PlayOneShot(baddySplat, 1f);
        TutState.NextStep(this);
    }
}
