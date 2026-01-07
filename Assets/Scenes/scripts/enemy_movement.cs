using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy_movement : MonoBehaviour
{
    public Transform leftBlock;
    public Transform rightBlock;
    public float moveSpeed = 2.0f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Calculate the position between left and right blocks using Mathf.PingPong
        float pingPong = Mathf.PingPong(Time.time * moveSpeed, 2);
        Vector3 targetPosition = Vector3.Lerp(leftBlock.position, rightBlock.position, pingPong);

        // Move the object towards the target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    }
}
