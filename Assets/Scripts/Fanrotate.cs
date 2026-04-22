using UnityEngine;

public class FanRotate : MonoBehaviour
{
    public float speed = 500f; // Скорость вращения
    public bool isWorking = true; // Сразу ставим галочку "Работает"

    void Start()
    {
        // При запуске игры принудительно включаем
        isWorking = true; 
        Debug.Log("Вентилятор " + gameObject.name + " запущен автоматически!");
    }

    void Update()
    {
        // Если галочка стоит — крутим
        if (isWorking)
        {
            // Вращение по оси X (если крутится не туда, замени на 0, 0, speed...)
            transform.Rotate(0,0, speed * Time.deltaTime);
        }
    }
}