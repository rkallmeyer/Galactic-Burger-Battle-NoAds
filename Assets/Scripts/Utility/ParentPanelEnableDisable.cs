using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParentPanelEnableDisable : MonoBehaviour
{
    private void OnEnable()
    {
        transform.parent.gameObject.SetActive(true);
        Debug.Log("onEnable ran");
    }

    private void OnDisable()
    {
        transform.parent.gameObject.SetActive(false);
        Debug.Log("onDisable ran");
    }
}
