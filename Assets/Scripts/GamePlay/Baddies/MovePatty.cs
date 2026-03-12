using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePatty : MonoBehaviour
{
    private GamePlay gamePlay;
    private BaddyParentPatty parent;
    
    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        if (transform.parent)
        {
            parent = transform.parent.gameObject.GetComponent<BaddyParentPatty>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(!gamePlay.Settings.Paused && parent)
        {
            float curX = transform.position.x + parent.XSpeed * Time.deltaTime;
            if(parent.XSpeed < 0)
            {
                Debug.Log("xspeed is negative -- " + parent.XSpeed);
            }
            if(Time.deltaTime < 0)
            {
                Debug.Log("time.deltaTime is negative -- " + Time.deltaTime);
            }
            if (curX > gamePlay.Interface.PlayArea.max.x)
            {
                curX -= gamePlay.Interface.PlayArea.width;
                //if(gamePlay.Baddies.Num == 15 && gameObject.name == "firstBaddy")
                if(gamePlay.Baddies.Count == 15 && gameObject.name == "firstBaddy")
                {
                    gamePlay.Trophies.Award(49); //Look At 'Em Go
                }
            }
            transform.position = new Vector3(curX, transform.position.y, transform.position.z);
        }
    }
}
