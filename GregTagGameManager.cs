using UnityEngine;

public class GregTagGameManager : MonoBehaviour
{
    public string gameName = "Greg's Tag";

    public int maxPlayers = 10;

    public int currentPlayers = 0;

    public bool voiceChatEnabled = true;

    public bool publicRoomsEnabled = true;

    public bool privateRoomsEnabled = true;

    public bool CanPlayerJoin()
    {
        return currentPlayers < maxPlayers;
    }

    public void PlayerJoined()
    {
        if (CanPlayerJoin())
        {
            currentPlayers++;
        }
    }

    public void PlayerLeft()
    {
        currentPlayers = Mathf.Max(0, currentPlayers - 1);
    }
}
