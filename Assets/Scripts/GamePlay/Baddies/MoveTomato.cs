using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveTomato : MonoBehaviour
{
    private BaddyParentTomato parent;
    private GamePlay gamePlay;
    
    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        Transform trTmp = transform.parent;
        if (trTmp)
        {
            GameObject goTmp = transform.parent.gameObject;
            if (goTmp != null)
            {
                parent = goTmp.GetComponent<BaddyParentTomato>();
            }
        }


        
        //parent = transform.parent.gameObject.GetComponent<BaddyParentTomato>();
    }

    // Update is called once per frame
    void Update()
    {
        if(parent && gamePlay && !gamePlay.Settings.Paused)
        {
            float curY = transform.position.y - parent.YSpeed * Time.deltaTime;
            if(curY < gamePlay.Interface.PlayArea.min.y)
            {
                curY += gamePlay.Interface.PlayArea.height;
                //if (gamePlay.Baddies.Num == 15 && gameObject.name == "firstBaddy")
                if(gamePlay.Baddies.Count == 15 && gameObject.name == "firstBaddy")
                {
                    gamePlay.Trophies.Award(49); //Look At 'Em Go
                }
            }
            transform.position = new Vector3(transform.position.x, curY, 0);
        }

        //if x outside of playArea, wrap
        //if(transform.position.x > gamePlay.Interface.PlayArea.max.x)
        //{
        //    transform.position = new Vector3(transform.position.x - gamePlay.Interface.PlayArea.width, transform.position.y, transform.position.z);
        //}
        //else if(transform.position.x < gamePlay.Interface.PlayArea.min.x)
        //{
        //    transform.position = new Vector3(transform.position.x + gamePlay.Interface.PlayArea.width, transform.position.y, transform.position.z);
        //}
        //still need to stay with formation though
    }
}
