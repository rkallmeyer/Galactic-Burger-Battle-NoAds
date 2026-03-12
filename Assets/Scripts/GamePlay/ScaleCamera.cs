using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Camera))]

public class ScaleCamera : MonoBehaviour
{
    void Awake()
    {
        //camera in scene must have size set to 5. this is so that there are 10 unity units to the playArea
        if (PlayerPrefs.HasKey("orientPortrait") && PlayerPrefs.GetInt("orientPortrait") == 1)
        { //Screen.orientation can't be relied on here, because there is not guarantee that it's still not set to autoRotate
            //this scales the camera based on the width of the screen instead of height
            float invertedAspectRatio = (float)Screen.height / Screen.width;
            GetComponent<Camera>().orthographicSize = GetComponent<Camera>().orthographicSize * invertedAspectRatio;
        }
        //else
        //{
        //    float newHeight = Screen.height - 50; //50 pixels for ad banner 
        //    //float resizeFactor = newHeight / Screen.height;
        //    float resizeFactor = Screen.height / newHeight;

        //    GetComponent<Camera>().orthographicSize = GetComponent<Camera>().orthographicSize * resizeFactor;
        //}
    }
}
