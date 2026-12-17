using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LaserManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private GridManager gridManager;
    [SerializeField] private int maxSteps = 100;

    [Header("Laser Shooter")]
    [SerializeField] private Transform laserShooter;
    [SerializeField] private Vector2Int initialDirection = Vector2Int.right;

    [Header("Puzzle Components")]
    [SerializeField] private LaserReflector[] reflectors;
    [SerializeField] private LaserReceiver receiver;

    [Header("Laser Visual")]
    [SerializeField] private LineRenderer laserLine;
    [SerializeField] private float laserHeight = 0.5f;

    [Header("Puzzle Completion")]
    [SerializeField] private UnityEvent onPuzzleSolved;

    private Dictionary<Vector2Int, LaserReflector> reflectorMap =
        new Dictionary<Vector2Int, LaserReflector>();

    private bool isSolved;

    private void Start()
    {
        InitializePuzzle();
        RefreshLaser();
    }

    private void InitializePuzzle()
    {
        if (gridManager == null)
        {
            Debug.LogError("GridManager is not assigned.");
            return;
        }

        if (laserShooter == null || receiver == null)
        {
            Debug.LogError("Laser shooter or receiver is not assigned.");
            return;
        }

        if (initialDirection == Vector2Int.zero)
        {
            Debug.LogError("Laser direction cannot be zero.");
            return;
        }

        reflectorMap.Clear();

        foreach (LaserReflector reflector in reflectors)
        {
            if (reflector == null)
                continue;

            reflector.Initialize(this);

            Vector2Int position = new Vector2Int(
                reflector.GridPosition.x,
                reflector.GridPosition.y
            );

            reflectorMap[position] = reflector;
        }
    }

    public void RefreshLaser()
    {
        if (gridManager == null ||
            laserShooter == null ||
            receiver == null ||
            laserLine == null)
            return;

        gridManager.GetCoords(
            laserShooter.position,
            out int shooterX,
            out int shooterZ
        );

        Vector2Int currentCell = new Vector2Int(shooterX, shooterZ);
        Vector2Int direction = initialDirection;

        Vector3[] points = new Vector3[maxSteps + 1];

        int pointCount = 0;

        points[pointCount++] = GetLaserPosition(currentCell);

        bool reachedReceiver = false;

        for (int i = 0; i < maxSteps; i++)
        {
            currentCell += direction;

            // Check whether the next cell exists.
            GridNode node = gridManager.GetNode(
                currentCell.x,
                currentCell.y
            );

            if (node == null)
                break;

            points[pointCount++] = GetLaserPosition(currentCell);

            // Check receiver.
            if (currentCell == new Vector2Int(
                receiver.GridPosition.x,
                receiver.GridPosition.y))
            {
                reachedReceiver = true;
                break;
            }

            // Check reflector.
            if (reflectorMap.TryGetValue(
                currentCell,
                out LaserReflector reflector))
            {
                direction = reflector.Reflect(direction);
            }
        }

        laserLine.positionCount = pointCount;

        for (int i = 0; i < pointCount; i++)
        {
            laserLine.SetPosition(i, points[i]);
        }

        receiver.SetActive(reachedReceiver);

        if (reachedReceiver)
        {
            SolvePuzzle();
        }
    }

    private Vector3 GetLaserPosition(Vector2Int cell)
    {
        Vector3 position = gridManager.GetPosition(
            cell.x,
            cell.y
        );

        position.y += laserHeight;

        return position;
    }

    private void SolvePuzzle()
    {
        if (isSolved)
            return;

        isSolved = true;

        Debug.Log("Laser puzzle solved!");

        onPuzzleSolved?.Invoke();
    }
}