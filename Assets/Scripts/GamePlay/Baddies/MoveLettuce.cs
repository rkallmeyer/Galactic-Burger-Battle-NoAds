using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLettuce : MonoBehaviour
{
    private GamePlay gamePlay;
    private BaddyParentLettuce parent;
    private float xSpeed;

    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").gameObject.GetComponent<GamePlay>();
        if (transform.parent)
        {
            GameObject goTmp = transform.parent.gameObject;
            if (goTmp) //when it's a regular baddy spawned by a boss, there is no BaddyParentLettuce
            {
                if (goTmp.GetComponent<BaddyParentLettuce>())
                {
                    parent = goTmp.GetComponent<BaddyParentLettuce>();
                }
            }
        }
       // parent = transform.parent.gameObject.GetComponent<BaddyParentLettuce>();
    }

    // Update is called once per frame
    void Update()
    {
        if(gamePlay && !gamePlay.Settings.Paused && parent)
        {
            float curX = transform.position.x + xSpeed * parent.LeftRightSpeed * Time.deltaTime;
            float curY = transform.position.y - parent.YSpeed * Time.deltaTime;
            //if (curX > gamePlay.Interface.PlayArea.max.x) //from MovePatty
            //curX -= gamePlay.Interface.PlayArea.width;
            if (curX > gamePlay.Interface.PlayArea.max.x)
            {
                curX -= gamePlay.Interface.PlayArea.width;
            }
            else if(curX < gamePlay.Interface.PlayArea.min.x)
            {
                curX += gamePlay.Interface.PlayArea.width;
            }
            if(curY < gamePlay.Interface.PlayArea.min.y)
            {
                curY += gamePlay.Interface.PlayArea.height;
                //if (gamePlay.Baddies.Num == 15 && gameObject.name == "firstBaddy")
                if(gamePlay.Baddies.Count == 15 && gameObject.name == "firstBaddy")
                {
                    gamePlay.Trophies.Award(49); //Look At 'Em Go
                }
            }
            transform.position = new Vector3(curX, curY, 0);
        }
    }

    public void SetXSpeed(float _xSpeed)
    {
        xSpeed = _xSpeed;
    }
}
