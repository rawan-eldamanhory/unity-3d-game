using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coinmusic : MonoBehaviour
{
    public AudioSource musicsource;

    void OnTriggerEnter(Collider other)
    {
        musicsource.Play();
    }
}
