using UnityEngine;

public class GregTagMapManager : MonoBehaviour
{
    public string currentMap = "Forest";

    public string[] maps =
    {
        "Forest",
        "City",
        "Caves",
        "Mountains",
        "Beach"
    };

    public void ChangeMap(string mapName)
    {
        foreach (string map in maps)
        {
            if (map == mapName)
            {
                currentMap = mapName;
                Debug.Log("Map changed to " + mapName);
                return;
            }
        }

        Debug.Log("Map not found!");
    }
}
