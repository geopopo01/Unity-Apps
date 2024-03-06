using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotLeg : MonoBehaviour
{
    public float min_rotation;
    public float max_rotation;
    public Vector3 dir;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.rotation.x < min_rotation || transform.rotation.x > max_rotation)
        {
            dir *= -1;
        }
        transform.Rotate(dir * Time.deltaTime * 10f);
    }
}
