using UnityEngine;

public enum SegmentType
{
    Default, Trap, Empty, Finish
}

public class Segment : MonoBehaviour
{
    [Header("Component")]
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private SegmentBreaker segmentBreaker;

    [Header("Materials")]
    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material trapMaterial;
    [SerializeField] private Material finishMaterial;

    [Header("Parameters")]
    [SerializeField] private SegmentType type;

    public SegmentType Type => type;

    public void SetTrap()
    {
        meshRenderer.enabled = true;
        meshRenderer.material = trapMaterial;

        type = SegmentType.Trap;
    }

    public void SetEmpty()
    {
        meshRenderer.enabled = false;

        type = SegmentType.Empty;
    }

    public void SetFinish()
    {
        meshRenderer.enabled = true;
        meshRenderer.material = finishMaterial;

        type = SegmentType.Finish;
    }

    public void CallBreak()
    {
        segmentBreaker.CallBreak();
    }

    public void Break()
    {
        segmentBreaker.Break();
    }
}
