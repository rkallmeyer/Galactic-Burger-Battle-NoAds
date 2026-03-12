using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class picFlip : MonoBehaviour
{
    public Sprite[] sprites;
    public float speed = .09f;
    private float nextTime = -1;
    private int index = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        nextTime = Time.fixedTime + speed;
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.fixedTime > nextTime)
        {
            index++;
            if(index == sprites.Length)
            {
                index = 0;
            }
            //gameObject.GetComponent<UnityEngine.UI.Image>().sprite = sprites[index];
            gameObject.GetComponent<UnityEngine.UI.Image>().sprite = sprites[index];
            nextTime = Time.fixedTime + speed;
        }
    }
}
