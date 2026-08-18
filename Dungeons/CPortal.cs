/*******************************************
 * Filename:            CPortal.cs
 * Date:                10/03/2021
 * Mod. Date:           10/19/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Manages the portal logic between the hub and dungeons' end
 ******************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*******************************************
 * mc_HubStart                                  Starting point in the hub area for fast-travel from dungeons' end
 ******************************************/
public class CPortal : MonoBehaviour
{
    /*****************************
     * LevelComplete    An event that announces level compltion
    *****************************/
    public delegate void LevelComplete();
    public static event LevelComplete OnLevelComplete;

    public GameObject mc_HubStart;

    /***************************************
     * Awake()         Standard Unity function
     *                 
     *                  
     * 
     * Mod date:        09/13/2021
     * Mod initials:    TCC
    **************************************/
    private void Awake()
    {
        // Create link to HubStart 
        mc_HubStart = GameObject.FindWithTag("HubStart");
    }

    /***************************************
     * OnTriggerEnter()         Checks to see if the player has entered the collider and cues travel logic
     *                 
     *                  
     * 
     * Mod date:        10/20/2021
     * Mod initials:    ARV
    **************************************/
    private void OnTriggerEnter(Collider other)
    {
        // Only player should trigger travel logic
        if (other.name == "Player")
        {
            // Teleport player back to hub start
            other.transform.position = mc_HubStart.transform.position;
            CAudioManager.cAudioManagerInstance.Play("PortalActivation");
            CAudioManager.cAudioManagerInstance.Play("PortalAmbient");
            OnLevelComplete?.Invoke();
        }
    }
}
