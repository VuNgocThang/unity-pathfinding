using UnityEngine;

public class Node
{
    public Node parent;
    public Vector2Int position;
    public float gCost;
    public float hCost;

    public float fCost => gCost + hCost;

    public Node(Vector2Int position)
    {
        this.position = position;
    }
}
