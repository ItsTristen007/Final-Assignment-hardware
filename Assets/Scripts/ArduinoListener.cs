using UnityEngine;

public class ArduinoListener : MonoBehaviour
{
    FakeArduino arduino;

    void Start()
    {
        arduino = GameObject.FindFirstObjectByType<FakeArduino>();
    }

    void Update()
    {
        // Movement 
        CheckInput(0, KeyCode.A, "LEFT");
        CheckInput(1, KeyCode.S, "DOWN");
        CheckInput(2, KeyCode.D, "RIGHT");
        CheckInput(3, KeyCode.Space, "UP");

        // Attacks
        CheckInput(4, KeyCode.J, "Light Punch");
        CheckInput(5, KeyCode.K, "Medium Punch");
        CheckInput(6, KeyCode.L, "Heavy Punch");

        CheckInput(7, KeyCode.B, "Light Kick");
        CheckInput(8, KeyCode.N, "Medium Kick");
        CheckInput(9, KeyCode.M, "Heavy Kick");
    }

    void CheckInput(int pin, KeyCode key, string label)
    {
        bool arduinoInput = arduino != null && arduino.digitalRead(pin);

        if (Input.GetKeyDown(key) || arduinoInput)
        {
            Debug.Log(label + " pressed");
        }
    }
}