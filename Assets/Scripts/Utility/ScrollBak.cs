using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UIElements;

public class ScrollBak : MonoBehaviour {
	//attached to spaceBak 

	public float scrollSpeed;
    public bool scaleToScreen = false;
    public bool scaleForGame = false;
    //private int pixelsToUnits = 96;
	private Vector2 origOffset;
    private ScreenOrientation _orientation;
    public bool scaleSet { get; private set; } = false;
    public float yOffset = 0;

    void Start () {
		origOffset = GetComponent<Renderer>().sharedMaterial.GetTextureOffset ("_MainTex");
        doScale();
    }

	void Update () {
        if (_orientation != Screen.orientation)
        {
            doScale();
        }
        //float y = Mathf.Repeat (Time.time * scrollSpeed, 1);
        //Vector2 offset = new Vector2 (origOffset.x, y);
        yOffset += Time.deltaTime * scrollSpeed;
        if(yOffset > 1)
        {
            yOffset = yOffset - 1;
        }
        Vector2 offset = new Vector2(origOffset.x, yOffset);
		GetComponent<Renderer>().sharedMaterial.SetTextureOffset ("_MainTex", offset);
	}

    //private void doScale()
    public void doScale()
    {
        _orientation = Screen.orientation;
        if(scaleForGame == true)
        {
            if(Screen.width > Screen.height)
            {
                //regular size withough banner space
                transform.localScale = new Vector3(Camera.main.orthographicSize * 2, Camera.main.orthographicSize * 2, 1);
                //make bak size 50 pixels smaller so banner can be displayed without obstructing the play area
                //float newHeight = Screen.height - 50;
                //float resizeFactor = newHeight / Screen.height;

                //transform.localScale = new Vector3(Camera.main.orthographicSize * 2 * resizeFactor, Camera.main.orthographicSize * 2 * resizeFactor, 1);
                ////move it down so that all the extra space is at the top
                //Vector3 screenTopRight = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.nearClipPlane));
                //float bakTop = GetComponent<MeshRenderer>().bounds.max.y;
                //float newY = bakTop - screenTopRight.y;

                //transform.localPosition = new Vector3(transform.localPosition.x, newY, transform.localPosition.z);
            }
            else
            {
                float aspectRatio = (float)Screen.width / (float)Screen.height;
                transform.localScale = new Vector3(Camera.main.orthographicSize * 2 * aspectRatio, Camera.main.orthographicSize * 2 * aspectRatio, 1);
            }
            scaleSet = true;
        }
        else if(scaleToScreen == true)
        {
            if(Screen.width > Screen.height)
            {

                float aspectRatio = (float)Screen.width / (float)Screen.height;
                transform.localScale = new Vector3(Camera.main.orthographicSize * 2 * aspectRatio, Camera.main.orthographicSize * 2 * aspectRatio, 1);

            }
            else
            {
                transform.localScale = new Vector3(Camera.main.orthographicSize * 2, Camera.main.orthographicSize * 2, 1);
            }
        }
        //restart the texture at its original position
        GetComponent<Renderer>().sharedMaterial.SetTextureOffset("_MainTex", origOffset);
    }

    /*
	void OnDisable(){
		GetComponent<Renderer>().sharedMaterial.SetTextureOffset ("_MainText", origOffset);
	}
    */
}
