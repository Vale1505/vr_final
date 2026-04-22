using UnityEngine;

public class TurbineRotation : MonoBehaviour
{
    public float rotationSpeed = 500f;
    public bool isRunning = false;

    void Update()
    {
        if (isRunning) transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    public void Toggle()
    {
        isRunning = !isRunning;
    }
}
