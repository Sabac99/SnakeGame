using UnityEngine;
using System;

public class FoodScript : MonoBehaviour
{
    public static bool foodEaten;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.tag is "Player")
        {
            Destroy(gameObject);
            Score.pointsQuantity += 1;
            foodEaten = true;
            Debug.Log(Score.pointsQuantity);
        }
        
        else if (collision.tag is "Wall")
        {
            Destroy(gameObject);
        }
    }

}
