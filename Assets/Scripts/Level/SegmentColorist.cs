using UnityEngine;

[RequireComponent(typeof(Segment))]
public class SegmentColorist : OneColliderTrigger
{
    [SerializeField] private Segment segment;
    [SerializeField] private ColorSpot colorSpotPrefab;

    protected override void OnOneTriggerEnter(Collider other)
    {
        Renderer ballRenderer = other.GetComponent<Renderer>();

        if (segment.Type == SegmentType.Default)
        {
            var colorSpotInstance = Instantiate(colorSpotPrefab, other.transform.position + Vector3.down * 0.01f, Quaternion.Euler(90, Random.Range(0, 360), 0));

            colorSpotInstance.SetColor(ballRenderer.material.color);
            colorSpotInstance.transform.parent = transform;
        }
    }
}