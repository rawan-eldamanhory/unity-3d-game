using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coin : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            score.scorenum += 10;
            Destroy(this.gameObject);
            score.scoretext.text = "Score:" + score.scorenum;
        }
    }
}
