using UnityEngine;

public class Breakable : MonoBehaviour
{
    public GameObject itemPrefab;      // The same item prefab you use for pickups
    public int amount = 1;
    public float scatterRadius = 0.8f;

    public void Break()
    {
        for (int i = 0; i < amount; i++)
        {
            Vector2 pos = (Vector2)transform.position + Random.insideUnitCircle * scatterRadius;
            GameObject drop = Instantiate(itemPrefab, pos, Quaternion.identity);

            if (drop.TryGetComponent(out Item item)) item.quantity = 1;
            if (drop.TryGetComponent(out BounceEffect bounce)) bounce.StartBounce();
        }

        Destroy(gameObject);
    }
}