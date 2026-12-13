using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class FloorPortalGun : MonoBehaviour
{
    private PortalGun PG;
    public bool CanBePickedUp;
    public bool PickedUp;
    public GameObject FloorPortalGunOnFloor; //ok I had a little fun with this one
    public TMP_Text PickupPrompt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PG = FindFirstObjectByType<PortalGun>();
        CanBePickedUp = false;
        PickedUp = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (CanBePickedUp && !PickedUp && Input.GetKeyDown(KeyCode.E))
        {
            //Sets the portal gun to active in its script, sets teh picked up variable to true, gets rid of the button prompt and then gets rid of itself.
            PG.TogglePortalEquipped(true);
            PickedUp = true;
            PickupPrompt.text = "";
            FloorPortalGunOnFloor.SetActive(false);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        //Checks if the player is what trigged the collider and sets the gun to be able to be picked up if so
        if (other.gameObject.CompareTag("Player"))
        {
            CanBePickedUp = true;
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CanBePickedUp = false;
        }
    }
}
