using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Tilemaps;

public class StoredBlocks
{
    public TetrisBlockData TetrisBlockInfo;
    public Tile Tile;
}

[System.Serializable]
public enum TetrisType
{
    Tetromino,
    Pentomino,
    Hexomino
}

public class Board : MonoBehaviour
{
    //    public static Board instance;

    // == CONFIGURATION ==
    [Header("Block Settings")]
    public TetrisBlockData[] tetrisBlockData_;
    public Tile[] Tile;
    public Tile[] PreviewTiles;

    [Header("Board Settings")]
    public Vector2Int BoardSize;
    public Vector3Int SpawnPosition;

    // == GAME STATE ==
    [Header("Gameplay Data")]
    [HideInInspector] public TetrisType selectedType;
    public int HoldLimit = 1;
    public int NextPieceCount = 3;
    public RectTransform MerathonScoreBoard;
    public RectTransform LevelScoreBoard;
    [ReadOnlyInInspector] public int HoldCounter;
    [ReadOnlyInInspector] public int ForNext;
    [ReadOnlyInInspector] public TetrisBlockData LastAdded;

    // == TILEMAP REFERENCES ==
    [Header("Tilemap References")]
    public Tilemap Tilemap;
    public Tilemap HoldGrid;
    public Tilemap[] PreviewGridsForLevels;
    public Tilemap[] PreviewGridsForMarathon;

    // == ACTIVE & QUEUES ==
    [Header("Active Pieces")]
    [ReadOnlyInInspector] public Piece ActivePiece;
    [ReadOnlyInInspector] public Queue<TetrisBlockData> NextPieces = new Queue<TetrisBlockData>();

    [Header("Hold State")]
    [ReadOnlyInInspector] public Queue<StoredBlocks> HoldBlocks = new Queue<StoredBlocks>();
    [ReadOnlyInInspector] public bool IsUseOneTime = true;

    // == INTERNAL ==
    [Header("Internal")]
    [SerializeField] private Tilemap[] SpawnHere;

    public RectInt Bounds
    {
        get
        {
            Vector2Int position = new Vector2Int(-this.BoardSize.x / 2, -this.BoardSize.y / 2);
            return new RectInt(position, this.BoardSize);
        }
    }

    private void Awake()
    {
        this.SpawnPosition = GameManager.Instance.SpawnPosition;
        this.BoardSize = GameManager.Instance.BoardSize;
        this.NextPieceCount = GameManager.Instance.NextPieceCount;
        this.selectedType = GameManager.Instance.selectedType;
        this.tetrisBlockData_ = GameManager.Instance.tetrisBlockData_;

    }

    private void OnEnable()
    {
        Tile = SkinsManager.instance.GetCurrentTiles();
        PreviewTiles = SkinsManager.instance.GetCurrentPreviewTiles();

        SkinsManager.instance.SetBackgroundSkin(SkinsManager.instance.currentBGIndex);


        this.ActivePiece = GetComponentInChildren<Piece>();
        switch (GamePlay.Instance.GameType)
        {
            case GameType.Marathon:
                HoldLimit = 3;
                SpawnHere = PreviewGridsForMarathon;
                break;

            case GameType.TimeRush:
            case GameType.Classic:
                HoldLimit = 1;
                SpawnHere = PreviewGridsForLevels;
                break;
        }

        InitializeQueue();
        SpawnPiece();

        HoldCounter = 0;
        IsUseOneTime = false;
    }

    private void InitializeQueue()
    {
        for (int i = 0; i < HoldLimit; i++)
        {
            TetrisBlockData newPiece = GetRandomPiece();
            NextPieces.Enqueue(newPiece);
            UpdatePreviewGrids();
        }
    }

