using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    public Transform ground;
    void Start()
    {
        ground = GameObject.FindGameObjectWithTag("Ground").transform;
    }

    void Update()
    {
        if(transform.position.y < ground.position.y && !LevelManager.isGameOver)
        {
            //end of game
            FindObjectOfType<LevelManager>().LevelLost();
            Destroy(gameObject, 1);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            //end of game
            FindObjectOfType<LevelManager>().LevelLost();
            Destroy(gameObject, 1);
            
        }
    }
}
