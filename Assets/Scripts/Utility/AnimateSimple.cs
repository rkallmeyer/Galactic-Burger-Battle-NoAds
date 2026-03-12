using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimateSimple : MonoBehaviour
{
    public bool playOnce = false;
    public Sprite[] sprites;
    public Vector2[] scale;
    public Vector2[] colliderSize;
    public float speed = .09f;
    public bool randomize = false;
    private int index = 0;
    private float nextTime = -1;
    private GamePlay gamePlay;
    private float scaleMod = 1;
    public bool useRealTime = false;

    // Start is called before the first frame update
    void Start()
    {
        GameObject goTmp = GameObject.Find("GamePlay");
        if(goTmp != null)
        {
            gamePlay = goTmp.GetComponent<GamePlay>();
        }
        if (randomize)
        {
            index = Random.Range(0, sprites.Length - 1);
            GetComponent<SpriteRenderer>().sprite = sprites[index];
            if(colliderSize.Length != 0 && sprites.Length == colliderSize.Length)
            {
                GetComponent<BoxCollider2D>().size = colliderSize[index];
            }
        }
        if (useRealTime)
        {
            nextTime = Time.realtimeSinceStartup + speed;
        }
        else
        {
            nextTime = Time.fixedTime + speed;
        }
        
    }

    public void SetScale(float _scale)
    {
        scaleMod = _scale;
    }

    // Update is called once per frame
    void Update()
    {
        //if(scale.Length != sprites.Length)
        //{
        //    Debug.Log(gameObject.name + " - sprite and scale arrays do not match length!");
        //}
        if((!gamePlay || !gamePlay.Settings.Paused) && Time.fixedTime > nextTime && nextTime != -1)
        {
            index++;
            nextTime = Time.fixedTime + speed;
            if(index == sprites.Length)
            {
                if(index == sprites.Length && playOnce)
                {
                    Destroy(gameObject);
                }
                else
                {
                    if(index == sprites.Length)
                    {
                        index = 0;
                    }
                    if (GetComponent<SpriteRenderer>())
                    {
                        GetComponent<SpriteRenderer>().sprite = sprites[index];
                    }
                    else
                    {
                        GetComponent<UnityEngine.UI.Image>().sprite = sprites[index];
                    }
                    
                    if(colliderSize.Length != 0 && sprites.Length == colliderSize.Length)
                    {
                        //Debug.Log("Collider changed " + index + " - " + colliderSize[index].x);
                        GetComponent<BoxCollider2D>().size = colliderSize[index];
                    }
                }
            }
            else
            {
                if (GetComponent<SpriteRenderer>())
                {
                    GetComponent<SpriteRenderer>().sprite = sprites[index];
                }
                else if(GetComponent<UnityEngine.UI.Image>())
                {
                    GetComponent<UnityEngine.UI.Image>().sprite = sprites[index];
                }


                
            }
        }else if (useRealTime && Time.realtimeSinceStartup > nextTime && nextTime != -1)
        {
            index++;
            nextTime = Time.realtimeSinceStartup + speed;
            if (index == sprites.Length)
            {
                index = 0;
            }
            if (GetComponent<SpriteRenderer>())
            {
                GetComponent<SpriteRenderer>().sprite = sprites[index];
            }
            else if (GetComponent<UnityEngine.UI.Image>())
            {
                GetComponent<UnityEngine.UI.Image>().sprite = sprites[index];
            }
        }
        if(index < sprites.Length && sprites.Length != 0)
        {
            transform.localScale = new Vector3(scale[index].x * scaleMod, scale[index].y * scaleMod);
        }
        if(index < colliderSize.Length && colliderSize.Length != 0)
        {
            GetComponent<BoxCollider2D>().size = colliderSize[index];
        }
    }
}
