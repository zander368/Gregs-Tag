using UnityEngine;

public class GameInfo : MonoBehaviour
{
    public string gameName = "Greg's Tag";
    public int maxPlayers = 10;
    public bool voiceChatEnabled = true;
    public bool publicRoomsEnabled = true;
    public bool privateRoomsEnabled = true;

    void Start()
    {
        Debug.Log("Welcome to Greg's Tag!");
        Debug.Log("Maximum players: " + maxPlayers);
    }
}
