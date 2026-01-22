using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Segment))]
public class SegmentBreaker : OneColliderTrigger
{
    [Header("Components")]
    [SerializeField] private Segment segment;
    [SerializeField] private Collider _collider;
    [SerializeField] private Floor floor;

    [Header("Parameter")]
    [SerializeField][Min(0)] private float breakDistance = 40;

    private Vector3 targetPosition;
    private bool isBreaking = false;

    public void Break()
    {
        isBreaking = true;
        _collider.enabled = false;
        segment.transform.parent = null;

        targetPosition = new Vector3(
            transform.position.x + breakDistance * Mathf.Cos(transform.eulerAngles.y),
            transform.position.y + 10,
            transform.position.z + breakDistance * Mathf.Sin(transform.eulerAngles.y)
        );

        StartCoroutine(WaitDestroy());
    }

    public void CallBreak()
    {
        floor.Break();
    }

    private void Update()
    {
        if (!isBreaking) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, 0.02f);
    }

    private IEnumerator WaitDestroy()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}