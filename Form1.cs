namespace AStarPathfindingApp;

public partial class Form1 : Form
{
    private const int Rows = 17;
    private const int Cols = 25;
    private const int CellSize = 30;

    private readonly Node[,] grid = new Node[Rows, Cols];
    private Node? startNode;
    private Node? goalNode;

    public Form1()
    {
        InitializeComponent();
        InitializeGrid();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        pnlGrid.Width = Cols * CellSize + 1;
        pnlGrid.Height = Rows * CellSize + 1;
    }

    private void InitializeGrid()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                grid[row, col] = new Node(row, col);
            }
        }
    }

    private void pnlGrid_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;

        using SolidBrush brush = new(Color.White);
        using Pen gridPen = new(Color.FromArgb(189, 189, 189));

        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                Node node = grid[row, col];
                brush.Color = GetNodeColor(node);

                Rectangle rect = new(col * CellSize, row * CellSize, CellSize, CellSize);
                g.FillRectangle(brush, rect);
                g.DrawRectangle(gridPen, rect);
            }
        }
    }

    private void pnlGrid_MouseDown(object sender, MouseEventArgs e)
    {
        int col = e.X / CellSize;
        int row = e.Y / CellSize;

        if (row < 0 || row >= Rows || col < 0 || col >= Cols)
        {
            return;
        }

        ClearSearchVisuals();
        Node selectedNode = grid[row, col];

        switch (e.Button)
        {
            case MouseButtons.Left:
                ToggleWall(selectedNode);
                SetStatus("Duvar durumu guncellendi.");
                break;
            case MouseButtons.Right:
                SetGoalNode(selectedNode);
                break;
            case MouseButtons.Middle:
                SetStartNode(selectedNode);
                break;
        }

        pnlGrid.Invalidate();
    }

    private void ToggleWall(Node node)
    {
        if (node.IsStart)
        {
            startNode = null;
            node.IsStart = false;
        }

        if (node.IsGoal)
        {
            goalNode = null;
            node.IsGoal = false;
        }

        node.IsWall = !node.IsWall;
    }

    private void SetStartNode(Node node)
    {
        if (node == goalNode)
        {
            goalNode = null;
            node.IsGoal = false;
        }

        if (startNode == node)
        {
            node.IsStart = false;
            startNode = null;
            SetStatus("Baslangic noktasi kaldirildi.");
            return;
        }

        if (startNode is not null)
        {
            startNode.IsStart = false;
        }

        node.IsWall = false;
        node.IsStart = true;
        startNode = node;
        SetStatus("Baslangic noktasi ayarlandi.");
    }

    private void SetGoalNode(Node node)
    {
        if (node == startNode)
        {
            startNode = null;
            node.IsStart = false;
        }

        if (goalNode == node)
        {
            node.IsGoal = false;
            goalNode = null;
            SetStatus("Hedef noktasi kaldirildi.");
            return;
        }

        if (goalNode is not null)
        {
            goalNode.IsGoal = false;
        }

        node.IsWall = false;
        node.IsGoal = true;
        goalNode = node;
        SetStatus("Hedef noktasi ayarlandi.");
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        if (startNode is null || goalNode is null)
        {
            MessageBox.Show(
                "Lutfen algoritmayi calistirmadan once bir baslangic ve bir hedef noktasi secin.",
                "Eksik Secim",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            SetStatus("Algoritma baslatilamadi. Baslangic veya hedef eksik.");
            return;
        }

        bool pathFound = RunAStar();
        pnlGrid.Invalidate();

        if (pathFound)
        {
            int pathLength = GetPathLength();
            SetStatus($"En kisa yol bulundu. Yol uzunlugu: {pathLength} adim.");
        }
        else
        {
            MessageBox.Show(
                "Baslangic ile hedef arasinda ulasilabilir bir yol bulunamadi.",
                "Yol Bulunamadi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            SetStatus("Yol bulunamadi.");
        }
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                Node node = grid[row, col];
                node.IsWall = false;
                node.IsStart = false;
                node.IsGoal = false;
                node.ResetPathState();
            }
        }

        startNode = null;
        goalNode = null;
        SetStatus("Grid temizlendi.");
        pnlGrid.Invalidate();
    }

    private bool RunAStar()
    {
        ClearSearchVisuals();

        List<Node> openList = new() { startNode! };
        HashSet<Node> closedList = [];

        startNode!.GCost = 0;
        startNode.HCost = GetDistance(startNode, goalNode!);
        startNode.IsOpen = true;

        while (openList.Count > 0)
        {
            Node currentNode = GetLowestCostNode(openList);
            openList.Remove(currentNode);
            currentNode.IsOpen = false;
            closedList.Add(currentNode);

            if (currentNode != startNode && currentNode != goalNode)
            {
                currentNode.IsClosed = true;
            }

            if (currentNode == goalNode)
            {
                TracePath();
                return true;
            }

            foreach (Node neighbor in GetNeighbors(currentNode))
            {
                if (neighbor.IsWall || closedList.Contains(neighbor))
                {
                    continue;
                }

                int tentativeGCost = currentNode.GCost + 1;
                if (tentativeGCost < neighbor.GCost)
                {
                    neighbor.Parent = currentNode;
                    neighbor.GCost = tentativeGCost;
                    neighbor.HCost = GetDistance(neighbor, goalNode!);

                    if (!openList.Contains(neighbor))
                    {
                        openList.Add(neighbor);
                        if (neighbor != goalNode)
                        {
                            neighbor.IsOpen = true;
                        }
                    }
                }
            }
        }

        return false;
    }

    private Node GetLowestCostNode(List<Node> openList)
    {
        Node bestNode = openList[0];

        for (int index = 1; index < openList.Count; index++)
        {
            Node candidate = openList[index];
            if (candidate.FCost < bestNode.FCost ||
                (candidate.FCost == bestNode.FCost && candidate.HCost < bestNode.HCost))
            {
                bestNode = candidate;
            }
        }

        return bestNode;
    }

    private IEnumerable<Node> GetNeighbors(Node node)
    {
        int[,] directions =
        {
            { -1, 0 },
            { 1, 0 },
            { 0, -1 },
            { 0, 1 }
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int newRow = node.Row + directions[i, 0];
            int newCol = node.Col + directions[i, 1];

            if (newRow >= 0 && newRow < Rows && newCol >= 0 && newCol < Cols)
            {
                yield return grid[newRow, newCol];
            }
        }
    }

    private int GetDistance(Node first, Node second)
    {
        return Math.Abs(first.Row - second.Row) + Math.Abs(first.Col - second.Col);
    }

    private void TracePath()
    {
        Node? currentNode = goalNode?.Parent;

        while (currentNode is not null && currentNode != startNode)
        {
            currentNode.IsPath = true;
            currentNode = currentNode.Parent;
        }
    }

    private int GetPathLength()
    {
        int count = 0;

        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                if (grid[row, col].IsPath)
                {
                    count++;
                }
            }
        }

        return count + 1;
    }

    private void ClearSearchVisuals()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Cols; col++)
            {
                grid[row, col].ResetPathState();
            }
        }
    }

    private Color GetNodeColor(Node node)
    {
        if (node.IsStart)
        {
            return Color.FromArgb(67, 160, 71);
        }

        if (node.IsGoal)
        {
            return Color.FromArgb(229, 57, 53);
        }

        if (node.IsWall)
        {
            return Color.FromArgb(66, 66, 66);
        }

        if (node.IsPath)
        {
            return Color.FromArgb(255, 235, 59);
        }

        if (node.IsClosed)
        {
            return Color.FromArgb(144, 202, 249);
        }

        if (node.IsOpen)
        {
            return Color.FromArgb(129, 199, 132);
        }

        return Color.White;
    }

    private void SetStatus(string message)
    {
        lblStatus.Text = message;
    }
}
