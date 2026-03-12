using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Power
{
    private GamePlay gamePlay;
    private UnityEngine.UI.Slider meter; //the slider that shows current power
    private UnityEngine.UI.Image background; //the background to the slider
    private Color origClr; //the original color of the background, used to flash it
    public float Value { get; private set; }
    public bool AddEnergy { get; private set; } = false; //has an energy packet been collided with?
    public bool PoweringUp { get; private set; } = true;
    public bool Counting { get; private set; } = false; //is the meter counting down
    private GameObject soundPrefab; //the sound prefab
    private AudioSource sound; //the AudioSource of the currently instantiated soundPrefab
    public Power(GamePlay _gamePlay, GameObject _soundPrefab)
    {
        gamePlay = _gamePlay;
        soundPrefab = _soundPrefab;

        if (gamePlay.Interface.Canvas.name == "CanvasPortrait")
        {
            meter = gamePlay.Interface.Canvas.transform.Find("PanelTop/Slider").GetComponent<UnityEngine.UI.Slider>();
        }
        else if(gamePlay.Interface.Canvas.name == "CanvasLandscape" || gamePlay.Interface.Canvas.name == "CanvasLandscapeSquare")
        {
            meter = gamePlay.Interface.Canvas.transform.Find("PanelRight/Slider").GetComponent< UnityEngine.UI.Slider>();
        }
        else
        {
            meter = gamePlay.Interface.Canvas.transform.Find("Slider").GetComponent<UnityEngine.UI.Slider>();
        }

        background = meter.transform.Find("Background").GetComponent<UnityEngine.UI.Image>();
        origClr = background.color;
    }

    public void EnergyPacketCollided()
    {
        AddEnergy = true;
    }
    
    private void InstantiateSound()
    {
        if (gamePlay.Settings.FxOn && sound == null)
        {
            sound = GameObject.Instantiate(soundPrefab).GetComponent<AudioSource>();
        }
    }

    private void PitchSound(float pitch = 0)
    {
        if(sound != null)
        {
            if(pitch == 0 && Value > 0)
            {
                sound.pitch = .01f * Value;
            }
            else
            {
                sound.pitch = pitch;
            }
        }
    }

    public void PowerUpOrDown(float newValue)
    {
        background.color = origClr;
        PoweringUp = true;
        InstantiateSound();
        if(newValue < 100)
        {
            Value = newValue;
            meter.value = Value;
            PitchSound();
        }
    }

    public void PowerUpDone(bool powerDown = false)
    {
        if (powerDown)
        {
            Value = 0;
        }
        else
        {
            Value = 100;
        }
        meter.value = Value;
        DestroySound();
        PoweringUp = false;
    }

    public void Flash(float val)
    {
        InstantiateSound();
        background.color = Color.Lerp(origClr, Color.clear, val);
        PitchSound(6 * background.color.a);
    }

    public void ShowNormal()
    {
        DestroySound();
        background.color = origClr;
    }

    public void Set(float newValue, bool addedEnergy)
    {
        Value = newValue;
        meter.value = Value;
        if (addedEnergy)
        {
            AddEnergy = false;
        }
    }

    public void DestroySound()
    {
        if(sound != null)
        {
            GameObject.Destroy(sound.gameObject);
            sound = null;
        }

    }
}
