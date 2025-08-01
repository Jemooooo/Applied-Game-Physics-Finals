using UnityEngine;

public class PinRemover : MonoBehaviour
{
    public float delay = 3f;
    public float knowckThreshold = 0.6f;

    private bool scheduled = false;

    void Update()
    {
        if(!scheduled && IsKnocked())
        {
            scheduled = true;
            Invoke(nameof(Disappear), delay);
        }
    }

    bool IsKnocked()
    {
        float uprightness = Vector3.Dot(transform.up, Vector3.up);
        return uprightness > knowckThreshold;
    }

    void Disappear()
    {
        Destroy(gameObject);
    }
}
