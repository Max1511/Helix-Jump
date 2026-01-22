using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GUILevelProgress : BallEvents
{
    [SerializeField] private LevelProgress levelProgress;
    [SerializeField] private LevelGenerator levelGenerator;

    [SerializeField] private TMP_Text currentLevelTMPText;
    [SerializeField] private TMP_Text nextLevelTMPText;
    [SerializeField] private Image progressBar;

    private float fillStep;

    protected override void Awake()
    {
        base.Awake();
        levelGenerator.OnGenerated.AddListener(Init);
    }

    private void Init()
    {
        currentLevelTMPText.text = levelProgress.CurrentLevel.ToString();
        nextLevelTMPText.text = $"{levelProgress.CurrentLevel + 1}";

        progressBar.fillAmount = 0;
        fillStep = 1.0f / levelGenerator.FloorCount;

    }

    protected override void BallCollision(SegmentType segmentType)
    {
        if (segmentType == SegmentType.Empty || segmentType == SegmentType.Finish)
        {
            progressBar.fillAmount += fillStep;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        levelGenerator.OnGenerated.RemoveListener(Init);
    }
}