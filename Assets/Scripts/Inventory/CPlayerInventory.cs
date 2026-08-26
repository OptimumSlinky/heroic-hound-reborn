/*******************************************
 * Filename:            CPlayerInventory.cs
 * Date:                09/15/2021
 * Mod. Date:           11/16/2021
 * Mod. Initials:       ARV
 * Author:              Trevor Cook
 * Purpose:             Inventory system to allow the player to pick up and store items as they play
 ******************************************/
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

/*******************************************
 * cPlayerInventory:            Static instance of the player's inventory
 * m_tItems:                    List data structure that stores CItems for the player
 * OnInventoryChanged():        Delegate for inventory UI logic
 * OnInventoryChangedCallback:  Delegate callback to be invoked when an item is added or removed from inventory
 ******************************************/
public class CPlayerInventory : MonoBehaviour
{
    public static CPlayerInventory instance;
    public List<CItem> m_Items = new List<CItem>();
    public List<CItem> mc_QuestItems = new List<CItem>();
    public int m_Capacity = 9;

    public delegate void OnInventoryChanged();
    public OnInventoryChanged OnInventoryChangedCallback;

    /*******************************************
     * Awake()          Checks for duplicate inventory and sets player's inventory to this instance 
     * 
     * Date:            09/15/2021
     * Mod date:        09/21/2021
     * Mod initials:    TCC
    *******************************************/
    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Duplicate player inventory found.");
            return;
        }
      
        instance = this;
    }




    /*******************************************
     * AddItem()        Adds an item to the player's inventory 
     * 
     * Date:            09/15/2021
     * Mod date:        09/21/2021
     * Mod initials:    TCC
    *******************************************/
    public bool AddItem(CItem newItem)
    {
        if (m_Items.Count >= m_Capacity)
        {
            Debug.Log("Inventory full!");
            return false;
        }
        
        else
        {
            if (newItem.m_bIsQuestItem)
            {
                mc_QuestItems.Add(newItem);
                CGameManager.mi_QuestItem++;
            }

            m_Items.Add(newItem);
            if (OnInventoryChangedCallback != null)
            {
                OnInventoryChangedCallback.Invoke();
            }
            return true;
        }   
    }

    /*******************************************
     * RemoveItem()     Removes an item to the player's inventory 
     * 
     * Date:            09/15/2021
     * Mod date:        09/21/2021
     * Mod initials:    TCC
    *******************************************/
    public void RemoveItem(CItem oldItem)
    {
        if (m_Items.Count != 0)
        {
            m_Items.Remove(oldItem);
            if (OnInventoryChangedCallback != null)
            {
                OnInventoryChangedCallback();
            }
        }
    }

    /*******************************************
     * FindItem()       Searches the player's inventory for an item 
     * 
     * Date:            10/19/2021
     * Mod initials:    MRHA
    *******************************************/
    public bool FindItem(string _id)
    {
        for (int i = 0; i < m_Items.Count; ++i)
        {
            if (m_Items[i].m_szItemName == _id)
                return true;
        }
        return false;
    }

    /*******************************************
     * FindAndRemove()  Searches the player's inventory 
     *                  for an item and deletes it
     * 
     * Notes:           Returns true on a successful removal and false if not
     * 
     * Date:            10/12/2021
     * Mod initials:    MRHA
    *******************************************/
    public bool FindAndRemove(string _id)
    {
        for (int i = 0; i < m_Items.Count; ++i)
        {
            if (m_Items[i].m_szItemName == _id)
            {
                RemoveItem(m_Items[i]);
                return true;
            }
        }
        return false;
    }

    /*******************************************
     * FindAndUse()  Searches the player's inventory 
     *                  for an item and uses it
     * 
     * Notes:           Returns true on a successful usage and false if not
     * 
     * Date:            10/12/2021
     * Mod initials:    MRHA
    *******************************************/
    public bool FindAndUse(string _id)
    {
        for (int i = 0; i < m_Items.Count; ++i)
        {
            if (m_Items[i].m_szItemName == _id)
            {
                m_Items[i].UseItem();
                RemoveItem(m_Items[i]);
                return true;
            }
        }
        return false;
    }
}
