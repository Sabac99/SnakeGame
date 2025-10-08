using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using CodeMonkey.Utils;
using UnityEngine.SceneManagement;
public class PlayerMove : MonoBehaviour
{
    private float gridMoveTimer;
    [SerializeField] private float gridMoveTimerMax = 1f;
    public Sprite snakeBody;
    private Vector2 gridMoveDirection;
    private Vector2 gridPosition;
    private int snakeBodySize = 0;
    private List<Vector2> snakeMovePositionList = new List<Vector2>();
    private List<Transform> snakeBodyTransformList = new List<Transform>();
    private void Awake()
    {
        gridPosition = new Vector2(-7.5f, 0.5f);
        gridMoveTimer = gridMoveTimerMax;
        gridMoveDirection = new Vector2(0.5f, 0);
    }
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (gridMoveDirection.y != -0.5)
            {
                gridMoveDirection.x = 0;
                gridMoveDirection.y = 0.5f;
            }
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            if (gridMoveDirection.y != 0.5)
            {
                gridMoveDirection.x = 0;
                gridMoveDirection.y = -0.5f;
            }
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            if (gridMoveDirection.x != -0.5)
            {
                gridMoveDirection.x = 0.5f;
                gridMoveDirection.y = 0;
            }
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            if (gridMoveDirection.x != 0.5)
            {
                gridMoveDirection.x = -0.5f;
                gridMoveDirection.y = 0;
            }
        }
    }
    private void HandleGridMovement()
    {
        if ( FoodScript.foodEaten == true)
        {
            snakeBodySize += 1;
            CreateSnakeBody(gameObject.transform.position);
            FoodScript.foodEaten = false;
        }
        gridMoveTimer += Time.deltaTime;

        if (gridMoveTimer >= gridMoveTimerMax)
        {
            gridMoveTimer -= gridMoveTimerMax;
            snakeMovePositionList.Insert(0, gridPosition);
            gridPosition += gridMoveDirection;

            
            if (snakeMovePositionList.Count >= snakeBodySize+1)
            {
                snakeMovePositionList.RemoveAt(snakeMovePositionList.Count-1);
            }

            transform.position = new Vector3(gridPosition.x, gridPosition.y);
            transform.eulerAngles = new Vector3(0, 0, GetAngleFromVector(gridMoveDirection) - 90);

            for (int i = 0; i < snakeMovePositionList.Count; i++)
            {
                Vector3 snakeBodyPosition = new Vector3(snakeMovePositionList[i].x, snakeMovePositionList[i].y);
                snakeBodyTransformList[i].position = snakeBodyPosition;

            }
            
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag is "Wall")
        {
            GameOverScript1.Status.GameOver = true;
            Destroy(gameObject);
        }
    }
    private void CreateSnakeBody(Vector2 pos)
    {
        GameObject snakeBodyGameObject = new GameObject("SnakeBody", typeof(SpriteRenderer), typeof(BoxCollider2D));
        snakeBodyGameObject.GetComponent<Transform>().position = pos;
        snakeBodyGameObject.GetComponent<SpriteRenderer>().sprite = snakeBody;
        snakeBodyGameObject.GetComponent<SpriteRenderer>().sortingOrder = 1;
        snakeBodyGameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        snakeBodyGameObject.GetComponent<BoxCollider2D>().size = new Vector2(0.35f, 0.35f);
        snakeBodyGameObject.tag = "Wall";

        snakeBodyTransformList.Add(snakeBodyGameObject.transform);
    }
    private float GetAngleFromVector(Vector2 dir)
    {
        float n = Mathf.Atan2(dir.y, dir.x)*Mathf.Rad2Deg;
        if (n < 0) n += 360;
        return n;
    }
    private void Update()
    {
        HandleInput();
        HandleGridMovement();
    }
    
    
}
