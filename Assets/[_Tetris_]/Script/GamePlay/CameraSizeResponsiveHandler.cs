using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSizeResponsiveHandler : MonoBehaviour
{
    [SerializeField] Camera _camera;
    [SerializeField] SpriteRenderer SpriteRenderer;
    [SerializeField] bool UpdateInEditorMode;

    void Awake()
    {
        MakeCameraSizeResponsive();
    }

    private void OnDrawGizmos()
    {
        if (UpdateInEditorMode) MakeCameraSizeResponsive();
    }

    void MakeCameraSizeResponsive()
    {
        float screenRatio = _camera.aspect;
        float targetRatio = SpriteRenderer.size.x / SpriteRenderer.size.y;

        if (screenRatio >= targetRatio)
        {
            _camera.orthographicSize = SpriteRenderer.size.y / 2;
        }
        else
        {
            _camera.orthographicSize = SpriteRenderer.size.x / screenRatio / 2;
        }
    }
}
