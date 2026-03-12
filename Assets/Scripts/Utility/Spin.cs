using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spin : MonoBehaviour
{
    private float speed = .05f;
    private float rotAngle = 22.5f;
    private float rotTime;
    private GamePlay gamePlay;

    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").gameObject.GetComponent<GamePlay>();
        rotTime = Time.time + speed;
    }

    // Update is called once per frame
    void Update()
    {
        if((!gamePlay || !gamePlay.Settings.Paused) && Time.time > rotTime)
        {
            Quaternion curRot = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z + rotAngle);
            transform.rotation = curRot;
            rotTime = Time.time + speed;
        }
    }
}
