using UnityEngine;

public abstract class BallEvents : MonoBehaviour
{
    [SerializeField] private BallController ballController;

    protected virtual void Awake()
    {
        ballController.OnCollisionSegment.AddListener(BallCollision);
    }

    protected virtual void OnDestroy()
    {
        ballController.OnCollisionSegment.RemoveListener(BallCollision);
    }

    protected virtual void BallCollision(SegmentType segmentType) {}
}