using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cnpc : CInteractable
{
    CDialogueTrigger g_Dialogue;

    private void Awake()
    {
        // Get reference to player
        m_cPlayer = GameObject.FindWithTag("Player");
        g_Dialogue = GetComponent<CDialogueTrigger>();
    }

    /***************************************
     * Interact()       --
     *                 
     *                  
     * 
     * Mod date:        10/05/2021
     * Mod initials:    MRHA
    **************************************/
    public override void Interact()
    {
        // Interact with player
        //Debug.Log("Player interacted with NPC!");
        if (CDialogueManager.instance.g_bconversationActive == false)
        {
            g_Dialogue.TriggerDialogue();
        }
        //if(g_DialogueManager.g_conversationActive==true)
        //{
        //    g_DialogueManager.DisplayNextSentence();
        //}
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
