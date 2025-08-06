using UnityEngine;

public class MazeGame : MonoBehaviour
{
    private const int WIDTH = 19;
    private const int HEIGHT = 10;

    private char[,] maze = {
        {'#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#','#'},
        {'#',' ',' ',' ',' ','#',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'},
        {'#',' ','#','#','#',' ','#',' ','#','#','#','#','#','#','#',' ','#',' ','#'},
        {'#',' ','#',' ',' ',' ','#',' ',' ',' ',' ',' ',' ','#',' ','#',' ','#','#'},
        {'#',' ','#',' ','#','#','#','#','#',' ','#','#','#',' ','#',' ','#',' ','#'},
        {'#',' ','#',' ',' ',' ',' ',' ','#',' ','#',' ','#',' ',' ',' ','#',' ','#'},
        {'#',' ','#','#','#','#',' ','#',' ','#',' ','#','#','#','#','#',' ','#',' '},
        {'#',' ',' ',' ',' ','#',' ',' ',' ','#',' ',' ',' ',' ',' ','#','G','#'},
        {'#','#','#','#','#',' ','#','#','#','#','#','#',' ','#','#','#',' ','#'},
        {'#','P',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ','#'}
    };

    private int playerX = 1;
    private int playerY = 9;

    void Start()
    {
        DrawMaze();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) MovePlayer(0, -1);
        if (Input.GetKeyDown(KeyCode.S)) MovePlayer(0, 1);
        if (Input.GetKeyDown(KeyCode.A)) MovePlayer(-1, 0);
        if (Input.GetKeyDown(KeyCode.D)) MovePlayer(1, 0);
    }

    void MovePlayer(int dx, int dy)
    {
        int newX = playerX + dx;
        int newY = playerY + dy;

        if (newX < 0 || newX >= WIDTH || newY < 0 || newY >= HEIGHT)
            return;

        char nextPos = maze[newY, newX];

        if (nextPos == ' ' || nextPos == 'G')
        {
            maze[playerY, playerX] = ' ';
            playerX = newX;
            playerY = newY;
            maze[playerY, playerX] = 'P';
            DrawMaze();

            if (nextPos == 'G')
            {
                Debug.Log("Congratulations! You reached the goal!");
                enabled = false;
            }
        }
    }

    void DrawMaze()
    {
        string mazeStr = "";
        for (int y = 0; y < HEIGHT; y++)
        {
            for (int x = 0; x < WIDTH; x++)
            {
                mazeStr += maze[y, x];
            }
            mazeStr += "\n";
        }
        Debug.Log(mazeStr);
    }
}
