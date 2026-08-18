/*******************************************
 * Filename:            CBonfire.cs
 * Date:                10/03/2021
 * Mod. Date:           10/03/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Manages the travel logic between the hub and dungeons' end
 ******************************************/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/*******************************************
 * hubStart                       Starting point in the hub area for fast-travel from dungeons' end
 ******************************************/
public class CBonfire : CInteractable
{
    private GameObject hubStart;

    /***************************************
     * Awake()         Standard Unity function
     *                 
     *                  
     * 
     * Mod date:        10/03/2021
     * Mod initials:    TCC
    **************************************/
    private void Awake()
    {
        // Create link to HubStart 
        hubStart = GameObject.FindWithTag("HubStart");
        m_cPlayer = GameObject.FindWithTag("Player");
    }

    public override void Interact()
    {
        // Teleport player back to starting point
        m_cPlayer.transform.position = hubStart.transform.position;
    }

    /***************************************
     * Update()         Standard Unity function
     *                 
     *                  
     * 
     * Mod date:        10/03/2021
     * Mod initials:    TCC
    **************************************/
    private void Update()
    {
        // Check distance between player and the bonfire
        float m_fDistance = Vector3.Distance(m_cPlayer.transform.position, transform.position);

        // Check player is in range to interact
        if (m_fDistance <= m_fRange)
        {
            // Check that the player has chosen to interact with the object
            if (m_cPlayer.GetComponent<CPlayerController>().m_bInteracting && !m_bHasBeenActivated)
            {
                Interact();
            }
        }
    }
}