    public void SpawnPiece()
    {
        if (NextPieces.Count == 0) InitializeQueue();

        TetrisBlockData tetrisBlockData = NextPieces.Dequeue();

        if (GameTourManager.Instance.NeedToChange && tetrisBlockData.TetrominoBlock == TetrominoBlocks.O)
        {
            Debug.LogWarning("Came for change block O !!");
            do
            {
                tetrisBlockData = GetRandomPiece();
            }
            while (tetrisBlockData.TetrominoBlock == TetrominoBlocks.O);
        }

        Debug.Log($"[SpawnPiece] Spawning: {tetrisBlockData.TetrominoBlock}");

        this.ActivePiece.Initialize(this, this.SpawnPosition, tetrisBlockData, Tile[tetrisBlockData.tileIndex]);

        if (IsValidPosition(this.ActivePiece, SpawnPosition))
        {
            Set(this.ActivePiece);

            TetrisBlockData newPiece = GetRandomPiece();
            NextPieces.Enqueue(newPiece);
            UpdatePreviewGrids();

            switch (selectedType)
            {
                case TetrisType.Tetromino:
                    Debug.Log($"[Queue State] {string.Join(" -> ", NextPieces.Select(p => p.TetrominoBlock))}");
                    break;
                case TetrisType.Pentomino:
                    Debug.Log($"[Queue State] {string.Join(" -> ", NextPieces.Select(p => p.PentominoBlock))}");
                    break;
                case TetrisType.Hexomino:
                    Debug.Log($"[Queue State] {string.Join(" -> ", NextPieces.Select(p => p.HexominoBlock))}");
                    break;
            }
        }
        else
        {
            NextPieces.Clear();
            HoldBlocks.Clear();
            UpdatePreviewGrids();
            UpdateHeldGrid();
            StartCoroutine(GameOver());
            Debug.Log("It's here!!");
        }
    }

    public void RecallSpawner(StoredBlocks storedBlocks)
    {
        TetrisBlockData tetrisBlockData = storedBlocks.TetrisBlockInfo;

        this.ActivePiece.Initialize(this, this.SpawnPosition, tetrisBlockData, Tile[tetrisBlockData.tileIndex]);

        if (IsValidPosition(this.ActivePiece, SpawnPosition))
        {
            Set(this.ActivePiece);
        }
        else
        {
            StartCoroutine(GameOver());
        }
    }

    public void UpdatePreviewGrids()
    {
        foreach (var previewGrid in SpawnHere)
        {
            previewGrid.ClearAllTiles();
        }

        var nextPiecesArray = NextPieces.ToArray();
        int max = Mathf.Min(nextPiecesArray.Length, SpawnHere.Length);

        for (int i = 0; i < max; i++)
        {
            TetrisBlockData piece = nextPiecesArray[i];
            Tilemap previewGrid = SpawnHere[i];

            foreach (var cell in piece.cells_)
            {
                Vector3Int tilePosition = new Vector3Int(cell.x, cell.y, 0);
                previewGrid.SetTile(tilePosition, PreviewTiles[piece.tileIndex]);
            }
        }
    }

    public void UpdateHeldGrid()
    {
        HoldGrid.ClearAllTiles();

        if (HoldBlocks.Count > 0)
        {
            StoredBlocks nextHoldBlock = HoldBlocks.Peek();
            TetrisBlockData temp = nextHoldBlock.TetrisBlockInfo;

            foreach (var cell in temp.cells_)
            {
                Vector3Int tilePosition = new Vector3Int(cell.x, cell.y, 0);
                HoldGrid.SetTile(tilePosition, PreviewTiles[temp.tileIndex]);
            }
        }

    }

    private TetrisBlockData GetRandomPiece()
    {
        int randomIndex = Random.Range(0, tetrisBlockData_.Length);

        TetrisBlockData original = tetrisBlockData_[randomIndex];
        original.tileIndex = Random.Range(0, Tile.Length);

        return original;
    }

