using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BossParent : MonoBehaviour
{
    /*
		All children of the parent have the SpriteRenderer disabled in the prefab 
		this is so that they don't "pop" in the middle of the screen before they are
		properly set in place.
		Once they're off-screen, the SpriteRenderer is enabled
	*/
    private bool twoBosses = false; //does this level have 2 bosses?
    private GamePlay gamePlay;
    private float[] childOrigY; //the original position of each child
    private bool doneSlidingIn = false; //are all the children done sliding in?
    private bool positionSet = false;
    private const float slideInSpeed = 2; //how fast do they slide in? 
    public float MoveSpeed { get; private set; } = 3f;
    [SerializeField]
    private GameObject bossPower; //the prefab that displays the boss power
    private GameObject displayedBossPower; //the currently displayed bossPower
    private const float powerOffsetX = .5f; //the distance to the right to display the power

    private float regBaddyTimer; //timer to spawn regular baddies
    private const float regBaddyInterval = 4; //how often to spawn regular baddies
    private float shotTime = 0; //the time for the next shot

    private int directionX = 1; //controls horizontal movement direction
    private int directionY = 1; //controls vertical movement direction
    private float minY;
    private float maxY;
    private float minX;
    private float maxX;

    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        childOrigY = new float[transform.childCount];

        //randomize initial movement
        directionX = Random.Range(1, 3);
        if(directionX == 2)
        {
            directionX = -1;
        }
    }

    //public void SpawnSecondBoss()
    //{
    //    twoBosses = true;
    //    GameObject secondBoss = (GameObject)Instantiate(gameObject, transform.position, Quaternion.Euler(0, 180, 0));
    //    secondBoss.name = "SecondBoss";
    //}

    // Update is called once per frame
    void Update()
    {
        if(!positionSet)
        {
            SetPosition();
        }
        else if(positionSet && !doneSlidingIn)
        {
            int cntOrigPos = 0;
            for(int i = 0;i < transform.childCount; i++)
            {
                transform.GetChild(i).Translate(Vector3.down * slideInSpeed * Time.deltaTime);
                if(transform.GetChild(i).position.y <= childOrigY[i])
                {
                    transform.GetChild(i).position = new Vector3(transform.GetChild(i).position.x, childOrigY[i], transform.GetChild(i).position.z);
                    cntOrigPos++;
                    //turn on cheese that is combined with patty
                    if(transform.GetChild(i).gameObject.name.ToLower().IndexOf("cheese") != -1)
                    {
                        transform.GetChild(i).GetComponent<Renderer>().enabled = true;
                    }
                }
            }
            if(cntOrigPos == transform.childCount)
            {
                regBaddyTimer = Time.time + regBaddyInterval;
                shotTime = Time.time + gamePlay.Baddies.ShotInterval;
                if(gameObject.name.IndexOf("secondBoss") != -1)
                {
                    shotTime += Random.Range(0, gamePlay.Baddies.ShotInterval);
                    regBaddyTimer += Random.Range(0, regBaddyInterval);
                }
                for(int i = 0;i < transform.childCount; i++)
                {
                    if (transform.GetChild(i).GetComponent<Boss>())
                    {
                        transform.GetChild(i).GetComponent<Boss>().StartInvincibleClock();
                    }
                }
                doneSlidingIn = true;

                //figure max y here
                float topY = transform.GetChild(0).gameObject.GetComponent<BoxCollider2D>().bounds.max.y;
                float offsetY = topY - transform.position.y;
                maxY = gamePlay.Interface.PlayArea.max.y - offsetY;
            }
        }
        else if (!gamePlay.Settings.Paused && doneSlidingIn)
        {
            float curX = transform.position.x + MoveSpeed * directionX * Time.deltaTime;
            float curY = transform.position.y + MoveSpeed * .25f * directionY * Time.deltaTime;
            //if((directionX == 1 && curX > gamePlay.Interface.PlayArea.max.x) || (directionX == -1 && curX < gamePlay.Interface.PlayArea.min.x))
            if ((directionX == 1 && curX > maxX) || (directionX == -1 && curX < minX))
            {
                directionX *= -1;
            }
            if((directionY == 1 && curY > maxY) || (directionY == -1 && curY < minY))
            {
                directionY *= -1;
            }

            transform.position = new Vector3(curX, curY, transform.position.z);

            if(Time.time > regBaddyTimer && transform.childCount != 0)
            { //spawn regular baddies
                transform.GetChild(transform.childCount - 1).gameObject.GetComponent<Boss>().SpawnBaddy();
                regBaddyTimer = Time.time + regBaddyInterval;
            }

            if (Time.time > shotTime && transform.childCount != 0)
            {
                transform.GetChild(transform.childCount - 1).gameObject.GetComponent<Boss>().Shoot();
                shotTime = Time.time + gamePlay.Baddies.ShotInterval;
            }
        }
    }

    private void SetPosition()
    {
        float bossBotY = transform.GetChild(transform.childCount - 1).gameObject.GetComponent<BoxCollider2D>().bounds.min.y;
        //float bossBotY = 0;
        //for(int i = transform.childCount - 1;i>= 0; i--)
        //{
        //    if (transform.GetChild(i).gameObject.GetComponent<BoxCollider2D>())
        //    {
        //        bossBotY = transform.GetChild(i).gameObject.GetComponent<BoxCollider2D>().bounds.min.y;
        //        break;
        //    }
        //}
        float parentOffsetY = transform.position.y - bossBotY;

        //move the parent so that the bottom child is at the vertical center of the PlayArea and horizontal center
        //change the position.y depending on the boss
        float[] newY = new float[2];
        if(gameObject.name.IndexOf("superBurger") != -1)
        {
            newY[0] = 1.25f;
            newY[1] = gamePlay.Interface.PlayArea.height * 1.75f;
        }
        else if (gameObject.name.IndexOf("tripleCB") != -1 || gameObject.name.IndexOf("doubleDecker") != -1 || gameObject.name.IndexOf("doubleCB") != -1)
        {
            newY[0] = 1.4f;
            newY[1] = gamePlay.Interface.PlayArea.height * 1.3f;
        }
        else
        {
            newY[0] = 2.5f;
            newY[1] = gamePlay.Interface.PlayArea.max.y;
        }

        //transform.position = new Vector3(gamePlay.Interface.PlayArea.center.x, gamePlay.Interface.PlayArea.max.y * newY[0] + parentOffsetY, transform.position.z);
        if(gamePlay.NumBosses[(gamePlay.Score.Level / 9 - 1)] == 2)
        {
            twoBosses = true;
            if(gameObject.name.IndexOf("secondBoss") != -1)
            {
                transform.position = new Vector3(gamePlay.Interface.PlayArea.center.x - 2.5f, newY[0] + parentOffsetY, transform.position.z);
            }
            else
            {
                transform.position = new Vector3(gamePlay.Interface.PlayArea.center.x + 2.5f, newY[0] + parentOffsetY, transform.position.z);
            }
        }
        else
        {
            transform.position = new Vector3(gamePlay.Interface.PlayArea.center.x, newY[0] + parentOffsetY, transform.position.z);
            //Debug.Log("gamePlay.Interface.PlayArea.max.y * newY[0] = " + gamePlay.Interface.PlayArea.max.y * newY[0]);
        }

        //for movement
        minY = transform.position.y;
        //playArea.max.y - the total height of the boss's children
        //maxY = gamePlay.Interface.PlayArea.max.y - transform.GetChild(0).gameObject.GetComponent<BoxCollider2D>().bounds.max.y - 
        //    transform.GetChild(transform.childCount - 1).gameObject.GetComponent<BoxCollider2D>().bounds.min.y;
        //Debug.Log("top boss part name = " + transform.GetChild(0).gameObject.name);


        //get the max.y of the first boss part
        //subtract the current y from the max.y of the first boss part
        //float topY = transform.GetChild(0).gameObject.GetComponent<BoxCollider2D>().bounds.max.y;
        //Debug.Log("topY = " + topY + ", bossParentY = " + transform.position.y + ", playArea topY = " + gamePlay.Interface.PlayArea.max.y);


        //float maxW = 0;
        float minXTmp = 9000;
        float maxXTmp = -9000;


        int cntNotCheese = 0;
        for(int i = 0;i < transform.childCount; i++)
        {
            childOrigY[i] = transform.GetChild(i).position.y;
            transform.GetChild(i).position = new Vector3(transform.GetChild(i).position.x, transform.GetChild(i).position.y + newY[1] - cntNotCheese, 
                transform.GetChild(i).position.z);
            //turn off cheese that is combined with patty
            if(transform.GetChild(i).gameObject.name.ToLower().IndexOf("cheese") == -1 && transform.GetChild(i).GetComponent<Renderer>())
            {
                transform.GetChild(i).GetComponent<Renderer>().enabled = true;
                cntNotCheese++;
            }

            if(transform.GetChild(i).gameObject.GetComponent<BoxCollider2D>().bounds.min.x < minXTmp)
            {
                minXTmp = transform.GetChild(i).gameObject.GetComponent<BoxCollider2D>().bounds.min.x;
            }
            if(transform.GetChild(i).gameObject.GetComponent<BoxCollider2D>().bounds.max.x > maxXTmp)
            {
                maxXTmp = transform.GetChild(i).gameObject.GetComponent<BoxCollider2D>().bounds.max.x;
            }
        }

        //for movement --- pad the playArea with half the total width of the boss
        if (twoBosses)
        {
            if(gameObject.name.IndexOf("secondBoss") != -1)
            { //keep the boss on the left side of the playArea
                minX = gamePlay.Interface.PlayArea.min.x + ((maxXTmp - minXTmp) / 2);
                maxX = gamePlay.Interface.PlayArea.center.x - ((maxXTmp - minXTmp) / 2);
            }
            else
            { //keep the boss on the right side of the playArea
                minX = gamePlay.Interface.PlayArea.center.x + ((maxXTmp - minXTmp) / 2);
                maxX = gamePlay.Interface.PlayArea.max.x - ((maxXTmp - minXTmp) / 2);
            }
        }
        else
        {
            minX = gamePlay.Interface.PlayArea.min.x + ((maxXTmp - minXTmp) / 2);
            maxX = gamePlay.Interface.PlayArea.max.x - ((maxXTmp - minXTmp) / 2);
        }
        

        //gamePlay.Baddies.SetNum(transform.childCount);
        for(int i = 0;i < transform.childCount; i++)
        {
            gamePlay.Baddies.Add(transform.GetChild(i).gameObject);
        }

        //so each of the bosses stay on their side of the screen
        //if(gameObject.name != "SecondBoss" && twoBosses)
        //{
        //    transform.position = new Vector3((gamePlay.Interface.PlayArea.max.x * .25f) + Random.Range(-2, 2), transform.position.y, transform.position.z);
        //    maxX = gamePlay.Interface.PlayArea.center.x - ((maxXTmp - minXTmp) / 2);
        //    gamePlay.Baddies.SetNum(transform.childCount * 2);
        //}
        //else if(gameObject.name == "SecondBoss")
        //{
        //    transform.position = new Vector3((gamePlay.Interface.PlayArea.max.x * .75f) + Random.Range(-2, 2), transform.position.y, transform.position.z);
        //    minX = gamePlay.Interface.PlayArea.center.x + ((maxXTmp - minXTmp) / 2);
        //    directionX = -1;
        //}
        positionSet = true;
    }

    public void ShowPower(Transform boss, float power)
    {
        if (displayedBossPower)
        {
            Destroy(displayedBossPower);
        }
        float bossRight = boss.gameObject.GetComponent<BoxCollider2D>().bounds.max.x;
        Vector3 powerPos = new Vector3(bossRight + powerOffsetX, boss.position.y, boss.position.z);
        displayedBossPower = (GameObject)Instantiate(bossPower, powerPos, Quaternion.identity, boss);
        displayedBossPower.GetComponent<PowerBoss>().value = power;
    }

    private void OnDestroy()
    {
        if (this.enabled)
        {
            gamePlay.Score.DestroyEnergyPackets();
        }
    }
}
