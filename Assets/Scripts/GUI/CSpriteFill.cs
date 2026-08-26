using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*******************************************
 * Filename             CSriteFill
 * Author               Matthew Hoekstra-Abel
 * Date                 09/--/21
*******************************************/
public class CSpriteFill : MonoBehaviour
{
    /***************************************
     * m_cTimer             if the object uses a timer, fill based on this reference
     * m_cFill              The image to fill
    ***************************************/
    public CTimer m_cTimer;
    public Image m_cFill;

    void Update()
    {
        m_cFill.fillAmount = (m_cTimer.GetTime() / m_cTimer.m_fMaximum);
    }
}
