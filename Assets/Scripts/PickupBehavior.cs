using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupBehaviour : MonoBehaviour
{
    public static int pickupCount = 0;
    public AudioClip pickupSFX;
    public float scoreValue = 1.0f;
    void Start()
    {
        pickupCount++;
    }
    void Update()
    {
        if(LevelManager.isGameOver)
        {
            pickupCount = 0;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Pickup collected! by " + other.gameObject.name);
            AudioSource.PlayClipAtPoint(pickupSFX, Camera.main.transform.position);
            FindObjectOfType<LevelManager>().incrementScore(scoreValue);
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if(!LevelManager.isGameOver)
        {
            pickupCount--;
            if(pickupCount == 0)
            {
                LevelManager levelManager = FindObjectOfType<LevelManager>();
                if (levelManager != null)
                {
                    levelManager.LevelBeat();
                }
                else
                {
                    Debug.LogWarning("LevelManager not found when Pickup destroyed.");
                }

            }
        }
    }
}
