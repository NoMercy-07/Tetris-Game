using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class LoadingAnim : MonoBehaviour
{
    public Sprite blockSprite;
    public float blockSize = 0.5f;

    private float blockSpacing => blockSize * 1.25f;

    private TetrisBlockData[] blockData;
    private TetrisBlockData currentBlock;
    private List<GameObject> activeBlocks = new List<GameObject>();

    private void OnEnable()
    {
        blockData = GameManager.Instance.tetrisBlockData_;
        SpawnNewShape();
        InvokeRepeating(nameof(AnimateLoader), 0, 2f);
    }

    private void OnDisable()
    {
        foreach (var block in activeBlocks)
        {
            Destroy(block.gameObject);
        }
        StopAllCoroutines();
        CancelInvoke();
    }

    void SpawnNewShape()
    {
        TetrisBlockData newPiece;
        do
        {
            newPiece = GetRandomBlock();
        }
        while (ReferenceEquals(newPiece, currentBlock));

        currentBlock = newPiece;

        foreach (var cell in newPiece.cells_)
        {
            Vector3 targetPos = GetWorldPosition(cell);
            GameObject block = CreateBlock(targetPos);
            activeBlocks.Add(block);
        }
    }

    public void AnimateLoader()
    {
        StartCoroutine(AnimateShapeTransition());
    }

    IEnumerator AnimateShapeTransition()
    {
        Vector3 centerPosition = transform.position;

        foreach (var block in activeBlocks)
        {
            block.transform.DOMove(centerPosition, 0.5f).SetEase(Ease.InOutQuad);
        }

        yield return new WaitForSeconds(0.5f);

        TetrisBlockData newPiece = GetRandomBlock();
        List<Vector3> targetPositions = new List<Vector3>();

        foreach (var cell in newPiece.cells_)
        {
            targetPositions.Add(GetWorldPosition(cell));
        }

        if (targetPositions.Count != activeBlocks.Count)
        {
            Debug.LogError("Mismatch in block count, adjust logic if needed.");
            yield break;
        }

        for (int i = 0; i < activeBlocks.Count; i++)
        {
            GameObject block = activeBlocks[i];
            Vector3 targetPos = targetPositions[i];

            block.transform.DOMove(targetPos, 0.5f).SetEase(Ease.InOutQuad);
            block.transform.DORotate(new Vector3(0, 0, 360), 0.5f, RotateMode.FastBeyond360);
        }

        yield return new WaitForSeconds(0.5f);

        currentBlock = newPiece;
    }

    GameObject CreateBlock(Vector3 position)
    {
        GameObject block = new GameObject("Block");
        block.transform.position = position;
        block.transform.localScale = Vector3.one * blockSize;

        SpriteRenderer renderer = block.AddComponent<SpriteRenderer>();
        renderer.sprite = blockSprite;
        renderer.sortingOrder = 5;

        block.transform.SetParent(transform);
        return block;
    }

    Vector3 GetWorldPosition(Vector2Int cell)
    {
        return new Vector3(cell.x * blockSpacing, cell.y * blockSpacing, 0);
    }

    TetrisBlockData GetRandomBlock()
    {
        int index = Random.Range(0, blockData.Length);
        return blockData[index];
    }
}
