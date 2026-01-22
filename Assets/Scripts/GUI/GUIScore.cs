using TMPro;
using UnityEngine;

public class GUIScore : BallEvents
{
    [SerializeField] private ScoreCollector scoreCollector;
    [SerializeField] private TMP_Text scoreTMPText;
    [SerializeField] private TMP_Text recordTMPText;

    private void Start()
    {
        scoreTMPText.text = scoreCollector.Scores.ToString();
    }

    protected override void BallCollision(SegmentType segmentType)
    {
        if (segmentType != SegmentType.Trap)
        {
            scoreTMPText.text = scoreCollector.Scores.ToString();
        }
        else
        {
            recordTMPText.text = $"Рекорд: {scoreCollector.Record}";
        }
    }
}