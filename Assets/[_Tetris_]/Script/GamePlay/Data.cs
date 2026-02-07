using System.Collections.Generic;
using UnityEngine;

public static class Data
{
    public static readonly float cos = Mathf.Cos(Mathf.PI / 2f);
    public static readonly float sin = Mathf.Sin(Mathf.PI / 2f);
    public static readonly float[] RotationMatrix = new float[] { cos, sin, -sin, cos };

    public static readonly Dictionary<TetrominoBlocks, Vector2Int[]> TetrominoCells = new Dictionary<TetrominoBlocks, Vector2Int[]>()
    {
        { TetrominoBlocks.I, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int( 2, 1) } },
        { TetrominoBlocks.J, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        { TetrominoBlocks.L, new Vector2Int[] { new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        { TetrominoBlocks.O, new Vector2Int[] { new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        { TetrominoBlocks.S, new Vector2Int[] { new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0) } },
        { TetrominoBlocks.T, new Vector2Int[] { new Vector2Int( 0, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        { TetrominoBlocks.Z, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
    };

    public static readonly Dictionary<PentominoBlocks, Vector2Int[]> PentominoCells = new Dictionary<PentominoBlocks, Vector2Int[]>()
    {
        { PentominoBlocks.F, new Vector2Int[] { new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 0,-1) } },
        { PentominoBlocks.I, new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0) } },
        { PentominoBlocks.L, new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 0, 1), new Vector2Int( 0, 2) } },
        { PentominoBlocks.N, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0) } },
        { PentominoBlocks.P, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        { PentominoBlocks.T, new Vector2Int[] { new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 0, 1), new Vector2Int( 0, 2) } },
        { PentominoBlocks.U, new Vector2Int[] { new Vector2Int(-1, 0), new Vector2Int( 1, 0), new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 1, 1) } },
        { PentominoBlocks.V, new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 0, 1), new Vector2Int( 0, 2) } },
        { PentominoBlocks.W, new Vector2Int[] { new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 1, 1), new Vector2Int( 2, 1) } },
        { PentominoBlocks.X, new Vector2Int[] { new Vector2Int(-1, 0), new Vector2Int( 0,-1), new Vector2Int( 0, 0), new Vector2Int( 0, 1), new Vector2Int( 1, 0) } },
        { PentominoBlocks.Y, new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 0, 1) } },
        { PentominoBlocks.Z, new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 1,-1) } },
    };

    public static readonly Dictionary<HexominoBlocks, Vector2Int[]> HexominoCells = new Dictionary<HexominoBlocks, Vector2Int[]>()
    {
        { HexominoBlocks.I,  new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0), new Vector2Int( 3, 0) } },
        { HexominoBlocks.L,  new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0), new Vector2Int( 2, 1) } },
        { HexominoBlocks.P,  new Vector2Int[] { new Vector2Int( 0, 2), new Vector2Int( 1, 2), new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0) } },
        { HexominoBlocks.T,  new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0), new Vector2Int( 0,-1) } },
        { HexominoBlocks.U,  new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0), new Vector2Int( 0,-1) } },
        { HexominoBlocks.Z,  new Vector2Int[] { new Vector2Int(-2, 1), new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0) } },
        { HexominoBlocks.F,  new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 0,-1) } },
        { HexominoBlocks.X,  new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 0,-1) } },
        { HexominoBlocks.W,  new Vector2Int[] { new Vector2Int(-1, 2), new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 1,-1) } },
        { HexominoBlocks.Y,  new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0), new Vector2Int( 2, 1) } },
        { HexominoBlocks.H,  new Vector2Int[] { new Vector2Int(-2, 0), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 0, 1), new Vector2Int( 1, 0), new Vector2Int( 2, 0) } },
        { HexominoBlocks.C,  new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int( 1, 0), new Vector2Int( 1,-1) } },
        { HexominoBlocks.J,  new Vector2Int[] { new Vector2Int(-1, 2), new Vector2Int(-1, 1), new Vector2Int(-1, 0), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0) } },
        { HexominoBlocks.O,  new Vector2Int[] { new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int( 2, 1), new Vector2Int( 0, 0), new Vector2Int( 1, 0), new Vector2Int( 2, 0) } },
        { HexominoBlocks.S,  new Vector2Int[] { new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int(-1, 0), new Vector2Int(-1,-1), new Vector2Int( 0,-1) } },
        { HexominoBlocks.N,  new Vector2Int[] { new Vector2Int(-1, 2), new Vector2Int(-1, 1), new Vector2Int( 0, 1), new Vector2Int( 1, 1), new Vector2Int( 1, 0), new Vector2Int( 1,-1) } },
    };

    private static readonly Vector2Int[,] WallKicksI = new Vector2Int[,] {
        { new Vector2Int(0, 0), new Vector2Int(-2, 0), new Vector2Int( 1, 0), new Vector2Int(-2,-1), new Vector2Int( 1, 2), new Vector2Int(-3, 0), new Vector2Int(2, -1) },
        { new Vector2Int(0, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 0), new Vector2Int( 2, 1), new Vector2Int(-1,-2), new Vector2Int( 3, 0), new Vector2Int(-2, 1) },
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 2), new Vector2Int( 2,-1), new Vector2Int(-2, 1), new Vector2Int(3, -1) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int(-2, 0), new Vector2Int( 1,-2), new Vector2Int(-2, 1), new Vector2Int(2, 1), new Vector2Int(-3, 0) },
        { new Vector2Int(0, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 0), new Vector2Int( 2, 1), new Vector2Int(-1,-2), new Vector2Int(3, 0), new Vector2Int(-2, -1) },
        { new Vector2Int(0, 0), new Vector2Int(-2, 0), new Vector2Int( 1, 0), new Vector2Int(-2,-1), new Vector2Int( 1, 2), new Vector2Int(-3, 1), new Vector2Int(2, 0) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int(-2, 0), new Vector2Int( 1,-2), new Vector2Int(-2, 1), new Vector2Int(2, 1), new Vector2Int(-3, 0) },
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 2), new Vector2Int( 2,-1), new Vector2Int(-2, 1), new Vector2Int(3, -1) },
    };

    private static readonly Vector2Int[,] WallKicksJLOSTZ = new Vector2Int[,] {
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1, 1), new Vector2Int(0,-2), new Vector2Int(-1,-2), new Vector2Int(-2, 0), new Vector2Int(1, -1) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int( 1,-1), new Vector2Int(0, 2), new Vector2Int( 1, 2), new Vector2Int( 2, 0), new Vector2Int(-1, 1) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int( 1,-1), new Vector2Int(0, 2), new Vector2Int( 1, 2), new Vector2Int( 2, 1), new Vector2Int(-2, 0) },
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1, 1), new Vector2Int(0,-2), new Vector2Int(-1,-2), new Vector2Int(-2, -1), new Vector2Int(1, 0) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int( 1, 1), new Vector2Int(0,-2), new Vector2Int( 1,-2), new Vector2Int( 2, 0), new Vector2Int(-1, -1) },
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1,-1), new Vector2Int(0, 2), new Vector2Int(-1, 2), new Vector2Int(-2, 0), new Vector2Int(1, 1) },
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int(-1,-1), new Vector2Int(0, 2), new Vector2Int(-1, 2), new Vector2Int(-2, 0), new Vector2Int(1, 1) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int( 1, 1), new Vector2Int(0,-2), new Vector2Int( 1,-2), new Vector2Int( 2, 0), new Vector2Int(-1, -1) },
    };

    private static readonly Vector2Int[,] WallKicksHexomino = new Vector2Int[,]
    {
        { new Vector2Int(0, 0), new Vector2Int(-2, 0), new Vector2Int( 2, 0), new Vector2Int(-2,-1), new Vector2Int( 2, 1) },
        { new Vector2Int(0, 0), new Vector2Int( 2, 0), new Vector2Int(-2, 0), new Vector2Int( 2, 1), new Vector2Int(-2,-1) },
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int( 1, 0), new Vector2Int(-1,-2), new Vector2Int( 1, 2) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int(-1, 0), new Vector2Int( 1, 2), new Vector2Int(-1,-2) },
        { new Vector2Int(0, 0), new Vector2Int(-2, 1), new Vector2Int(2, -1), new Vector2Int(-1, 2), new Vector2Int(1, -2) },
        { new Vector2Int(0, 0), new Vector2Int( 2,-1), new Vector2Int(-2, 1), new Vector2Int(1, -2), new Vector2Int(-1, 2) },
        { new Vector2Int(0, 0), new Vector2Int(-1, 1), new Vector2Int(1, -1), new Vector2Int(-2, 2), new Vector2Int(2, -2) },
        { new Vector2Int(0, 0), new Vector2Int( 1,-1), new Vector2Int(-1, 1), new Vector2Int( 2,-2), new Vector2Int(-2, 2) }
    };

    private static readonly Vector2Int[,] WallKicksPentomino = new Vector2Int[,]
    {
        { new Vector2Int(0, 0), new Vector2Int(-1, 0), new Vector2Int( 1, 0), new Vector2Int(-1,-1), new Vector2Int( 1, 1) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 0), new Vector2Int(-1, 0), new Vector2Int( 1, 1), new Vector2Int(-1,-1) },
        { new Vector2Int(0, 0), new Vector2Int(-1, 1), new Vector2Int( 1,-1), new Vector2Int(-2, 2), new Vector2Int(2, -2) },
        { new Vector2Int(0, 0), new Vector2Int( 1,-1), new Vector2Int(-1, 1), new Vector2Int( 2,-2), new Vector2Int(-2, 2) },
        { new Vector2Int(0, 0), new Vector2Int(-2, 0), new Vector2Int( 2, 0), new Vector2Int(-1, 2), new Vector2Int(1, -2) },
        { new Vector2Int(0, 0), new Vector2Int( 2, 0), new Vector2Int(-2, 0), new Vector2Int( 1,-2), new Vector2Int(-1, 2) },
        { new Vector2Int(0, 0), new Vector2Int(-1,-1), new Vector2Int( 1, 1), new Vector2Int(-2,-2), new Vector2Int( 2, 2) },
        { new Vector2Int(0, 0), new Vector2Int( 1, 1), new Vector2Int(-1,-1), new Vector2Int( 2, 2), new Vector2Int(-2,-2) }
    };

    public static readonly Dictionary<TetrominoBlocks, Vector2Int[,]> TetrominoWallKicks = new Dictionary<TetrominoBlocks, Vector2Int[,]>()
    {
        { TetrominoBlocks.I, WallKicksI },
        { TetrominoBlocks.J, WallKicksJLOSTZ },
        { TetrominoBlocks.L, WallKicksJLOSTZ },
        { TetrominoBlocks.O, WallKicksJLOSTZ },
        { TetrominoBlocks.S, WallKicksJLOSTZ },
        { TetrominoBlocks.T, WallKicksJLOSTZ },
        { TetrominoBlocks.Z, WallKicksJLOSTZ },
    };

    public static readonly Dictionary<PentominoBlocks, Vector2Int[,]> PentominoWallKicks = new Dictionary<PentominoBlocks, Vector2Int[,]>()
    {
        { PentominoBlocks.F, WallKicksPentomino },
        { PentominoBlocks.I, WallKicksPentomino },
        { PentominoBlocks.L, WallKicksPentomino },
        { PentominoBlocks.N, WallKicksPentomino },
        { PentominoBlocks.P, WallKicksPentomino },
        { PentominoBlocks.T, WallKicksPentomino },
        { PentominoBlocks.U, WallKicksPentomino },
        { PentominoBlocks.V, WallKicksPentomino },
        { PentominoBlocks.W, WallKicksPentomino },
        { PentominoBlocks.X, WallKicksPentomino },
        { PentominoBlocks.Y, WallKicksPentomino },
        { PentominoBlocks.Z, WallKicksPentomino },
    };

    public static readonly Dictionary<HexominoBlocks, Vector2Int[,]> HexominoWallKicks = new Dictionary<HexominoBlocks, Vector2Int[,]>()
    {
        { HexominoBlocks.I, WallKicksHexomino },
        { HexominoBlocks.L, WallKicksHexomino },
        { HexominoBlocks.P, WallKicksHexomino },
        { HexominoBlocks.T, WallKicksHexomino },
        { HexominoBlocks.U, WallKicksHexomino },
        { HexominoBlocks.Z, WallKicksHexomino },
        { HexominoBlocks.F, WallKicksHexomino },
        { HexominoBlocks.X, WallKicksHexomino },
        { HexominoBlocks.W, WallKicksHexomino },
        { HexominoBlocks.Y, WallKicksHexomino },
        { HexominoBlocks.H, WallKicksHexomino },
        { HexominoBlocks.C, WallKicksHexomino },
        { HexominoBlocks.J, WallKicksHexomino },
        { HexominoBlocks.O, WallKicksHexomino },
        { HexominoBlocks.S, WallKicksHexomino },
        { HexominoBlocks.N, WallKicksHexomino },
    };
}