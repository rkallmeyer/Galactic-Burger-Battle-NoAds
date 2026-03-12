using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class BaddyParentBacon : MonoBehaviour
{
    [SerializeField]
    private GameObject baddyPrefab;
    public float XSpeed { get; private set; } = 0;
    public float YSpeed { get; private set; } = 2;
    private GamePlay gamePlay;
    private GameObject leftRight;
    //public float[] XSlots { get; private set; }
    private float[] xSlots;
    //private GameObject[,] slots;
    private byte[,] slots;

    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();

        leftRight = new GameObject("leftRight");
        leftRight.transform.parent = transform;
        leftRight.transform.position = new Vector3(gamePlay.Interface.PlayArea.x, gamePlay.Interface.PlayArea.y, 0);

        //set speed depending on level
        YSpeed = Mathf.Min(2 + Mathf.Floor(gamePlay.Score.Level / 8) * .5f, 6);
        XSpeed = Mathf.Floor(gamePlay.Score.Level / 8) - 1;

        float space = baddyPrefab.GetComponent<BoxCollider2D>().size.y * 1.5f;

        int numXSlots = System.Convert.ToInt32(Mathf.Floor(gamePlay.Interface.PlayArea.width / space)); //9
        //slots = new GameObject[5, numXSlots]; //5 rows
        slots = new byte[5, numXSlots];
        float baddyX = gamePlay.Interface.PlayArea.min.x + 1.5f * space;
        xSlots = new float[numXSlots];
        for(int i = 0;i < numXSlots; i++)
        {
            xSlots[i] = baddyX;
            for(int j = 0;j < 5; j++)
            {
                slots[j, i] = 0;
            }
            baddyX += space;
        }

        float baddyY = gamePlay.Interface.PlayArea.max.y;
        float ySpace = gamePlay.Interface.PlayArea.height / 5;

        //3 baddies per row
        //5 rows

        int cnt = 0;
        GameObject[] baddies = new GameObject[15];
        for(int i = 0;i < 5;i++)
        {
            for(int j = 0;j < 3;j++)
            {
                int rand = Random.Range(0, numXSlots);
                while (slots[i, rand] == 1)
                {
                    rand = Random.Range(0, numXSlots);
                }
                GameObject thisBaddy = (GameObject)Instantiate(baddyPrefab, new Vector3(xSlots[rand], baddyY, 0), Quaternion.Euler(0,180,0));
                if (i == 0 && j == 0)
                {
                    thisBaddy.gameObject.name = "firstBaddy";
                }
                thisBaddy.transform.parent = transform;
                thisBaddy.GetComponent<MoveBacon>().SetRowCol(j, rand);
                slots[j, rand] = 1;
                baddies[cnt] = thisBaddy;
                cnt++;
                gamePlay.Baddies.Add(thisBaddy);
            }
            baddyY += ySpace;
        }

        //keep the bacon on this level from shooting
        if(gamePlay.Score.Level > 18)
        {
            GetComponent<BaddyShoot>().SetBaddies(baddies);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!gamePlay.Settings.Paused)
        {
            float leftRightY = leftRight.transform.position.y - YSpeed * Time.deltaTime;
            if(leftRightY < gamePlay.Interface.PlayArea.min.y)
            {
                XSpeed *= -1;
                leftRightY -= gamePlay.Interface.PlayArea.height;
            }
            leftRight.transform.position = new Vector3(0, leftRightY, 0);
        }
    }

    public float GetNewRandomSlot(int row, int col, MoveBacon baconIn)
    {
        slots[row, col] = 0;
        int rand = Random.Range(0, xSlots.Length);
        while (slots[row, rand] == 1)
        {
            rand = Random.Range(0, xSlots.Length);
        }
        baconIn.SetRowCol(row, rand);
        return xSlots[rand];
    }

    public void RemoveSlot(int row, int col)
    {
        slots[row, col] = 0;
    }

    void OnDestroy()
    {
        Destroy(leftRight);
    }
}
