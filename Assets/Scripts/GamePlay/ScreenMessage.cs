using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using UnityEngine;

public class ScreenMessage
{
    private GamePlay gamePlay;
    private TextMeshProUGUI text;
    private UnityEngine.UI.Image textParent = null;
    private Color textParentOrigColor;
    private List<string> queue = new List<string>();
    private const float fadeSpeed = .75f; //how long does it take to fade out?
    private const float showTime = 5f; //how long is the message displayed?
    private const float betweenTime = 2f; //the amount of time between messages in queue
    private float nextTime = -1; //when is the next message displayed?
    private bool fadeOut = false; //is the message fading out
    private float timer = 0f; //the timer that controls message fading
    private bool soundPlayed; //had the sound played?

    public ScreenMessage(GamePlay _gamePlay)
    {
        gamePlay = _gamePlay;
        if (gamePlay.Interface.Canvas.name == "CanvasPortrait")
        {
            text = gamePlay.Interface.Canvas.transform.Find("PanelTop/TextMessage").GetComponent<TextMeshProUGUI>();
        }
        else if (gamePlay.Interface.Canvas.name == "CanvasLandscape")
        {
            text = gamePlay.Interface.Canvas.transform.Find("TextMessage").GetComponentInParent<TextMeshProUGUI>();
        }
        else if (gamePlay.Interface.Canvas.name == "CanvasPortraiteSquare")
        {
            text = gamePlay.Interface.Canvas.transform.Find("PanelMessage/TextMessage").GetComponent<TextMeshProUGUI>();
            textParent = text.transform.parent.GetComponent<UnityEngine.UI.Image>();
            textParentOrigColor = textParent.color;
            textParent.color = Color.clear;
        }
        else
        {
            text = gamePlay.Interface.Canvas.transform.Find("PanelMessage/TextMessage").GetComponent<TextMeshProUGUI>();
            textParent = text.transform.parent.GetComponent<UnityEngine.UI.Image>();
            textParentOrigColor = textParent.color;
            textParent.color = Color.clear;
        }
        text.alpha = 0;
    }

    public void Add(string msg)
    {
        queue.Add(msg);
    }

    public void Manage()
    {
        if(queue.Count != 0)
        {
            if(!fadeOut && text.alpha == 0 && (nextTime == -1 || Time.time >= nextTime))
            { //new message
                if(gamePlay.Settings.FxOn && !soundPlayed)
                {
                    //play sound
                    soundPlayed = true;
                }
                text.text = queue[0];
                text.alpha = 1;
                if (textParent)
                {
                    textParent.color = textParentOrigColor;
                }
                timer = Time.time + showTime;
                gamePlay.PlayTadaSound();
            }
            else if(!fadeOut && Time.time >= timer && text.alpha == 1)
            {
                fadeOut = true;
                timer = 0;
            }
            else if (fadeOut)
            {
                timer += Time.deltaTime * fadeSpeed;
                text.alpha = Mathf.Lerp(1, 0, timer);
                if (textParent)
                {
                    textParent.color = Color.Lerp(textParentOrigColor, Color.clear, timer);
                }
                if (text.alpha == 0)
                {
                    if(queue.Count == 1)
                    {
                        nextTime = -1;
                    }
                    else
                    {
                        nextTime = Time.time + betweenTime;
                    }
                    queue.RemoveAt(0);
                    fadeOut = false;
                }
            }
        }
    }
}
