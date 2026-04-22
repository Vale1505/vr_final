using UnityEngine;

public class LightChanger : MonoBehaviour
{
    [Header("Перетащи сюда Spotlight из иерархии!")]
    public Light targetLight;

    public Color hoverColor = Color.red;
    private Color originalColor;

    private bool isOn = false; // состояние света

    // 🔥 ДОБАВЛЕНО — дистанция для hover
    [Header("Дистанция для Hover")]
    public Transform hand;
    public float maxHoverDistance = 0.005f; // 1 см


    void Start()
    {
        if (targetLight != null)
        {
            originalColor = targetLight.color;
            targetLight.enabled = false;
        }
    }

    // ВЫЗЫВАТЬ ТОЛЬКО В Hover Entered
    public void ToggleLight()
    {
        // 🔥 ДОБАВЛЕНО — проверка расстояния
        if (hand != null)
        {
            float dist = Vector3.Distance(hand.position, transform.position);
            if (dist > maxHoverDistance) return; // слишком далеко — игнорируем
        }

        if (targetLight == null) return;

        isOn = !isOn;

        if (isOn)
        {
            targetLight.enabled = true;
            targetLight.color = hoverColor;
            targetLight.intensity = 20f;
            Debug.Log("Свет включён");
        }
        else
        {
            targetLight.color = originalColor;
            targetLight.enabled = false;
            Debug.Log("Свет выключён");
        }
    }
}
