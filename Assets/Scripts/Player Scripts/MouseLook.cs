using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Transform lookRoot;

    [SerializeField] private bool invert = false;
    [SerializeField] private bool canUnlock = true;

    [SerializeField] private float sensitivity = 5f;

    [SerializeField] private Vector2 lookLimits = new Vector2(-70f, 80f);

    private Vector2 lookAngles;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        LockAndUnlockCursor();

        if (Cursor.lockState == CursorLockMode.Locked)
            LookAround();
    }

    void LockAndUnlockCursor()
    {
        if (!canUnlock) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    void LookAround()
    {
        float mouseX = Input.GetAxis(MouseAxis.MOUSE_X);
        float mouseY = Input.GetAxis(MouseAxis.MOUSE_Y);

        lookAngles.x += (invert ? mouseY : -mouseY) * sensitivity;
        lookAngles.y += mouseX * sensitivity;

        lookAngles.x = Mathf.Clamp(lookAngles.x, lookLimits.x, lookLimits.y);

        lookRoot.localRotation = Quaternion.Euler(lookAngles.x, 0f, 0f);
        playerRoot.localRotation = Quaternion.Euler(0f, lookAngles.y, 0f);
    }
}
