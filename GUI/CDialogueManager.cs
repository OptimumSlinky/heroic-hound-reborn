using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class CDialogueManager : MonoBehaviour
{
    public static CDialogueManager instance;
    public TextMeshProUGUI g_nameText;
    public TextMeshProUGUI g_dialogueText;
    public Queue<string> g_sentences;
    public Animator g_animator;
    public PlayerInput g_cPlayerInput;
    public bool g_bconversationActive = false;
    public GameObject g_finalPortal;

    /*******************************************
    * Awake()          Function that covers actions once the dialogue manager is created
    *                 
    * ins:
    *                  Void
    * 
    * Mod date:        10/09/2021
    * Mod initials:    ARV
    *******************************************/
    private void Awake()
    {
        instance = this;
    }

    /*******************************************
    * Start()          Function that covers actions once the game starts after the dialogue manager is created
    *                 
    * ins:
    *                  Void
    * 
    * Mod date:        10/09/2021
    * Mod initials:    ARV
    *******************************************/
    private void Start()
    {
        g_sentences = new Queue<string>();
        g_cPlayerInput = CPlayerManager.instance.player.GetComponent<PlayerInput>();
    }

    /*******************************************
* checkCondition()          Function that checks to see if the objective has been reached and returns the bool on
*                           whether it hs been or not
*                 
* ins:
*                  CDialoguePack
* 
* outs:             bool
* 
* 
* Mod date:        10/09/2021
* Mod initials:    ARV
*******************************************/
    public bool checkCondition(CDialoguePack m_DialoguePack)
    {
        if (m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_bhasobjective)
        {
            return m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_bobjectivereached;
        }
        else
        {
            return false;
        }
    }

    /*******************************************
   * orderDialogue()          Function that figures out which dialogue should play depending
   *                          on whether if the objective has been reached yet
   *                 
   * ins:
   *                  CDialoguePack
   * 
   * Mod date:        10/09/2021
   * Mod initials:    ARV
   *******************************************/
    public void orderDialogue(CDialoguePack m_DialoguePack)
    {
        if (m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_bhasobjective)
        {
            if (checkCondition(m_DialoguePack))
            {
                m_DialoguePack.currentConversation++;
            }
        }
        else
        {
            m_DialoguePack.currentConversation++;
        }
    }

    /*******************************************
* startDialoguePack()          Function that plays the correct dialogue conversation 
*                          
*                 
* ins:
*                  CDialoguePack
* 
* Mod date:        10/09/2021
* Mod initials:    ARV
*******************************************/
    public void startDialoguePack(CDialoguePack m_DialoguePack)
    {//checking to amke sure it had the first conversation incase it didn't have an objective tied to it. 
        //this first if statement checks to see if you've perhaps completed the objective before even talking the npc for the first time
        if (m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_bhasobjective && checkCondition(m_DialoguePack) && m_DialoguePack.hadFirstConversationOnce == false)
        {
            orderDialogue(m_DialoguePack);
        }
        else if (m_DialoguePack.currentConversation == 0 && m_DialoguePack.hadFirstConversationOnce == true)//makes sure you don't have the same first conversation twice
        {
            orderDialogue(m_DialoguePack); //first order it to make sure it's on the correct conversation
        }
        else if (m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_btalkingObjective)
        {
            orderDialogue(m_DialoguePack);// needed for once the conversation has happened
            if (m_DialoguePack.talkingUpdate())
            {
                orderDialogue(m_DialoguePack);
            }
        }
        else if (m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_bgatheringObjective || m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation + 1].g_bgatheringObjective)
        {
            orderDialogue(m_DialoguePack);
            if (m_DialoguePack.gatheringUpdate())
            {
                orderDialogue(m_DialoguePack);
            }

        }
        else if (m_DialoguePack.currentConversation != 0 && m_DialoguePack.hadFirstConversationOnce == true)
        {
            orderDialogue(m_DialoguePack);
        }
        if (m_DialoguePack.currentConversation == 7)
        {
            g_finalPortal.SetActive(true);
        }
        m_DialoguePack.hadFirstConversationOnce = true;
        m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_bconversationHad = true;
        g_bconversationActive = true;
        g_animator.SetBool("isOpen", true);
        g_nameText.text = m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_szname;
        //don't forget to change the action map to whatver we are gonna call the dialogue one
        g_cPlayerInput.actions.FindActionMap("Player").Disable();
        g_cPlayerInput.actions.FindActionMap("Dialogue").Enable();
        g_sentences.Clear();
        Time.timeScale = 0.01f;

        foreach (string szSentence in m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_szsentences)
        {
            g_sentences.Enqueue(szSentence);
        }
        DisplayNextSentence();
        //if (m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation].g_bconversationHad)
        //{
        //    m_DialoguePack.g_DialogueMarker.SetActive(false);//turns it off once it has a conversation it needed
        //}
        //if (m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation+1].g_bhasobjective&& 
        //    !m_DialoguePack.g_listOfDialogues[m_DialoguePack.currentConversation + 1].g_bobjectivereached)
        //{
        //    m_DialoguePack.g_DialogueMarker.SetActive(true);
        //}
        
        if (m_DialoguePack.currentConversation == 0 ||
            m_DialoguePack.currentConversation == 1 ||
            m_DialoguePack.currentConversation == 3 ||
            m_DialoguePack.currentConversation == 5||
            m_DialoguePack.currentConversation == 7)
        {
            m_DialoguePack.g_DialogueMarker.SetActive(true);
        }
        else
        {
            m_DialoguePack.g_DialogueMarker.SetActive(false);
        }

        
    }


    public void StartDialogue(CDialogue g_dialogue)
    {
        g_bconversationActive = true;
        g_animator.SetBool("isOpen", true);
        g_nameText.text = g_dialogue.g_szname;

        //don't forget to change the action map to whatver we are gonna call the dialogue one
        g_cPlayerInput.actions.FindActionMap("Player").Disable();
        g_cPlayerInput.actions.FindActionMap("Dialogue").Enable();
        g_sentences.Clear();
        Time.timeScale = 0.01f;

        foreach (string szSentence in g_dialogue.g_szsentences)
        {
            g_sentences.Enqueue(szSentence);
        }
        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        //this is for continuing the dialogue
        if (g_sentences.Count == 0)
        {
            EndDialogue();
            return;
        }
        string szSentence = g_sentences.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(szSentence));
    }

    IEnumerator TypeSentence(string szSentence)
    {
        g_dialogueText.text = "";
        foreach (char chletter in szSentence.ToCharArray())
        {
            g_dialogueText.text += chletter;
            yield return new WaitForSecondsRealtime(0);
        }
    }

    void EndDialogue()
    {
        Time.timeScale = 1f;
        g_animator.SetBool("isOpen", false);
        Debug.Log("End of sentence");
        //this is where we will change the action map back to player
        g_cPlayerInput.actions.FindActionMap("Dialogue").Disable();
        g_cPlayerInput.actions.FindActionMap("Player").Enable();
        g_bconversationActive = false;
        
    }

}
