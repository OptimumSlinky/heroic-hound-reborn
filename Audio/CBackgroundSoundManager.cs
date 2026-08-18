using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CBackgroundSoundManager : MonoBehaviour
{
    public AudioSource g_backgroundSound;
    

    public void changeBackgroundMusic(AudioClip m_music)
    {
        if (g_backgroundSound.clip.name == m_music.name)
        {
            return;
        }

        g_backgroundSound.Stop();
        g_backgroundSound.clip = m_music;
        g_backgroundSound.Play();
    }
}
