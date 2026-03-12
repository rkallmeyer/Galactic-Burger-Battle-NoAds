using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PowerBoss : MonoBehaviour
{
    private const float fadeDuration = .75f; //how long does it take for this fade out
    private const float fadeDelay = 0; //how long before this starts to fade
    private float timer = 0; //timer for delay and fading
    private bool fading = false; //is it fading out?
    public float value = 0; //the value for the slider
    private UnityEngine.UI.Image background;
    private UnityEngine.UI.Image fill;


    // Start is called before the first frame update
    void Start()
    {
        GameObject goTmp = transform.Find("Slider/Background").gameObject;
        background = goTmp.GetComponent<UnityEngine.UI.Image>();
        goTmp = transform.Find("Slider").gameObject;
        goTmp = goTmp.transform.Find("Fill Area").gameObject;
        goTmp = goTmp.transform.Find("Fill").gameObject;
        fill = goTmp.GetComponent< UnityEngine.UI.Image>();
        goTmp = transform.Find("Slider").gameObject;
        goTmp.GetComponent<Slider>().value = value;
    }

    // Update is called once per frame
    void Update()
    {
        if (!fading)
        {
            timer += Time.deltaTime;
            if(timer >= fadeDelay)
            {
                timer = 0;
                fading = true;
            }
        }
        else
        {
            timer += Time.deltaTime;
            background.color = Color.Lerp(Color.white, Color.clear, timer / fadeDuration);
            fill.color = Color.Lerp(Color.white, Color.clear, timer / fadeDuration);
            if(background.color.a == 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
