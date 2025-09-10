using UnityEngine;
using System.Collections;

public class DiceRoller : MonoBehaviour
{
    public float rollForce = 5f;
    public float bounceForce = 10f;
    public float torqueMagnitude = 5f;

    public GameObject player;
    public float playerMoveDistance = 3f;
    public float spaceSize = 1f;       // How big each "step" is

    private Rigidbody rb;
    private int diceResult = 0;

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

        // Start waiting for result

        StartCoroutine(WaitForResult());

    }



    IEnumerator WaitForResult()

    {

        // Wait until dice slows down

        yield return new WaitUntil(() => rb.linearVelocity.magnitude < 0.1f && rb.angularVelocity.magnitude < 0.1f);



        // Get dice result

        diceResult = GetDiceValue();

        Debug.Log("Dice rolled: " + diceResult);



        // Move player that many spaces

        if (player != null)
        {
            player.transform.position += Vector3.forward * playerMoveDistance;
        }
    }

    int GetDiceValue()

    {

        Vector3 up = transform.up;

        Vector3 down = -transform.up;

        Vector3 forward = transform.forward;

        Vector3 back = -transform.forward;

        Vector3 right = transform.right;

        Vector3 left = -transform.right;



        // Find which face points most upwards

        float maxDot = -1f;

        int value = 0;



        if (Vector3.Dot(up, Vector3.up) > maxDot) { maxDot = Vector3.Dot(up, Vector3.up); value = 1; }

        if (Vector3.Dot(down, Vector3.up) > maxDot) { maxDot = Vector3.Dot(down, Vector3.up); value = 6; }

        if (Vector3.Dot(forward, Vector3.up) > maxDot) { maxDot = Vector3.Dot(forward, Vector3.up); value = 5; }

        if (Vector3.Dot(back, Vector3.up) > maxDot) { maxDot = Vector3.Dot(back, Vector3.up); value = 2; }

        if (Vector3.Dot(right, Vector3.up) > maxDot) { maxDot = Vector3.Dot(right, Vector3.up); value = 3; }

        if (Vector3.Dot(left, Vector3.up) > maxDot) { maxDot = Vector3.Dot(left, Vector3.up); value = 4; }



        return value;
    }
}