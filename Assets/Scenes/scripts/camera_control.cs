using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camera_control : MonoBehaviour
{
    private Transform player;

    private void Awake()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    private void LateUpdate()
    {
        Vector3 cameraPosition = transform.position;
        cameraPosition.z = Mathf.Max(cameraPosition.z, player.position.z) - 3;
        cameraPosition.x = Mathf.Max(cameraPosition.x, player.position.x) - 1;

        transform.position = cameraPosition;
    }
}
