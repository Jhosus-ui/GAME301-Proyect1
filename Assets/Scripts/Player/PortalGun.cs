using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Animations;

public class PortalGun : MonoBehaviour
{

    public Camera playerCamera;
    public float maxDistance = 100f;
    public Transform bluePortal;
    public Transform redPortal;
    public LayerMask portalSurface;
    public PlayerController playerController;
    public MeshRenderer PortalGunModel;
    public bool PortalGunActive;

    [SerializeField] private LayerMask portalBlocker;
    [SerializeField] private AudioSource portalShootaudio;
 
    public void Start()
    {
        // Keep the Blue Portal hidden until the player's first valid shot.
        bluePortal.gameObject.SetActive(false);
        redPortal.gameObject.SetActive(false);


    }
    private void Update()
    {
        //Enables and disables the portal gun model's mesh renderer based on if the gun is enabled.
        if (PortalGunActive)
        {
            PortalGunModel.enabled = true;
        }
        else
        {
            PortalGunModel.enabled = false;
        }
        // A single left click attempts to place the Blue Portal.
        // The player no longer needs to enter a separate aiming mode.
        if (Input.GetMouseButtonDown(0) && PortalGunActive)
        {
            ShootPortal();
        }
        if (Input.GetMouseButtonDown(1) && PortalGunActive)
        {
            ShootRedPortal();
        }

        if (Input.GetKeyDown(KeyCode.R) && PortalGunActive)
        {
            ReloadPortal();
        }
    }

    private void ReloadPortal()
    {
        Start();
    }
    private void ShootPortal()
    {
        // Cast a ray from the camera through the mouse position
        // to find a valid portal placement surface
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxDistance, portalSurface))
        {
            Vector3 direction = hit.point - playerController.transform.position;
            float distance = direction.magnitude;

            // Check the path from the player to the target
            // Prevent portal placement through blocking walls
            if (Physics.Raycast(playerController.transform.position,direction.normalized, distance,portalBlocker))
            {
                Debug.Log("Portal shot blocked.");
                return;
            }

            // The shot is valid, so the character faces the direction
            // where the Blue Portal is about to be placed
            playerController.FaceShootDirection(hit.point);

            bluePortal.gameObject.SetActive(true);

            bluePortal.gameObject.SetActive(true);
            Debug.Log("Portal shot hit: " + hit.collider.name);
            Debug.Log("Hit Position: " + hit.point);

            // Offset the portal slightly above the surface
            // to prevent visual overlap with the floor
            bluePortal.position = hit.point + hit.normal * 0.02f;
            portalShootaudio.Play();
        }
    }
    private void ShootRedPortal()
    {
        // Cast a ray from the camera through the mouse position
        // to find a valid portal placement surface
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, maxDistance, portalSurface))
        {
            Vector3 direction = hit.point - playerController.transform.position;
            float distance = direction.magnitude;

            // Check the path from the player to the target
            // Prevent portal placement through blocking walls
            if (Physics.Raycast(playerController.transform.position, direction.normalized, distance, portalBlocker))
            {
                Debug.Log("Portal shot blocked.");
                return;
            }

            // The shot is valid, so the character faces the direction
            // where the Blue Portal is about to be placed
            playerController.FaceShootDirection(hit.point);

            redPortal.gameObject.SetActive(true);

            redPortal.gameObject.SetActive(true);
            Debug.Log("Portal shot hit: " + hit.collider.name);
            Debug.Log("Hit Position: " + hit.point);

            // Offset the portal slightly above the surface
            // to prevent visual overlap with the floor
            redPortal.position = hit.point + hit.normal * 0.02f;
            portalShootaudio.Play();
        }
        
    }
    public void TogglePortalEquipped(bool isEquipped)
    {
        //Called by the FloorPortalGun script when the player picks up the portal gun.
        PortalGunActive = isEquipped;
    }
}
