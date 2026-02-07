using UnityEngine;
using UnityEngine.Tilemaps;

public class Ghost : MonoBehaviour
{
    public Tile tile;
    public Board mainBoard;
    public Piece trackingPiece;

    public Tilemap tilemap { get; private set; }
    public Vector3Int[] cells { get; private set; }
    public Vector3Int position { get; private set; }

    private void Awake()
    {
        tilemap = GetComponentInChildren<Tilemap>();
    }

    private void LateUpdate()
    {
        Debug.Log(":: This is status from LateUpdate::" + " GamePause = " + GameManager.Instance.IsGamePause + " GameOver = " + GameManager.Instance.IsGameOver);

        if (GameManager.Instance.IsGamePause) { return; }
        if (GameManager.Instance.IsGameOver) { return; }

        Debug.Log(":: This is status from LateUpdate::" + " GamePause = " + GameManager.Instance.IsGamePause + " GameOver = " + GameManager.Instance.IsGameOver);

        if (!GameManager.Instance.isGhostPieceOn)
        {
            if (!trackingPiece.isLockAnimationRunning) mainBoard.Set(trackingPiece);

            return;
        }

        if (trackingPiece == null || mainBoard == null) return;

        Clear();
        Copy();
        Drop();
        Set();
    }

    private void Clear()
    {
        if (cells == null) return;

        for (int i = 0; i < cells.Length; i++)
        {
            Vector3Int tilePosition = cells[i] + position;
            tilemap.SetTile(tilePosition, null);
        }
    }

    private void Copy()
    {
        cells = new Vector3Int[trackingPiece.Cells.Length];

        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = trackingPiece.Cells[i];
        }
    }

    private void Drop()
    {
        Vector3Int position = trackingPiece.Position;
        int current = position.y;
        int bottom = -mainBoard.BoardSize.y / 2 - 1;


        for (int row = current; row >= bottom; row--)
        {
            position.y = row;

            if (mainBoard.IsValidPosition(trackingPiece, position))
            {
                this.position = position;
            }
            else
            {
                break;
            }
        }

        if (!trackingPiece.isLockAnimationRunning) mainBoard.Set(trackingPiece);
    }

    private void Set()
    {
        if (cells == null) return;

        for (int i = 0; i < cells.Length; i++)
        {
            Vector3Int tilePosition = cells[i] + position;
            if (!trackingPiece.isLockAnimationRunning) tilemap.SetTile(tilePosition, tile);
        }
    }
}
