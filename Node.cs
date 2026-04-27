namespace AStarPathfindingApp;

public class Node
{
    public int Row { get; }
    public int Col { get; }
    public bool IsWall { get; set; }
    public bool IsStart { get; set; }
    public bool IsGoal { get; set; }
    public bool IsPath { get; set; }
    public bool IsOpen { get; set; }
    public bool IsClosed { get; set; }
    public int GCost { get; set; } = int.MaxValue;
    public int HCost { get; set; }
    public int FCost => GCost == int.MaxValue ? int.MaxValue : GCost + HCost;
    public Node? Parent { get; set; }

    public Node(int row, int col)
    {
        Row = row;
        Col = col;
    }

    public void ResetPathState()
    {
        IsPath = false;
        IsOpen = false;
        IsClosed = false;
        GCost = int.MaxValue;
        HCost = 0;
        Parent = null;
    }
}
