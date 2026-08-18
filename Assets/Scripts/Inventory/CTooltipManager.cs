using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
/*******************************************
 * Filename:            CTooltipManager.cs
 * Date:                12/08/21
 * Mod. Date:           12/08/21
 * Mod. Initials:       MRHA
 * Author:              Matthew Hoekstra Abel
 * Purpose:             Controls the tooltip window
 ******************************************/
public class CTooltipManager : MonoBehaviour
{
    /*****************************************
     * CTooltipManager      Holds a reference to the tooltip interface manager
     * CSlotManager         Holds a reference to the CSlotManager for this item
    *****************************************/
    public CTooltipInterface m_cTooltipWindow;
    public CSlotManager m_cSlot;

    void Start()
    {
        if (!m_cTooltipWindow)
        {
            m_cTooltipWindow = GameObject.FindGameObjectWithTag("TooltipWindow").GetComponent<CTooltipInterface>();
        }

        //m_cSlot = GetComponentInParent<CSlotManager>();
        m_cSlot = GetComponent<CSlotManager>();
        if (!m_cSlot)
            Debug.Log("No CSlotManager found");
    }
    private void OnMouseEnter()
    {
        Debug.Log("moused over item");
        if (m_cSlot.m_cItem)
        {
            m_cTooltipWindow.UpdateTooltipInfo(m_cSlot.m_cItem.m_szSummary);
        }
    }
    private void OnMouseOver()
    {
        Debug.Log("moused over item");
        m_cTooltipWindow.MoveWindow(transform.position - new Vector3(150, 100, 0));
    }
    private void OnMouseExit()
    {
        m_cTooltipWindow.UpdateTooltipInfo("");
    }
}
