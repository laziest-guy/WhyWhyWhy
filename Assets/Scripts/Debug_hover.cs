using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverTest : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("버튼 위에 마우스 올라옴");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("버튼에서 마우스 나감");
    }
}
