using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Animate : MonoBehaviour
{
    [SerializeField]
    private bool playOnce = false;
    [SerializeField]
    private Sprite[] sprites;
    [SerializeField]
    private Vector2[] scale;
    [SerializeField]
    private Vector2[] colliderSize;
    [SerializeField]
    private float speed = .09f;
    [SerializeField]
    private bool randomize = false;
    private int index = 0;
    private float nextTime = -1;
    private float scaleMode = 1;
    // Start is called before the first frame update
    void Start()
    {
        if(randomize)
        {
            index = Random.Range(0, sprites.Length - 1);
            GetComponent<SpriteRenderer>().sprite = sprites[index];
            if(colliderSize.Length != 0 && sprites.Length == colliderSize.Length)
            {
                GetComponent<BoxCollider2D>().size = colliderSize[index];
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.fixedTime > nextTime && nextTime != -1)
        {
            index++;
            nextTime = Time.fixedTime + speed;
            if(gameObject.name == "explode")
            {
                Debug.Log("explode index = " + index);
            }
            if(index == sprites.Length)
            {
                if (playOnce)
                {
                    Destroy(gameObject);
                }
                else
                {
                    index = 0;
                    GetComponent<SpriteRenderer>().sprite = sprites[index];
                    if(colliderSize.Length != 0 && sprites.Length == colliderSize.Length)
                    {
                        GetComponent<BoxCollider2D>().size = colliderSize[index];
                    }
                }
            }
            else
            {
                GetComponent<SpriteRenderer>().sprite = sprites[index];
                if (colliderSize.Length != 0 && sprites.Length == colliderSize.Length)
                {
                    GetComponent<BoxCollider2D>().size = colliderSize[index];
                }
            }
        }
        if(index < sprites.Length)
        {
            transform.localScale = new Vector3(scale[index].x * scaleMode, scale[index].y * scaleMode, 1);
        }
    }

    
}
