using UnityEngine;

public class ObjectSelection : MonoBehaviour
{
    public float distance = 30f;
    public LayerMask interactableLayer = -1; // Выбери "Everything"

    private Outline _lastOutline;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        // Визуальный луч в окне Scene
        Debug.DrawRay(transform.position, transform.forward * distance, Color.red);

        if (Physics.Raycast(ray, out hit, distance, interactableLayer))
        {
            Outline currentOutline = hit.collider.GetComponent<Outline>();

            // Если нашли новый объект с обводкой
            if (currentOutline != null)
            {
                if (currentOutline != _lastOutline)
                {
                    ClearSelection(); // Гасим старый
                    _lastOutline = currentOutline;
                    _lastOutline.enabled = true;
                    _lastOutline.OutlineMode = Outline.Mode.OutlineVisible;
                }
            }
            else 
            {
                // Если луч попал в стену или что-то без Outline — гасим
                ClearSelection();
            }
        }
        else
        {
            // Если луч вообще ни во что не попал — гасим
            ClearSelection();
        }
    }

    private void ClearSelection()
    {
        if (_lastOutline != null)
        {
            _lastOutline.enabled = false;
            _lastOutline = null;
        }
    }
}