using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimateMenu : MonoBehaviour
{
    private bool currentlyAnimating = false;
    private bool slidingIn = true;
    private float t = 0;
    private float origX;
    private float offScreenX;
    private const float duration = .5f;
    private const int easingStrength = 5;
    public bool Moving { get { return currentlyAnimating; } }

    // Start is called before the first frame update
    void Start()
    {
        //gameObject.transform.parent.gameObject.SetActive(true);
        //Debug.Log(gameObject.transform.parent.gameObject.name);
        gameObject.SetActive(false);
        origX = GetComponent<RectTransform>().localPosition.x;
    }

    // Update is called once per frame
    void Update()
    {
        if (currentlyAnimating)
        {
            DoAnimation();
        }   
    }

    public void Toggle()
    {
        //if(gameObject.transform.parent.gameObject.activeSelf == false)
        //{
        //    gameObject.transform.parent.gameObject.SetActive(true);
        //}
        if(currentlyAnimating == false)
        {
            t = 0;
            currentlyAnimating = true;
            offScreenX = origX - GetComponent<RectTransform>().rect.width / 2; //have to figure this out on the fly, because it hasn't been figured before Start

            if (gameObject.activeSelf == false)
            {
                RectTransform rectT = GetComponent<RectTransform>();
                rectT.localPosition = new Vector3(offScreenX, rectT.localPosition.y, rectT.localPosition.z);
                rectT.localScale = new Vector3(0, 1, 1);
                gameObject.SetActive(true);
            }
        }
    }

    public void TurnOn()
    {
        RectTransform rectT = GetComponent<RectTransform>();
        rectT.localPosition = new Vector3(origX, rectT.localPosition.y, rectT.localPosition.z);
        rectT.localScale = Vector3.one;
        slidingIn = false;
        currentlyAnimating = false;
    }

    private void DoAnimation()
    {
        //scale in from the left
        RectTransform rectT = GetComponent<RectTransform>();
        t += Time.deltaTime;
        if (slidingIn)
        {
            rectT.localPosition = new Vector3(Mathf.Lerp(origX, offScreenX, EaseOut(t/duration)), rectT.localPosition.y, rectT.localPosition.z);
            rectT.localScale = new Vector3(Mathf.Lerp(1, 0, EaseOut(t / duration)), 1, 1);
            if (rectT.localPosition.x >= origX)
            {
                rectT.localPosition = new Vector3(origX, rectT.localPosition.y, rectT.localPosition.z);
                rectT.localScale = Vector3.one;
                slidingIn = false;
                currentlyAnimating = false;
            }
        }
        else
        {
            rectT.localPosition = new Vector3(Mathf.Lerp(origX, offScreenX, EaseIn(t / duration)), rectT.localPosition.y, rectT.localPosition.z);
            rectT.localScale = new Vector3(Mathf.Lerp(1, 0, EaseIn(t / duration)), rectT.localScale.y, rectT.localScale.z);
            if (rectT.localPosition.x <= offScreenX)
            {
                rectT.localPosition = new Vector3(offScreenX, rectT.localPosition.y, rectT.localPosition.z);
                rectT.localScale = new Vector3(0, 1, 1);
                slidingIn = true;
                currentlyAnimating = false;
                gameObject.SetActive(false);
            }
        }
    }

    private float EaseIn(float n)
    {
        return Mathf.Pow(n, easingStrength);
    }

    private float EaseOut(float n)
    {
        return 1 - EaseIn(n);
    }
}
