using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CSpriteFill : MonoBehaviour
{
    public CTimer m_cTimer;
    public Image m_cFill;

    void Update()
    {
        m_cFill.fillAmount = (m_cTimer.GetTime() / m_cTimer.m_fMaximum);
    }
}
