using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*******************************************
 * Filename:            CDialoguePack.cs
 * Date:                10/09/2021
 * Mod. Date:           10/09/2021
 * Mod. Initials:       ARV
 * Author:              Angel Rivera-Velez
 * Purpose:             This controls the managment multiple conversations of dialogue that the NPC's will hold
 ******************************************/
[System.Serializable]
public class CDialoguePack
{
    public int currentConversation=0;
    public bool hadFirstConversationOnce = false;
    //public int g_numberOfConversations;
    public CDialogue[] g_listOfDialogues;
    public GameObject g_DialogueMarker;
    private CPlayerInventory m_cPlayerInventory;
    public string g_nBlueKeyID = "Blue Crystal";
    public string g_nRedKeyID = "Red Crystal";
    public string g_nFinalKeyID = "Final Crystal";
    public bool g_bfirstKeyfound = false;
    public bool g_bsecondKeyfound = false;
    public bool g_bfinalKeyfound = false;
    public bool g_bkillingObjective;
    public int g_nKillsleft;
    public bool g_bgatheringObjective;
  

    /*******************************************
    * achievedObjective()   Marks the objective as complete
    *                 
    * ins:
    *                  void
    * 
    * Mod date:        10/11/2021
    * Mod initials:    ARV
    *******************************************/
    public void achievedObjective()
    {
        if (g_listOfDialogues[currentConversation].g_bhasobjective) //just a safety check 
        {
        g_listOfDialogues[currentConversation].g_bobjectivereached = true;
        }

    }


    public void Start()
    {

        //g_DialoguePackReference = GetComponentInChildren<CDialoguePack>(); find a way to grab a reference 

        m_cPlayerInventory = CPlayerInventory.instance;
        g_DialogueMarker = GameObject.FindGameObjectWithTag("Marker");

        for (int i = 0; i < g_listOfDialogues.Length; i++)
        {
            if (g_listOfDialogues[currentConversation].g_bkillingObjective)
            {
                CControllerManager.OnEnemySlain += killUpdate;

            }
        }

        if (g_bkillingObjective)
        {
            CControllerManager.OnEnemySlain += killUpdate;
        }
    }

    public void killUpdate()
    {

        if (g_listOfDialogues[currentConversation].g_nKillsleft != 0)
        {
            g_listOfDialogues[currentConversation].g_nKillsleft--;
        }
        if (g_listOfDialogues[currentConversation].g_nKillsleft == 0)
        {
            achievedObjective();
        }

    }

    

    public bool gatheringUpdate() 
    {
        if (!g_listOfDialogues[currentConversation].g_bobjectivereached)
        {
            if (g_bfirstKeyfound == false)
            {
                if ((CheckInventory(g_nRedKeyID) || CheckInventory(g_nBlueKeyID)))
                {
                    achievedObjective();
                    g_bfirstKeyfound = true;
                    return true;
                }
            }
            else if (g_bfirstKeyfound == true && g_bsecondKeyfound == false)
            {
                if ((CheckInventory(g_nRedKeyID) && CheckInventory(g_nBlueKeyID)))
                {
                    achievedObjective();
                    g_bsecondKeyfound = true;
                    return true;
                }
            }
            else if (g_bfirstKeyfound == true && g_bsecondKeyfound == true && g_bfinalKeyfound == false)
            {

                if ((CheckInventory(g_nRedKeyID) && CheckInventory(g_nBlueKeyID) && CheckInventory(g_nFinalKeyID))) //this should be true if the crystal is not taken out
                {
                    ClearCrystalInventory(g_nRedKeyID);
                    ClearCrystalInventory(g_nBlueKeyID);
                    ClearCrystalInventory(g_nFinalKeyID);
                    achievedObjective();
                    return true;
                }
            }
        }
        return false;
    }


    /*******************************************
    * talkingUpdate()   Marks the talking objective as complete since it
    *                   is only making sure a certain conversation happens without having to 
    *                   directly hardcode the numbers of the array into the logic
    *                 
    * ins:
    *                  void
    * 
    * Mod date:        10/27/2021
    * Mod initials:    ARV
    *******************************************/
    public bool talkingUpdate()
    {
        achievedObjective();
        return true;
    }



    /*******************************************
     * CheckInventory() Checks player inventory for quest items 
     * 
     * Mod date:        10/14/2021
     * Mod initials:    MRHA
     * 
     * DUPLICATE OF CODE FOUND IN CObjectiveTrigger
    *******************************************/
    private bool CheckInventory(string _id)
    {
        bool bCrystalFound = m_cPlayerInventory.FindItem(_id);
        if (!bCrystalFound)
        {
            return false;
        }
        return true;
    }

    private bool ClearCrystalInventory(string _id)
    {
        bool bCrystalFound = m_cPlayerInventory.FindAndRemove(_id);
        if (!bCrystalFound)
        {
            return false;
        }
        return true;
    }


}
