using JetBrains.Annotations;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using UnityEngine.XR;

public class GameManager : MonoBehaviour
{

    public Transform ballStartPosition;
    public GameObject bowlingBall;
    public GameObject pinSet;

    private Vector3[] pinStartPosition;
    private Quaternion[] pinStartRotations;              

    void Start()
    {
        SavePinPosition();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) 
        {
            ResetBall();
            ResetPins();
        }
    }

    void ResetBall()
    {
        Rigidbody rb = bowlingBall.GetComponent<Rigidbody>();
        rb.angularVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.Sleep();

        bowlingBall.transform.position = ballStartPosition.position;
        bowlingBall.transform.rotation = Quaternion.identity;

        var ballController = bowlingBall.GetComponent<BallController>();
        ballController.hasThrown = false;
    }

    void SavePinPosition()
    {
        int count = pinSet.transform.childCount;
        pinStartPosition = new Vector3[count];
        pinStartRotations = new Quaternion[count];

        for(int i = 0; i < count; i++)
        {
            pinStartPosition[i] = pinSet.transform.GetChild(i).position;
            pinStartRotations[i] = pinSet.transform.GetChild(i).rotation;
        }
    }

    void ResetPins()
    {
        for(int i = 0;i < pinSet.transform.childCount;i++)
        {
            Transform pin = pinSet.transform.GetChild(i);
            Rigidbody rb = pin .GetComponent<Rigidbody>();
            rb.angularVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            pin.position = pinStartPosition[i];
            pin.rotation = pinStartRotations[i];
        }
    }
}
