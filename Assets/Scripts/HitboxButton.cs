using UnityEngine;

public class HitboxButton : MonoBehaviour
{
    bool isPressed = false;

    Vector3 originalScale;
    Vector3 pressedScale;

    void Start()
    {
        originalScale = transform.localScale;
        pressedScale = originalScale * 0.8f;
    }

    public void UpdateState(bool state)
    {
        isPressed = state;

        transform.localScale = isPressed ? 
            pressedScale : 
            originalScale;
    }

    public bool GetState()
    {
        return isPressed;
    }


}