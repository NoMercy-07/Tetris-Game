using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

public enum TetrominoBlocks
{
    I, J, L, O, S, T, Z,
}

public enum PentominoBlocks
{
    F, I, L, N, P, T, U, V, W, X, Y, Z
}

public enum HexominoBlocks
{
    I, L, P, T, U, Z, F, X, W, Y, H, C, J, O, S, N
}

[System.Serializable]
public struct TetrisBlockData
{
    public TetrominoBlocks TetrominoBlock;
    public PentominoBlocks PentominoBlock;
    public HexominoBlocks HexominoBlock;
    public int tileIndex;

    public Vector2Int[] cells_ { get; private set; }
    public Vector2Int[,] wallkicks_ { get; private set; }

    public void Initialize(TetrisType type)
    {
        switch (type)
        {
            case TetrisType.Tetromino:
                this.cells_ = Data.TetrominoCells[this.TetrominoBlock];
                this.wallkicks_ = Data.TetrominoWallKicks[this.TetrominoBlock];
                break;
            case TetrisType.Pentomino:
                this.cells_ = Data.PentominoCells[this.PentominoBlock];
                this.wallkicks_ = Data.PentominoWallKicks[this.PentominoBlock];
                break;
            case TetrisType.Hexomino:
                this.cells_ = Data.HexominoCells[this.HexominoBlock];
                this.wallkicks_ = Data.HexominoWallKicks[this.HexominoBlock];
                break;
        }
    }
}