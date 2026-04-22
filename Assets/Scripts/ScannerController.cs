using UnityEngine;
using TMPro;
using System.Collections;

public class ScannerController : MonoBehaviour
{
    public TMP_Text displayText; 
    public float scanDuration = 2.0f;
    private bool isScanning = false;

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем предмет только если мы еще не сканируем
        if (!isScanning)
        {
            SampleItem item = other.GetComponentInParent<SampleItem>();
            if (item != null)
            {
                isScanning = true;
                StartCoroutine(ProcessScan(item.itemName));
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<SampleItem>() != null)
        {
            isScanning = false;
            StopAllCoroutines();
            if(displayText != null) displayText.text = "READY";
        }
    }

    IEnumerator ProcessScan(string itemName)
    {
        if(displayText != null) displayText.text = "SCANNING...";
        yield return new WaitForSeconds(scanDuration);
        if(displayText != null) displayText.text = "DONE" + itemName;
    }
}
