/*******************************************
 * Filename:            CPlayerState.cs
 * Date:                09/15/2021
 * Mod. Date:           10/12/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Class for storing player's data for save/load function
 ******************************************/
using UnityEngine;

/*******************************************
 * mf_Health:               Player's health
 * mt_PlayerPosition:       Sprite for item icon 
 * mc_Player:               Reference to the player
 * 
 ******************************************/
public class CPlayerState
{
    public float mf_Health;
    public Vector3 mt_PlayerPosition;
    public int mi_PlayerInventory;
    public int mi_QuestItems;
    public GameObject mc_Player = GameObject.FindGameObjectWithTag("Player");

    public CPlayerState()
    {
        mf_Health = mc_Player.GetComponent<CHealth>().m_fCurrentHealth;
        mt_PlayerPosition = mc_Player.transform.position;

        for (int i = 0; i < CPlayerInventory.instance.m_Items.Count; i++)
        {
            mi_PlayerInventory++;
        }

        for (int i = 0; i < CPlayerInventory.instance.mc_QuestItems.Count; i++)
        {
            mi_QuestItems++;
        }
        
    }
};