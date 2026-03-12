using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class GameWonPanel
{
    private const float fadeDuration = 1; //time it takes to fade in a baddy
    private float showDelay = 10; //time to show baddies
    private readonly float baddyScale = 3; //the size of the baddies that are displayed
    private GameObject[] baddies;
    private string[] descriptions;
    private GameObject panel;
    private GameObject panelPrefab;
    private float rollCallTime = -1; //the time to call the next baddy
    private float flyoutTime = -1; //the time to start the transition out
    private float fadeTimer; // the timer used to fade the baddy in and out
    private GameObject baddy; //the currently displayed baddy
    private int baddyIndex = 0; //the current index of the baddy in the array
    private UnityEngine.Transform canvas;
    private Vector3 baddyPosition;
    private bool isBoss = false; //is this the boss panel?
    private GamePlay gamePlay;
    

    public GameWonPanel(GameObject[] _baddies, string[] _descriptions, GameObject _panelPrefab, Vector3 _baddyPosition, bool _isBoss = false)
    {
        baddies = _baddies;
        descriptions = _descriptions;
        panelPrefab = _panelPrefab;
        canvas = GameObject.Find("CanvasGameWon").gameObject.transform;
        baddyPosition = _baddyPosition;
        isBoss = _isBoss;
        if (isBoss)
        {
            baddyScale = 1.5f;
            gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
            showDelay = showDelay / 2;
        }

        rollCallTime = Time.time;
    }

    public int Manage()
    { //return false if it's done with the array
        if(rollCallTime != -1 && Time.time > rollCallTime)
        {
            if(baddyIndex == baddies.Length)
            {
                return -1;
            }
            fadeTimer = 0;
            rollCallTime = -1;
            if (!isBoss)
            {
                SetUpBaddyForDisplay(baddies[baddyIndex]);
            }
            else
            {
                SetUpBossForDisplay(baddies[baddyIndex]);
            }
            
            if (panel)
            {
                GameObject.Destroy(panel);
            }
            panel = (GameObject)GameObject.Instantiate(panelPrefab, canvas.transform);
            panel.GetComponent<Animator>().SetTrigger("TriggerFlyIn");
            panel.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = descriptions[baddyIndex];
        }
        else if(baddy && flyoutTime == -1) //fade in
        {
            fadeTimer += Time.deltaTime;
            if (!isBoss)
            {
                BaddyFadeIn(fadeTimer);
            }
            else
            {
                BossFadeIn(fadeTimer);
            }
        }
        else if(flyoutTime != -1 && Time.time > flyoutTime) //fade out
        {
            if (fadeTimer == 0)
            {
                panel.GetComponent<Animator>().SetTrigger("TriggerFlyOut");
            }
            fadeTimer += Time.deltaTime;
            if (!isBoss)
            {
                BaddyFadeOut(fadeTimer);
            }
            else
            {
                BossFadeOut(fadeTimer);
            }
        }

        return baddyIndex;
    }

    private void BaddyFadeIn(float timer)
    {
        baddy.GetComponent<SpriteRenderer>().color = Color.Lerp(Color.clear, Color.white, timer / fadeDuration);
        if (baddy.GetComponent<SpriteRenderer>().color == Color.white)
        {
            flyoutTime = Time.time + showDelay;
            fadeTimer = 0;
        }
    }

    private void BaddyFadeOut(float timer)
    {
        baddy.GetComponent<SpriteRenderer>().color = Color.Lerp(Color.white, Color.clear, timer / fadeDuration);
        if (baddy.GetComponent<SpriteRenderer>().color == Color.clear)
        {
            rollCallTime = Time.time + 2; //+2 gives time for the flyout animation to play
            flyoutTime = -1;
            GameObject.Destroy(baddy);
            baddyIndex++;
        }
    }

    private void BossFadeIn(float timer)
    {
        for(int i = 0; i < baddy.transform.childCount; i++)
        {
            baddy.transform.GetChild(i).GetComponent<SpriteRenderer>().color = Color.Lerp(Color.clear, Color.white, timer / fadeDuration);
        }
        if(baddy.transform.GetChild(0).GetComponent<SpriteRenderer>().color == Color.white)
        {
            flyoutTime = Time.time + showDelay;
            fadeTimer = 0;
        }
    }

    private void BossFadeOut(float timer)
    {
        for(int i = 0;i < baddy.transform.childCount; i++)
        {
            baddy.transform.GetChild(i).GetComponent<SpriteRenderer>().color = Color.Lerp(Color.white, Color.clear, timer / fadeDuration);
        }
        if(baddy.transform.GetChild(0).GetComponent<SpriteRenderer>().color == Color.clear)
        {
            rollCallTime = Time.time + 2; //+2 gives time for the flyout animation to play
            flyoutTime = -1;
            GameObject.Destroy(baddy);
            baddyIndex++;
        }
    }

    private void SetUpBossForDisplay(GameObject bossIn)
    {
        baddy = (GameObject)GameObject.Instantiate(bossIn, baddyPosition, Quaternion.identity);
        baddy.GetComponent<BossParent>().enabled = false;
        baddy.transform.localScale = new Vector3(baddyScale, baddyScale, baddyScale);
        baddy.transform.position = SetBossPosition();
        for (int i = 0;i < baddy.transform.childCount; i++)
        {
            baddy.transform.GetChild(i).GetComponent<SpriteRenderer>().enabled = true;
            baddy.transform.GetChild(i).GetComponent<SpriteRenderer>().color = Color.clear;
        }
    }

    private Vector3 SetBossPosition()
    {
        //setting position must be set like BossParent.SetPosition()
        float bossBotY = baddy.transform.GetChild(baddy.transform.childCount - 1).gameObject.GetComponent<BoxCollider2D>().bounds.min.y;
        float parentOffsetY = baddy.transform.position.y - bossBotY;

        float yOffset = 0;
        switch (baddy.name)
        {
            case "slider(Clone)":
                yOffset = 2;
                break;
            case "cheeseBurger(Clone)":
                yOffset = 2.5f;
                break;
            case "doubleCB(Clone)":
                yOffset = 2.8f;
                break;
            case "tripleCB(Clone)":
                yOffset = 3;
                break;
            case "doubleDecker(Clone)":
                yOffset = 3;
                break;
            case "superBurger(Clone)":
                yOffset = 2;
                break;
        }
        return new Vector3(baddyPosition.x, baddyPosition.y + parentOffsetY + yOffset, baddyPosition.z);
    }

    private void SetUpBaddyForDisplay(GameObject baddyIn)
    {
        baddy = (GameObject)GameObject.Instantiate(baddyIn, baddyPosition, Quaternion.identity);
        if (baddy.GetComponent<AnimateSimple>())
        {
            for(int i = 0;i < baddy.GetComponent<AnimateSimple>().scale.Length; i++)
            {
                baddy.GetComponent<AnimateSimple>().scale[i] = new Vector2(baddy.GetComponent<AnimateSimple>().scale[i].x * baddyScale,
                    baddy.GetComponent<AnimateSimple>().scale[i].y * baddyScale);
            }
        }
        else
        {
            baddy.transform.localScale = new Vector3(baddyScale, baddyScale, baddyScale);
        }
        baddy.GetComponent<SpriteRenderer>().color = Color.clear; //they come in invisible
    }



}
