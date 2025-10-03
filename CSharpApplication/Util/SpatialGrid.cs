using CSharpApplication;

internal class SpatialGrid
{
    private readonly float cellSize;
    private readonly Dictionary<(int x, int y), List<Actor>> cells = new();

    public SpatialGrid(float _cellSize)
    {
        this.cellSize = _cellSize;
    }

    private (int x, int y) GetCell(Vector2 _position)
    {
        float cellX = _position.x / cellSize;
        float cellY = _position.y / cellSize;

        return ((int)cellX, (int)cellY);
    }

    public void Clear()
    {
        cells.Clear();
    }

    public void Add(Actor _actor)
    {
        // adds a cell if no cell exists at target
        var cell = GetCell(_actor.GetTransform().position);
        if (!cells.ContainsKey(cell))
        {
            cells[cell] = new List<Actor>();
        }

        cells[cell].Add(_actor);
    }

    public List<Actor> GetNearby(Actor _actor)
    {
        List<Actor> result = new List<Actor>();
        var (cellX, cellY) = GetCell(_actor.GetTransform().position);

        // check each directional cell neighbour
        for (int x = cellX - 1; x <= cellX + 1; x++)
        {
            for (int y = cellY - 1; y <= cellY + 1; y++)
            {
                // if it finds a cell next to it, it adds the values to our result list
                if (cells.TryGetValue((x, y), out var list))
                {
                    result.AddRange(list);
                }
            }
        }

        return result;
    }
}
