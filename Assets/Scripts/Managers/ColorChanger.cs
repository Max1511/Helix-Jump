using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [Header("Materials")]
    [SerializeField] private Material ballMaterial;
    [SerializeField] private Material axisMaterial;
    [SerializeField] private Material defaultSegmentMaterial;
    [SerializeField] private Material trapSegmentMaterial;
    [SerializeField] private Material finishSegmentMaterial;

    [Header("Colors")]
    [SerializeField] private Color[] ballColors;
    [SerializeField] private Color[] axisColors;
    [SerializeField] private Color[] defaultSegmentColors;
    [SerializeField] private Color[] trapSegmentColors;
    [SerializeField] private Color[] finishSegmentColors;

    private void Start()
    {
        ChangeAllColors();
    }

    private void ChangeAllColors()
    {
        int randomDesign = Random.Range(0, ballColors.Length);

        ballMaterial.color = ballColors[randomDesign];
        axisMaterial.color = axisColors[randomDesign % axisColors.Length];
        defaultSegmentMaterial.color = defaultSegmentColors[randomDesign % defaultSegmentColors.Length];
        trapSegmentMaterial.color = trapSegmentColors[randomDesign % trapSegmentColors.Length];
        finishSegmentMaterial.color = finishSegmentColors[randomDesign % finishSegmentColors.Length];
    }
}