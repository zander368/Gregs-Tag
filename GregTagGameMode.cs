using UnityEngine;

public class GregTagGameMode : MonoBehaviour
{
    public string gameMode = "Infection";

    public int taggedPlayers = 0;

    public int maxPlayers = 10;

    public bool gameStarted = false;

    public void StartGame()
    {
        gameStarted = true;
        taggedPlayers = 1;
        Debug.Log("Greg's Tag has started!");
    }

    public void TagPlayer()
    {
        if (gameStarted && taggedPlayers < maxPlayers)
        {
            taggedPlayers++;
        }
    }

    public void EndGame()
    {
        gameStarted = false;
        Debug.Log("Game over!");
    }
}
