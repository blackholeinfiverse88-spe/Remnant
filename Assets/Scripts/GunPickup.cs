
using UnityEngine;

public class GunPickup : MonoBehaviour
{
    public GameObject displayGun;
    public GameObject heldGun;
    public GameObject pickupCanvas;

    public void PickUpGun()
    {
        if (displayGun != null)
            displayGun.SetActive(false);

        if (heldGun != null)
            heldGun.SetActive(true);

        if (pickupCanvas != null)
            pickupCanvas.SetActive(false);

        Debug.Log("GUN PICKED UP!");
    }
}
