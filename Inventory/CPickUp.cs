/*******************************************
 * Filename:            CPickUp.cs
 * Date:                09/15/2021
 * Mod. Date:           09/21/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Logic for items that the player can pick up
 ******************************************/
using UnityEngine;

/*******************************************
 * cItem:            Item (scriptable object) to be picked up
 ******************************************/
public class CPickUp : MonoBehaviour
{
    public CItem cItem;

    /*******************************************
     * PickUpItem()     Picks an item up, adding it to the player's inventory, and destroys the in-game game object 
     * 
     * Date:            09/15/2021
     * Mod date:        09/21/2021
     * Mod initials:    TCC
    *******************************************/
    private void PickUpItem()
    {
        // Check to make sure player inventory isn't full
        int mCurrentItems = CPlayerInventory.instance.m_Items.Count;

        if (mCurrentItems >= CPlayerInventory.instance.m_Capacity)
        {
            Debug.Log("Player inventory is full!");
        }

        // Add item to inventory and remove game object from world
        else
        {
            CPlayerInventory.instance.AddItem(cItem);
            Destroy(gameObject);
        }
        
    }

    /*******************************************
     * OnTriggerEnter()     Checks to see if the player has collided with the item's pick up radius and calls PickUpItem() 
     * 
     * Date:                09/15/2021
     * Mod date:            10/07/2021
     * Mod initials:        TCC
    *******************************************/
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            PickUpItem();
            CAudioManager.cAudioManagerInstance.Play("ItemPickup");
        }

    }
}
