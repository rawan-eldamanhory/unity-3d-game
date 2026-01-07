using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class endgame : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        score.ResetScore();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
