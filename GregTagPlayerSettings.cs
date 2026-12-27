using UnityEngine;

public class GregTagPlayerSettings : MonoBehaviour
{
    public Color playerColor = Color.green;

    public float movementSpeed = 5f;

    public bool showHandTrails = true;

    public void SetPlayerColor(Color newColor)
    {
        playerColor = newColor;
    }

    public void SetMovementSpeed(float speed)
    {
        movementSpeed = Mathf.Clamp(speed, 1f, 10f);
    }

    public void ToggleHandTrails()
    {
        showHandTrails = !showHandTrails;
    }
}
