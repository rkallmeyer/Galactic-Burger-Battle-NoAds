using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotBaddyTut : MonoBehaviour
{
    private float shotSpeed;
    private float minY;
    //private GamePlay gamePlay;
    private Tutorial tutorial;

    // Start is called before the first frame update
    void Start()
    {
        //gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        //shotSpeed = gamePlay.Baddies.ShotSpeed;
        //minY = gamePlay.Interface.PlayArea.y;
        tutorial = GameObject.Find("GamePlay").GetComponent<Tutorial>();
        shotSpeed = 4;
        minY = tutorial.Interface.PlayArea.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (tutorial.BaddyMove)
        {
            transform.Translate(Vector3.down * shotSpeed * Time.deltaTime);
            if (transform.position.y < minY)
            {
                Destroy(gameObject);
            }
        }
    }
}
