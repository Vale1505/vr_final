using UnityEngine;

public class CardScanner : MonoBehaviour
{
    public Transform door;                 // сама дверь (один объект)
    public Vector3 openOffset = new Vector3(-0.5f, 0, 0); // направление открытия
    public float speed = 2f;               // скорость открытия

    private bool opened = false;
    private Vector3 closedPos;
    private Vector3 openPos;

    private void Start()
    {
        closedPos = door.localPosition;
        openPos = closedPos + openOffset;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (opened) return;

        // Проверяем, что это карта (по имени)
        if (other.name.ToLower().Contains("card"))
        {
            opened = true;
            StopAllCoroutines();
            StartCoroutine(OpenDoor());
        }
    }

    private System.Collections.IEnumerator OpenDoor()
    {
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * speed;
            door.localPosition = Vector3.Lerp(closedPos, openPos, t);
            yield return null;
        }
    }
}
