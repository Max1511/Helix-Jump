using UnityEngine;
using UnityEngine.Events;

public class LevelGenerator : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private Transform axis;
    [SerializeField] private Floor floorPrefab;
    [SerializeField] private BallMovement ballMovement;

    [Header("Settings")]
    [SerializeField][Min(0)] private int defaultFloorCount;
    [SerializeField][Min(0)] private float floorHeight;

    private int floorCount;

    public int FloorCount => floorCount;
    public float FloorHeight => floorHeight;

    [HideInInspector] public UnityEvent OnGenerated;

    public void Generate(int level)
    {
        floorCount = defaultFloorCount + level;
        axis.transform.localScale = new Vector3(1, floorCount * (floorHeight + 1), 1);

        for (int i = 0; i < floorCount; i++)
        {
            Floor floorInstance = Instantiate(floorPrefab, transform);
            floorInstance.transform.Translate(0, i * floorHeight, 0);
            floorInstance.name = $"Floor {i}";

            if (i == 0)
            {
                floorInstance.SetFinishAllSegments();
                continue;
            }

            if (i > 0 && i < floorCount - 1)
            {
                floorInstance.SetEmptySegments(2);
                floorInstance.AddRandomTrapSegments(Random.Range(1, 3));
                floorInstance.SetRandomRotation();
                continue;
            }

            floorInstance.SetEmptySegments(2);
        }

        OnGenerated?.Invoke();
    }

    private void DestroyChild()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i) == axis) continue;
            Destroy(transform.GetChild(i).gameObject);
        }
    }
}