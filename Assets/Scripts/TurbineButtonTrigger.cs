using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TurbineButtonTrigger : MonoBehaviour
{
    public TurbineRotation turbineScript;

    private bool hovered = false;   // фиксируем состояние

    public void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (hovered) return;        // защита от двойного вызова
        hovered = true;

        turbineScript.Toggle();     // ВКЛ или ВЫКЛ
        Debug.Log("HOVER: переключили турбину");
    }

    public void OnHoverExited(HoverExitEventArgs args)
    {
        hovered = false;            // разрешаем следующее переключение
        Debug.Log("EXIT: можно снова переключать");
    }
}
