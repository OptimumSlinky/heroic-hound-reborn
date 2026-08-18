using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class CDelay : MonoBehaviour
{
    public AudioSource m_Audiosource;
    public float m_delayInSeconds;
    public bool g_bstoppedAmbiance;

    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.GetComponent<AudioSource>();
        //StartCoroutine(playSoundAfterXSeconds(m_delayInSeconds));
        m_Audiosource.PlayDelayed(m_delayInSeconds);
    }


    private void Update()
    {
        if (!g_bstoppedAmbiance)
        {
            if (!m_Audiosource.isPlaying)
            {
                m_Audiosource.PlayDelayed(m_delayInSeconds);
            }
        }
    }


}
