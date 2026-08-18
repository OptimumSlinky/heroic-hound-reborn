using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/*******************************************
 * Filename:            CMixlevels.cs
 * Date:                08/27/2021
 * Mod. Date:           11/01/2021
 * Mod. Initials:       ARV
 * Author:              Angel Rivera-Velez
 * Purpose:             This mixes the levels for audio that has been exposed by the audio mixer.
 ******************************************/
public class CMixLevels : MonoBehaviour
{

    /***************************************
    * g_MasterMixer:                 A reference to the audiomixer so it can be affected in run-time
    **************************************/
    public AudioMixer g_MasterMixer;

    /*******************************************
    * SetMasterVolumeLevel()          Function that sets the master volume based on the float passed to it
    *                 
    * ins:
    *                  float fmasterVolumeLevel
    * 
    * Mod date:        11/01/2021
    * Mod initials:    ARV
    *******************************************/
    public void SetMasterVolumeLevel(float fmasterVolumeLevel)
    {
        g_MasterMixer.SetFloat("MasterVol", fmasterVolumeLevel);
    }

 /*******************************************
 * SetMusicLevel()          Function that sets the music volume based on the float passed to it
 *                 
 * ins:
 *                  float fmusiclevel
 * 
 * Mod date:        11/01/2021
 * Mod initials:    ARV
 *******************************************/
    public void SetMusicLevel(float fmusicLevel)
    {
        g_MasterMixer.SetFloat("BackgroundMusicVol", fmusicLevel);
    }

 /*******************************************
 * SetMenuLevel()          Function that sets the menu volume based on the float passed to it
 *                 
 * ins:
 *                  float fmenulevel
 * 
 * Mod date:        11/01/2021
 * Mod initials:    ARV
 *******************************************/
    public void SetMenuLevel(float fmenuLevel)
    {
        g_MasterMixer.SetFloat("MenuVol", fmenuLevel);
    }

/*******************************************
* SetSFXLevel()          Function that sets the sound effects volume based on the float passed to it
*                 
* ins:
*                  float fsfxlevel
* 
* Mod date:        11/01/2021
* Mod initials:    ARV
*******************************************/
    public void SetSFXLevel(float fsfxLevel)
    {
        g_MasterMixer.SetFloat("SoundEffectsVol", fsfxLevel);
    }


}
