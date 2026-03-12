using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Splash : MonoBehaviour
{
    //might put brain winking animation in here

    //private string appKey = "1ccc9fc35"; //gbb appKey
    //private string appKey = "85460dcd"; //testing appKey

    private float fadeDuration = 1.5f; //how long it takes to fade in
    private float timer;
    public float speed = .1f; //how fast the images a iterated through
    private float nextTime = -1;
    private int winkIndex = -1;

    private float screenWidth;
    public Texture landscapeTexture;
    public Texture[] landscapeTextures;
    public Texture portraitTexture;
    public Texture[] portraitTextures;
    private Texture[] winkTextures;
    private float portraitPositionRatio = 0.85f; //.85 works well on zFlip
    //public bool scaleToWidest = true;

    void Awake()
    {
        //IronSource.Agent.init(appKey, IronSourceAdUnits.INTERSTITIAL, IronSourceAdUnits.REWARDED_VIDEO);
    }

    private void Start()
    {
        scaleQuad();
        screenWidth = Screen.width;
        //StartCoroutine(WaitTenSecondsThenHome());
    }

    IEnumerator WaitOneSecondThenHome()
    {
        yield return new WaitForSeconds(1);
        UnityEngine.SceneManagement.SceneManager.LoadScene("home");
    }

    private void Update()
    {
        if(Screen.width != screenWidth)
        {
            scaleQuad();
            screenWidth = Screen.width;
        }
        if(nextTime != -1 && Time.fixedTime > nextTime)
        {
            winkIndex++;
            if(winkIndex >= landscapeTextures.Length)
            {
                nextTime = -1;
                //UnityEngine.SceneManagement.SceneManager.LoadScene("home");
                StartCoroutine(WaitOneSecondThenHome());
            }
            else
            {
                GetComponent<MeshRenderer>().material.mainTexture = winkTextures[winkIndex];
                nextTime = Time.fixedTime + speed;
            }
        }
        //if (winkIndex == -1)
        //{//fade wink UI image in
        //    timer += Time.deltaTime;
        //    winkImage.GetComponent<Image>().color = Color.Lerp(Color.clear, Color.white, timer / fadeDuration);
        //    if (winkImage.GetComponent<Image>().color == Color.white)
        //    {
        //        nextTime = Time.fixedTime + speed;
        //        winkIndex = 0;
        //    }
        //}
        //else if (nextTime != -1 && Time.fixedTime > nextTime)
        //{//loop through wind images once
        //    winkIndex++;
        //    if (winkIndex >= winks.Length)
        //    {
        //        nextTime = -1;
        //        UnityEngine.SceneManagement.SceneManager.LoadScene("home");
        //    }
        //    else
        //    {
        //        winkImage.GetComponent<Image>().sprite = winks[winkIndex];
        //        nextTime = Time.fixedTime + speed;
        //    }
        //}
    }


    private void scaleQuad()
    {
        Camera cam = Camera.main;
        Vector3 camTopRight = Camera.main.ScreenToWorldPoint(new Vector3(cam.pixelWidth, cam.pixelHeight, cam.nearClipPlane)); //top right corner of the camera
        if (Screen.width < Screen.height) //portrait
        {
            float aspectRatio = (float)Screen.width / (float)Screen.height;
            transform.localScale = new Vector3(Camera.main.orthographicSize * 2 * aspectRatio, Camera.main.orthographicSize * 2 * aspectRatio, 1);
            GetComponent<MeshRenderer>().material.mainTexture = portraitTexture;
            transform.position = new Vector3(transform.position.x, (camTopRight.y * portraitPositionRatio) - (GetComponent<MeshRenderer>().bounds.size.y / 2), transform.position.z);
            winkTextures = portraitTextures;
        }
        else
        {
            transform.localScale = new Vector3(Camera.main.orthographicSize * 2, Camera.main.orthographicSize * 2, 1);
            GetComponent<MeshRenderer>().material.mainTexture = landscapeTexture;
            transform.position = new Vector3(transform.position.x, camTopRight.y - (GetComponent<MeshRenderer>().bounds.size.y / 2), transform.position.z);
            winkTextures = landscapeTextures;
        }
        nextTime = Time.fixedTime + speed;
    }

}
