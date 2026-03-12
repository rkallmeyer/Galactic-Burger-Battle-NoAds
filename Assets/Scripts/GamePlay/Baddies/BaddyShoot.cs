using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaddyShoot : MonoBehaviour
{
    private GameObject[] baddies = null; //collection baddies in the current level
    //private float shotInterval = 0; //the time between shots
    private float shotTime = 0; //holds the time for the next shot
    private int shooter1 = 0; //one of the baddies that shoots
    private int shooter2 = 2; //the other baddy that shoots
    private bool firstShooter = true; //allows the current shooting baddy to altername
    private GamePlay gamePlay;

    // Start is called before the first frame update
    void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!gamePlay.Settings.Paused && baddies != null && baddies.Length != 0 && Time.time > shotTime)
        {
            int thisShooter = shooter1;
            if (!firstShooter)
            {
                thisShooter = shooter2;
                firstShooter = true;
            }
            else
            {
                firstShooter = false;
            }
            if (!baddies[thisShooter])
            {
                for(int i = thisShooter + 1;i < baddies.Length; i++)
                {
                    if(i != shooter1 && i != shooter2 && baddies[i])
                    {
                        if(thisShooter == shooter1)
                        {
                            shooter1 = i;
                        }
                        else
                        {
                            shooter2 = i;
                        }
                        break;
                    }
                }
            }
            if (baddies[thisShooter] && baddies[thisShooter].GetComponent<Baddy>())
            {
                baddies[thisShooter].GetComponent<Baddy>().Shoot();
            }
            //shotTime = Time.time + shotInterval;
            shotTime = Time.time + gamePlay.Baddies.ShotInterval;
        }
    }

    public void SetBaddies(GameObject[] _baddies)
    {
        baddies = _baddies;
    }

    /*public void SetShotInterval(float _shotInterval)
    {
        shotInterval = _shotInterval;
    }*/
}
