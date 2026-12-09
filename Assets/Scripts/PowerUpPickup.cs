using UnityEngine;

// Collider on this object must have Is Trigger ticked.
public class PowerUpPickup : MonoBehaviour
{
    public enum Type { TimeFreeze, Immunity }

    [SerializeField] Type type;
    [SerializeField] AudioClip pickupClip;   // optional

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<PlayerVariables>(out _)) return;
        if (!other.TryGetComponent<PlayerPowerUps>(out var powerUps))
        {
            Debug.LogWarning($"Pickup: PlayerPowerUps is missing on {other.name}. Add it to the same object as PlayerVariables.");
            return;
        }

        if (type == Type.TimeFreeze) powerUps.ActivateFreeze();
        else powerUps.ActivateImmunity();

        if (pickupClip != null) AudioSource.PlayClipAtPoint(pickupClip, transform.position);
        Destroy(gameObject);
    }
}