    public void HoldOrRecall()
    {
        if (IsUseOneTime)
        {
            return;
        }

        IsUseOneTime = true;

        if (HoldCounter < 1)
        {
            StoredBlocks storedBlock = new StoredBlocks
            {
                TetrisBlockInfo = this.ActivePiece.BlockData,
                Tile = this.ActivePiece.Tile
            };

            HoldBlocks.Enqueue(storedBlock);

            Clear(ActivePiece);
            SpawnPiece();

            HoldCounter++;
            UpdateHeldGrid();
        }
        else if (HoldBlocks.Count > 0)
        {
            StoredBlocks recalledBlock = HoldBlocks.Dequeue();

            StoredBlocks currentBlock = new StoredBlocks
            {
                TetrisBlockInfo = this.ActivePiece.BlockData,
                Tile = this.ActivePiece.Tile
            };

            HoldBlocks.Enqueue(currentBlock);

            Clear(ActivePiece);
            RecallSpawner(recalledBlock);

            UpdateHeldGrid();
        }
        else
        {
            Debug.Log($"Hold not allowed or no piece to recall. {HoldBlocks.Count} :: {IsUseOneTime}");
        }
    }


    public bool IsValidPosition(Piece piece, Vector3Int position)
    {
        RectInt bounds = this.Bounds;

        for (int i = 0; i < piece.Cells.Length; i++)
        {
            Vector3Int tileposition = piece.Cells[i] + position;

            if (!bounds.Contains((Vector2Int)tileposition))
            {
                return false;
            }

            if (this.Tilemap.HasTile(tileposition))
            {
                return false;
            }
        }

        return true;
    }

    private IEnumerator GameOver()
    {
        AudioManager.instance.Play(SoundNames.Lose);
        GameManager.Instance._ghost.tilemap.ClearAllTiles();
        Debug.Log("[Game Over] No valid position found!");
        GameManager.Instance.IsGameOver = true;
        GamePlay.Instance.HighScoreSave(GamePlay.Instance.GameType);

        GameObject _particle = Instantiate(GamePlay.Instance.BlockOutParticle, GamePlay.Instance.ParticleParent);
        Destroy(_particle, 5f);

        yield return new WaitForSeconds(2.65f);
        UIManager.Instance.HidePopup(UIPopup.PausePopUp);

        AudioManager.instance.Play(SoundNames.PopUp);
        switch (GamePlay.Instance.GameType)
        {
            case GameType.Marathon:
                GamePlay.Instance.allTimeBest.text = GameManager.Instance.MerathonHighestScore.ToString();
                GamePlay.Instance.winAmount.text = GameManager.Instance.TotalCoinOfPhase.ToString();
                UIManager.Instance.ShowPopup(UIPopup.LosePopUp);
                CoinManager.Instance.AddCoins(GameManager.Instance.TotalCoinOfPhase);
                break;
            case GameType.TimeRush:
            case GameType.Classic:
                GamePlay.Instance.Head_ForLose.text = "Level " + GamePlay.Instance.Details.Level + " Failed!";
                UIManager.Instance.ShowPopup(UIPopup.LosePopUpForLevel);
                break;
            default:
                break;
        }

        NextPieces.Clear();
        InitializeQueue();
    }

    public void Set(Piece piece)
    {
        for (int i = 0; i < piece.Cells.Length; i++)
        {
            Vector3Int tileposition = piece.Cells[i] + piece.Position;
            this.Tilemap.SetTile(tileposition, piece.Tile);
        }

        StartCoroutine(DelayHandUI(piece));
    }

    IEnumerator DelayHandUI(Piece piece)
    {
        yield return new WaitForSeconds(0.5f);
        // ✅ Only show hand UI once, not every time Set() is called
        if (GameTourManager.Instance.IsGameTuT && !GameTourManager.Instance.IsHandAlreadyShown)
        {
            GameTourManager.Instance.ShowTutorialUI(piece);
        }
    }


    public void Clear(Piece piece)
    {
        if (this.Tilemap == null) return;

        for (int i = 0; i < piece.Cells.Length; i++)
        {
            Vector3Int tileposition = piece.Cells[i] + piece.Position;
            this.Tilemap.SetTile(tileposition, null);
        }
    }

