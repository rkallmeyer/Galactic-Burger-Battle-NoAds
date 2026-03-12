using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipSpawnTut : MonoBehaviour
{
    [SerializeField]
    private Sprite leftSprite;
    [SerializeField]
    private GameObject ship;
    private const float duration = 1;
    private const float endPos = 0;
    private const int easingStrength = 5;
    private float timer = 0;
    private bool left = false;
    //private GamePlay gamePlay;
    //private Tutorial tutorial;
    private float initialPos;
    private float initialScale;
    private float spawnDelay = 1; //the delay before spawning begins

    // Start is called before the first frame update
    void Start()
    {
        //gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        //tutorial = GameObject.Find("GamePlay").GetComponent<Tutorial>();
        if (!left)
        {
            GameObject leftSpawn = (GameObject)Instantiate(gameObject, new Vector3(transform.position.x * -1, transform.position.y, transform.position.z), Quaternion.Euler(0, 180, 0));
            //leftSpawn.GetComponent<ShipSpawn>().SetLeft();
            leftSpawn.GetComponent<ShipSpawnTut>().SetLeft();
            leftSpawn.GetComponent<SpriteRenderer>().sprite = leftSprite;
        }
        initialPos = transform.position.x;
        initialScale = transform.localScale.x;
        GetComponent<SpriteRenderer>().color = Color.clear;
    }

    // Update is called once per frame
    void Update()
    {
        //if (!gamePlay.Settings.Paused && (gamePlay.GameState.Name == "Playing" || gamePlay.GameState.Name == "LevelStart"))
        //{
            if(spawnDelay != -1 && timer >= spawnDelay)
            {
                spawnDelay = -1;
                timer = 0;
                GetComponent<SpriteRenderer>().color = Color.white;
            }
            else if(spawnDelay == -1 && timer < 1)
            {
                transform.position = new Vector3(Mathf.Lerp(initialPos, endPos, EaseIn(timer / duration)), transform.position.y, transform.position.z);
                transform.localScale = new Vector3(Mathf.Lerp(initialScale, 1, EaseIn(timer / duration)), transform.localScale.y, transform.localScale.z);
                //if (!left)
                //{
                //    gamePlay.Power.PowerUpOrDown(Mathf.Lerp(0, 100, EaseIn(timer / duration)));
                //}
                timer += Time.deltaTime;
            }
            else if(spawnDelay == -1)
            {
                transform.position = new Vector3(0, transform.position.y, transform.position.z);
                if (left)
                {
                    //gamePlay.Power.DestroySound();
                    Instantiate(ship, transform.position, Quaternion.Euler(0, 180, 0));

                }
                Destroy(gameObject);
            }
            else
            {
                timer += Time.deltaTime;
            }
        //}
    }

    private float EaseIn(float n)
    {
        return Mathf.Pow(n, easingStrength);
    }

    public void SetLeft()
    {
        left = true;
    }
}
