using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;


public class RecordsList : MonoBehaviour
{
    private GameObject Scores;
    private GameObject Names;
    private GameObject[] ScoresBuff;
    private GameObject[] NamesBuff;


    
    void Start()
    {
        for (int i = 0; i < 7; i++)
        { 
            Scores = GameObject.Find("Score"+(i + 1).ToString());
            Names = GameObject.Find("Name" + (i + 1).ToString());
            Scores.GetComponent<TextMeshProUGUI>().text = PlayerPrefs.GetInt(i.ToString() + "score").ToString();
            Names.GetComponent<TextMeshProUGUI>().text = PlayerPrefs.GetString(i.ToString() + "name");
        }
    }
    public void UpdateRecords()
    {
        for (int i = 0; i < 7; i++)
        {
            Scores.GetComponent<TextMeshProUGUI>().text = PlayerPrefs.GetInt(i.ToString() + "score").ToString();
            Names.GetComponent<TextMeshProUGUI>().text = PlayerPrefs.GetString(i.ToString() + "name");
        }
    }
 
}
