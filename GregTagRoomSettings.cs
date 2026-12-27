using UnityEngine;

public class GregTagRoomSettings : MonoBehaviour
{
    public bool isPrivateRoom = false;

    public string roomName = "Greg's Room";

    public int maxPlayers = 10;

    public void MakePrivate()
    {
        isPrivateRoom = true;
    }

    public void MakePublic()
    {
        isPrivateRoom = false;
    }

    public void ChangeRoomName(string newName)
    {
        roomName = newName;
    }

    public bool CanJoin()
    {
        return !isPrivateRoom;
    }
}
