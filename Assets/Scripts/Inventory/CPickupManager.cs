using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CPickupManager : MonoBehaviour
{
    public struct TItemInformation
    {
        public GameObject m_cItemObject;
        public CPickUp m_cItemController;
        public bool m_bIsEnabled;

        public void Initialize(GameObject _cItemObject, CPickUp _cItemController)
        {
            m_cItemObject = _cItemObject;
            m_cItemController = _cItemController;
            m_bIsEnabled = false;
        }
    };
    [SerializeField] private int m_nItemPoolSize = 10;
    public List<TItemInformation> m_tcItemPool;
    [SerializeField] private GameObject m_cItemPrefab;
    // Start is called before the first frame update
    void Start()
    {
        m_tcItemPool = new List<TItemInformation>();
        for (int i = m_tcItemPool.Count; i < m_nItemPoolSize; i++)
        {
            AllocateNewItem();
        }
    }

    public void SpawnItem(Vector3 tPosition)
    {
        int nIndex = FindNextAvailableItem();
        if (nIndex < 0)
        {
            nIndex = m_nItemPoolSize;
            m_nItemPoolSize += 1;
            AllocateNewItem();
        }

        TItemInformation tItem = m_tcItemPool[nIndex];
        tItem.m_cItemObject.transform.position = tPosition;
        tItem.m_bIsEnabled = true;
        tItem.m_cItemObject.SetActive(true);


        m_tcItemPool[nIndex] = tItem;

        //m_sItemCount += 1;
    }
    private int FindNextAvailableItem()
    {
        return 0;
    }
    private void AllocateNewItem()
    {

    }
    public void DeactivateItem(int nIndex)
    {

    }
    private void Update()
    {
        for (int i = 0; i < m_tcItemPool.Count; ++i)
        {
            TItemInformation tItem = m_tcItemPool[i];

            if (!tItem.m_cItemController)
                continue;

            if (!tItem.m_cItemObject.activeSelf)
                continue;

            if (tItem.m_cItemObject.activeSelf)
                DeactivateItem(i);
        }
    }
}
