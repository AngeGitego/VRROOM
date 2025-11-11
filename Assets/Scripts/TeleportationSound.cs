using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

[RequireComponent(typeof(BaseTeleportationInteractable))]
public class TeleportationSound : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip teleportSound;
    public AudioSource audioSource;

    private BaseTeleportationInteractable teleportInteractable;

    private void Awake()
    {
        teleportInteractable = GetComponent<BaseTeleportationInteractable>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.playOnAwake = false;
            audioSource.volume = 0.8f;
        }
    }

    private void OnEnable()
    {
        teleportInteractable.teleporting.AddListener(OnTeleporting);
    }

    private void OnDisable()
    {
        teleportInteractable.teleporting.RemoveListener(OnTeleporting);
    }

    private void OnTeleporting(TeleportingEventArgs args)
    {
        if (teleportSound == null) return;

        Vector3 destination = Vector3.zero;

        // ✅ Try both property names to support all XR Toolkit versions
        var type = args.GetType();
        var destProp =
            type.GetProperty("destinationPosition") ??
            type.GetProperty("requestDestinationPosition");

        if (destProp != null)
        {
            destination = (Vector3)destProp.GetValue(args);
        }
        else
        {
            destination = Camera.main ? Camera.main.transform.position : Vector3.zero;
        }

        AudioSource.PlayClipAtPoint(teleportSound, destination, 1f);
    }
}

