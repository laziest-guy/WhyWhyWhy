using UnityEngine;
using UnityEngine.InputSystem;

public class UIPointProbe : MonoBehaviour
{
    public InputActionReference uiPoint; // UI/Point 지정

    void OnEnable() => uiPoint.action.Enable();
    void OnDisable() => uiPoint.action.Disable();

    void Update()
    {
        Vector2 p = uiPoint.action.ReadValue<Vector2>();
        // 작은 화면에서도 마우스를 움직이면 값이 계속 변해야 정상
        Debug.Log($"UI/Point = {p}");
    }
}

