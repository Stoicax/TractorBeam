
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Unity.Mathematics;

public class ScrapGrid : MonoBehaviour
{
    [ReadOnly,ShowInInspector]Dictionary<Vector2Int, ScrapCell> grid = new();

    [SerializeField] private int rows = 5;
    [SerializeField] private int columns = 5;
    [SerializeField] private float cellSize = 1f;

    [SerializeField] private int centralCellCapacity = 100;
    [SerializeField] private int capacityReductionPerRing = 30;
    private void Awake()
    {
        GenerateAndUpdateGrid();
    }

    public void GenerateAndUpdateGrid()
    {
        ValidateDimensions();

        for (int x = -(columns/2); x <= columns / 2; x++)
        {
            for (int z = -(rows/2); z <= rows / 2; z++)
            {
                Vector2Int position = new Vector2Int(x, z);
                int capacity = CalculateCellCapacity(position);

                ScrapCell cellToDictionary = new(position,capacity);


                if (!grid.TryAdd(position,cellToDictionary))
                {
                    Debug.Log($"Grid contain {position} or {cellToDictionary}");
                }
              
                   


            }
        }
    
    
    }

    private void OnValidate()
    {
        ValidateDimensions();
    }



    public ScrapCell GetCell(Vector2Int position)
    {
       
        if(grid.TryGetValue(position, out ScrapCell cell)){
            return cell;
        }
        return null;
    }

    public Vector3 GridToWorld(Vector2Int position)
    {
        Vector3 cellPos = new Vector3( (position.x * cellSize), 0, (position.y * cellSize));

        

        return transform.TransformPoint(cellPos); 
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        Vector3 local = transform.InverseTransformPoint(worldPosition);
       

        return new Vector2Int(Mathf.RoundToInt( local.x / cellSize), Mathf.RoundToInt(local.z / cellSize));
    }

    private void ValidateDimensions()
    {
        columns = Mathf.Max(1, columns);
        rows = Mathf.Max(1, rows);

        cellSize = Mathf.Max(1, cellSize);

        if (columns % 2 == 0)
            columns++;

        if (rows % 2 == 0)
            rows++;

    }

    private int GetCellRing(Vector2Int position)
    {
        return Mathf.Max(Mathf.Abs(position.x), Mathf.Abs(position.y));
    }

    private int CalculateCellCapacity(Vector2Int position)
    {
        if(centralCellCapacity <=0 || capacityReductionPerRing < 0)
        {
            return 1;
        }

        return Mathf.Max(1, centralCellCapacity - ((GetCellRing(position) * capacityReductionPerRing)));

    }

    private void OnDrawGizmos()
    {
        for (int x = -(columns / 2); x <= columns/2; x++)
        {
            for (int z = -(rows / 2); z <= rows/2; z++)
            {
                Vector2Int position = new Vector2Int(x, z);


                var world = GridToWorld(position);

                Gizmos.DrawWireCube(world, new Vector3(cellSize,0,cellSize));

            }
        }

    }
}
