using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class MonitorSwitcher : MonoBehaviour
{
    [Header("Мониторы")]
    public List<MeshRenderer> allMonitors = new List<MeshRenderer>();
    public string materialSearchName = "Monitor";

    [Header("Картинка, которая появится")]
    public Texture newTexture;

    [Header("VR")]
    public float activationDistance = 0.2f;

    private bool isActivated = false;
    private List<Material> targetMaterials = new List<Material>();

    private void Start()
    {
        // Находим материалы мониторов
        foreach (var monitor in allMonitors)
        {
            foreach (Material mat in monitor.materials)
            {
                if (mat.name.Contains(materialSearchName))
                {
                    targetMaterials.Add(mat);
                }
            }
        }
    }

    // Вызывается при касании кнопки
    public void OnTouch(HoverEnterEventArgs args)
    {
        if (isActivated) return;

        float dist = Vector3.Distance(args.interactorObject.transform.position, transform.position);
        if (dist > activationDistance) return;

        isActivated = true;
        ApplyScreenTexture();
    }

    // Ставим картинку на экран
    private void ApplyScreenTexture()
    {
        foreach (var mat in targetMaterials)
        {
            if (newTexture != null)
            {
                mat.SetTexture("_BaseMap", newTexture);   // URP
                mat.SetTexture("_MainTex", newTexture);   // Standard
            }

            // Цвет НЕ трогаем — иначе перекроет картинку
            mat.color = Color.white;
            mat.SetColor("_EmissionColor", Color.black);
        }

        Debug.Log("Картинка включена!");
    }
}
