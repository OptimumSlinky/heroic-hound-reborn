using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*******************************************
 * Filename:            CTimer.cs
 * Date:                09/14/2021
 * Mod. Date:           09/14/2021
 * Mod. Initials:       MRHA
 * Author:              Matthew Hoekstra-Abel
 * Purpose:             Timer that ticks up to a set maxiumum.
 ******************************************/
public class CTimer : MonoBehaviour
{
    /**************************************
     * m_fTimerValue        Current value of the timer
     * m_fMaximum           The maximum value of a timer (the cooldown value, if you will)
     * m_bTimerRunning      Indicates whether the timer is paused
    **************************************/
    [SerializeField]  private float m_fTimerValue;
    public float m_fMaximum;
    [SerializeField] private bool m_bTimerRunning = true;

    public CTimer(float fMaximum)
    {
        m_fMaximum = fMaximum;
    }

    /**************************************
     * Update()         Increments the timer
     * 
     * Mod Date         09/14/21
     * Mod Initials     MRHA
    **************************************/
    void Update()
    {
        if (m_bTimerRunning) // Check to see if timer is paused
        {
            if (m_fTimerValue >= m_fMaximum) // If the timer has expired
            {
                m_bTimerRunning = false;
            }
            else
            {
                m_fTimerValue += Time.deltaTime;
            }
        }
    }
    /**************************************
     * StartTimer()     Resets and begins the timer
     * 
     * Mod Date         09/14/21
     * Mod Initials     MRHA
    **************************************/
    public void StartTimer()
    {
        m_fTimerValue = 0;
        m_bTimerRunning = true;
    }
    /**************************************
     * PauseTimer()     Temporarily stop the timer
     * 
     * Mod Date         09/14/21
     * Mod Initials     MRHA
    **************************************/
    public void PauseTimer()
    {
        m_bTimerRunning = false;
    }
    /**************************************
     * ResumeTimer()    Resume the timer after a pause
     * 
     * Mod Date         09/14/21
     * Mod Initials     MRHA
    **************************************/
    public void ResumeTimer()
    {
        m_bTimerRunning = true;
    }
    /**************************************
     * ResetTimer       Set timer value to 0
     * 
     * Mod Date         09/14/21
     * Mod Initials     MRHA
    **************************************/
    public void ResetTimer()
    {
        m_fTimerValue = 0;
    }
    /**************************************
     * GetTime()        Returns the timer's value
     * 
     * Outs:            m_fTimerValue
     * 
     * Mod Date         09/14/21
     * Mod Initials     MRHA
    **************************************/
    public float GetTime()
    {
        return m_fTimerValue;
    }
    /**************************************
     * SetTimer         Set m_fTimerValue to fValue
     * 
     * Ins              fValue
     * 
     * Mod Date         09/14/21
     * Mod Initials     MRHA
    **************************************/
    public void SetTime(float fValue)
    {
        m_fTimerValue = fValue;
    }
    /**************************************
     * Expired          Returns true if the timer has reached maximum
     * 
     * Outs             boolean return value
     * 
     * Mod Date         09/14/21
     * Mod Initials     MRHA
    **************************************/
    public bool Expired()
    {
        return m_fTimerValue >= m_fMaximum;
    }
    /**************************************
     * GetRemainingTime     Returns the amount of time left
     * 
     * Mod Date             09/14/21
     * Mod Initials         MRHA
    **************************************/
    public float GetRemainingTime()
    {
        return m_fMaximum - m_fTimerValue;
    }
}
