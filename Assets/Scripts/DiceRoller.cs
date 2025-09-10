using UnityEngine;
using System.Collections;

public class DiceRoller : MonoBehaviour
{
    public float rollForce = 5f;
    public float bounceForce = 10f;
    public float torqueMagnitude = 5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Optional: Freeze rotation on specific axes if you want to limit how it rolls
        // rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ; 
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RollDice();
        }
    }

    void RollDice()
    {
        // Apply an upward force to make it jump
        rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse);

        // Apply a random torque for rolling effect
        Vector3 randomTorque = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
        rb.AddTorque(randomTorque * torqueMagnitude, ForceMode.Impulse);

        // Apply a forward force to make it move
        rb.AddForce(transform.forward * rollForce, ForceMode.Impulse);
    }
}