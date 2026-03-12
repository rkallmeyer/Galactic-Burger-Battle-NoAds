using UnityEngine;

public class MusicBoss : MonoBehaviour
{
    [SerializeField]
    private AudioClip bossMusic; //the background music
    private bool introDone = false;

    private void Update()
    {
        if(!introDone && !GetComponent<AudioSource>().isPlaying)
        {
            GetComponent<AudioSource>().clip = bossMusic;
            GetComponent<AudioSource>().Play();
            GetComponent<AudioSource>().loop = true;
            introDone = true;
        }
    }
}
