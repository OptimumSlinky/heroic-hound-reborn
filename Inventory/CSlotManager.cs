/*******************************************
 * Filename:            CSlotManager.cs
 * Date:                09/26/2021
 * Mod. Date:           10/04/2021
 * Mod. Initials:       MRHA
 * Author:              Trevor Cook
 * Purpose:             Controls the visual inventory UI
 ******************************************/
using UnityEngine;
using UnityEngine.UI;

/*******************************************
 * m_cItem:            
 * m_Icon:                    
 * m_RemoveItem:        
 ******************************************/
public class CSlotManager : MonoBehaviour
{
    public CItem m_cItem;
    public Image m_Icon;
    public Button m_RemoveItem;

    /*******************************************
     * AddItemToUI(CItem):  Enables inventory UI element          
     * 
     * Mod date:            10/07/2021
     * Mod initials:        TCC
    *******************************************/
    public void AddItemToUI(CItem newItem)
    {
        m_cItem = newItem;
        m_Icon.sprite = m_cItem.m_Icon;
        m_Icon.enabled = true;
        m_RemoveItem.interactable = true;
    }

    /*******************************************
     * RemoveItemFromUI():  Disables inventory UI element          
     * 
     * Mod date:            10/07/2021
     * Mod initials:        TCC
    *******************************************/
    public void RemoveItemFromUI()
    {
        m_cItem = null;
        m_Icon.sprite = null;
        m_Icon.enabled = false;
        m_RemoveItem.interactable = false;
    }

    /*******************************************
     * RemoveButtonPressed():          
     * 
     * Mod date:            10/07/2021
     * Mod initials:        TCC
    *******************************************/
    public void RemoveButtonPressed()
    {
        if (m_cItem && !m_cItem.m_bIsQuestItem && m_cItem.m_eFunction != CItem.eFunctions.NONE)
            CPlayerInventory.instance.RemoveItem(m_cItem);
    }

    /*******************************************
     * UseItem():          
     * 
     * Mod date:            10/14/2021
     * Mod initials:        MRHA
    *******************************************/
    public void UseItem()
    {
        if (m_cItem && !m_cItem.m_bIsQuestItem)
        {
            if (m_cItem.m_eFunction != CItem.eFunctions.NONE)
            {
                m_cItem.UseItem();
                CPlayerInventory.instance.RemoveItem(m_cItem);
            }
        }
    }
}
