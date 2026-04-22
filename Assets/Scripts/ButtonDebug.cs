using UnityEngine;
using UnityEngine.UI;

public class ButtonDebug : MonoBehaviour
{
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        if (_button == null)
        {
            Debug.LogError("[ButtonDebug] На объекте нет компонента Button!");
        }
    }

    public void OnButtonClick()
    {
        Debug.Log("[ButtonDebug] OnButtonClick() вызван");
    }
}
