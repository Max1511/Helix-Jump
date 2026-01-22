using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BallMovement))]
public class BallController : OneColliderTrigger
{
    [SerializeField] private BallMovement movement;

    [HideInInspector] public UnityEvent<SegmentType> OnCollisionSegment;

    protected override void OnOneTriggerEnter(Collider other)
    {
        Segment segment = other.GetComponent<Segment>();

        if (segment.Type == SegmentType.Empty)
        {
            movement.Fall();
            segment.CallBreak();
        }
        if (segment.Type == SegmentType.Default)
        {
            movement.Jump();
        }
        if (segment.Type == SegmentType.Trap || segment.Type == SegmentType.Finish)
        {
            movement.Stop();
        }

        OnCollisionSegment?.Invoke(segment.Type);
    }
}