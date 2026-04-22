using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using System.Collections.Generic;

public class ScreenSwitcher : MonoBehaviour
{
    [Header("Настройки мониторов")]
    public Renderer[] allMonitors;        // Список всех мониторов
    public Color targetColor = Color.yellow; // Цвет включенного экрана
    public string materialSearchName = "Black"; // Имя материала экрана (или часть имени)
    public float fadeDuration = 1.5f;     // Длительность плавного включения

    [Header("Настройки VR")]
    public float activationDistance = 0.2f; // Расстояние в метрах (20 см), ближе которого сработает Hover

    private bool isActivated = false; // Чтобы включилось только один раз

    // Этот метод привяжи к Hover Entered в инспекторе
    public void OnTouch(HoverEnterEventArgs args)
    {
        // Если уже включено — ничего не делаем
        if (isActivated) return;

        // Считаем дистанцию между рукой (interactor) и кнопкой (this.transform)
        float dist = Vector3.Distance(args.interactorObject.transform.position, transform.position);

        // Если рука далеко (например, это просто длинный луч из другого конца комнаты) — выходим
        if (dist > activationDistance) 
        {
            return;
        }

        // Если мы подошли близко — включаем!
        isActivated = true;
        StartCoroutine(FadeInScreens());
    }

    private IEnumerator FadeInScreens()
    {
        // 1. Собираем все материалы, которые нужно зажечь
        List<Material> targetMaterials = new List<Material>();
        foreach (Renderer monitor in allMonitors)
        {
            if (monitor == null) continue;
            foreach (Material mat in monitor.materials)
            {
                if (mat.name.Contains(materialSearchName))
                {
                    targetMaterials.Add(mat);
                    mat.EnableKeyword("_EMISSION"); // Включаем свечение в шейдере
                }
            }
        }

        // 2. Плавно меняем цвет и яркость
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float progress = t / fadeDuration;

            // Считаем промежуточный цвет
            Color current = Color.Lerp(Color.black, targetColor, progress);

            foreach (Material mat in targetMaterials)
            {
                mat.color = current; // Основной цвет
                mat.SetColor("_EmissionColor", current * 1.5f); // Цвет свечения (яркость)
            }

            yield return null; // Ждем следующего кадра
        }

        Debug.Log("Экраны успешно включены при близком контакте!");
    }
}
