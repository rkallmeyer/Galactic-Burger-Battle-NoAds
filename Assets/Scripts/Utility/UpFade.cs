using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpFade : MonoBehaviour
{
    [SerializeField]
    private float fadeSpeed;
    [SerializeField]
    private float upSpeed;
    private float fadeTimer = 0;

    // Update is called once per frame
    void Update()
    {
        fadeTimer += Time.deltaTime * fadeSpeed;
        float newA = Mathf.Lerp(1, 0, fadeTimer);
        GetComponent<Renderer>().material.color = new Color(GetComponent<Renderer>().material.color.r, 
            GetComponent<Renderer>().material.color.g, 
            GetComponent<Renderer>().material.color.b, 
            newA);
        if(GetComponent<Renderer>().material.color.a == 0)
        {
            Destroy(gameObject);
        }
        transform.Translate(Vector3.up * upSpeed * Time.deltaTime);
    }
}
