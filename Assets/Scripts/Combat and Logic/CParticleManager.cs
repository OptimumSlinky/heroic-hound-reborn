using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*******************************************
 * Filename:            CParticleManager.cs
 * Date:                11/15/2021
 * Mod. Date:           12/06/2021
 * Mod. Initials:       MRHA
 * Author:              Matthew Hoekstra-Abel
 * Purpose:             This contains all pools of particles
 ******************************************/
public class CParticleManager : MonoBehaviour
{
    /***************************************
     * g_cParticleManagerInstance       Singleton variable
     * 
     * m_tParticlePool                  List of particle pool objects
    ***************************************/
    public static CParticleManager g_cParticleManagerInstance;

    [SerializeField] public List<CParticleList> m_tParticlePool = new List<CParticleList>();

    void Start()
    {
        //m_tParticlePool = new List<TParticleInfo>();
        if (g_cParticleManagerInstance)
        {
            Debug.LogWarning("Duplicate particle manager found.");
            return;
        }
        g_cParticleManagerInstance = this;
    }
    /***********************************************
     * PlayParticleEffect       Tell the correct pool to play an effect
     * 
     * Mod Date         12/06/21
     * Mod Initials     MRHA
     ***********************************************/
    public void PlayParticleEffect(string szName, Transform tPos)
    {
        int nIndex = -1; 
        for (int i = 0; i < m_tParticlePool.Count; ++i)
        {
            if (m_tParticlePool[i].m_szName == szName)
                nIndex = i;
        }
        if (nIndex == -1)
        {
            Debug.Log("No particle with name \"" + szName + "\" found.");
            return;
        }

        m_tParticlePool[nIndex].PlayParticleEffect(tPos);
    }
}
