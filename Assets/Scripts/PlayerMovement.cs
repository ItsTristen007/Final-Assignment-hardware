using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 8f;

    public TextMeshProUGUI actionText;
    public float textDisplayTime = 1f;

    Rigidbody2D rb;
    FakeArduino arduino;

    bool isGrounded = true;
    float textTimer;

    bool hasStartedInput = false;

    bool hasMovedLeft;
    bool hasCrouched;
    bool hasMovedRight;
    bool hasJumped;
    bool hasLightPunch;
    bool hasMediumPunch;
    bool hasHeavyPunch;
    bool hasLightKick;
    bool hasMediumKick;
    bool hasHeavyKick;
    bool hasWon;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        arduino = GameObject.FindFirstObjectByType<FakeArduino>();

        if (actionText != null)
        {
            actionText.text = "Press all buttons to win!";
            actionText.gameObject.SetActive(true);
        }
    }

    void Update()
    {
        if (hasWon)
            return;

        HandleMovement();
        HandleJump();
        HandleAttacks();
        HandleTextTimer();
        CheckWinCondition();
    }

    void HandleMovement()
    {
        float move = 0f;

        bool left = arduino != null && arduino.digitalRead(0);
        bool down = arduino != null && arduino.digitalRead(1);
        bool right = arduino != null && arduino.digitalRead(2);

        if (Input.GetKey(KeyCode.A)) left = true;
        if (Input.GetKey(KeyCode.S)) down = true;
        if (Input.GetKey(KeyCode.D)) right = true;

        float controllerMove = Input.GetAxisRaw("Horizontal");

        move = controllerMove;

        if (left) move = -1f;
        if (right) move = 1f;

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        transform.localScale = down
            ? new Vector3(1f, 0.7f, 1f)
            : Vector3.one;

        if ((Input.GetKeyDown(KeyCode.A) || left || controllerMove < -0.5f) && !hasMovedLeft)
        {
            hasMovedLeft = true;
            ShowActionText("Moving Left");
        }

        if ((Input.GetKeyDown(KeyCode.S) || down) && !hasCrouched)
        {
            hasCrouched = true;
            ShowActionText("Crouching");
        }

        if ((Input.GetKeyDown(KeyCode.D) || right || controllerMove > 0.5f) && !hasMovedRight)
        {
            hasMovedRight = true;
            ShowActionText("Moving Right");
        }
    }

    void HandleJump()
    {
        bool up = arduino != null && arduino.digitalRead(3);

        if (Input.GetKeyDown(KeyCode.Space))
            up = true;

        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.JoystickButton0))
            up = true;

        if (up && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;

            if (!hasJumped)
            {
                hasJumped = true;
                ShowActionText("Jump");
            }
        }
    }

    void HandleAttacks()
    {
        bool lp = arduino != null && arduino.digitalRead(4);
        bool mp = arduino != null && arduino.digitalRead(5);
        bool hp = arduino != null && arduino.digitalRead(6);
        bool lk = arduino != null && arduino.digitalRead(7);
        bool mk = arduino != null && arduino.digitalRead(8);
        bool hk = arduino != null && arduino.digitalRead(9);

        if ((Input.GetKeyDown(KeyCode.J) || lp || Input.GetButtonDown("Fire1") || Input.GetKeyDown(KeyCode.JoystickButton2)) && !hasLightPunch)
        {
            hasLightPunch = true;
            ShowActionText("Light Punch");
        }

        if ((Input.GetKeyDown(KeyCode.K) || mp || Input.GetButtonDown("Fire2") || Input.GetKeyDown(KeyCode.JoystickButton3)) && !hasMediumPunch)
        {
            hasMediumPunch = true;
            ShowActionText("Medium Punch");
        }

        if ((Input.GetKeyDown(KeyCode.L) || hp || Input.GetButtonDown("Fire3") || Input.GetKeyDown(KeyCode.JoystickButton5)) && !hasHeavyPunch)
        {
            hasHeavyPunch = true;
            ShowActionText("Heavy Punch");
        }

        if ((Input.GetKeyDown(KeyCode.B) || lk || Input.GetKeyDown(KeyCode.JoystickButton1)) && !hasLightKick)
        {
            hasLightKick = true;
            ShowActionText("Light Kick");
        }

        if ((Input.GetKeyDown(KeyCode.N) || mk || Input.GetKeyDown(KeyCode.JoystickButton4)) && !hasMediumKick)
        {
            hasMediumKick = true;
            ShowActionText("Medium Kick");
        }

        if ((Input.GetKeyDown(KeyCode.M) || hk || Input.GetKeyDown(KeyCode.JoystickButton6)) && !hasHeavyKick)
        {
            hasHeavyKick = true;
            ShowActionText("Heavy Kick");
        }
    }

    void CheckWinCondition()
    {
        if (hasMovedLeft &&
            hasCrouched &&
            hasMovedRight &&
            hasJumped &&
            hasLightPunch &&
            hasMediumPunch &&
            hasHeavyPunch &&
            hasLightKick &&
            hasMediumKick &&
            hasHeavyKick)
        {
            hasWon = true;
            ShowWinText();
        }
    }

    void ShowActionText(string message)
    {
        if (actionText != null)
        {
            hasStartedInput = true;
            actionText.text = message;
            actionText.gameObject.SetActive(true);
            textTimer = textDisplayTime;
        }
    }

    void ShowWinText()
    {
        if (actionText != null)
        {
            actionText.text = "You Win!";
            actionText.gameObject.SetActive(true);
        }
    }

    void HandleTextTimer()
    {
        if (hasWon)
            return;

        if (!hasStartedInput)
            return;

        if (actionText != null && actionText.gameObject.activeSelf)
        {
            textTimer -= Time.deltaTime;

            if (textTimer <= 0f)
            {
                actionText.gameObject.SetActive(false);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }
}