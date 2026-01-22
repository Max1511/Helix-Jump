using UnityEngine;

public class InputManager : BallEvents
{
    [SerializeField] private MouseRotator mouseRotator;

    protected override void BallCollision(SegmentType segmentType)
    {
        if (segmentType == SegmentType.Finish || segmentType == SegmentType.Trap)
        {
            mouseRotator.enabled = false;
        }
    }
}