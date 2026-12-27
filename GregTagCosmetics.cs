using UnityEngine;

public class GregTagCosmetics : MonoBehaviour
{
    public Renderer playerBody;

    public Color playerColor = Color.green;

    public GameObject hat;
    public GameObject glasses;

    public void ChangeColor(Color newColor)
    {
        playerColor = newColor;

        if (playerBody != null)
        {
            playerBody.material.color = newColor;
        }
    }

    public void ToggleHat()
    {
        if (hat != null)
        {
            hat.SetActive(!hat.activeSelf);
        }
    }

    public void ToggleGlasses()
    {
        if (glasses != null)
        {
            glasses.SetActive(!glasses.activeSelf);
        }
    }
}
