using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void RecordButton()
    {
        SceneManager.LoadScene("Records");
    }
    public void SettingsdButton()
    {
        SceneManager.LoadScene("Settings");
    }
    public void ChooseLevelButton()
    {
        SceneManager.LoadScene("DifficultSelect");
    }
    public void ExitButton()
    {
        Application.Quit(); ;
    }
    public void EasyLevelButton()
    {
        SceneManager.LoadScene("Easy");
    }
    public void NormLevelButton()
    {
        SceneManager.LoadScene("Norm");
    }
    public void HardLevelButton()
    {
        SceneManager.LoadScene("Hard");
    }
}
