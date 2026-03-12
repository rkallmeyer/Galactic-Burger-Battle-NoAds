using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BaddyParentPatty : MonoBehaviour
{
    [SerializeField]
    private GameObject baddyPrefab;
    //public float xSpeed = 2;
    public float XSpeed { get; private set; } = 2;
    private float ySpeed = 0;
    private float xSpeedOrig = 0;
    private int xSpeedState = 1; //0 = regular speed, 1 = paused, 2 = double-time
    private float xSpeedTimer = 0;
    private float xSpeedInterval = 4;
    private bool doPause = false; //does this formation pause?
    private GamePlay gamePlay;
    private float minY; //the lowest formation can go before going back up
    private float maxY; //the highest formation can go before going back up
    
    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();

        if (gamePlay.Score.Level > 7)
        {
            xSpeedTimer = Time.time + Random.Range(0f, xSpeedInterval);
            doPause = true;
        }

        //set speeds depending on level
        XSpeed = 2 + (.25f * gamePlay.Score.Level / 8);
        ySpeed = .2f * gamePlay.Score.Level / 8 - .025f; //subtract .025 so that the first level starts off with a ySpeed of 0
        //start the formation going down
        ySpeed *= -1;

        xSpeedOrig = XSpeed;

        float xSpace = gamePlay.Interface.PlayArea.width / 5f;
        float ySpace = gamePlay.Interface.PlayArea.height / 10f;
        float baddyX;
        float baddyY = gamePlay.Interface.PlayArea.y + gamePlay.Interface.PlayArea.height * .7f; //half screen

        int cnt = 0;
        GameObject[] baddies = new GameObject[15];

        for (int i = 0; i < 3; i++)
        {
            if (i == 1)
            { //stagger 2nd row from the others
                baddyX = gamePlay.Interface.PlayArea.min.x - gamePlay.Interface.PlayArea.width + xSpace * .5f;
            }
            else
            {
                baddyX = gamePlay.Interface.PlayArea.min.x - gamePlay.Interface.PlayArea.width;
            }
            for (int j = 0; j < 5; j++)
            {
                GameObject thisBaddy = (GameObject)Instantiate(baddyPrefab, new Vector3(baddyX, baddyY, 0), Quaternion.Euler(0, 180, 0));
                if (i == 1 && j == 4)
                {
                    thisBaddy.gameObject.name = "firstBaddy";
                }
                thisBaddy.transform.parent = transform;
                baddies[cnt] = thisBaddy;
                cnt++;
                baddyX += xSpace;
                gamePlay.Baddies.Add(thisBaddy);
            }
            baddyY += ySpace;
        }

        //parent always starts at y = 0
        //get the top of the highest baddy
        float highY = baddies[baddies.Length - 1].GetComponent<SpriteRenderer>().bounds.max.y;
        float lowY = baddies[0].GetComponent<SpriteRenderer>().bounds.min.y;
        maxY = gamePlay.Interface.PlayArea.yMax - highY;
        minY = gamePlay.Interface.PlayArea.yMin - lowY;

        GetComponent<BaddyShoot>().SetBaddies(baddies);
    }

    // Update is called once per frame
    void Update()
    {
        if (!gamePlay.Settings.Paused)
        {
            float newY = transform.position.y + (ySpeed * Time.deltaTime);
            if(newY < minY || newY > maxY)
            {
                ySpeed *= -1;
            }
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);

            if (doPause && Time.time > xSpeedTimer)
            {
                switch (xSpeedState)
                {
                    case 0:
                        XSpeed = xSpeedOrig;
                        xSpeedState = 1;
                        xSpeedTimer = Time.time + xSpeedInterval;
                        break;
                    case 1:
                        XSpeed = 0;
                        xSpeedState = 2;
                        xSpeedTimer = Time.time + xSpeedInterval / 2f;
                        break;
                    case 2:
                        XSpeed = xSpeedOrig * 4;
                        xSpeedState = 0;
                        xSpeedTimer = Time.time + xSpeedInterval / 4;
                        break;
                }
            }

        }
    }
}
