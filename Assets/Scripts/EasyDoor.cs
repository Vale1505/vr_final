using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorScript02 : MonoBehaviour
{
    [SerializeField] private float _closeAngle = 125.3f;
    [SerializeField] private float _openAngle = 35f;

    private float _targetY;
    private bool _doorStatus = false;

    void Start()
    {
        // Устанавливаем закрытое положение при старте
        transform.localEulerAngles = new Vector3(0, _closeAngle, 0);
        _targetY = _closeAngle;
    }

    public void InteractWithDoor()
    {
        // Переключаем цель: если закрыта — открываем, и наоборот
        _targetY = (_doorStatus == false) ? _openAngle : _closeAngle;
        _doorStatus = !_doorStatus;

        StopAllCoroutines();
        StartCoroutine(RotateDoor(_targetY));
    }

    private IEnumerator RotateDoor(float targetY)
    {
        float speed = 3f; // Скорость открытия
        while (Mathf.Abs(Mathf.DeltaAngle(transform.localEulerAngles.y, targetY)) > 0.1f)
        {
            float angle = Mathf.MoveTowardsAngle(transform.localEulerAngles.y, targetY, speed * Time.deltaTime * 50f);
            transform.localEulerAngles = new Vector3(0, angle, 0);
            yield return null;
        }
        transform.localEulerAngles = new Vector3(0, targetY, 0);
    }
}
