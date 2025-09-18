using UnityEngine;

public class BouncyBlock : MonoBehaviour
{
    public Color colorA = Color.magenta;
    public Color colorB = Color.white;
    public float colorSpeed = 1.0f;
    private Renderer blockRenderer;
    private Color currentColor;

    private void Start()
    {
        blockRenderer = GetComponent<Renderer>();
        currentColor = colorA;
    }

    private void Update()
    {   
        currentColor = Color.Lerp(colorA, colorB, Mathf.PingPong(Time.time * colorSpeed, 1));
        blockRenderer.material.color = currentColor;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Rigidbody rb = collision.collider.GetComponent<Rigidbody>();
        if (rb != null)
        {
            //normal returns perpendicular vector to the collision surface
            Vector3 bounceDirection = collision.GetContact(0).normal;
            //Reverse the direction of the force
            rb.AddForce(-bounceDirection * 10f, ForceMode.Impulse);
        }
    }
}
