using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerClickBreaker : MonoBehaviour
{
    public float maxDistance = 2f;   // How close the player must be
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (PauseController.IsGamePaused) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return; // ignore clicks on UI

        Vector2 mouseWorld = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Collider2D hit = Physics2D.OverlapPoint(mouseWorld);

        if (hit != null && hit.TryGetComponent(out Breakable breakable))
        {
            if (Vector2.Distance(transform.position, breakable.transform.position) <= maxDistance)
                breakable.Break();
        }
    }
}