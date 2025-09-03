using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LogicUI : MonoBehaviour
{
    public static LogicUI Instance;
    public Button btnRegenerate, btnFind, btnRetry;
    public GameObject popupNoPath;
    public TMP_InputField inputFieldWidth, inputFieldHeight;

    private void Awake()
    {
        Instance = this;
        btnRegenerate.onClick.AddListener(() =>
        {
            GridManager.Instance.SetUpGrid(int.Parse(inputFieldWidth.text), int.Parse(inputFieldHeight.text));
            GridManager.Instance.GenerateGrid();
        });
        btnFind.onClick.AddListener(() => GridManager.Instance.StartFindPath());
        btnRetry.onClick.AddListener(Retry);
    }

    public void Init()
    {
        inputFieldWidth.text = GridManager.Instance.width.ToString();
        inputFieldHeight.text = GridManager.Instance.height.ToString();
    }

    private void Retry()
    {
        popupNoPath.SetActive(false);
        GridManager.Instance.SetUpGrid(int.Parse(inputFieldWidth.text), int.Parse(inputFieldHeight.text));
        GridManager.Instance.GenerateGrid();
    }
}
