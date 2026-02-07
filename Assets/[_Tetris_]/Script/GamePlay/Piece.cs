using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.XR;

public class Piece : MonoBehaviour
{
    public Board Board { get; private set; }
    public TetrisBlockData BlockData { get; private set; }
    public Vector3Int Position { get; private set; }
    public Vector3Int[] Cells { get; private set; }
    public Tile Tile { get; private set; }
    public int RotationIndex { get; private set; }
    public float stepDelay;
    public float lockDelay { get; private set; }

    private float stepTime;
    private float lockTime;

    public void Initialize(Board board_, Vector3Int position_, TetrisBlockData blockData_, Tile tile_)
    {
        IsHelpingDown = false;
        this.stepDelay = GameManager.Instance.StepDelay;
        this.lockDelay = GameManager.Instance.LockDelay;

        this.Board = board_;
        this.BlockData = blockData_;
        this.Position = position_;
        this.Tile = tile_;
        this.RotationIndex = 0;
        this.stepTime = Time.time + stepDelay;
        this.lockTime = 0;

        if (this.Cells == null)
        {
            this.Cells = new Vector3Int[blockData_.cells_.Length];
        }

        for (int i = 0; i < blockData_.cells_.Length; i++)
        {
            this.Cells[i] = (Vector3Int)blockData_.cells_[i];
        }

        leftRightSensitivity = GameManager.Instance.leftRightSensitivity;

        isLockAnimationRunning = false;
    }

    public static Vector2 startTouchPosition;
    private Vector2 currentPosition;
    private Vector2 endTouchPosition;
    private bool moving = false;
    private bool movingDown = false;

    private float softDropTimer = 0f;
    public float softDropInterval = 0.07f;

    public float leftRightSensitivity = 120f;
    public float hardDropDistance = 180f;
    public float hardDropSpeed = 1500f;
    public float softDropDistance = 30f;

    private float tapRange = 120f;
    public static bool leftCounterclockwise = false;

    private float startTouchTime;
    private float endTouchTime;

