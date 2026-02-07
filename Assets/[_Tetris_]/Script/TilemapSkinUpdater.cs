using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapSkinUpdater : MonoBehaviour
{
    public Tilemap tilemap;

    void Start()
    {
        ApplyCurrentSkin();
    }

    void ApplyCurrentSkin()
    {
        Tile[] defaultTiles = SkinsManager.instance.tileSkins[0].tiles;
        Tile[] selectedTiles = SkinsManager.instance.GetCurrentTiles();

        if (defaultTiles.Length != selectedTiles.Length)
        {
            Debug.LogError("Tile skin length mismatch!");
            return;
        }

        BoundsInt bounds = tilemap.cellBounds;
        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                TileBase currentTile = tilemap.GetTile(pos);

                if (currentTile == null)
                    continue;

                for (int i = 0; i < defaultTiles.Length; i++)
                {
                    if (currentTile.name == defaultTiles[i].name)  // compare by name
                    {
                        tilemap.SetTile(pos, selectedTiles[i]);
                        break;
                    }
                }
            }
        }
    }

}
