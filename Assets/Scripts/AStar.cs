using System.Collections.Generic;
using UnityEngine;

public class AStar
{
    private GridManager gridManager;
    private int[,] grid;

    public AStar(GridManager gridManager, int[,] grid)
    {
        this.gridManager = gridManager;
        this.grid = grid;
    }
    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int end)
    {
        var openSet = new List<Node>();
        var closedSet = new HashSet<Vector2Int>();

        Node startNode = new Node(start) { gCost = 0, hCost = Heuristic(start, end) };
        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];
            foreach (var node in openSet)
            {
                if (node.fCost < currentNode.fCost ||
                   (Mathf.Approximately(node.fCost, currentNode.fCost) && node.hCost < currentNode.hCost))
                {
                    currentNode = node;
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode.position);

            if (currentNode.position == end)
                return RetracePath(currentNode);

            foreach (var neighbourPos in gridManager.GetNeighbours(currentNode.position))
            {
                if (closedSet.Contains(neighbourPos)) continue;
                if (grid[neighbourPos.x, neighbourPos.y] == 1) continue;

                int newCost = (int)currentNode.gCost + 1;
                Node neighbourNode = openSet.Find(n => n.position == neighbourPos);

                if (neighbourNode == null)
                {
                    neighbourNode = new Node(neighbourPos);
                    neighbourNode.gCost = newCost;
                    neighbourNode.hCost = Heuristic(neighbourPos, end);
                    neighbourNode.parent = currentNode;
                    openSet.Add(neighbourNode);
                }
                else if (newCost < neighbourNode.gCost)
                {
                    neighbourNode.gCost = newCost;
                    neighbourNode.parent = currentNode;
                }
            }
        }

        return null;
    }

    private int Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private List<Vector2Int> RetracePath(Node endNode)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Node currentNode = endNode;

        while (currentNode != null)
        {
            path.Add(currentNode.position);
            currentNode = currentNode.parent;
        }

        path.Reverse();
        return path;
    }
}
