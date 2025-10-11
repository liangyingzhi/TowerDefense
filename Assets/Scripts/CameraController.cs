using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float speed = 3;
    public float z_speed = 10;
    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        float z = Input.GetAxisRaw("Mouse ScrollWheel");

        transform.Translate(new Vector3(x, z*z_speed, y)*Time.deltaTime*speed,Space.World);
    }
}
