using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BaddyParentTomato : MonoBehaviour
{
    [SerializeField]
    private GameObject baddyPrefab;
    private float xSpeed = 1;
    public float YSpeed { get; private set; } = 1;
    private GamePlay gamePlay;
    private float ySpeedOrig = 1;
    private float xSpace;
    private GameObject pauseObject; //empty gameObject to control puases in the formations' vertical movement
    private float pauseTimer = 0; //time until the format moves again
    private const float pauseSecs = 1; //number of seconds formation pauses

    private float randomXTimer = 0; //when to do next random horizontal movement
    private float randomX = 0; //x to move to
    private const float randomXTimeMin = .5f;
    private const float randomXTimeMax = 3;
    private float xSpeedMax;
    private float xSpeedMin;

    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        //transform.position = new Vector3(gamePlay.Interface.PlayArea.x, gamePlay.Interface.PlayArea.y, 0); //this isn't needed and made the formatation go off screen

        xSpeed = Mathf.Floor(gamePlay.Score.Level / 9);
        //ySpeedOrig = YSpeed;

        pauseObject = new GameObject("pauseObject");
        pauseObject.transform.position = new Vector3(transform.position.x, gamePlay.Interface.PlayArea.max.y, 0);

        randomXTimer = Time.time + Random.Range(randomXTimeMin, randomXTimeMax);
        xSpeedMin = xSpeed;
        xSpeedMax = xSpeed * 2;

        xSpace = gamePlay.Interface.PlayArea.width / 6;
        float ySpace = gamePlay.Interface.PlayArea.height / 5;
        float baddyX;
        float baddyY = gamePlay.Interface.PlayArea.max.y;

        int cnt = 0;
        GameObject[] baddies = new GameObject[15];
        for(int i = 0;i < 5; i++)
        {
            baddyX = xSpace;
            for(int j = 0;j < 3; j++)
            {
                GameObject thisBaddy = (GameObject)Instantiate(baddyPrefab, new Vector3(baddyX, baddyY, 0), Quaternion.Euler(0, 180, 0));
                if(i == 0&& j == 0)
                {
                    thisBaddy.gameObject.name = "firstBaddy";
                }
                thisBaddy.transform.parent = transform;
                baddies[cnt] = thisBaddy;
                cnt++;
                baddyX -= xSpace;
                gamePlay.Baddies.Add(thisBaddy);
            }
            baddyY += ySpace;
        }
        GetComponent<BaddyShoot>().SetBaddies(baddies);
    }

    // Update is called once per frame
    void Update()
    {
        float pauseY = pauseObject.transform.position.y - ySpeedOrig * 2 * Time.deltaTime;
        //Debug.Log("pauseY = " + pauseY + ", min.y = " + gamePlay.Interface.PlayArea.min.y);
        if(pauseY < gamePlay.Interface.PlayArea.min.y)
        {
            pauseY += gamePlay.Interface.PlayArea.height;
            if(YSpeed != 0)
            {
                pauseTimer = Time.time + pauseSecs;
                YSpeed = 0;
            }
        }
        pauseObject.transform.position = new Vector3(0, pauseY, 0);

        if(YSpeed == 0 && Time.time > pauseTimer)
        {
            YSpeed = ySpeedOrig;
        }

        //random horizontal movement
        if (xSpeed == 0 && Time.time > randomXTimer)
        {
            xSpeed = Random.Range(xSpeedMin, xSpeedMax);
            randomX = Random.Range(gamePlay.Interface.PlayArea.min.x + xSpace, gamePlay.Interface.PlayArea.max.x - xSpace);
            if (randomX < transform.position.x)
            {
                xSpeed *= -1;
            }
        }

        if(xSpeed != 0)
        {
            if((xSpeed < 0 && transform.position.x < randomX) || (xSpeed > 0 && transform.position.x > randomX))
            {
                xSpeed = 0;
                randomXTimer = Time.time + Random.Range(randomXTimeMin, randomXTimeMax);
            }
            else
            {
                transform.position = new Vector3(transform.position.x +xSpeed * Time.deltaTime, transform.position.y, transform.position.z);
            }
        }
        
    }

    private void OnDestroy()
    {
        Destroy(pauseObject);
    }
}
