using UnityEngine;

public class LampController : MonoBehaviour
{
    private Light myLight;
    public Light spotlight; // ← ДОБАВИЛИ ЭТО
    private float lastTime = 0f;

    void Awake()
    {
        myLight = GetComponent<Light>();
        if (myLight != null) myLight.enabled = false;

        if (spotlight != null) spotlight.enabled = false; // ← Spotlight выключен при старте
    }

    private void OnTriggerEnter(Collider other)
    {
        // Реагируем на руки
        if (!other.name.Contains("Hand") && !other.CompareTag("Player")) return;
        if (Time.time - lastTime < 1.0f) return;

        // ВКЛ/ВЫКЛ локального света (если он есть)
        if (myLight != null)
        {
            myLight.enabled = !myLight.enabled;

            myLight.intensity = 200f;
            myLight.range = 10f;
            myLight.spotAngle = 60f;
        }

        // ВКЛ/ВЫКЛ Spotlight
        if (spotlight != null)
        {
            spotlight.enabled = !spotlight.enabled; // ← ТОГГЛ КАК У ТЕБЯ
        }

        lastTime = Time.time;
        Debug.Log("<color=green>УСПЕХ!</color> Свет переключён рукой: " + other.name);
    }
}
