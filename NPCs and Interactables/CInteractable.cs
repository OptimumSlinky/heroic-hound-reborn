using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CInteractable : MonoBehaviour
{
    protected GameObject m_cPlayer;
    protected bool m_bHasBeenActivated = false;
    public float m_fRange = 2.5f;

    public virtual void Interact()
    {

    }
}
