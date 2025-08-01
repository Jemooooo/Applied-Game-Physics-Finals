using UnityEngine;

public class PinPhysics : MonoBehaviour
{

    public float activationDistance = 5f;

    void Update()
    {
        GameObject[] pins = GameObject.FindGameObjectsWithTag("Pin");

        foreach (GameObject pin in pins)
        {
            float dist = Vector3.Distance(transform.position, pin.transform.position);
            if (dist > activationDistance)
            {
                Rigidbody rb = pin.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = false;
            }
        }
    }
}
