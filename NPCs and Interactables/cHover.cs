using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cHover : MonoBehaviour
{

    public float g_nyTop = 0;
    public float g_nyBottom = 0;
    public float g_nxTop = 0;
    public float g_nxBottom = 0;
    public float g_nYRange = 0;
    public float g_nXRange = 0;
    public float g_nYRate = 0;
    public float g_nXRate = 0;
    public Transform g_objectTransform;

    // Start is called before the first frame update
    void Start()
    {
        g_objectTransform = GetComponent<Transform>();
        g_nyTop = g_objectTransform.position.y + g_nYRange;
        g_nyBottom = g_objectTransform.position.y - g_nYRange;
        g_nxTop = g_objectTransform.position.x + g_nXRange;
        g_nxBottom = g_objectTransform.position.x - g_nXRange;

    }

    // Update is called once per frame
    void Update()
    {

        if (g_objectTransform.position.y < g_nyTop)
        {

            // g_objectTransform.position =(g_objectTransform.position.x ,g_objectTransform.position.y + g_nYRate,g_objectTransform.position.z);
            g_objectTransform.position += Vector3.up; //* g_nYRate;
        }
        else if (g_objectTransform.position.y > g_nyTop)
        {
          // g_objectTransform.TransformPoint(g_objectTransform.position.x, g_objectTransform.position.y - g_nYRate, g_objectTransform.transform.position.z);
            Debug.Log("2");
            g_objectTransform.position += Vector3.down;//  g_nYRate;
        }
        if (g_objectTransform.position.x < g_nxTop)
        {
           // g_objectTransform.TransformPoint(g_objectTransform.position.x + g_nXRate, g_objectTransform.position.y, g_objectTransform.transform.position.z);
            Debug.Log("3");
          //  g_objectTransform.position += Vector3.left * g_nXRate;
        }
        else if (g_objectTransform.position.x > g_nxTop)
        {
           // g_objectTransform.TransformPoint(g_objectTransform.position.x - g_nXRate, g_objectTransform.position.y - g_nYRate, g_objectTransform.transform.position.z);
            Debug.Log("4");
          //  g_objectTransform.position += Vector3.right * g_nXRate;
        }

    }
}
