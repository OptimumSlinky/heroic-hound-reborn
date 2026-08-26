/*******************************************
 * Filename:            CController.cs
 * Date:                09/26/2021
 * Mod. Date:           10/04/2021
 * Mod. Initials:       MRHA
 * Author:              Trevor Cook
 * Purpose:             This is the UI element for the inventory
 ******************************************/
using UnityEngine;

public class CInventoryUI : MonoBehaviour
{
    public CPlayerInventory m_Inventory;
    public Transform m_ItemsContainer;
    [SerializeField] private CSlotManager[] slots;

    // Start is called before the first frame update
    void Start()
    {
        m_Inventory = CPlayerInventory.instance;
        m_Inventory.OnInventoryChangedCallback += UpdateUI;
        slots = m_ItemsContainer.GetComponentsInChildren<CSlotManager>();
    }
    private void OnEnable()
    {
        Debug.Log("Inventory updated");
        UpdateUI();
    }

    /*******************************************
     * UpdateUI():          Removes all items in the ui, then adds the items in the inventory
     * 
     * Mod date:            10/04/2021
     * Mod initials:        MRHA
    *******************************************/
    void UpdateUI()
    {
        //for (int i = 0; i < slots.Length; i++)
        //for (int i = 0; i < 9; i++)
        for (int i = 0; i < m_Inventory.m_Items.Count; i++)
        {
            slots[i].RemoveItemFromUI();
            if (i < m_Inventory.m_Items.Count)
            {
                slots[i].AddItemToUI(m_Inventory.m_Items[i]);
            }
        }
    }
}
