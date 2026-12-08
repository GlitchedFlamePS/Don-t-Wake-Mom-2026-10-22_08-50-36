using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerVariables : MonoBehaviour
{
    public float soundValue = 0f;
    public float minSoundValue = 0f;
    public float maxSoundValue = 100f;


    public float timeSinceLastSound = 0f;
    public float angerValue = 1f;

    public event Action OnMaxSoundReached;      // Mum wakes
    public event Action<float> OnSoundAfterMax; // Mum walks
    bool maxReached;

    public float maxHealth = 100f;
    public float currentHealth;
    public event Action<float, float> OnHealthChanged;   // for the health bar


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        timeSinceLastSound += (angerValue * Time.deltaTime);
    }

    public void KillPlayer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IncreaseSound(float sound)
    {
        if (!maxReached)
        {
            soundValue = Mathf.Min(soundValue + sound, maxSoundValue);
            if (soundValue >= maxSoundValue)
            {
                maxReached = true;
                OnMaxSoundReached?.Invoke();
            }
        }
        else
        {
            OnSoundAfterMax?.Invoke(sound);
        }
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0f) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        
        if (currentHealth <= 0f) KillPlayer();
    }
    public void DecreaseSound(float sound)
    {

    }
}
