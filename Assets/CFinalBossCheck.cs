using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CFinalBossCheck : MonoBehaviour
{
    CHealth m_BossHealth;

    // Start is called before the first frame update
    void Start()
    {
        m_BossHealth = GetComponent<CHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        if (m_BossHealth.m_fCurrentHealth <= 0)
        {
            CUiManager.instance.Win();
        }
    }
}
