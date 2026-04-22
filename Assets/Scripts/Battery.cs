using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Battery : MonoBehaviour
{
    public bool batteryCharged;

    public void OnCableConnected(SelectEnterEventArgs args)
    {
        batteryCharged = true;
    }
}

