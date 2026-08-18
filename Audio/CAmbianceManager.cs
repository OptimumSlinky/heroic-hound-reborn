using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CAmbianceManager : MonoBehaviour
{
    public bool g_bstopMusic;
    public AudioSource g_AmbianceClip;
    public CDelay g_delayScriptReference;


    public void Start()
    {
        g_delayScriptReference = FindObjectOfType<CDelay>();
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            if (g_bstopMusic)
            {
                g_delayScriptReference.g_bstoppedAmbiance = true;
                g_AmbianceClip.Stop();
            }
            else
            {
                g_delayScriptReference.g_bstoppedAmbiance = false;
                if (!g_AmbianceClip.isPlaying)
                {
                g_AmbianceClip.Play();
                }
            }
        }
    }
}
