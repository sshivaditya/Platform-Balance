using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 2f;
    public float jumpAmount = 5;
    Rigidbody rb;
    AudioSource jumpSFX;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jumpSFX = GetComponent<AudioSource>();
    }

    void Update()
    {
        if(!LevelManager.isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.Space)) {
                if(transform.position.y < 1.2)
                {
                    rb.AddForce(0, jumpAmount, 0, ForceMode.Impulse);
                    jumpSFX.Play();
                }
            }   
        }
    }

    private void FixedUpdate()
    {
        if(!LevelManager.isGameOver)
        {
            float moveHorizontal = Input.GetAxis("Horizontal");
            float moveVertical = Input.GetAxis("Vertical");

            Vector3 forceVector = new Vector3(moveHorizontal, 0.0f, moveVertical);
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                rb.AddForce(forceVector * speed * 2);
            }
            else
            {
                rb.AddForce(forceVector * speed);
            }
        } else
        {
            rb.velocity = Vector3.zero;
            rb.angularDrag = 0;
        }
        
    }
}
