using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceObjectToCamera : MonoBehaviour
{
    Transform target;   

    public void SetTarget(Transform t) => target = t;

    void LateUpdate()
    {
        
        if (target == null)
        {
            var cam = Camera.main;
            if (cam == null) return;        
            target = cam.transform;
        }
        transform.LookAt(target);
    }
}




