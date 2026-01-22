using System.Collections.Generic;
using UnityEngine;

public class Floor : MonoBehaviour
{
    [SerializeField] private List<Segment> segments;

    public void SetEmptySegments(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            segments[i].SetEmpty();
        }

        for (int i = amount; i >= 0; i--)
        {
            segments.RemoveAt(i);
        }
    }

    public void AddRandomTrapSegments(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            int index = Random.Range(0, segments.Count);
            segments[index].SetTrap();
            segments.RemoveAt(index);
        }
    }

    public void SetRandomRotation()
    {
        transform.eulerAngles = new Vector3(0, Random.Range(0, 360), 0);
    }

    public void SetFinishAllSegments()
    {
        for (int i = 0; i < segments.Count; i++)
        {
            segments[i].SetFinish();
        }
    }

    public void Break()
    {
        foreach (var segment in segments)
        {
            segment.Break();
        }
        Destroy(gameObject);
    }
}