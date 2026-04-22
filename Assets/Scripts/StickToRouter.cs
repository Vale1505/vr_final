using UnityEngine;

public class StickToRouter : MonoBehaviour
{
    [Header("Настройки подключения")]
    public Transform snapPoint; // Сюда перетяни свой Correct_Socket

    private void OnTriggerEnter(Collider other)
    {
        // 1. Проверяем, что это объект с тегом Cable
        if (other.CompareTag("Cable"))
        {
            Debug.Log("<color=green>КАБЕЛЬ КОСНУЛСЯ ПОРТА!</color>");

            // 2. Пробуем найти компонент захвата VR, чтобы рука отпустила кабель
            var grabScript = other.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (grabScript != null)
            {
                grabScript.enabled = false; // Выключаем захват, чтобы рука не тянула кабель назад
                Debug.Log("Рука отпустила кабель.");
            }

            // 3. Настраиваем физику кабеля, чтобы он "застыл" в роутере
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;  // ВКЛЮЧАЕМ кинематику (кабель замирает)
                rb.useGravity = false; // ВЫКЛЮЧАЕМ гравитацию
                Debug.Log("Физика кабеля заморожена.");
            }

            // 4. ГЛАВНОЕ: Приклеиваем кабель точно в точку Snap Point
            if (snapPoint != null)
            {
                // Делаем кабель "ребенком" точки привязки (теперь они одно целое)
                other.transform.SetParent(snapPoint); 
                
                // ОБНУЛЯЕМ координаты относительно точки (это вытащит его из пола)
                other.transform.localPosition = Vector3.zero; 
                other.transform.localRotation = Quaternion.identity; 

                Debug.Log("<color=cyan>ГОТОВО: Кабель вставлен ровно в порт!</color>");
            }
            else
            {
                Debug.LogError("ОШИБКА: В инспекторе Роутера не назначена точка Snap Point!");
            }
        }
    }
}