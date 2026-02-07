using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.Tilemaps;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI BTN_Text;
    [SerializeField] private Image Lock;
    [SerializeField] private Button Button;

    private LevelDetails details;

    public LevelDetails LevelData => details;

    public void Initialize(LevelDetails levelDetails)
    {
        details = levelDetails;

        BTN_Text.text = details.Level.ToString();
        Lock.gameObject.SetActive(details.IsLocked);
        Button.interactable = !details.IsLocked;

        // Use local variable in lambda
        LevelDetails localDetails = details;
        Button.onClick.AddListener(() => GameManager.Instance.LoadLevel(localDetails));
    }
}
