using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaddyParentLettuce : MonoBehaviour
{
    [SerializeField]
    private GameObject baddyPrefab;
    private float xSpeed = 2;
    [SerializeField]
    private bool altXDirection = false;
    public float YSpeed { get; private set; } = 2;
    public int LeftRightSpeed { get; private set; } = 1;
    private GamePlay gamePlay;
    private GameObject leftRight;
    private const float ySpeedIntervalStop = 1.5f; //the amount of time between vertical pauses
    private const float ySpeedIntervalGo = .5f; //the amount of time between vertical movements
    private float ySpeedOrig; //original ySpeed value
    private float ySpeedTimer = 0; //time for the next ySpeed Change
    


    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        YSpeed = Mathf.Min(2 + Mathf.Floor(gamePlay.Score.Level / 8) * .5f, 6);
        xSpeed = Mathf.Min(Mathf.Floor(gamePlay.Score.Level / 8) - 1, 7f);
        if(xSpeed < 1)
        {
            xSpeed = 1;
        }
        ySpeedOrig = YSpeed;
        ySpeedTimer = Time.time + ySpeedIntervalGo;

        leftRight = new GameObject("leftRight");
        leftRight.transform.parent = transform;
        leftRight.transform.position = new Vector3(gamePlay.Interface.PlayArea.x, gamePlay.Interface.PlayArea.y, 0);

        float xSpace = gamePlay.Interface.PlayArea.width / 6f;
        float ySpace = gamePlay.Interface.PlayArea.height / 5f;
        float baddyX;
        float baddyY = gamePlay.Interface.PlayArea.max.y;
        int altXSpeed = -1;

        int cnt = 0;
        GameObject[] baddies = new GameObject[15];

        for (int i = 0; i < 5; i++)
        {
            if (i == 0 || i % 2 == 0)
            {
                baddyX = gamePlay.Interface.PlayArea.min.x;
            }
            else
            {
                baddyX = gamePlay.Interface.PlayArea.min.x + .5f * gamePlay.Interface.PlayArea.width;
            }
            for (int j = 0; j < 3; j++)
            {
                GameObject thisBaddy = (GameObject)Instantiate(baddyPrefab, new Vector3(baddyX, baddyY, 0), Quaternion.Euler(0, 180, 0));
                if (i == 0 && j == 0)
                {
                    thisBaddy.gameObject.name = "firstBaddy";
                }
                thisBaddy.GetComponent<MoveLettuce>().SetXSpeed(xSpeed);
                thisBaddy.transform.parent = transform;
                baddies[cnt] = thisBaddy;
                cnt++;
                baddyX += xSpace;
                gamePlay.Baddies.Add(thisBaddy);
            }
            if (altXSpeed == 1 && altXDirection)
            {
                altXSpeed = -1;
            }
            else
            {
                altXSpeed = 1;
            }
            baddyY += ySpace;
            GetComponent<BaddyShoot>().SetBaddies(baddies);
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (!gamePlay.Settings.Paused)
        {
            leftRight.transform.position = new Vector3(leftRight.transform.position.x + Time.deltaTime * LeftRightSpeed * xSpeed * 2f, transform.position.y, 0);
            if(leftRight.transform.position.x < gamePlay.Interface.PlayArea.min.x && LeftRightSpeed == -1)
            {
                LeftRightSpeed = 1;
            }
            else if(leftRight.transform.position.x > gamePlay.Interface.PlayArea.max.x && LeftRightSpeed == 1)
            {
                LeftRightSpeed = -1;
            }
            //pause vertical movement
            if(Time.time > ySpeedTimer)
            {
                if(YSpeed == 0)
                {
                    YSpeed = ySpeedOrig;
                    ySpeedTimer = Time.time + ySpeedIntervalGo;
                }
                else
                {
                    YSpeed = 0;
                    ySpeedTimer = Time.time + ySpeedIntervalStop;
                }
            }
        }
    }

    private void OnDestroy()
    {
        Destroy(leftRight);
    }
}
