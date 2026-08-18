using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CTooltipInterface : MonoBehaviour
{
    public TextMeshProUGUI m_cTextMesh;
    public GameObject m_cParentWindow;
    private void Start()
    {
        //m_cParentWindow = GetComponentInParent<GameObject>();
        if (!m_cParentWindow)
            Debug.Log("Parent of tooltip interface not found");

        m_cTextMesh = GetComponent<TextMeshProUGUI>();
        if (!m_cTextMesh)
            Debug.Log("TextMeshProUGUI not found");

        m_cParentWindow.SetActive(false);
    }
    public void UpdateTooltipInfo(string szText)
    {
        m_cTextMesh.text = szText;

        if (szText != "")
            m_cParentWindow.SetActive(true);
        else
            m_cParentWindow.SetActive(false);
    }
    public void MoveWindow(Vector3 tPosition)
    {
        m_cParentWindow.transform.position = tPosition;
    }
}
