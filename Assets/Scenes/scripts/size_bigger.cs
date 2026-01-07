using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class size_bigger : MonoBehaviour
{
    public float scaleIncrease = 1.5f;

    // Start is called before the first frame update
    void Start()
    {

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            // Increase the scale of the player
            other.gameObject.transform.localScale *= scaleIncrease;

            // Destroy the object
            Destroy(gameObject);
        }
    }
}
