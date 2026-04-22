using UnityEngine;

public class HideMenu : MonoBehaviour
{
    public GameObject menu; // сюда перетащишь панель меню

    public void Hide()
    {
        menu.SetActive(false);
        Debug.Log("Меню скрыто");
    }
}
