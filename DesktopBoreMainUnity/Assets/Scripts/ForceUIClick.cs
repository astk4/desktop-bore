using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class ForceUIClick : MonoBehaviour
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private const int VK_LBUTTON = 0x01;
    private bool wasPressed = false;

    void Update()
    {
#if !UNITY_EDITOR
        bool isPressed = (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;

        // works once when the left mouse button is pressed
        if (isPressed && !wasPressed)
        {
            TriggerClickUnderMouse();
        }

        wasPressed = isPressed;
#endif
    }

    private void TriggerClickUnderMouse()
    {
        if (EventSystem.current == null) return;

        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (RaycastResult result in results)
        {
            // look for a button on the object or its parent and trigger a click on it
            GameObject clickTarget = ExecuteEvents.GetEventHandler<IPointerClickHandler>(result.gameObject);
            if (clickTarget != null)
            {
                ExecuteEvents.Execute(clickTarget, pointerData, ExecuteEvents.pointerClickHandler);
                break;
            }
        }
    }
}
