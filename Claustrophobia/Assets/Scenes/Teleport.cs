using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Transform player, destination;
    public GameObject playerg;
    public float CooldownTime;
    float cooldownUntilNextPress;

    void Update()
    {
        if (Input.GetButton("Jump") && cooldownUntilNextPress < Time.time)
        {
            cooldownUntilNextPress = Time.time + CooldownTime;
            var futureDestination = new Vector3(player.position.x, player.position.y, player.position.z); ;
            playerg.SetActive(false);
            player.position = destination.position;
            playerg.SetActive(true);
            destination.position = futureDestination;
        }
    }
}