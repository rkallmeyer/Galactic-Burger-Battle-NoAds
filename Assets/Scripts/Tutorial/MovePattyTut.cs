using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.U2D;

public class MovePattyTut : MonoBehaviour
{
    //private GamePlay gamePlay;
    //private BaddyParentPatty parent;
    private Tutorial tutorial;
    private float xSpeed = 2;
    [SerializeField]
    private GameObject shot;
    private const float shotInterval = 2;
    private float shotTime;
    
    // Start is called before the first frame update
    void Start()
    {
        tutorial = GameObject.Find("GamePlay").GetComponent<Tutorial>();
        shotTime = Time.time + shotInterval;
    }

    // Update is called once per frame
    void Update()
    {
        if (tutorial.BaddyMove)
        {
            float curX = transform.position.x + xSpeed * Time.deltaTime;
            if(curX > tutorial.Interface.PlayArea.max.x)
            {
                curX -= tutorial.Interface.PlayArea.width;
            }
            transform.position = new Vector3(curX, transform.position.y, transform.position.z);
        }
        //if(Time.time > shotTime)
        //{
        //    Shoot();
        //    shotTime = Time.time + shotInterval;
        //}
    }

    public void Shoot() //if it's in the playArea, it's okay to shoot
    {
        //if (gamePlay != null && transform != null && gamePlay.Interface.PlayArea.Contains(new Vector2(transform.position.x, transform.position.y)))
        //{
        //    Vector3 shotPos = new Vector3(transform.position.x, transform.position.y + sprite.bounds.min.y, 0);
        //    GameObject thisShot = (GameObject)Instantiate(gamePlay.BaddyShot, shotPos, Quaternion.Euler(0, 180, 0));
        //}
        Vector3 shotPos = new Vector3(transform.position.x, transform.position.y + GetComponent<SpriteRenderer>().sprite.bounds.min.y, 0);
        GameObject.Instantiate(shot, shotPos, Quaternion.Euler(0, 180, 0));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerShot"))
        {
            tutorial.RegisterShot(transform);
            Destroy(gameObject);
        }
    }

    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.CompareTag("PlayerShot"))
    //    {
    //        if (gameObject.name == "pickle(Clone)" && collision.gameObject.name == "shotG(Clone)")
    //        {
    //            gamePlay.Trophies.Award(34); // Department of Redundancy Department
    //        }
    //        Destroy(collision.gameObject); //destroy projectile or player
    //        InGame = true;
    //        if (gamePlay.Score.Shots == 1 && gamePlay.Score.BaddiesHit == 0)
    //        {
    //            gamePlay.Trophies.Award(25); // 1 Shot 1 Kill
    //        }
    //        Destroy(gameObject); //destroy baddy
    //    }

    //}

    //private void OnDestroy()
    //{
    //    if (InGame)
    //    {
    //        //gamePlay.Score.Add(transform.position, isBoss);
    //        gamePlay.Score.Add(gameObject, isBoss);
    //        gamePlay.ExplodeBaddy(transform.position);
    //    }
    //}
}