    public void ClearActivePiece()
    {
        Clear(this.ActivePiece);
    }

    int ScoreOfLine(int Lines)
    {
        int Score = 0;

        switch (Lines)
        {
            case 1:
                Score = 10;
                break;
            case 2:
                Score = 25;
                break;
            case 3:
                Score = 40;
                break;
            case 4:
                Score = 60;
                break;
            case 5:
                Score = 100;
                break;
        }

        return Score;
    }

    public bool IsLineFull(int row)
    {
        RectInt bounds = Bounds;

        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);

            if (!Tilemap.HasTile(position))
            {
                return false;    
                  }
        }

        return true;
    }

    public void LineClear(int row)
    {
        RectInt bounds = Bounds;

        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            Tilemap.SetTile(position, null);
        }

        while (row < bounds.yMax)
        {
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row + 1, 0);
                TileBase above = Tilemap.GetTile(position);

                position = new Vector3Int(col, row, 0);
                Tilemap.SetTile(position, above);
            }

            row++;
            Debug.Log("Board is for clearing!!!!");
        }
    }

    Vector3 ToptilePOS()
    {
        RectInt bounds = Bounds;

        for (int row = bounds.yMax - 1; row >= bounds.yMin; row--)
        {
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row, 0);

                if (Tilemap.HasTile(position))
                {
                    Vector3Int centerPos = new Vector3Int((bounds.xMin + bounds.xMax) / 2, row, 0);
                    Vector3 worldPos = Tilemap.CellToWorld(centerPos);
                    worldPos.y += 2.5f;
                    return worldPos;
                }
            }
        }

        return Vector3.zero;
    }

    public bool ClearLines()
    {
        RectInt bounds = Bounds;
        int row = bounds.yMin;
        List<int> clearedRows = new List<int>();

        while (row < bounds.yMax)
        {
            if (IsLineFull(row))
            {
                clearedRows.Add(row);
            }
            row++;
        }

        if (clearedRows.Count <= 0) return false;

        clearedRows.Sort();
        StartCoroutine(AnimateLineClear(clearedRows));
        return true;
    }

    [SerializeField] Material sharedMat;
    private IEnumerator AnimateLineClear(List<int> rows)
    {
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        Texture temp = ActivePiece.Tile.sprite.texture;
        float animDuration = 0.3f;
        RectInt bounds = Bounds;

        foreach (int row in rows)
        {
            int midCol = (bounds.xMin + bounds.xMax) / 2;
            int steps = Mathf.Max(midCol - bounds.xMin, bounds.xMax - midCol);

            for (int offset = 0; offset <= steps; offset++)
            {
                List<int> cols = new List<int>();
                int left = midCol - offset;
                int right = midCol + offset;

                if (left >= bounds.xMin) cols.Add(left);
                if (right < bounds.xMax && right != left) cols.Add(right);

                foreach (int col in cols)
                {
                    Vector3Int pos = new Vector3Int(col, row, 0);
                    TileBase tile = Tilemap.GetTile(pos);
                    if (tile != null)
                    {
                        Vector3 worldPos = Tilemap.CellToWorld(pos) + Tilemap.cellSize / 2;
                        worldPos.z = -0.01f;

                        GameObject particle = Instantiate(TileEffectManager.Instance.ClearLine, worldPos, Quaternion.identity);
                        particle.GetComponent<ParticleSystem>().Play();
                        Destroy(particle, 2f);

                        GameObject fx = GameObject.CreatePrimitive(PrimitiveType.Quad);
                        fx.transform.position = worldPos;
                        fx.transform.localScale = Vector3.one * 0.9f;

                        MeshRenderer renderer = fx.GetComponent<MeshRenderer>();
                        renderer.sharedMaterial = sharedMat;

                        block.SetTexture("_MainTex", temp);
                        renderer.SetPropertyBlock(block);

                        fx.transform.DOScale(0, animDuration).SetEase(Ease.InBack);
                        Destroy(fx, animDuration + 0.1f);

                        Tilemap.SetTile(pos, null);
                    }
                }


                yield return new WaitForSeconds(0.05f);
            }
        }

        yield return new WaitForSeconds(0.2f);

        MoveTilesDown(rows);

        GameManager.Instance.AddClearedLines(rows.Count);
        GameManager.Instance.MultipleScore = ScoreOfLine(rows.Count);

        Vector3 centerTilePosition = ToptilePOS();

        RectTransform togo = null;

        switch (GamePlay.Instance.GameType)
        {
            case GameType.Marathon:
                togo = MerathonScoreBoard;
                break;
            case GameType.TimeRush:
            case GameType.Classic:
                togo = LevelScoreBoard;
                break;
        }

        GameObject _particle = Instantiate(ParticleTOSpawn(), centerTilePosition, Quaternion.identity, GamePlay.Instance.ParticleParent);

        _particle.transform.DOMove(togo.position, 0.4f).SetDelay(1f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            AudioManager.instance.Play(SoundNames.BonusScore);
            GamePlay.Instance.TaskChecker();
            _particle.transform.DOKill();
            Destroy(_particle, 1f);
        });
    }

    GameObject ParticleTOSpawn()
    {
        GameObject PickedParticle = null;

        switch (GameManager.Instance.MultipleScore)
        {
            case 10:
                PickedParticle = GamePlay.Instance.Score_10;
                break;
            case 25:
                PickedParticle = GamePlay.Instance.Score_25;
                break;
            case 40:
                PickedParticle = GamePlay.Instance.Score_40;
                break;
            case 60:
                PickedParticle = GamePlay.Instance.Score_60;
                break;
            case 100:
                PickedParticle = GamePlay.Instance.Score_100;
                break;
        }

        return PickedParticle;
    }

    private void MoveTilesDown(List<int> clearedRows)
    {
        clearedRows.Sort();

        int height = Bounds.yMax;
        int width = Bounds.xMax - Bounds.xMin;

        Dictionary<Vector3Int, TileBase> newTiles = new Dictionary<Vector3Int, TileBase>();

        for (int y = Bounds.yMin; y < height; y++)
        {
            int offset = clearedRows.Count(row => row < y);

            for (int x = Bounds.xMin; x < Bounds.xMax; x++)
            {
                Vector3Int from = new Vector3Int(x, y, 0);
                TileBase tile = Tilemap.GetTile(from);

                if (tile != null && !clearedRows.Contains(y))
                {
                    Vector3Int to = new Vector3Int(x, y - offset, 0);
                    newTiles[to] = tile;
                }
            }
        }

        for (int y = Bounds.yMin; y < height; y++)
        {
            for (int x = Bounds.xMin; x < Bounds.xMax; x++)
            {
                Tilemap.SetTile(new Vector3Int(x, y, 0), null);
            }
        }

        foreach (var pair in newTiles)
        {
            Tilemap.SetTile(pair.Key, pair.Value);

            Vector3 worldFrom = Tilemap.CellToWorld(new Vector3Int(pair.Key.x, pair.Key.y + clearedRows.Count(row => row < pair.Key.y), 0)) + Tilemap.cellSize / 2;
            Vector3 worldTo = Tilemap.CellToWorld(pair.Key) + Tilemap.cellSize / 2;

            GameObject fx = GameObject.CreatePrimitive(PrimitiveType.Quad);
            fx.transform.position = worldFrom;
            fx.transform.localScale = Vector3.one * 0.9f;
            fx.GetComponent<MeshRenderer>().material.color = Color.white;

            fx.transform.DOMove(worldTo, 0.75f).SetEase(Ease.OutQuad).OnComplete(() => Destroy(fx));
        }
    }
}