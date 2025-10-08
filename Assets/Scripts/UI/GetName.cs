using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GetName : MonoBehaviour
{
    public static GetName UserParametrs { get; private set; }
    public string user_name;
    public TMP_InputField user_inputField;

    public void setName()
    {
        user_name = user_inputField.text;
        if (Score.pointsQuantity > PlayerPrefs.GetInt("15score"))
        {
            for (int f = 0; f < 7; f++)
            {
                Debug.Log(Score.pointsQuantity);
                Debug.Log(PlayerPrefs.GetInt(f.ToString() + "score"));
                if (Score.pointsQuantity > PlayerPrefs.GetInt(f.ToString() + "score"))
                {
                    for (int i = 0; i < 7 - f; i++)
                    {
                        PlayerPrefs.SetInt((7 - i).ToString() + "score", PlayerPrefs.GetInt((7 - i - 1).ToString() + "score"));
                        PlayerPrefs.SetString((7 - i).ToString() + "name", PlayerPrefs.GetString((7 - i - 1).ToString() + "name"));
                    }
                    PlayerPrefs.SetInt((f).ToString() + "score", Score.pointsQuantity);
                    PlayerPrefs.SetString((f).ToString() + "name", user_name);
                    break;
                }
            }
        }
    }
    private void Update()
    {

    }
}
