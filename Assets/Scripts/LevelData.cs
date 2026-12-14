using UnityEngine;

public enum SlideResult
{
    Stopped,
    Exit,
    Spike
}

[CreateAssetMenu(fileName = "Level", menuName = "Marblip/Level")]
public class LevelData : ScriptableObject
{
    public const char WallSymbol = '#';
    public const char FloorSymbol = '.';
    public const char MarbleSymbol = 'M';
    public const char ExitSymbol = 'E';
    public const char SpikeSymbol = 'S';

    static readonly Vector2Int[] gravity =
    {
        new Vector2Int(0, 1),
        new Vector2Int(-1, 0),
        new Vector2Int(0, -1),
        new Vector2Int(1, 0)
    };

    [SerializeField] string[] rows;
    [SerializeField] int moveLimit = 6;
    [SerializeField] float targetTime = 30f;
    [SerializeField] int shortestSolution = 3;

    public int Size { get { return rows.Length; } }
    public int MoveLimit { get { return moveLimit; } }
    public float TargetTime { get { return targetTime; } }
    public int ShortestSolution { get { return shortestSolution; } }

    public char CellAt(int col, int row)
    {
        if (row < 0 || row >= rows.Length || col < 0 || col >= rows[row].Length)
        {
            return WallSymbol;
        }

        return rows[row][col];
    }

    public Vector2Int FindCell(char symbol)
    {
        for (int row = 0; row < rows.Length; row++)
        {
            for (int col = 0; col < rows[row].Length; col++)
            {
                if (rows[row][col] == symbol)
                {
                    return new Vector2Int(col, row);
                }
            }
        }

        return new Vector2Int(-1, -1);
    }

    public SlideResult Slide(Vector2Int start, int quarter, out Vector2Int end)
    {
        Vector2Int step = gravity[quarter];
        end = start;

        while (CellAt(end.x + step.x, end.y + step.y) != WallSymbol)
        {
            end += step;
            char cell = CellAt(end.x, end.y);

            if (cell == ExitSymbol)
            {
                return SlideResult.Exit;
            }

            if (cell == SpikeSymbol)
            {
                return SlideResult.Spike;
            }
        }

        return SlideResult.Stopped;
    }

    public int StarsFor(int moves)
    {
        if (moves <= shortestSolution)
        {
            return 3;
        }

        return moves <= shortestSolution + 1 ? 2 : 1;
    }
}
