using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Packet : MonoBehaviour
{
    //public int WeaponType { get; private set; }
    [SerializeField]
    private int _weaponType;
    public int WeaponType
    {
        get
        {
            return _weaponType;
        }
        /*private set
        {
            _weaponType = value;
        }*/
    }
    private float speed = 3f;
    private float minY;
    private GamePlay gamePlay;

    private void Start()
    {
        gamePlay = GameObject.Find("GamePlay").GetComponent<GamePlay>();
        minY = gamePlay.Interface.PlayArea.y;
    }

    // Update is called once per frame
    void Update()
    {
        float curY = transform.position.y - speed * Time.deltaTime;
        if(curY < minY)
        {
            Destroy(gameObject);
        }
        else
        {
            transform.position = new Vector3(transform.position.x, curY, transform.position.z);
        }
    }

    private void OnDestroy()
    {
        if(WeaponType == 99)
        {
            gamePlay.Score.DestroyEnergyPackets(gameObject);
        }
    }
}
