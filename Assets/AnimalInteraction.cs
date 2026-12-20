using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

[RequireComponent(typeof(UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable))]
[RequireComponent(typeof(AudioSource))]
public class AnimalInteraction : MonoBehaviour
{
    [Header("Animal Info")]
    public string animalName;
    [TextArea(3, 6)]
    public string animalFact;

    [Header("Info Board Text")]
    public TextMeshProUGUI animalNameText;
    public TextMeshProUGUI animalFactText;

    [Header("Sound")]
    public AudioClip animalSound;
    private AudioSource audioSource;

    [Header("Animation")]
    public Animator animalAnimator;
    public string animationTriggerName = "Roar";

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f; // 3D sound
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnAnimalSelected);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnAnimalSelected);
    }

    private void OnAnimalSelected(SelectEnterEventArgs args)
    {
        ShowAnimalInfo();
        PlayAnimalSound();
        PlayAnimalAnimation();
    }

    private void ShowAnimalInfo()
    {
        if (animalNameText != null)
            animalNameText.text = animalName;

        if (animalFactText != null)
            animalFactText.text = animalFact;
    }

    private void PlayAnimalSound()
    {
        if (animalSound != null && audioSource != null)
        {
            audioSource.Stop();
            audioSource.PlayOneShot(animalSound);
        }
    }

    private void PlayAnimalAnimation()
    {
        if (animalAnimator != null && !string.IsNullOrEmpty(animationTriggerName))
        {
            animalAnimator.SetTrigger(animationTriggerName);
        }
    }
}