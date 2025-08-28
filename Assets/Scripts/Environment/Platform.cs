using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Platform : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private SliderJoint2D _slide;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Trigger")
        {

            _slide = GetComponent<SliderJoint2D>();
            JointMotor2D motor = _slide.motor;
            motor.motorSpeed *= -1;
            _slide.motor = motor;
            GetComponent<SliderJoint2D>().motor = motor;
        }
    }
    void Update()
    {
        
    }
}
