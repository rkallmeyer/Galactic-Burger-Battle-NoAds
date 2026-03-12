using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shot : MonoBehaviour
{
    private const float shotSpeed = 7;
    private float swapTime = 0;
    private float maxY = 9999;
    private bool noDecrement = false;
    private GamePlay gamePlay;
    private GameObject ship;
    private GameObject relishSibling; //the GameObject for the other relish shot
    private bool siblingKill = false; //did on of this shot's siblings make a kill?
    private bool inGame = false; //was this an in game kill?

    private void Awake()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        ship = GameObject.Find("Ship(Clone)").gameObject;
        maxY = gamePlay.Interface.PlayArea.y + gamePlay.Interface.PlayArea.height;
    }

    // Update is called once per frame
    void Update()
    {
        if (!gamePlay.Settings.Paused)
        {
            if(Time.fixedTime > swapTime)
            {
                GetComponent<SpriteRenderer>().flipX = !GetComponent<SpriteRenderer>().flipX;
            }

            transform.Translate(Vector3.up * shotSpeed * Time.deltaTime);

            if(transform.position.y > maxY)
            {
                Destroy(gameObject);
            }

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Baddy>())
        {
            inGame = true;
        }
    }

    public void SetSiblingKill()
    {
        siblingKill = true;
    }

    public void SetSibling(GameObject _sibling)
    {
        relishSibling = _sibling;
    }

    private void OnDestroy()
    {
        if(inGame && relishSibling)
        {
            relishSibling.GetComponent<Shot>().SetSiblingKill();
            if(siblingKill && ship)
            {
                gamePlay.Trophies.Award(26); //1 shot 2 kills
            }
        }
        if(ship && !noDecrement)
        {
            ship.GetComponent<ShipCtrl>().DecrementShot();
        }
    }
}
