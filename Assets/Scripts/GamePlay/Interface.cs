using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Interface : MonoBehaviour
{
    [SerializeField]
    private GameObject canvasPortrait;
    [SerializeField]
    private GameObject canvasLandscape;
    [SerializeField]
    private GameObject canvasPortraitSquare;
    [SerializeField]
    private GameObject canvasLandscapeSquare;
    [HideInInspector]
    public GameObject Canvas { get; private set; }
    [HideInInspector]
    public Rect PlayArea { get; private set; } = Rect.zero;

    private Dictionary<string, Vector2> dictButtonPosition = new Dictionary<string, Vector2>();

    // Update is called once per frame
    void Update()
    {
        if(PlayArea == Rect.zero)
        {
            GameObject goTmp = GameObject.Find("spaceBakQuad");
            if(goTmp.GetComponent<ScrollBak>().scaleSet == true)
            {
                SetPlayArea(goTmp);
            }
        }
    }

    public void ResetPlayArea(GameObject spaceBak)
    {
        //change PlayerPrefs based on the orientation
        if(Screen.orientation == ScreenOrientation.Portrait || Screen.orientation == ScreenOrientation.PortraitUpsideDown)
        {
            PlayerPrefs.SetInt("orientPortrait", 1);
        }
        else
        {
            PlayerPrefs.SetInt("orientPortrait", 0);
        }

        dictButtonPosition.Clear();
        SetPlayArea(spaceBak);
    }

    private void SetPlayArea(GameObject spaceBak)
    {
        Vector3 lowerLeft = Vector3.zero;
        Vector3 upperRight = Vector3.zero;
        GameObject goTmp;
        if (PlayerPrefs.HasKey("orientPortrait") && PlayerPrefs.GetInt("orientPortrait") == 1)
        {
            if (Screen.orientation == ScreenOrientation.Portrait)
            {
                Screen.orientation = ScreenOrientation.Portrait;
            }
            else
            {
                Screen.orientation = ScreenOrientation.PortraitUpsideDown;
            }

            float playAreaTop = RectTransformUtility.WorldToScreenPoint(Camera.main, new Vector3(spaceBak.transform.position.x,
                spaceBak.GetComponent<MeshRenderer>().bounds.max.y, spaceBak.transform.position.z)).y;

            if(Screen.height - playAreaTop < 370)
            {
                canvasLandscape.SetActive(false);
                canvasPortrait.SetActive(false);
                canvasLandscapeSquare.SetActive(false);
                canvasPortraitSquare.SetActive(true);
                Canvas = canvasPortraitSquare;
                //dictButtonPosition.Add("rightFire", Canvas.transform.Find("PanelBot/ButtonFire").GetComponent<RectTransform>().offsetMax);
                //dictButtonPosition.Add("fireSize", Canvas.transform.Find("PanelBot/ButtonFire").GetComponent<RectTransform>().sizeDelta);
                //dictButtonPosition.Add("rightLeft", Canvas.transform.Find("PanelBot/ButtonLeft").GetComponent<RectTransform>().offsetMin);
                //dictButtonPosition.Add("rightRight", Canvas.transform.Find("PanelBot/ButtonRight").GetComponent<RectTransform>().offsetMin);
                //dictButtonPosition.Add("leftSize", Canvas.transform.Find("PanelBot/ButtonLeft").GetComponent<RectTransform>().sizeDelta);

                //move power meter slider so that it's just above the play area to make room for the banner ad
                //goTmp = Canvas.transform.Find("Slider").gameObject;
                //goTmp.GetComponent<RectTransform>().anchoredPosition = new Vector2(goTmp.GetComponent<RectTransform>().anchoredPosition.x,
                //    (Screen.height - playAreaTop) * -1 + 50);
            }
            else
            {
                canvasLandscape.SetActive(false);
                canvasPortrait.SetActive(true);
                canvasLandscapeSquare.SetActive(false);
                canvasPortraitSquare.SetActive(false);
                Canvas = canvasPortrait;
                //if there is space, put the message text below the power slider
                goTmp = Canvas.transform.Find("PanelTop").gameObject;
                float panelHeight = goTmp.GetComponent<RectTransform>().sizeDelta.y;
                goTmp = Canvas.transform.Find("PanelTop/Slider").gameObject;
                float sliderHeight = goTmp.GetComponent<RectTransform>().sizeDelta.y;
                goTmp = Canvas.transform.Find("PanelTop/TextMessage").gameObject;
                float textHeight = goTmp.GetComponent<RectTransform>().sizeDelta.y;

                if (Screen.height - panelHeight - playAreaTop > textHeight)
                {
                    goTmp.GetComponent<RectTransform>().anchoredPosition = new Vector2(goTmp.GetComponent<RectTransform>().anchoredPosition.x,
                        goTmp.GetComponent<RectTransform>().anchoredPosition.y - textHeight - sliderHeight);
                }
                //dictButtonPosition.Add("rightRight", Canvas.transform.Find("PanelBot/Panel/PanelRight").GetComponent<RectTransform>().offsetMax);
                //dictButtonPosition.Add("rightSize", Canvas.transform.Find("PanelBot/Panel/PanelRight").GetComponent<RectTransform>().sizeDelta);
                //dictButtonPosition.Add("rightLeft", Canvas.transform.Find("PanelBot/Panel/PanelLeft").GetComponent<RectTransform>().offsetMin);
                //dictButtonPosition.Add("leftSize", Canvas.transform.Find("PanelBot/Panel/PanelLeft").GetComponent<RectTransform>().sizeDelta);

                ////move ButtonPause and PanelInfo down to allow room for the banner without it blocking them
                //goTmp = GameObject.Find("CanvasFull/ButtonPause").gameObject;

                //Debug.Log("position.y = " + goTmp.GetComponent<RectTransform>().position.y);
                //goTmp.GetComponent<RectTransform>().anchoredPosition = new Vector2(goTmp.GetComponent<RectTransform>().anchoredPosition.x,
                //    goTmp.GetComponent<RectTransform>().anchoredPosition.y - 50);
                //Debug.Log("position.y = " + goTmp.GetComponent<RectTransform>().position.y);
                //goTmp = GameObject.Find("CanvasFull/PanelInfo").gameObject;
                //goTmp.GetComponent<RectTransform>().anchoredPosition = new Vector2(goTmp.GetComponent<RectTransform>().anchoredPosition.x,
                //    goTmp.GetComponent<RectTransform>().anchoredPosition.y - 50);
            }

            dictButtonPosition.Add("rightFire", Canvas.transform.Find("PanelBot/ButtonFire").GetComponent<RectTransform>().offsetMax);
            dictButtonPosition.Add("fireSize", Canvas.transform.Find("PanelBot/ButtonFire").GetComponent<RectTransform>().sizeDelta);
            dictButtonPosition.Add("rightLeft", Canvas.transform.Find("PanelBot/ButtonLeft").GetComponent<RectTransform>().offsetMin);
            dictButtonPosition.Add("rightRight", Canvas.transform.Find("PanelBot/ButtonRight").GetComponent<RectTransform>().offsetMin);
            dictButtonPosition.Add("leftSize", Canvas.transform.Find("PanelBot/ButtonLeft").GetComponent<RectTransform>().sizeDelta);

            //resize top and bottom fillers so that objects in PlayArea don't appear outside
            goTmp = Canvas.transform.Find("FillerTop").gameObject;
            goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(goTmp.GetComponent<RectTransform>().sizeDelta.x, Screen.height - playAreaTop);
            goTmp = Canvas.transform.Find("FillerBot").gameObject;
            goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(goTmp.GetComponent<RectTransform>().sizeDelta.x, Screen.height - playAreaTop);
        }
        else
        {
            if (Screen.orientation == ScreenOrientation.LandscapeRight)
            {
                Screen.orientation = ScreenOrientation.LandscapeRight;
            }
            else
            {
                Screen.orientation = ScreenOrientation.LandscapeLeft;
            }

            //resize left and right panels to match screen
            float newWidth = RectTransformUtility.WorldToScreenPoint(Camera.main, new Vector3(spaceBak.GetComponent<MeshRenderer>().bounds.min.x, 
                spaceBak.transform.position.y, spaceBak.transform.position.z)).x;

            if(newWidth < 370)
            {
                canvasLandscape.SetActive(false);
                canvasPortrait.SetActive(false);
                canvasLandscapeSquare.SetActive(true);
                canvasPortraitSquare.SetActive(false);
                Canvas = canvasLandscapeSquare;

                dictButtonPosition.Add("rightFire", Canvas.transform.Find("PanelRight/ButtonFire").GetComponent<RectTransform>().offsetMax);
                dictButtonPosition.Add("sizeFire", Canvas.transform.Find("PanelRight/ButtonFire").GetComponent<RectTransform>().sizeDelta);
                dictButtonPosition.Add("sizeDir", Canvas.transform.Find("PanelLeft/ButtonLeft").GetComponent<RectTransform>().sizeDelta);
                dictButtonPosition.Add("rightLeft", Canvas.transform.Find("PanelLeft/ButtonLeft").GetComponent<RectTransform>().offsetMin);
                dictButtonPosition.Add("rightRight", Canvas.transform.Find("PanelLeft/ButtonRight").GetComponent<RectTransform>().offsetMin);
            }
            else
            {
                canvasLandscape.SetActive(true);
                canvasPortrait.SetActive(false);
                canvasLandscapeSquare.SetActive(false);
                canvasPortraitSquare.SetActive(false);
                Canvas = canvasLandscape;
                goTmp = GameObject.Find("PanelLeft");
                goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(newWidth, goTmp.GetComponent<RectTransform>().sizeDelta.y);
                goTmp = GameObject.Find("PanelRight");
                goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(newWidth, goTmp.GetComponent<RectTransform>().sizeDelta.y);

                //resize TextMessage to match left panel
                goTmp = Canvas.transform.Find("TextMessage").gameObject;
                goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(newWidth, goTmp.GetComponent<RectTransform>().sizeDelta.y);

                //resize left and right buttons to match left panel
                goTmp = Canvas.transform.Find("PanelLeft/ButtonLeft").gameObject;
                goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(newWidth / 2, goTmp.GetComponent<RectTransform>().sizeDelta.y);
                goTmp = Canvas.transform.Find("PanelLeft/ButtonRight").gameObject;
                goTmp.GetComponent<RectTransform>().offsetMin = new Vector2(newWidth / 2, goTmp.GetComponent<RectTransform>().offsetMin.y);
                goTmp.GetComponent<RectTransform>().offsetMax = new Vector2(newWidth / 2, goTmp.GetComponent<RectTransform>().offsetMax.y);
                goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(newWidth / 2, goTmp.GetComponent<RectTransform>().sizeDelta.y);

                dictButtonPosition.Add("rightFire", Canvas.transform.Find("PanelRight/ButtonFire").GetComponent<RectTransform>().offsetMin);
                dictButtonPosition.Add("sizeDelta", Canvas.transform.Find("PanelLeft/ButtonLeft").GetComponent<RectTransform>().sizeDelta);
                dictButtonPosition.Add("rightLeft", Canvas.transform.Find("PanelLeft/ButtonLeft").GetComponent<RectTransform>().offsetMin);
                dictButtonPosition.Add("rightRight", Canvas.transform.Find("PanelLeft/ButtonRight").GetComponent<RectTransform>().offsetMin);
            }

            //resize left and right fillers so that objects in PlayArea don't appear outside
            goTmp = Canvas.transform.Find("FillerLeft").gameObject;
            goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(newWidth, goTmp.GetComponent<RectTransform>().sizeDelta.y);
            goTmp = Canvas.transform.Find("FillerRight").gameObject;
            goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(newWidth, goTmp.GetComponent<RectTransform>().sizeDelta.y);
            ////resize top filler so objects in PlayArea don't appear outside
            //float playAreaTop = RectTransformUtility.WorldToScreenPoint(Camera.main, new Vector3(spaceBak.transform.position.x,
            //    spaceBak.GetComponent<MeshRenderer>().bounds.max.y, spaceBak.transform.position.z)).y;
            //goTmp = Canvas.transform.Find("FillerTop").gameObject;
            //goTmp.GetComponent<RectTransform>().sizeDelta = new Vector2(goTmp.GetComponent<RectTransform>().sizeDelta.x, Screen.height - playAreaTop);




        }
        PlayArea = new Rect(spaceBak.GetComponent<MeshRenderer>().bounds.min.x,
            spaceBak.GetComponent<MeshRenderer>().bounds.min.y,
            spaceBak.GetComponent<MeshRenderer>().bounds.size.x,
            spaceBak.GetComponent<MeshRenderer>().bounds.size.y);
        if (PlayerPrefs.HasKey("fireButtonRight") && PlayerPrefs.GetInt("fireButtonRight") == 0)
        {
            SwapFireButtonLocation();
        }
    }

    public void SwapFireButtonLocation()
    {
        GamePlay gamePlay = GetComponent<GamePlay>();
        if (gamePlay)
        {
            gamePlay.Trophies.CheckFireButtonSwap();
        }
        string pos = "right";
        if(Canvas.name == "CanvasPortrait" || Canvas.name == "CanvasPortraitSquare")
        {
            RectTransform fireButton = Canvas.transform.Find("PanelBot/ButtonFire").gameObject.GetComponent<RectTransform>();
            RectTransform leftButton = Canvas.transform.Find("PanelBot/ButtonLeft").gameObject.GetComponent<RectTransform>();
            RectTransform rightButton = Canvas.transform.Find("PanelBot/ButtonRight").gameObject.GetComponent<RectTransform>();
            if (PlayerPrefs.HasKey("fireButtonRight") && PlayerPrefs.GetInt("fireButtonRight") == 0)
            {
                if (!dictButtonPosition.ContainsKey("leftFire"))
                {
                    dictButtonPosition.Add("leftFire", new Vector2(-1 * Screen.width + 10 + dictButtonPosition["fireSize"].x, fireButton.offsetMax.y));
                    dictButtonPosition.Add("leftLeft", new Vector2(Screen.width - 10 - dictButtonPosition["leftSize"].x * 2, leftButton.offsetMin.y));
                    dictButtonPosition.Add("leftRight", new Vector2(Screen.width - 10 - dictButtonPosition["leftSize"].x, rightButton.offsetMin.y));
                }
                pos = "left";
            }
            fireButton.offsetMax = dictButtonPosition[pos + "Fire"];
            fireButton.sizeDelta = dictButtonPosition["fireSize"];
            leftButton.offsetMin = dictButtonPosition[pos + "Left"];
            leftButton.sizeDelta = dictButtonPosition["leftSize"];
            rightButton.offsetMin = dictButtonPosition[pos + "Right"];
            rightButton.sizeDelta = dictButtonPosition["leftSize"];
        }
        else if (Canvas.name == "CanvasLandscape")
        {
            RectTransform fireButton = Canvas.transform.Find("PanelRight/ButtonFire").gameObject.GetComponent<RectTransform>();
            RectTransform leftButton = Canvas.transform.Find("PanelLeft/ButtonLeft").gameObject.GetComponent<RectTransform>();
            RectTransform rightButton = Canvas.transform.Find("PanelLeft/ButtonRight").gameObject.GetComponent<RectTransform>();

            if (PlayerPrefs.HasKey("fireButtonRight") && PlayerPrefs.GetInt("fireButtonRight") == 0)
            {
                if (!dictButtonPosition.ContainsKey("leftFire"))
                {
                    //-1 * Screen.width + origFire.offsetMin.x + origFire.sizeDelta.x
                    dictButtonPosition.Add("leftFire", new Vector2(-1 * Screen.width + dictButtonPosition["rightFire"].x + dictButtonPosition["sizeDelta"].x * 2, fireButton.offsetMin.y));
                    //Screen.width - origFire.offsetMin.x - origFire.sizeDelta.x
                    dictButtonPosition.Add("leftLeft", new Vector2(Screen.width - dictButtonPosition["rightFire"].x - dictButtonPosition["sizeDelta"].x * 2, leftButton.offsetMin.y));
                    //Screen.width - origFire.offsetMin.x - origFire.sizeDelta.x / 2
                    dictButtonPosition.Add("leftRight", new Vector2(Screen.width - dictButtonPosition["rightFire"].x - dictButtonPosition["sizeDelta"].x, rightButton.offsetMin.y));
                }
                pos = "left";
            }
            fireButton.offsetMin = dictButtonPosition[pos + "Fire"];
            fireButton.offsetMax = dictButtonPosition[pos + "Fire"];
            leftButton.offsetMin = dictButtonPosition[pos + "Left"];
            leftButton.sizeDelta = dictButtonPosition["sizeDelta"];
            rightButton.offsetMin = dictButtonPosition[pos + "Right"];
            rightButton.sizeDelta = dictButtonPosition["sizeDelta"];
        }
        else if (Canvas.name == "CanvasLandscapeSquare")
        {
            RectTransform fireButton = Canvas.transform.Find("PanelRight/ButtonFire").gameObject.GetComponent<RectTransform>();
            RectTransform leftButton = Canvas.transform.Find("PanelLeft/ButtonLeft").gameObject.GetComponent<RectTransform>();
            RectTransform rightButton = Canvas.transform.Find("PanelLeft/ButtonRight").gameObject.GetComponent<RectTransform>();
            if (PlayerPrefs.HasKey("fireButtonRight") && PlayerPrefs.GetInt("fireButtonRight") == 0)
            {
                if (!dictButtonPosition.ContainsKey("leftFire"))
                {
                    //-1 * Screen.width + marginLeft(10) + origFire.sizeDelta.x
                    dictButtonPosition.Add("leftFire", new Vector2(-1 * Screen.width + 10 + dictButtonPosition["sizeFire"].x, fireButton.offsetMin.y));
                    //Screen.width - origFire.offsetMin.x - origFire.sizeDelta.x * 2
                    dictButtonPosition.Add("leftLeft", new Vector2(Screen.width - 10 - dictButtonPosition["sizeDir"].x * 2, leftButton.offsetMin.y));
                    //Screen.width - origFire.offsetMin.x - origFire.sizeDelta.x
                    dictButtonPosition.Add("leftRight", new Vector2(Screen.width - 10 - dictButtonPosition["sizeDir"].x, rightButton.offsetMin.y));
                }
                pos = "left";
            }
            fireButton.offsetMax = dictButtonPosition[pos + "Fire"];
            fireButton.sizeDelta = dictButtonPosition["sizeFire"];
            leftButton.offsetMin = dictButtonPosition[pos + "Left"];
            leftButton.sizeDelta = dictButtonPosition["sizeDir"];
            rightButton.offsetMin = dictButtonPosition[pos + "Right"];
            rightButton.sizeDelta = dictButtonPosition["sizeDir"];
        }
    }

    public void TurnOffButtons()
    {
        if (Canvas.name == "CanvasPortrait" || Canvas.name == "CanvasPortraitSquare")
        {
            Canvas.transform.Find("PanelBot/ButtonFire").gameObject.SetActive(false);
            Canvas.transform.Find("PanelBot/ButtonLeft").gameObject.SetActive(false);
            Canvas.transform.Find("PanelBot/ButtonRight").gameObject.SetActive(false);
            Canvas.transform.Find("PanelTop/Slider").gameObject.SetActive(false);
        }
        else
        {
            Canvas.transform.Find("PanelRight/ButtonFire").gameObject.SetActive(false);
            Canvas.transform.Find("PanelLeft/ButtonLeft").gameObject.SetActive(false);
            Canvas.transform.Find("PanelLeft/ButtonRight").gameObject.SetActive(false);
            Canvas.transform.Find("PanelRight/Slider").gameObject.SetActive(false);
        }
    }
}
