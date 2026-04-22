using UnityEngine;

public class EthernetPort : MonoBehaviour
{
    public string targetTag = "Cable"; // Тег вашего кабеля
    public Transform snapPoint;        // Точка (Empty Object), куда кабель должен "встать"

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {
            // 1. Останавливаем физику кабеля
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            // 2. Примагничиваем кабель к разъему
            other.transform.position = snapPoint.position;
            other.transform.rotation = snapPoint.rotation;

            // 3. Делаем кабель дочерним объектом роутера (опционально)
            other.transform.SetParent(snapPoint);
            
            Debug.Log("Кабель подключен!");
        }
    }
}