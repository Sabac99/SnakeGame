using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score Points { get; private set; }
    public static int pointsQuantity;
    private void Awake()
    {
        Points = this;
        pointsQuantity = 0;
    }
}
