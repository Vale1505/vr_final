using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Настройки объектов")]
    public Transform player;      // Твоя Main Camera
    public Transform rightDoor;   // Вторая (правая) створка

    [Header("Параметры движения")]
    public float openDistance = 4f;   // Расстояние открытия
    public float openWidth = 1.5f;    // На сколько метров разъедутся
    public float speed = 3f;          // Скорость

    private Vector3 leftClosedPos;
    private Vector3 rightClosedPos;

    void Start()
    {
        // Запоминаем позиции в момент запуска игры
        leftClosedPos = transform.position;
        if (rightDoor != null)
        {
            rightClosedPos = rightDoor.position;
        }
        else
        {
            Debug.LogError("ОШИБКА: Забыли перетащить Right Door в инспекторе!");
        }
    }

    void Update()
    {
        if (player == null || rightDoor == null) return;

        // Считаем дистанцию
        float dist = Vector3.Distance(player.position, transform.position);

        // ЛОГИКА РАЗЪЕЗДА: 
        // Левая (эта) дверь едет ВЛЕВО (минус)
        // Правая дверь едет ВПРАВО (плюс)
        // Если едут "вперед-назад", замени ниже transform.right на transform.forward
        Vector3 leftTarget = (dist < openDistance) ? leftClosedPos + transform.right * -openWidth : leftClosedPos;
        Vector3 rightTarget = (dist < openDistance) ? rightClosedPos + transform.right * openWidth : rightClosedPos;

        // Плавно двигаем обе двери к их целям
        transform.position = Vector3.MoveTowards(transform.position, leftTarget, speed * Time.deltaTime);
        rightDoor.position = Vector3.MoveTowards(rightDoor.position, rightTarget, speed * Time.deltaTime);

        // Отладка в консоль
        if (dist < openDistance) 
        {
            Debug.Log("<color=green>Игрок рядом! Двери разъезжаются.</color>");
        }
    }
}