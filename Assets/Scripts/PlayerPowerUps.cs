using UnityEngine;

// Put on the same object as PlayerVariables (FirstPersonController).
public class PlayerPowerUps : MonoBehaviour
{
    [Header("Time Freeze")]
    [SerializeField] float freezeMin = 8f;
    [SerializeField] float freezeMax = 10f;

    [Header("Immunity (from minor enemies)")]
    [SerializeField] float immunityMin = 3f;
    [SerializeField] float immunityMax = 10f;

    float freezeTimeLeft;
    float immunityTimeLeft;

    public bool EnemiesFrozen => freezeTimeLeft > 0f;
    public bool IsImmune => immunityTimeLeft > 0f;
    public float FreezeTimeLeft => freezeTimeLeft;
    public float ImmunityTimeLeft => immunityTimeLeft;

    void Update()
    {
        if (freezeTimeLeft > 0f) freezeTimeLeft -= Time.deltaTime;
        if (immunityTimeLeft > 0f) immunityTimeLeft -= Time.deltaTime;
    }

    [ContextMenu("Test Time Freeze")]
    public void ActivateFreeze()
    {
        freezeTimeLeft = Random.Range(freezeMin, freezeMax);
        Debug.Log($"Time freeze: {freezeTimeLeft:F1}s");
    }

    [ContextMenu("Test Immunity")]
    public void ActivateImmunity()
    {
        immunityTimeLeft = Random.Range(immunityMin, immunityMax);
        Debug.Log($"Immunity: {immunityTimeLeft:F1}s");
    }
}