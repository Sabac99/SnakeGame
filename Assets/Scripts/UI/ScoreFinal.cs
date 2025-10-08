using TMPro;
using UnityEngine;

public class ScoreFinal : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<TMP_Text>().text = Score.pointsQuantity.ToString();
    }
}
