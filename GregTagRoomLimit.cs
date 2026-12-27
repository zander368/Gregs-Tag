using UnityEngine;

public class GregTagRoomLimit : MonoBehaviour
{
    public int maxPlayers = 10;

    public bool CanJoinRoom(int currentPlayers)
    {
        return currentPlayers < maxPlayers;
    }
}
