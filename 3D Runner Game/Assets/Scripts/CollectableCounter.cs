using UnityEngine;
using TMPro;

public class CollectableCounter : MonoBehaviour
{
    public static CollectableCounter instance;

    [Header("UI")]
    [SerializeField] private TMP_Text countText;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip defaultCollectionSound;

    private int count;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        UpdateUI();
    }

    public void AddToCount(AudioClip customSound = null)
    {
        count++;
        UpdateUI();

        AudioClip clipToPlay = customSound != null ? customSound : defaultCollectionSound;
        if (audioSource != null && clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }
    }

    private void UpdateUI()
    {
        if (countText != null)
        {
            countText.text = count.ToString();
        }
    }
}