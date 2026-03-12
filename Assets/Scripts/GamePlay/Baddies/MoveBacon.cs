using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBacon : MonoBehaviour
{
    private GamePlay gamePlay;
    private BaddyParentBacon parent;
    //private MoveBacon rowMate = null;
    private int row;
    private int col;

    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        if (transform.parent)
        {
            GameObject goTmp = transform.parent.gameObject;
            if (goTmp)
            {
                parent = goTmp.GetComponent<BaddyParentBacon>();
            }
        }
        
        //parent = transform.parent.gameObject.GetComponent<BaddyParentBacon>();
    }

    // Update is called once per frame
    void Update()
    {
        if(parent && !gamePlay.Settings.Paused)
        {
            float curX = transform.position.x + parent.XSpeed * Time.deltaTime;
            float curY = transform.position.y - parent.YSpeed * Time.deltaTime;
            if(curX > gamePlay.Interface.PlayArea.max.x)
            {
                curX -= gamePlay.Interface.PlayArea.width;
            }
            else if(curX < gamePlay.Interface.PlayArea.min.x)
            {
                curX += gamePlay.Interface.PlayArea.width;
            }
            //make sure this baddy isn't sharing a slot with one of its rowmats
            if(curY < gamePlay.Interface.PlayArea.min.y)
            {
                curX = parent.GetNewRandomSlot(row, col, this);
                curY += gamePlay.Interface.PlayArea.height;
            }

            transform.position = new Vector3(curX, curY, 0);
        }
    }

    public void SetRowCol(int _row, int _col)
    {
        row = _row;
        col = _col;
    }

    private void OnDestroy()
    {
        if (parent)
        {
            parent.RemoveSlot(row, col);
        }
    }
}
