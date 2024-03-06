using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotivationBye : MonoBehaviour
{
    private GameObject hidey;
    void Start()
    {
        hidey = GameObject.Find("MotivationGuy");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hidey.gameObject.SetActive(false);
        }
    }
}
