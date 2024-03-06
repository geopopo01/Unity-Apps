using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class RobotAnimation : MonoBehaviour
{
    public float min_angle;
    public float max_angle;
    public Vector3 dir;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.localEulerAngles.x < min_angle || transform.localEulerAngles.x > max_angle)
            {
                dir *= -1;
            }
        transform.Rotate(dir * Time.deltaTime * 10f);
    }
}
