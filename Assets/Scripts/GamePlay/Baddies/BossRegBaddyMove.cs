using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossRegBaddyMove : MonoBehaviour
{
    private float speed = -1;
    private GamePlay gamePlay;
    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        BossParent bossParent = (BossParent)FindObjectOfType(typeof(BossParent));
        if (bossParent)
        {
            speed = bossParent.MoveSpeed / 2f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (speed != -1 && !gamePlay.Settings.Paused) //speed = -1 if it's not a boss child
        {
            float curY = transform.position.y - speed * Time.deltaTime;
            float curX = transform.position.x - speed * Time.deltaTime;
            if (curY < gamePlay.Interface.PlayArea.y)
            {
                curY = transform.position.y + gamePlay.Interface.PlayArea.height;
            }
            if (curX < gamePlay.Interface.PlayArea.x)
            {
                curX = transform.position.x + gamePlay.Interface.PlayArea.width;
            }
            else if (curX > gamePlay.Interface.PlayArea.x + gamePlay.Interface.PlayArea.width)
            {
                curX = transform.position.x - gamePlay.Interface.PlayArea.width;
            }
            transform.position = new Vector3(curX, curY, transform.position.z);
        }
    }

    public void SetSpeed(float _speed)
    {
        speed = _speed;
    }
}
