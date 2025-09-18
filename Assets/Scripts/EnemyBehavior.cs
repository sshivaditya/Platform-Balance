using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 2.0f;
    public AudioClip enemySFX;
    void Start()
    {
        if(player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }
    void Update()
    {
        if(!LevelManager.isGameOver)
        {
            transform.Rotate(Vector3.forward, 360 * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            gameObject.GetComponent<Animator>().SetTrigger("enemyHit");
            AudioSource.PlayClipAtPoint(enemySFX, Camera.main.transform.position);
            Destroy(gameObject);
        }
    }
}
