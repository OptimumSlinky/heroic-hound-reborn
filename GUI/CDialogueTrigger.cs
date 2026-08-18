using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*******************************************
 * Filename:            CDialogueTrigger.cs
 * Date:                10/06/2021
 * Mod. Date:           10/09/2021
 * Mod. Initials:       ARV
 * Author:              Angel Rivera-Velez
 * Purpose:             This controls the starting of conversations 
 ******************************************/

public class CDialogueTrigger : MonoBehaviour
{
    public CDialoguePack g_DialoguePack;
    public CDialogue g_dialogue;
    public int g_numberOfConversations = 1;


    private void Start()
    {
        g_DialoguePack.Start();
        g_numberOfConversations = g_DialoguePack.g_listOfDialogues.Length; //this reads as 0 for some reason even if it is different in the editor not sure why
    }

    public void TriggerDialogue()
    {
        //this is for starting the conversation
        //m_cDialogueManager.StartDialogue(g_dialogue);
        CDialogueManager.instance.startDialoguePack(g_DialoguePack);
    }
}