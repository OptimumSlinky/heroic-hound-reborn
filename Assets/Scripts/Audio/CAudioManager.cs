using System.Collections;
using System.Collections.Generic;
using UnityEngine.Audio;
using System;
using UnityEngine;


[System.Serializable]
public struct t_Sound{
    public string t_sname;

    public AudioClip t_clip;
    public AudioMixerGroup t_outputAudioMixerGroup;

    [Range(0f, 1f)]
    public float t_fvolume;
    [Range(.1f, 3f)]
    public float t_fpitch;
    [Range(0f, 1f)]
    public float t_fspatialBlend;


    public bool t_bloop;
    public bool t_bPointPlay;
    public Transform t_transform;

    [HideInInspector]
    public AudioSource t_source;
}


/*******************************************
 * Filename:            CAudioManager.cs
 * Date:                08/23/2021
 * Mod. Date:           11/01/2021
 * Mod. Initials:       MRHA
 * Author:              Angel Rivera-Velez
 * Purpose:             This controls the managment of audio 
 ******************************************/

public class CAudioManager : MonoBehaviour
{
    /***************************************
  * m_Sounds:               An array of audiosources to be held and used
  * cAudioManagerInstance: An instance of the audiomanager that will be used to keep sounds like background music constant and not break
  *                        overall immersion, it also doubles as a great reference for things that need an instance of the audiomanager

  **************************************/
    public t_Sound[] m_Sounds;
    public static CAudioManager cAudioManagerInstance;


    /*******************************************
* Awake()      Instantiates the audiosources in the array of sounds
*                  
* 
* ins:
*                   None
* 
* Mod date:        09/06/2021
* Mod initials:    ARV
*******************************************/
    void Awake()
    {
        if(cAudioManagerInstance == null)
        {
            cAudioManagerInstance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

    for( int i = 0; i< m_Sounds.Length;i++)
        {
            m_Sounds[i].t_source = gameObject.AddComponent<AudioSource>();
            m_Sounds[i].t_source.clip = m_Sounds[i].t_clip;
            m_Sounds[i].t_source.volume = m_Sounds[i].t_fvolume;
            m_Sounds[i].t_source.pitch = m_Sounds[i].t_fpitch;
            m_Sounds[i].t_source.loop = m_Sounds[i].t_bloop;
            m_Sounds[i].t_source.spatialBlend = m_Sounds[i].t_fspatialBlend;
            m_Sounds[i].t_source.outputAudioMixerGroup = m_Sounds[i].t_outputAudioMixerGroup;
            m_Sounds[i].t_bPointPlay = m_Sounds[i].t_bPointPlay;
            m_Sounds[i].t_transform = m_Sounds[i].t_transform;
        }    
    }


    /*******************************************
   * Play()      Searches for the audiosource as passed in by the name
   *            and then if it finds it, it plays the audio.
   *                  
   * 
   * ins:
   *                  String name
   * 
   * Mod date:        11/01/2021
   * Mod initials:    MRHA
  *******************************************/

    public void Play (string m_name)
    {
        t_Sound m_sound = Array.Find(m_Sounds, _sound => _sound.t_sname == m_name);
        if (m_sound.t_source == null)
        {
            return;
        }
       
        if (!m_sound.t_source.isPlaying)
        {
            m_sound.t_source.Play();
        }
    }

}