using UnityEngine;

[System.Serializable]
public class GregTagPlayerData
{
    public string playerName = "Player";
    public int playerLevel = 1;
    public int wins = 0;
    public int tags = 0;
    public int coins = 0;

    public void AddWin()
    {
        wins++;
    }

    public void AddTag()
    {
        tags++;
    }

    public void AddCoins(int amount)
    {
        coins += Mathf.Max(0, amount);
    }
}
