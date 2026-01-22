using System.Collections;
using UnityEngine;

public class ColorSpot : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField][Min(0)] private float destroyDuration = 30;

    private void Start()
    {
        StartCoroutine(WaitDestroy());
    }

    public void SetColor(Color color)
    {
        spriteRenderer.color = color;
    }

    private IEnumerator WaitDestroy()
    {
        yield return new WaitForSeconds(destroyDuration);
        Destroy(gameObject);
    }
}