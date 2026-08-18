/*******************************************
 * Filename:            CItem.cs
 * Date:                09/15/2021
 * Mod. Date:           10/07/2021
 * Mod. Initials:       TCC
 * Author:              Trevor Cook
 * Purpose:             Base class for scriptable inventory items
 ******************************************/
using UnityEngine;

/*******************************************
 * Allows new items to be created from within the Unity Editor with default values
 ******************************************/
[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]

public class CItem : ScriptableObject
{
    public enum eFunctions
    {
        NONE = 0,
        HEALTH
    }
    /*******************************************
     * m_szItemName:            String containing the item's name
     * m_Icon:                  Sprite for item icon
     * m_bIsQuestItem           Simple bool to ensure player doesn't destroy needed quest items
     * 
     * m_eFunction              The item's function upon use
     ******************************************/
    public string m_szItemName = "New Item";
    public Sprite m_Icon = null;
    public bool m_bIsQuestItem;

    public eFunctions m_eFunction = 0;

    public void UseItem()
    {
        switch (m_eFunction)
        {
            case eFunctions.NONE:
                break;
            case eFunctions.HEALTH:
                CPlayerController.instance.GetComponent<CHealth>().GainHealth(10);
                break;
            default:
                break;
        }
        return;
    }
}
