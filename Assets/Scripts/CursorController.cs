using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public float idleTimeToLock = 2f; // po ilu sekundach braku ruchu kursor wraca do locka

    private float idleTimer = 0f;
    private Vector3 lastMousePosition;

    void Start()
    {
        LockCursor();
        lastMousePosition = Input.mousePosition;
    }

    void Update()
    {
        // ESC odblokowuje kursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
            idleTimer = 0f; // resetujemy timer
        }

        // Sprawdzamy ruch myszki
        if (Cursor.lockState == CursorLockMode.None)
        {
            if (Input.mousePosition != lastMousePosition)
            {
                idleTimer = 0f; // gracz ruszył myszką → resetujemy timer
            }
            else
            {
                idleTimer += Time.deltaTime; // brak ruchu → licz timer
            }

            if (idleTimer >= idleTimeToLock)
            {
                LockCursor(); // automatycznie blokujemy kursor po idleTimeToLock sekundach
            }
        }

        lastMousePosition = Input.mousePosition;
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
