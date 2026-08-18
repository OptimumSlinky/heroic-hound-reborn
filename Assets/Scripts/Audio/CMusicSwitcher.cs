using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CMusicSwitcher : MonoBehaviour
{
    public AudioClip g_newTrack;
    private CBackgroundSoundManager g_backgroundSoundManager;


    private void Start()
    {
        g_backgroundSoundManager = FindObjectOfType<CBackgroundSoundManager>();
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            g_backgroundSoundManager.changeBackgroundMusic(g_newTrack);
        }
    }
}
