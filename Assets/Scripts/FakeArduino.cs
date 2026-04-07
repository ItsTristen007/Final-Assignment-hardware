using UnityEngine;

public class FakeArduino : MonoBehaviour
{
    
    public bool[] pinStates = new bool[10];

    public void digitalWrite(int pin, bool state)
    {
        if (pin >= 0 && pin < pinStates.Length)
        {
            pinStates[pin] = state;
            Debug.Log($"Hitbox Pin {pin} -> {(state ? "PRESSED" : "RELEASED")}");
        }
    }

    public bool digitalRead(int pin)
    {
        if (pin >= 0 && pin < pinStates.Length)
        {
            return pinStates[pin];
        }

        Debug.LogWarning($"Invalid pin read: {pin}");
        return false;
    }
}