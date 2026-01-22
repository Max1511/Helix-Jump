using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private Animator animator;

    [Header("Fall")]
    [SerializeField][Min(0)] private float fallSpeedDefault;
    [SerializeField][Min(0)] private float fallSpeedMax;
    [SerializeField][Min(0)] private float fallSpeedAcceleration;

    private float fallHeight;
    private float fallSpeed;
    private float floorY;

    private void Start()
    {
        enabled = true;
    }

    private void Update()
    {
        if (transform.position.y > floorY)
        {
            transform.Translate(0, -fallSpeed * Time.deltaTime, 0);
            if (fallSpeed < fallSpeedMax)
            {
                fallSpeed += fallSpeedAcceleration * Time.deltaTime;
            }
        }
        else
        {
            transform.position = new Vector3(transform.position.x, floorY - 0.05f, transform.position.z);
        }
    }

    public void SetStartPosition(int floorCount, float floorHeight)
    {
        fallHeight = floorHeight;

        float startFloorY = floorCount * floorHeight;

        transform.position = new Vector3(transform.position.x, startFloorY, transform.position.z);
        floorY = startFloorY;
    }

    public void Jump()
    {
        animator.speed = 1;
        fallSpeed = fallSpeedDefault;
    }

    public void Fall()
    {
        animator.speed = 0;
        floorY -= fallHeight;
    }

    public void Stop()
    {
        animator.speed = 0;
        enabled = false;
    }
}