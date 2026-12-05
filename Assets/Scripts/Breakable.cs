using System.Collections.Generic;
using UnityEngine;

public class Breakable : MonoBehaviour
{
    [Header("Requirement")]
    public int requiredItemID = 0;     // 0 = nothing needed. Axe = its ID (list index + 1 in ItemDictionary)

    [Header("Drops")]
    public GameObject itemPrefab;      // Optional, leave empty for blocking wood
    public int amount = 1;
    public float scatterRadius = 0.8f;

    public bool CanBreak()
    {
        if (requiredItemID == 0) return true;
        return InventoryController.Instance.GetItemCounts().GetValueOrDefault(requiredItemID) > 0;
    }

    public void Break()
    {
        if (itemPrefab != null)
        {
            for (int i = 0; i < amount; i++)
            {
                Vector2 pos = (Vector2)transform.position + Random.insideUnitCircle * scatterRadius;
                GameObject drop = Instantiate(itemPrefab, pos, Quaternion.identity);

                if (drop.TryGetComponent(out Item item)) item.quantity = 1;
                if (drop.TryGetComponent(out BounceEffect bounce)) bounce.StartBounce();
            }
        }

        Destroy(gameObject);
    }
}