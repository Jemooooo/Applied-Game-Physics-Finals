using UnityEngine;

public class BallController : MonoBehaviour
{

    public float speed = 1000f;
    public float movesSpeed = 5f;
    private Rigidbody rb;
    [HideInInspector] public bool hasThrown = false;
    void Start()
    {
        rb=GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!hasThrown)
        {
            float move = Input.GetAxis("Horizontal");
            transform.Translate(Vector3.right * move * movesSpeed * Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.AddForce(Vector3.forward * speed);
                hasThrown = true;
            }

        }

     }
}
