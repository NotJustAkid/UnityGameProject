using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerClickBreaker : MonoBehaviour
{
    public float reach = 1f;          // How far in front of the player to check
    public float hitRadius = 0.5f;    // Size of the hit area
    public bool snapToFourDirections = true;

    private Animator animator;
    private Vector2 facing = Vector2.down;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (PauseController.IsGamePaused) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        UpdateFacing();

        Vector2 hitPoint = (Vector2)transform.position + facing * reach;
        Collider2D[] hits = Physics2D.OverlapCircleAll(hitPoint, hitRadius);

        Breakable closest = null;
        float closestDist = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out Breakable breakable))
            {
                float dist = Vector2.Distance(transform.position, breakable.transform.position);
                if (dist < closestDist)
                {
                    closest = breakable;
                    closestDist = dist;
                }
            }
        }

        if (closest != null)
        {
            if (closest.CanBreak()) closest.Break();
            else Debug.Log("You need an axe!");   // swap for a UI message later
        }
    }

    void UpdateFacing()
    {
        Vector2 dir = new Vector2(animator.GetFloat("LastInputX"), animator.GetFloat("LastInputY"));
        if (dir == Vector2.zero) return;

        if (snapToFourDirections)
        {
            dir = Mathf.Abs(dir.x) > Mathf.Abs(dir.y)
                ? new Vector2(Mathf.Sign(dir.x), 0)
                : new Vector2(0, Mathf.Sign(dir.y));
        }

        facing = dir.normalized;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + facing * reach, hitRadius);
    }
}