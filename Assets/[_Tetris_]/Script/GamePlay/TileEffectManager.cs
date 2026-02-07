using UnityEngine;
using UnityEngine.Tilemaps;

public class TileEffectManager : MonoBehaviour
{
    public static TileEffectManager Instance;

    public GameObject[] LockEffects;
    public GameObject ClearLine;

    private void Awake()
    {
        Instance = this;
    }

    public void SpawnEffect(Tilemap tilemap, Vector3Int tilePosition, GameObject effectPrefab)
    {
        if (effectPrefab == null) return;

        Vector3 worldPosition = tilemap.GetCellCenterWorld(tilePosition);

        Instantiate(effectPrefab, tilePosition, Quaternion.identity);
    }
}
 