using UnityEngine;

public class PieceSpawner : MonoBehaviour
{
    [SerializeField] private PieceType[] pieceTypes;

    [Header("Spawn Zone")]
    [SerializeField] private Vector2 areaSize = new Vector2(3f, 3f);
    [SerializeField] private float spawnHeight = 2f;
    [SerializeField] private float heightVariation = 1.5f;

    private void Start()
    {
        foreach (PieceType type in pieceTypes)
        {
            if (type.prefab == null)
                continue;

            for (int i = 0; i < type.quantity; i++)
            {
                Vector3 position = transform.position + new Vector3(
                    Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
                    spawnHeight + Random.Range(0f, heightVariation),
                    Random.Range(-areaSize.y / 2f, areaSize.y / 2f)
                );

                Instantiate(type.prefab, position, Random.rotation);
            }
        }
    }
}