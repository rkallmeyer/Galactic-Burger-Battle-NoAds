using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipCtrlTut : MonoBehaviour
{
    [SerializeField]
    private Sprite[] sprites; //ship sprites
    [SerializeField]
    private GameObject[] shots; //shot prefabs
    //[SerializeField]
    //private GameObject oneFifty; //points150 sprite displayed when a packet is grabbed
    //[SerializeField]
    //private GameObject explode; //the explode prefab
    [SerializeField]
    private GameObject[] weaponSplats; //the splat objects for each weapon the appear when a baddy is hit
    [SerializeField]
    private AudioClip shotSound; //the shooting sound
    //[SerializeField]
    //private GameObject packetPowerUpSound; //the powerUp sound prefab
    //[SerializeField]
    //private GameObject packetEnergySound; //the energy powerUp prefab
    private const float moveSpeed = 3; //the speed that the ship moves
    public int WeaponType { get; private set; } //type of weapon
    public int WeaponNumber { get; private set; } //number of shooters
    private int numShots = 0; //number of shots on the screen
    private const int maxShots = 3; //max number of shots allowed on the screen
    private const float blinkRate = 15; //the speed it blinks when invincible
    //private GamePlay gamePlay;
    private Tutorial tutorial;
    private Vector2 size; //size of the ship's collder
    private bool invincible = true; //is the ship invincible
    private float invincibleTime = -1; //the time at which the ship is no longer invincible
    public bool InGame { get; private set; } = false; //was the death the result of an in game action?
    private float idleTimer = -1; //for "Are you still there?" trophy
    //private int leftLimitTouchedLvl = -1; //for "Edge of the Known Universe" trophy
    //private int rightLimitTouchedLvl = -1; //for "Edge of the Known Universe" trophy

    private void Awake()
    {
        size = transform.GetComponent<BoxCollider2D>().size;
        invincibleTime = Time.time + 2;
        //gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        tutorial = GameObject.Find("GamePlay").GetComponent<Tutorial>();
        //WeaponType = gamePlay.Defaults.WeaponType;
        //WeaponNumber = gamePlay.Defaults.WeaponNumber;
        WeaponType = 0;
        WeaponNumber = 1;
        //gamePlay.SetExplode(weaponSplats[WeaponType]);
        //gamePlay.Power.PowerUpDone();
    }

    // Update is called once per frame
    void Update()
    {
        //if (gamePlay.FirePressed)
        //{
        //    if(numShots < WeaponNumber * maxShots)
        //    {
        //        Shoot();
        //    }
        //    gamePlay.FireButtonUp();
        //}
        if (tutorial.FirePressed){
            if (numShots < WeaponNumber * maxShots)
            {
                Shoot();
            }
            tutorial.FireButtonUp();
        }

        int moveNum = 0;
        int xScale = 1;
        if (tutorial.LeftPressed)
        {
            Vector3 posTmp = transform.position;
            if(transform.position.x - size.x / 2 > tutorial.Interface.PlayArea.x)
            {
                posTmp.x -= moveSpeed * Time.deltaTime;
            }
            else
            {
                posTmp.x = tutorial.Interface.PlayArea.x + size.x / 2;
            }
            transform.position = posTmp;
            moveNum = 1;
        }
        else if (tutorial.RightPressed)
        {
            Vector3 posTmp = transform.position;
            if(transform.position.x + size.x / 2 < tutorial.Interface.PlayArea.x + tutorial.Interface.PlayArea.width)
            {
                posTmp.x += moveSpeed * Time.deltaTime;
            }
            else
            {
                posTmp.x = tutorial.Interface.PlayArea.x + tutorial.Interface.PlayArea.width - size.x / 2;
            }
            transform.position = posTmp;
            xScale = -1;
            moveNum = 1;
        }
        //if(gamePlay.LeftPressed && gamePlay.RightPressed)
        //{
        //    gamePlay.Trophies.Award(27); //Are you lost?
        //}
        //else if (gamePlay.LeftPressed)
        //{
        //    Vector3 posTmp = transform.position;
        //    if(transform.position.x - size.x / 2 > gamePlay.Interface.PlayArea.x)
        //    {
        //        posTmp.x -= moveSpeed * Time.deltaTime;
        //    }
        //    else
        //    {
        //        leftLimitTouchedLvl = gamePlay.Score.Level;
        //        posTmp.x = gamePlay.Interface.PlayArea.x + size.x / 2;
        //    }
        //    transform.position = posTmp;
        //    moveNum = 1;
        //}
        //else if (gamePlay.RightPressed)
        //{
        //    Vector3 posTmp = transform.position;
        //    if(transform.position.x + size.x / 2f < gamePlay.Interface.PlayArea.x + gamePlay.Interface.PlayArea.width)
        //    {
        //        posTmp.x += moveSpeed * Time.deltaTime;
        //    }
        //    else
        //    {
        //        rightLimitTouchedLvl = gamePlay.Score.Level;
        //        posTmp.x = gamePlay.Interface.PlayArea.x + gamePlay.Interface.PlayArea.width - size.x / 2;
        //    }
        //    transform.position = posTmp;
        //    xScale = -1;
        //    moveNum = 1;
        //}

        GetComponent<SpriteRenderer>().sprite = sprites[6 * WeaponType + (WeaponNumber - 1) * 2 + moveNum];
        transform.localScale = new Vector3(xScale, 1, 1);

        //CheckInvincible();
        //CheckMovementTrophies();
    }

    //private void CheckInvincible()
    //{
    //    if(invincible && invincibleTime != -1 && Time.time > invincibleTime)
    //    {
    //        GetComponent<SpriteRenderer>().color = Color.white;
    //        invincible = false;
    //    }
    //    else if (invincible)
    //    {
    //        GetComponent<SpriteRenderer>().color = Color.Lerp(Color.white, Color.clear, Mathf.PingPong(Time.time * blinkRate, 1));
    //    }
    //}

    //private void CheckMovementTrophies()
    //{
    //    if(gamePlay.LeftPressed && gamePlay.RightPressed)
    //    {
    //        gamePlay.Trophies.Award(27); //"Are you lost?
    //    }
    //    if(!gamePlay.Settings.Paused && idleTimer == -1 && !gamePlay.LeftPressed && !gamePlay.RightPressed && !gamePlay.FirePressed)
    //    {
    //        idleTimer = Time.time + 10;
    //    }
    //    else if(gamePlay.LeftPressed || gamePlay.RightPressed || gamePlay.FirePressed)
    //    {
    //        idleTimer = -1;
    //    }
    //    if(idleTimer != -1 && Time.time > idleTimer)
    //    {
    //        gamePlay.Trophies.Award(36); //Are you still there?
    //    }
    //    if(leftLimitTouchedLvl != -1 && rightLimitTouchedLvl != -1 && leftLimitTouchedLvl == rightLimitTouchedLvl)
    //    {
    //        gamePlay.Trophies.Award(35); //Edge of the known universe
    //    }
    //}

    private void Shoot()
    {
        //if (gamePlay.Settings.FxOn)
        //{
            GetComponent<AudioSource>().PlayOneShot(shotSound, 1);
        //}
        for(int i = 1;i <= WeaponNumber; i++)
        {
            numShots++;
            float shotX = transform.position.x;
            float shotY = transform.position.y + size.y / 2;
            float shotRotate = 0;

            if(i == 3 || (WeaponNumber == 2 && i == 1))
            {
                //shotX += .42f;
                shotX += .20f;
                shotY -= .45f;
                shotRotate = -5;
            }
            else if((WeaponNumber == 2 && i == 2) || i == 2 && WeaponNumber == 3)
            {
                //shotX -= .42f;
                shotX -= .20f;
                shotY -= .45f;
                shotRotate = 5;
            }

            if(WeaponType == 3)
            {
                GameObject thisShot = (GameObject)Instantiate(shots[3], new Vector3(shotX, shotY, transform.position.z), Quaternion.Euler(0, 0, shotRotate - 7));
                GameObject secondShot = (GameObject)Instantiate(shots[3], new Vector3(shotX, shotY, transform.position.z), Quaternion.Euler(0, 0, shotRotate + 7));
                thisShot.GetComponent<Shot>().SetSibling(secondShot);
                secondShot.GetComponent<Shot>().SetSibling(thisShot);
            }
            else
            {
                Instantiate(shots[WeaponType], new Vector3(shotX, shotY, transform.position.z), Quaternion.Euler(0, 0, shotRotate));
            }

            //gamePlay.Score.IncrementShots();

        }


    }

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if(!invincible && (collision.GetComponent<ShotBaddy>() != null || collision.GetComponent<Baddy>() != null))
    //    {
    //        InGame = true;
    //        if(collision.GetComponent<Baddy>() != null && collision.GetComponent<ShotBaddy>() == null)
    //        {
    //            collision.GetComponent<Baddy>().SetInGame();
    //            //gamePlay.Trophies.Award(15); //Kamikaze
    //        }
    //        Destroy(collision.gameObject);
    //        Destroy(gameObject);
    //    }
    //    else if(collision.GetComponent<Packet>() != null)
    //    {
    //        int tmpWeaponType = collision.GetComponent<Packet>().WeaponType;
    //        Destroy(collision.gameObject);
    //        if(tmpWeaponType == 99)
    //        {
    //            //gamePlay.Power.Add(); //this no longer works because GameStatePlaying handles counting power down
    //            gamePlay.Power.EnergyPacketCollided();
    //            if(gamePlay.Settings.FxOn && gamePlay.Power.Value > 27)
    //            {
    //                Instantiate(packetEnergySound);
    //            }
    //        }
    //        else if(tmpWeaponType == WeaponType)
    //        {
    //            WeaponNumber++;
    //            if(WeaponNumber == 2)
    //            {
    //                gamePlay.Trophies.Award(21); //double trouble
    //            }
    //            else if(WeaponNumber == 3)
    //            {
    //                gamePlay.Trophies.Award(22); //triple threat
    //                if(WeaponType == 3)
    //                {
    //                    gamePlay.Trophies.Award(23); //triforce
    //                }
    //            }
    //            if(WeaponNumber > 3)
    //            {
    //                WeaponNumber = 3;
    //                gamePlay.Score.Add(150);
    //                GameObject goTmp = (GameObject)Instantiate(oneFifty, new Vector3(transform.position.x, transform.position.y + size.y, transform.position.z), Quaternion.Euler(0, 0, 0));
    //                if (gamePlay.Settings.FxOn)
    //                {
    //                    goTmp.GetComponent<AudioSource>().Play();
    //                }
    //            }
    //            else
    //            {
    //                if (gamePlay.Settings.FxOn)
    //                {
    //                    Instantiate(packetPowerUpSound);
    //                }
    //            }
    //        }
    //        else
    //        {
    //            WeaponType = tmpWeaponType;
    //            WeaponNumber = 1;
    //            gamePlay.SetExplode(weaponSplats[tmpWeaponType]);
    //            if (gamePlay.Settings.FxOn)
    //            {
    //                Instantiate(packetPowerUpSound);
    //            }
    //        }
    //        gamePlay.Trophies.CheckPackets(collision.gameObject.name);
    //    }
    //}

    //public void Kill()
    //{
    //    InGame = true;
    //    gamePlay.Power.DestroySound();
    //    Destroy(gameObject);
    //}

    //private void OnDestroy()
    //{
    //    if (InGame)
    //    {
    //        Vector3 posTmp = transform.position;
    //        posTmp.x += GetComponent<BoxCollider2D>().offset.x;
    //        posTmp.y += GetComponent<BoxCollider2D>().offset.y;
    //        GameObject thisExplode = (GameObject)Instantiate(explode, posTmp, Quaternion.Euler(0, 0, 0));
    //        thisExplode.GetComponent<AudioSource>().mute = !gamePlay.Settings.FxOn;
    //        gamePlay.Score.DecrementLives();
    //        Handheld.Vibrate();
    //    }
    //}

    public void DecrementShot()
    {
        if (numShots > 0)
        {
            numShots--;
        }
    }
}
