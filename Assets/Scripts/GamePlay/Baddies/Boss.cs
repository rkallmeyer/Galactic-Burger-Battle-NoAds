using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [SerializeField]
    private int health = 5; //the starting health
    [SerializeField]
    private int startingHealth;
    [SerializeField]
    private int points = 50; //how much is this baddy worth?
    [SerializeField]
    private int numExplode = 3; //the number of explosios that are displayed when it's destoyed
    [SerializeField]
    private GameObject regBaddy; //the baddies this boss generates
    private bool inGame = false; //is this an in game kill?
    private GamePlay gamePlay;
    private float explodeTimer = -1;
    private int explodeCount = 0;
    private float[] explodeX;
    private bool[] exploded;
    private float flashTimer = -1;
    private List<GameObject> children = new List<GameObject>();
    //private float speed; //how fast do the children move?
    private bool invincible = true;
    private float invincibleTime = -1;
    private const float blinkRate = 15; //the speed it blinks when invincible
    private Color origClr;

    private void Awake()
    {
        if (GameObject.Find("GameWon(Clone)"))
        {
            invincible = false;
        }
        startingHealth = health;
    }

    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        origClr = GetComponent<SpriteRenderer>().color;
        explodeX = new float[numExplode];
        exploded = new bool[numExplode];
        float xSpace = transform.localScale.x / (numExplode + 1);
        float curX = transform.position.x - transform.localScale.x / 2 + xSpace;
        for(int i = 0;i < numExplode; i++)
        {
            explodeX[i] = curX;
            exploded[i] = false;
            curX += xSpace;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(explodeTimer != -1 && Time.time > explodeTimer)
        {
            if(explodeCount == numExplode)
            {
                inGame = true;
                Destroy(gameObject);
            }
            else
            {
                int thisExplode = Random.Range(0, numExplode);
                while (exploded[thisExplode])
                {
                    thisExplode = Random.Range(0, numExplode);
                }
                GameObject thisExplodeObj = gamePlay.ExplodeBaddy(new Vector3(transform.position.x + explodeX[thisExplode], transform.position.y, -1));
                thisExplodeObj.transform.parent = transform;
                thisExplodeObj.GetComponent<AnimateSimple>().SetScale(.33f);
                exploded[thisExplode] = true;
                explodeCount++;
                explodeTimer = Time.time + .5f;
            }
        }

        if(flashTimer != -1 && Time.fixedTime > flashTimer)
        {
            GetComponent<Renderer>().material.color = origClr;
            flashTimer = -1;
        }

        if(invincible && invincibleTime != -1 && Time.fixedTime > invincibleTime)
        {
            GetComponent<SpriteRenderer>().color = origClr;
            invincible = false;
        }
        else if (invincible)
        {
            GetComponent<SpriteRenderer>().color = Color.Lerp(origClr, new Color(origClr.r, origClr.g, origClr.b, .25f), Mathf.PingPong(Time.time * blinkRate, 1f));
        }
    }

    public void StartInvincibleClock()
    {
        invincibleTime = Time.fixedTime + .5f;
    }

    public void Shoot()
    {
        if (gamePlay)
        {
            Vector3 shotPos = new Vector3(transform.position.x, GetComponent<BoxCollider2D>().bounds.min.y, 0);
            Instantiate(gamePlay.BaddyShot, shotPos, Quaternion.Euler(0, 180, 0));
        }
    }

    public void SpawnBaddy()
    {
        Vector2 spawnLoc = new Vector2(transform.position.x, GetComponent<BoxCollider2D>().bounds.min.y);
        Vector3 baddyPos = new Vector3(spawnLoc.x, spawnLoc.y, 1);
        GameObject thisRegBaddy = (GameObject)Instantiate(regBaddy, baddyPos, Quaternion.Euler(0, 180, 0));
        //if parent is not set for any of the regular Move scripts, they won't control the movement
        //if gamePlay is not set for BossRegBaddyMove, it won't control the movement
        thisRegBaddy.GetComponent<Baddy>().SetIsBoss();
        children.Add(thisRegBaddy);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!invincible && collision.tag == "PlayerShot")
        {
            Destroy(collision.gameObject); //destroy projectile
            health--;
            if(health == 0)
            {
                inGame = true;
                explodeTimer = Time.time;
                GetComponent<Renderer>().enabled = false;
                GetComponent<BoxCollider2D>().enabled = false;
            }
            else
            {
                GetComponent<Renderer>().material.color = Color.red;
                flashTimer = Time.time + .1f;
                transform.parent.gameObject.GetComponent<BossParent>().ShowPower(transform, (float)health / (float)startingHealth);
            }
        }
    }

    private void OnDestroy()
    {
        if (inGame)
        {
            //gamePlay.Score.Add(Vector3.zero, false, points);
            gamePlay.Score.Add(gameObject, false, points);
            foreach(GameObject child in children)
            {
                if(child != null)
                {
                    gamePlay.ExplodeBaddy(child.transform.position);
                    Destroy(child);
                }
            }
        }
    }
}
