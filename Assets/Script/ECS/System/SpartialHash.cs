using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class SpatialHashGrid
{
    private readonly float cellSize;
    private readonly Dictionary<Vector2, List<int>> cells = new();

    public SpatialHashGrid(float cellSize)
    {
        this.cellSize = cellSize;
    }

    public void Clear()
    {
        cells.Clear();
    }

    public void Build(List<EnemyECS.Enemy> enemies)
    {
        cells.Clear();

        for (int i = 0; i < enemies.Count; i++)
        {
            Vector2Int cell = WorldToCell(enemies[i].Position);

            if (!cells.TryGetValue(cell, out var list))
            {
                list = new List<int>(16);
                cells.Add(cell, list);
            }

            list.Add(i);
        }
    }

    public bool TryGetCell(Vector2 cell, out List<int> indices)
    {
        return cells.TryGetValue(cell, out indices);
    }

    public Vector2Int WorldToCell(Vector2 pos)
    {
        return new Vector2Int(Mathf.FloorToInt(pos.x / cellSize), Mathf.FloorToInt(pos.y / cellSize));
    }
}