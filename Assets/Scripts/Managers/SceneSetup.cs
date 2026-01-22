using UnityEngine;

public class SceneSetup : MonoBehaviour
{
    [SerializeField] private LevelGenerator levelGenerator;
    [SerializeField] private BallMovement ballMovement;
    [SerializeField] private LevelProgress levelProgress;

    private void Start()
    {
        Screen.SetResolution(720, 1280, false);
        levelGenerator.Generate(levelProgress.CurrentLevel);
        ballMovement.SetStartPosition(levelGenerator.FloorCount, levelGenerator.FloorHeight);
    }
}