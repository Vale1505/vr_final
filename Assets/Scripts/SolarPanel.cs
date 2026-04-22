using UnityEngine;

public class SolarPanel : MonoBehaviour
{
    [Header("Настройки объекта")]
    public MeshRenderer panelRenderer; 
    
    [Header("Настройки свечения")]
    public bool glowAllMaterials = true; // Если галочка стоит — светится ВСЁ
    public int singleIndex = 7;         // Если галочка снята — светится только этот номер
    
    [ColorUsage(true, true)] public Color glowColor = Color.cyan;
    public float intensity = 5f; 

    // Эту функцию выбери в кнопке (Select Entered)
    public void TurnOnGlow()
    {
        if (panelRenderer == null) return;

        Material[] mats = panelRenderer.materials;
        Color finalColor = glowColor * Mathf.Pow(2, intensity);

        for (int i = 0; i < mats.Length; i++)
        {
            // Если включено "Glow All" ИЛИ индекс совпадает
            if (glowAllMaterials || i == singleIndex)
            {
                mats[i].SetColor("_EmissionColor", finalColor);
                mats[i].EnableKeyword("_EMISSION");
                // Пишем в консоль, какой индекс мы зажгли, чтобы ты видел номера
                Debug.Log("Зажгли материал №" + i + ": " + mats[i].name);
            }
        }
        panelRenderer.materials = mats;
    }

    // Эту функцию выбери в кнопке (Select Exited)
    public void TurnOffGlow()
    {
        if (panelRenderer == null) return;

        Material[] mats = panelRenderer.materials;
        for (int i = 0; i < mats.Length; i++)
        {
            mats[i].SetColor("_EmissionColor", Color.black);
            mats[i].DisableKeyword("_EMISSION");
        }
        panelRenderer.materials = mats;
    }
}