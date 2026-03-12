using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundSimple : MonoBehaviour
{
    [SerializeField]
    private bool playAndDie = false;
    [SerializeField]
    private AudioClip sound;
    private float destroyTime = -1;
    // Start is called before the first frame update
    void Start()
    {
        if (!playAndDie)
        {
            GetComponent<AudioSource>().PlayOneShot(sound, 1);
        }
        else
        {
            GetComponent<AudioSource>().PlayOneShot(sound, 1);
            destroyTime = Time.time + sound.length + .5f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(playAndDie && destroyTime != -1 && Time.time > destroyTime)
        {
            Destroy(gameObject);
        }
    }
}
