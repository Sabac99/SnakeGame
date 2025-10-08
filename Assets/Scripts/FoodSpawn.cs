using System;
using UnityEngine;


public class FoodSpawn : MonoBehaviour
{
    private Vector2 foodPosition;
    private float x_spawn;
    private float y_spawn;
    private float timeToSpawn = 0.01f;
    private float timer;

    private int maxEnemy = 1;
    public GameObject food;

    private void Awake()
    {
        timer = timeToSpawn;
    }
    private void FixedUpdate()
    {
        timer -= Time.deltaTime;
        if ((timer < 0f) && (GameObject.FindGameObjectsWithTag("Food").Length < maxEnemy))
        {
            
            x_spawn = UnityEngine.Random.Range(0, 30) - 7.5f;
            y_spawn = UnityEngine.Random.Range(0, 19) - 14.5f;
            Instantiate(food, foodPosition, Quaternion.identity);

            timer = timeToSpawn;
            foodPosition = new Vector2(x_spawn, y_spawn);
        }
    }
}
