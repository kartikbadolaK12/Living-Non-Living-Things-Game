using UnityEngine;

public class AudioManagerUI : MonoBehaviour
{
    public GameObject soundOnObject;   // Speaker icon GameObject
    public GameObject soundOffObject;  // Mute icon GameObject

    private bool isMuted = false;

    void Start()
    {
        UpdateUI();
    }

    public void ToggleSound()
    {
        isMuted = !isMuted;

        // Mute / Unmute audio
        AudioListener.volume = isMuted ? 0f : 1f;

        UpdateUI();
    }

    void UpdateUI()
    {
        soundOnObject.SetActive(!isMuted);
        soundOffObject.SetActive(isMuted);
    }
}