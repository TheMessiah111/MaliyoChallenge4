using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyX : MonoBehaviour
{
    public float speed = 5;
    private Rigidbody enemyRb;
    private GameObject playerGoal;
    private int waveNumber;

    // Start is called before the first frame update
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        playerGoal = GameObject.Find("Player Goal");
         SpawnManagerX spawnManager = FindAnyObjectByType<SpawnManagerX>();
        if (spawnManager != null)
        {
            waveNumber = spawnManager.waveCount;
            speed += (waveNumber - 1) * 3f; // increase speed per wave
        }
        else
        {
            Debug.LogWarning("SpawnManagerX not found!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Set enemy direction towards player goal and move there
        Vector3 lookDirection = (playerGoal.transform.position - transform.position).normalized;
        enemyRb.AddForce(lookDirection * speed * Time.deltaTime);

    }

    private void OnCollisionEnter(Collision other)
    {
        // If enemy collides with either goal, destroy it
        if (other.gameObject.name == "Enemy Goal")
        {
            Destroy(gameObject);
            Debug.Log("You Scored");
        }
        else if (other.gameObject.name == "Player Goal")
        {
            Destroy(gameObject);
            Debug.Log("You got Scored");
        }

    }
    

}
