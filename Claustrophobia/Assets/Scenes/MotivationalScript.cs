using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotivationalScript : MonoBehaviour
{
    private GameObject hidey;
    void Start()
    {
        hidey = GameObject.Find("MotivationGuy");
        hidey.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hidey.gameObject.SetActive(true);
        }
    }
}
