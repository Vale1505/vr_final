using UnityEngine;
using System.Collections;

public class DoorTrigger : MonoBehaviour
{
    public AudioSource conditionerAudio; // Сюда перетяни кондиционер
    public float fadeTime = 1.5f;        // За сколько секунд звук вырастет до максимума

    private Coroutine fadeCoroutine;

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем игрока (по камере или контроллеру)
        if (other.GetComponentInParent<Camera>() != null || other.GetComponentInParent<CharacterController>() != null)
        {
            if (conditionerAudio != null)
            {
                if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
                fadeCoroutine = StartCoroutine(FadeAudio(1f)); // Плавно до громкости 1
                Debug.Log("Плавно ВКЛЮЧАЮ звук");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<Camera>() != null || other.GetComponentInParent<CharacterController>() != null)
        {
            if (conditionerAudio != null)
            {
                if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
                fadeCoroutine = StartCoroutine(FadeAudio(0f)); // Плавно до 0
                Debug.Log("Плавно ВЫКЛЮЧАЮ звук");
            }
        }
    }

    IEnumerator FadeAudio(float targetVolume)
    {
        // Если включаем звук, сначала нажимаем Play
        if (targetVolume > 0 && !conditionerAudio.isPlaying) 
        {
            conditionerAudio.volume = 0f;
            conditionerAudio.Play();
        }

        float startVolume = conditionerAudio.volume;
        float timer = 0;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            conditionerAudio.volume = Mathf.Lerp(startVolume, targetVolume, timer / fadeTime);
            yield return null;
        }

        conditionerAudio.volume = targetVolume;

        // Если выключили до нуля, нажимаем Stop
        if (targetVolume <= 0) conditionerAudio.Stop();
    }
}