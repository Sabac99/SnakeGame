using UnityEngine;

public class GameOverScript1 : MonoBehaviour
{
    public static GameOverScript1 Status { get; private set; }
    public bool GameOver;
    private void Awake()
    {
        Status = this;
        GameOver = false;
    }
}
