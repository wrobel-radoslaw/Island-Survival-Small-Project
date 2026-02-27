using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonScaler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    Vector3 initialScale;
    Vector3 targetScale;

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = initialScale * 1.2f;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = initialScale;
    }

    void Start()
    {
        initialScale = transform.localScale;
        targetScale = initialScale;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * 10f);
    }
}
