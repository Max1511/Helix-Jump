using UnityEngine;

public class ScoreCollector : BallEvents
{
    [SerializeField] private LevelProgress levelProgress;
    [SerializeField] private int scores = 0;

    private int record = 0;
    private int repeats = 0;

    public int Scores => scores;
    public int Record => record;

    private void Start()
    {
        LoadScores();
        LoadRecord();
    }

    protected override void BallCollision(SegmentType segmentType)
    {
        if (segmentType == SegmentType.Empty)
        {
            repeats++;
            scores += repeats;
        }
        else
        {
            repeats = 0;
        }
        if (segmentType == SegmentType.Finish)
        {
            CheckRecord();
            SaveScores();
        }
        if (segmentType == SegmentType.Trap)
        {
            CheckRecord();
            scores = 0;
            SaveScores();
        }
    }

    private void CheckRecord()
    {
        if (scores > record)
        {
            record = scores;
            SaveRecord();
        }
    }

    private void SaveScores()
    {
        PlayerPrefs.SetInt("ScoreCollector:Scores", scores);
    }

    private void LoadScores()
    {
        scores = PlayerPrefs.GetInt("ScoreCollector:Scores", 0);
    }

    private void SaveRecord()
    {
        PlayerPrefs.SetInt("ScoreCollector:Record", record);
    }

    private void LoadRecord()
    {
        record = PlayerPrefs.GetInt("ScoreCollector:Record", 0);
    }
}