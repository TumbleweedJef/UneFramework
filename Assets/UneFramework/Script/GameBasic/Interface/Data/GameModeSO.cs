using UnityEngine;

[CreateAssetMenu(fileName = "NewGameMode", menuName = "Game/mGameMode")]
public class GameModeSO : ScriptableObject
{
    [Header("描述")]
    public string description; 

    public GameObject playerController;
    public GameObject defaultPawn;
    public GameObject gameState;
    public GameObject playerState;
    public GameObject HUD;
}
