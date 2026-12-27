using UnityEngine;

public class GorillaMovement : MonoBehaviour
{
    public float pushForce = 8f;
    public Rigidbody playerBody;

    public Transform leftHand;
    public Transform rightHand;

    void FixedUpdate()
    {
        if (playerBody == null) return;

        if (leftHand != null && OVRInput.Get(OVRInput.Button.PrimaryHandTrigger))
        {
            playerBody.AddForce(leftHand.forward * pushForce);
        }

        if (rightHand != null && OVRInput.Get(OVRInput.Button.SecondaryHandTrigger))
        {
            playerBody.AddForce(rightHand.forward * pushForce);
        }
    }
}
