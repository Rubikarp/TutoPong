using UnityEngine;
using UnityEngine.InputSystem;

public class PongManager : MonoBehaviour
{
    [Header("Components")]
    public GameObject player1;
    public GameObject player2;
    public GameObject ball;

    [Header("Settings")]
    public float playerSpeed = 10f;
    public float playerHeight = 1.5f;
    [Space]
    public float ballBaseSpeed = 5f;
    public float ballHitAcceleration = 1f;
    [Space]
    public Vector2 mapSize = new Vector2(16f, 9f);
    public int winningScore = 5;

    [Header("Settings")]
    [SerializeField] private Vector2 ballDirection;
    [SerializeField] private float ballSpeed;
    private int player1Score = 0;
    private int player2Score = 0;

    void Start()
    {
        //Place 1 player on map left side center
        player1.transform.position = new Vector3(-(player1.transform.localScale.x / 2) - (mapSize.x / 2), 0, 0);
        //Place 2 player on map right side center
        player2.transform.position = new Vector3( (player2.transform.localScale.x / 2) + (mapSize.x / 2), 0, 0);
        //Place ball on map center
        ball.transform.position = Vector3.zero;

        //Set ball direction to random normalized vector
        bool goingRight = Random.value > 0.5f;
        if (goingRight)
        {
            ballDirection = new Vector2(1f, Random.Range(-1f, 1f)).normalized;
        }
        else
        {
            ballDirection = new Vector2(-1f, Random.Range(-1f, 1f)).normalized;
        }
        ballSpeed = ballBaseSpeed;
    }

    void Update()
    {
        ball.transform.position += (Vector3)(ballDirection * ballSpeed * Time.deltaTime);

        //Check if ball hits top or bottom of map
        if (ball.transform.position.y >= mapSize.y / 2 || ball.transform.position.y <= -mapSize.y / 2)
        {
            ballDirection.y = -ballDirection.y;
            ball.transform.position = new Vector3(ball.transform.position.x, Mathf.Clamp(ball.transform.position.y, -mapSize.y / 2, mapSize.y / 2), 0);
        }

        //Player 1 Movement
        if (Keyboard.current[Key.W].isPressed)
        {
            player1.transform.position += Vector3.up * playerSpeed * Time.deltaTime;
        }
        if (Keyboard.current[Key.S].isPressed)
        {
            player1.transform.position += Vector3.down * playerSpeed * Time.deltaTime;
        }
        //Clamp Position 
        player1.transform.position = new Vector3(player1.transform.position.x, Mathf.Clamp(player1.transform.position.y, -mapSize.y / 2 + playerHeight / 2, mapSize.y / 2 - playerHeight / 2), 0);

        //Player 2 Movement
        if (Keyboard.current.upArrowKey.isPressed)
        {
            player2.transform.position += Vector3.up * playerSpeed * Time.deltaTime;
        }
        if (Keyboard.current.downArrowKey.isPressed)
        {
            player2.transform.position += Vector3.down * playerSpeed * Time.deltaTime;
        }
        //Clamp Position
        player2.transform.position = new Vector3(player2.transform.position.x, Mathf.Clamp(player2.transform.position.y, -mapSize.y / 2 + playerHeight / 2, mapSize.y / 2 - playerHeight / 2), 0);

        //Check if ball hits left side of map
        if (ball.transform.position.x <= -mapSize.x / 2)
        {
            //Check if ball hits player 1
            if (ball.transform.position.y <= player1.transform.position.y + playerHeight / 2 &&
           ball.transform.position.y >= player1.transform.position.y - playerHeight / 2)
            {
                ballDirection.x = -ballDirection.x;
                ballSpeed += ballHitAcceleration;
            }
            else
            {
                //Player 2 Score
                player2Score++;
                Debug.Log("Player 2 Scores! P1:" + player1Score + " - P2:" + player2Score);
                if (player2Score >= winningScore)
                {
                    Debug.Log("Player 2 Wins!");
                    //Reset Scores
                    player1Score = 0;
                    player2Score = 0;

                    gameObject.SetActive(false);
                }

                //Set ball direction to random right vector
                ball.transform.position = Vector3.zero;
                ballDirection = new Vector2(-1f, Random.Range(1f, 1f)).normalized;
                ballSpeed = ballBaseSpeed;
            }
        }
        //Check if ball hits right side of map
        if (ball.transform.position.x >= mapSize.x / 2)
        {
            //Check if ball hits player 2
            if (ball.transform.position.y <= player2.transform.position.y + playerHeight / 2 &&
           ball.transform.position.y >= player2.transform.position.y - playerHeight / 2)
            {
                ballDirection.x = -ballDirection.x;
                ballSpeed += ballHitAcceleration;
                ball.transform.position = new Vector3(player2.transform.position.x - 0.5f, ball.transform.position.y, 0);
            }
            else
            {
                //Player 1 Score
                player1Score++;
                Debug.Log("Player 1 Scores! P1:" + player1Score + " - P2:" + player2Score);
                if (player1Score >= winningScore)
                {
                    Debug.Log("Player 1 Wins!");
                    //Reset Scores
                    player1Score = 0;
                    player2Score = 0;
                    gameObject.SetActive(false);
                }
                //Set ball direction to random left vector
                ball.transform.position = Vector3.zero;
                ballDirection = new Vector2(1f, Random.Range(-1f, 1f)).normalized;
                ballSpeed = ballBaseSpeed;
            }
        }

    }
}
