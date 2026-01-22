using UnityEngine;

public class GUIPanel : BallEvents
{
    [SerializeField] private GameObject passedPanel;
    [SerializeField] private GameObject defeatedPanel;

    private void Start()
    {
        passedPanel.SetActive(false);
        defeatedPanel.SetActive(false);
    }

    protected override void BallCollision(SegmentType segmentType)
    {
        if (segmentType == SegmentType.Finish)
        {
            passedPanel.SetActive(true);
        }

        if (segmentType == SegmentType.Trap)
        {
            defeatedPanel.SetActive(true);
        }
    }
}