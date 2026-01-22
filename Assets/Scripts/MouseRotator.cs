using UnityEngine;

public class MouseRotator : MonoBehaviour
{
    [SerializeField] private string mouseInputAxis;
    [SerializeField][Min(0)] private float sensitive;

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            transform.Rotate(0, Input.GetAxis(mouseInputAxis) * -sensitive, 0);
        }
    }
}