    private void TouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                startTouchPosition = touch.position;
                startTouchTime = Time.time;
                moving = false;
                movingDown = false;
                softDropTimer = Time.time;
            }

            if (touch.phase == TouchPhase.Moved || moving)
            {
                currentPosition = touch.position;
                Vector2 distance = currentPosition - startTouchPosition;

                // Save current step
                TuTMovementSteps previousStep = GameTourManager.Instance.CurrentStep;

                bool isTuT = GameTourManager.Instance.IsGameTuT;
                var step = GameTourManager.Instance.CurrentStep;

                // === Left ===
                if (distance.x < -leftRightSensitivity && Mathf.Abs(distance.y) < Mathf.Abs(distance.x))
                {
                    if (!isTuT || step == TuTMovementSteps.LeftRight || step == TuTMovementSteps.Rotate || step == TuTMovementSteps.Hardrop)
                    {
                        Move(Vector2Int.left);
                        PermissionManager.instance.Vibrate();
                        startTouchPosition.x = currentPosition.x;
                        moving = true;
                         
                        if (isTuT && step == TuTMovementSteps.LeftRight)
                            GameTourManager.Instance.CurrentStep = TuTMovementSteps.Rotate;
                    }
                }

                // === Right ===
                else if (distance.x > leftRightSensitivity && Mathf.Abs(distance.y) < Mathf.Abs(distance.x))
                {
                    if (!isTuT || step == TuTMovementSteps.LeftRight || step == TuTMovementSteps.Rotate || step == TuTMovementSteps.Hardrop)
                    {
                        Move(Vector2Int.right);
                        PermissionManager.instance.Vibrate();
                        startTouchPosition.x = currentPosition.x;
                        moving = true;

                        if (isTuT && step == TuTMovementSteps.LeftRight)
                            GameTourManager.Instance.CurrentStep = TuTMovementSteps.Rotate;
                    }
                }

                // === Soft Drop (During Drag) ===
                if (distance.y < -softDropDistance && Mathf.Abs(distance.y) > Mathf.Abs(distance.x))
                {
                    if (Time.time - softDropTimer >= softDropInterval)
                    {
                        if (!isTuT || step == TuTMovementSteps.Hardrop)
                        {
                            bool IsPlaced = Move(Vector2Int.down);

                            if (!IsPlaced)
                            {
                                if (GameTourManager.Instance.IsGameTuT && GameTourManager.Instance.CurrentStep == TuTMovementSteps.Hardrop)
                                {
                                    GameTourManager.Instance.CurrentStep = TuTMovementSteps.Done;
                                    GameTourManager.Instance.IsGameTuT = false;
                                    Step();
                                    GameTourManager.Instance.GameTutBeingOff();
                                }
                            }

                            softDropTimer = Time.time;
                            movingDown = true;
                            moving = true;
                        }
                    }
                }

                if (isTuT && GameTourManager.Instance.CurrentStep != previousStep)
                    GameTourManager.Instance.IsHandAlreadyShown = false;
            }

            if (touch.phase == TouchPhase.Ended)
            {
                if (GameTourManager.Instance.IsGameTuT)
                {
                    bool IsPlaced = BoundryCheck(Vector2Int.down);

                    if (!IsPlaced)
                    {
                        if (GameTourManager.Instance.CurrentStep == TuTMovementSteps.Hardrop)
                        {
                            GameTourManager.Instance.CurrentStep = TuTMovementSteps.Done;
                            GameTourManager.Instance.IsGameTuT = false;
                            Step();
                            GameTourManager.Instance.GameTutBeingOff();
                        }
                    }
                }

                endTouchPosition = touch.position;
                endTouchTime = Time.time;

                Vector2 distance = endTouchPosition - startTouchPosition;
                float swipeDuration = endTouchTime - startTouchTime;
                float swipeSpeedY = Mathf.Abs(distance.y / swipeDuration);

                TuTMovementSteps previousStep = GameTourManager.Instance.CurrentStep;

                bool isTuT = GameTourManager.Instance.IsGameTuT;
                var step = GameTourManager.Instance.CurrentStep;

                // === Tap to Rotate ===
                if (Mathf.Abs(distance.x) < tapRange && Mathf.Abs(distance.y) < tapRange && endTouchPosition.y < Screen.height * 0.86f && !moving)
                {
                    if (!isTuT || step == TuTMovementSteps.Rotate || step == TuTMovementSteps.Hardrop)
                    {
                        if (leftCounterclockwise && endTouchPosition.x < Screen.width / 2)
                            Rotate(-1);
                        else
                            Rotate(1);

                        PermissionManager.instance.Vibrate();

                        if (isTuT && step == TuTMovementSteps.Rotate)
                            GameTourManager.Instance.CurrentStep = TuTMovementSteps.Hardrop;
                    }
                }

                // === Hard Drop ===
                else if (distance.y < -hardDropDistance &&
                         Mathf.Abs(distance.y) > Mathf.Abs(distance.x) &&
                         swipeSpeedY > hardDropSpeed)
                {
                    if (!isTuT || step == TuTMovementSteps.Hardrop)
                    {
                        HardDrop();
                        PermissionManager.instance.Vibrate();

                        if (GameTourManager.Instance.IsGameTuT && GameTourManager.Instance.CurrentStep == TuTMovementSteps.Hardrop)
                        {
                            GameTourManager.Instance.CurrentStep = TuTMovementSteps.Done;
                            GameTourManager.Instance.IsGameTuT = false;
                            GameTourManager.Instance.GameTutBeingOff();
                        }
                    }
                }

                if (isTuT && GameTourManager.Instance.CurrentStep != previousStep)
                    GameTourManager.Instance.IsHandAlreadyShown = false;

                moving = false;
                movingDown = false;
            }
        }
    }



    //private void TouchInput()
    //{
    //    if (Input.touchCount > 0)
    //    {
    //        Touch touch = Input.GetTouch(0);

    //        if (touch.phase == TouchPhase.Began)
    //        {
    //            startTouchPosition = touch.position;
    //            startTouchTime = Time.time;
    //            moving = false;
    //            movingDown = false;
    //            softDropTimer = Time.time;
    //        }

    //        if (touch.phase == TouchPhase.Moved || moving)
    //        {
    //            currentPosition = touch.position;
    //            Vector2 distance = currentPosition - startTouchPosition;

    //            // === Left Movement ===
    //            if (distance.x < -leftRightSensitivity && Mathf.Abs(distance.y) < Mathf.Abs(distance.x))
    //            {
    //                Move(Vector2Int.left);
    //                PermissionManager.instance.Vibrate();
    //                startTouchPosition.x = currentPosition.x;
    //                moving = true;
    //            }

    //            // === Right Movement ===
    //            else if (distance.x > leftRightSensitivity && Mathf.Abs(distance.y) < Mathf.Abs(distance.x))
    //            {
    //                Move(Vector2Int.right);
    //                PermissionManager.instance.Vibrate();
    //                startTouchPosition.x = currentPosition.x;
    //                moving = true;
    //            }

    //            // === Soft Drop (During Drag) ===
    //            if (distance.y < -30f && Mathf.Abs(distance.y) > Mathf.Abs(distance.x))
    //            {
    //                if (Time.time - softDropTimer >= softDropInterval)
    //                {
    //                    Move(Vector2Int.down);
    //                    softDropTimer = Time.time;
    //                    movingDown = true;
    //                    moving = true;
    //                }
    //            }
    //        }

    //        if (touch.phase == TouchPhase.Ended)
    //        {
    //            endTouchPosition = touch.position;
    //            endTouchTime = Time.time;

    //            Vector2 distance = endTouchPosition - startTouchPosition;
    //            float swipeDuration = endTouchTime - startTouchTime;
    //            float swipeSpeedY = Mathf.Abs(distance.y / swipeDuration);

    //            // === Tap to Rotate ===
    //            if (Mathf.Abs(distance.x) < tapRange && Mathf.Abs(distance.y) < tapRange && endTouchPosition.y < Screen.height * 0.86f && !moving)
    //            {
    //                if (leftCounterclockwise && endTouchPosition.x < Screen.width / 2)
    //                {
    //                    Rotate(-1);
    //                }
    //                else
    //                {
    //                    Rotate(1);
    //                }

    //                PermissionManager.instance.Vibrate();
    //            }

    //            // === Hard Drop (Only if fast and long) ===
    //            else if (
    //                distance.y < -hardDropDistance &&
    //                Mathf.Abs(distance.y) > Mathf.Abs(distance.x) &&
    //                swipeSpeedY > hardDropSpeed
    //            )
    //            {
    //                HardDrop();
    //                PermissionManager.instance.Vibrate();
    //            }

    //            // Reset on release
    //            moving = false;
    //            movingDown = false;
    //        }
    //    }
    //}

    public bool IsHelpingDown = false;
    private void Update()
    {
        Debug.Log(":: This is status from Update::" + " GamePause = " + GameManager.Instance.IsGamePause + " LockAnimation = " + isLockAnimationRunning + " GameOver = " + GameManager.Instance.IsGameOver);

        if ((!GameManager.Instance.IsGameOver && !isLockAnimationRunning) && !GameManager.Instance.IsGamePause)
        {
            Debug.Log(":: This is status from Update::" + " GamePause = " + GameManager.Instance.IsGamePause + " LockAnimation = " + isLockAnimationRunning + " GameOver = " + GameManager.Instance.IsGameOver);
            this.Board.Clear(this);
            lockTime += Time.deltaTime;
            TouchInput();

            if (Time.time >= stepTime && (!GameTourManager.Instance.IsGameTuT))
            {
                Step();
            }


            if (GameTourManager.Instance.IsGameTuT)
            {
                if (!IsHelpingDown)
                {
                    IsHelpingDown = true;
                    MoveTuTDown(Vector2Int.down);
                }

                TuTMovementSteps previousStep = GameTourManager.Instance.CurrentStep;

                switch (GameTourManager.Instance.CurrentStep)
                {
                    case TuTMovementSteps.LeftRight: 
                        if (Input.GetKeyDown(KeyCode.LeftArrow)) Move(Vector2Int.left);
                        if (Input.GetKeyDown(KeyCode.RightArrow)) Move(Vector2Int.right);
                        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
                            GameTourManager.Instance.CurrentStep = TuTMovementSteps.Rotate;
                        break;

                    case TuTMovementSteps.Rotate:
                        if (Input.GetKeyDown(KeyCode.LeftArrow)) Move(Vector2Int.left);
                        if (Input.GetKeyDown(KeyCode.RightArrow)) Move(Vector2Int.right);
                        if (Input.GetKeyDown(KeyCode.A)) Rotate(-1);
                        if (Input.GetKeyDown(KeyCode.D)) Rotate(1);
                        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
                            GameTourManager.Instance.CurrentStep = TuTMovementSteps.Hardrop;
                        break;
                          
                    case TuTMovementSteps.Hardrop:
                        if (Input.GetKeyDown(KeyCode.LeftArrow)) Move(Vector2Int.left);
                        if (Input.GetKeyDown(KeyCode.RightArrow)) Move(Vector2Int.right);
                        if (Input.GetKeyDown(KeyCode.A)) Rotate(-1);
                        if (Input.GetKeyDown(KeyCode.D)) Rotate(1);
                        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.DownArrow))
                        {
                            HardDrop();
                            GameTourManager.Instance.CurrentStep = TuTMovementSteps.Done;
                        }
                        break;

                    case TuTMovementSteps.Done:
                        GameTourManager.Instance.IsGameTuT = false;
                        GameTourManager.Instance.GameTutBeingOff();
                        break;
                }

                // ✅ Reset UI flag once per step change
                if (GameTourManager.Instance.CurrentStep != previousStep)
                {
                    GameTourManager.Instance.IsHandAlreadyShown = false;
                }

                return;
            }

            // === Normal gameplay input ===
            if (Input.GetKeyDown(KeyCode.A)) Rotate(-1);
            if (Input.GetKeyDown(KeyCode.D)) Rotate(1);
            if (Input.GetKeyDown(KeyCode.LeftArrow)) Move(Vector2Int.left);
            if (Input.GetKeyDown(KeyCode.RightArrow)) Move(Vector2Int.right);
            if (Input.GetKeyDown(KeyCode.DownArrow)) Move(Vector2Int.down);
            if (Input.GetKeyDown(KeyCode.Space)) HardDrop();
        }
    }



    void DelayThing()
    {
        GameTourManager.Instance.IsHandAlreadyShown = false;
        GameTourManager.Instance.HandUI.SetActive(false);
    }

    private void Step()
    {
        this.stepTime = Time.time + this.stepDelay;

        Move(Vector2Int.down);

        if (this.lockTime >= this.lockDelay)
        {
            Lock();
        }
    }
    public bool isLockAnimationRunning;
    private async void Lock()
    {
        isLockAnimationRunning = true;

        // ✅ Wait until unpaused before proceeding
        while (GameManager.Instance.IsGamePause)
        {
            await Task.Delay(100);
        }

        // ✅ Now safely lock block
        this.Board.Set(this);
        this.Board.IsUseOneTime = false;

        foreach (Vector3Int cell in this.Cells)
        {
            Vector3Int tilePos = this.Position + cell;
            Vector3 worldPos = this.Board.Tilemap.CellToWorld(tilePos) + this.Board.Tilemap.cellSize / 2;

            GameObject fx = Instantiate(TileEffectManager.Instance.LockEffects[this.BlockData.tileIndex], worldPos, Quaternion.identity * Quaternion.Euler(-90, 0, 0));
            Destroy(fx, 1.5f);
        }

        if (GamePlay.Instance.GameType == GameType.Classic)
            GamePlay.Instance.MovesChecker(); 

        // ✅ Wait until unpaused before clearing lines
        while (GameManager.Instance.IsGamePause)
        {
            await Task.Delay(100);
        }

        bool linesCleared = this.Board.ClearLines();

        if (linesCleared)
            await Task.Delay(500);

        // ✅ Again check pause before spawn (to prevent skip)
        while (GameManager.Instance.IsGamePause)
        {
            await Task.Delay(100);
        }

        this.Board.SpawnPiece();

        isLockAnimationRunning = false;
    }




    private void HardDrop()
    {

        while (Move(Vector2Int.down))
        {
            continue;
        }
        Lock();
    }

    private void Rotate(int direction)
    {
        int OriginalRotaion = this.RotationIndex;
        this.RotationIndex += Wrap(this.RotationIndex + direction, 0, 4);

        ApplyRotaion(direction);

        if (!TestWallkicks(this.RotationIndex, direction))
        {
            this.RotationIndex = OriginalRotaion;
            ApplyRotaion(-direction);
        }
    }

    int x, y;
    private void ApplyRotaion(int direction)
    {
        for (int i = 0; i < this.Cells.Length; i++)
        {
            Vector3 cell = this.Cells[i];

            switch (this.Board.selectedType)
            {
                case TetrisType.Tetromino:
                    switch (this.BlockData.TetrominoBlock)
                    {

                        case TetrominoBlocks.I:
                        case TetrominoBlocks.O:
                            cell.x -= 0.5f;
                            cell.y -= 0.5f;
                            x = Mathf.CeilToInt((cell.x * Data.RotationMatrix[0] * direction) + (cell.y * Data.RotationMatrix[1] * direction));
                            y = Mathf.CeilToInt((cell.x * Data.RotationMatrix[2] * direction) + (cell.y * Data.RotationMatrix[3] * direction));
                            break;


                        default:
                            x = Mathf.RoundToInt((cell.x * Data.RotationMatrix[0] * direction) + (cell.y * Data.RotationMatrix[1] * direction));
                            y = Mathf.RoundToInt((cell.x * Data.RotationMatrix[2] * direction) + (cell.y * Data.RotationMatrix[3] * direction));
                            break;
                    }
                    break;

                case TetrisType.Pentomino:
                    x = Mathf.RoundToInt((cell.x * Data.RotationMatrix[0] * direction) + (cell.y * Data.RotationMatrix[1] * direction));
                    y = Mathf.RoundToInt((cell.x * Data.RotationMatrix[2] * direction) + (cell.y * Data.RotationMatrix[3] * direction));
                    break;

                case TetrisType.Hexomino:
                    x = Mathf.RoundToInt((cell.x * Data.RotationMatrix[0] * direction) + (cell.y * Data.RotationMatrix[1] * direction));
                    y = Mathf.RoundToInt((cell.x * Data.RotationMatrix[2] * direction) + (cell.y * Data.RotationMatrix[3] * direction));
                    break;
            }

            this.Cells[i] = new Vector3Int(x, y, 0);
        }
    }

    private bool TestWallkicks(int rotationindex, int rotationdirection)
    {
        int wallkickIndex = GetWallkickIndex(rotationindex, rotationdirection);

        for (int i = 0; i < this.BlockData.wallkicks_.GetLength(1); i++)
        {
            Vector2Int translation = this.BlockData.wallkicks_[wallkickIndex, i];

            if (Move(translation))
            {
                return true;
            }
        }
        return false;
    }

    private int GetWallkickIndex(int rotationindex, int rotationdirection)
    {
        int wallkickIndex = rotationindex * 2;

        if (rotationdirection < 0)
        {
            wallkickIndex--;
        }

        return Wrap(wallkickIndex, 0, this.BlockData.wallkicks_.GetLength(0));
    }

    private int Wrap(int input, int min, int max)
    {
        if (input < min)
        {
            return max - (min - input) % (max - min);
        }
        else
        {
            return min + (input - min) % (max - min);
        }
    }

    private bool Move(Vector2Int tranlate)
    {
        Vector3Int newPosition = this.Position;
        newPosition.x += tranlate.x;
        newPosition.y += tranlate.y;

        bool Valid = this.Board.IsValidPosition(this, newPosition);

        if (Valid)
        {
            this.Position = newPosition;
            this.lockTime = 0;
        }

        return Valid;
    }

    private bool BoundryCheck(Vector2Int tranlate)
    {
        Vector3Int newPosition = this.Position;
        newPosition.x += tranlate.x;
        newPosition.y += tranlate.y;

        bool Valid = this.Board.IsValidPosition(this, newPosition);

        return Valid;
    }

    private bool MoveTuTDown(Vector2Int tranlate)
    {
        Vector3Int newPosition = this.Position;
        newPosition.x += (6 * tranlate.x);
        newPosition.y += (6 * tranlate.y);

        bool Valid = this.Board.IsValidPosition(this, newPosition);

        if (Valid)
        {
            this.Position = newPosition;
            this.lockTime = 0;
        }

        return Valid;
    }
}
