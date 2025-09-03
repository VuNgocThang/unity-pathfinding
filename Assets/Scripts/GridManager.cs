using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    public int width;
    public int height;
    public Cell cellPrefab;
    public Transform nParent;
    public float cellSize = 1f;

    private Cell[,] cells;
    private int[,] grid;
    private AStar aStar;

    private Vector2Int startPosition;
    private Vector2Int goalPosition;
    private Coroutine findPathCoroutine;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Refresh();
        GenerateGrid();
    }

    public void SetUpGrid(int width, int height)
    {
        this.width = width;
        this.height = height;
    }

    private void Refresh()
    {
        if (width == 0 || height == 0)
        {
            width = height = 10;
        }

        LogicUI.Instance.Init();
    }

    public void GenerateGrid()
    {
        foreach (Transform child in nParent)
        {
            Destroy(child.gameObject);
        }

        grid = new int[width, height];
        cells = new Cell[width, height];

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                grid[i, j] = 0;
            }
        }

        startPosition = GetRandomPositionEmpty();
        do
        {
            goalPosition = GetRandomPositionEmpty();
        } while (goalPosition == startPosition);

        grid[startPosition.x, startPosition.y] = 2;
        grid[goalPosition.x, goalPosition.y] = 3;

        // random wall
        int countWall = Mathf.FloorToInt(Random.Range(width, width * height / 5));
        for (int i = 0; i < countWall; i++)
        {
            Vector2Int position = GetRandomPositionEmpty();
            if (grid[position.x, position.y] == 0 && position != startPosition && position != goalPosition)
            {
                grid[position.x, position.y] = 1;
            }
        }

        DisplayVisualGrid();
        aStar = new AStar(this, grid);
        CameraResize();
    }

    Vector2Int GetRandomPositionEmpty()
    {
        int x, y;

        do
        {
            x = Random.Range(0, width);
            y = Random.Range(0, height);
        }
        while (grid[x, y] == 1);

        return new Vector2Int(x, y);
    }

    private void DisplayVisualGrid()
    {
        Vector2 offset = new Vector2((width - 1) / 2f, (height - 1) / 2f);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 spawnPos = new Vector3(x - offset.x, y - offset.y, 0);
                Cell cell = Instantiate(cellPrefab, spawnPos, Quaternion.identity, nParent);
                cell.name = $"Cell {x},{y}";
                cells[x, y] = cell;

                switch (grid[x, y])
                {
                    case 0:
                        cell.Init("", Color.white);
                        break;
                    case 1:
                        cell.Init("", Color.gray);
                        break;
                    case 2:
                        cell.Init("S", Color.green);
                        break;
                    case 3:
                        cell.Init("G", Color.red);
                        break;
                }
            }
        }
    }

    public void StartFindPath()
    {
        if (findPathCoroutine != null) StopCoroutine(findPathCoroutine);
        findPathCoroutine = StartCoroutine(FindPath());
    }

    IEnumerator FindPath()
    {
        var path = aStar.FindPath(startPosition, goalPosition);

        if (path == null)
        {
            Debug.Log("Khong tim thay duong di");
            LogicUI.Instance.popupNoPath.SetActive(true);
            yield break;
        }

        for (var i = 0; i < path.Count; i++)
        {
            var position = path[i];
            if (grid[position.x, position.y] == 0)
            {
                cells[position.x, position.y].Init(i.ToString(), Color.yellow);
            }

            yield return new WaitForSeconds(0.02f);
        }
    }

    public Cell GetCell(Vector2Int pos)
    {
        if (pos.x < 0 || pos.y < 0 || pos.x >= width || pos.y >= height) return null;
        return cells[pos.x, pos.y];
    }

    public List<Vector2Int> GetNeighbours(Vector2Int pos)
    {
        var neighbours = new List<Vector2Int>();

        Vector2Int[] directions =
        {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1)
        };

        foreach (var dir in directions)
        {
            Vector2Int checkPos = pos + dir;
            if (GetCell(checkPos) != null)
                neighbours.Add(checkPos);
        }

        return neighbours;
    }

    void CameraResize()
    {
        float aspectRatio = (float)Camera.main.aspect;
        float gridWidth = width;
        float gridHeight = height;
        float verticalSize = gridHeight / 2f + 1f;
        float horizontalSize = gridWidth / (2f * aspectRatio) + 1f;

        Camera.main.orthographicSize = aspectRatio > 1 ? verticalSize : horizontalSize;
    }
}
