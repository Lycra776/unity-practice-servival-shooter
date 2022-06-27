using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    public Transform targetPos;

    private float smoothing = 5f;
    private Vector3 offset;

    private void Start()
    {
        offset = transform.position - targetPos.position;
    }

    private void FixedUpdate()
    {
        Vector3 targetCamPos = targetPos.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetCamPos, smoothing * Time.deltaTime);
    }
}
