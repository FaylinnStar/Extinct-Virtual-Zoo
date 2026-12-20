using UnityEngine;

public class MammothBehaviour : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 1.5f;
    public float patrolRadius = 8f;
    public float turnSpeed = 60f;

    [Header("Head Sway")]
    public Transform headBone;
    public float headSwayAmount = 15f;
    public float headSwaySpeed = 1f;

    [Header("Trunk Sway")]
    public Transform trunkBone;
    public float trunkSwayAmount = 25f;
    public float trunkSwaySpeed = 1.2f;

    [Header("Sound")]
    public AudioSource mammothSound;
    public float roarInterval = 7f;
    public float hearDistance = 15f;
    public float closeDistance = 5f;
    public float fadeSpeed = 2f;

    [Header("Animation")]
    public Animator animator;
    public string walkParam = "isWalking";

    private Vector3 startPosition;
    private float roarTimer = 0f;
    private float currentVolume = 0f;
    private float targetVolume = 0f;
    private Transform player;

    void Start()
    {
        startPosition = transform.position;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        GameObject playerObj = GameObject.Find("XR Origin (VR)");
        if (playerObj != null)
            player = playerObj.transform;

        if (mammothSound != null)
        {
            mammothSound.spatialBlend = 1f;
            mammothSound.loop = false;
            mammothSound.volume = 0f;
            mammothSound.playOnAwake = false;
        }
    }

    void Update()
    {
        HandleMovement();
        HandleHeadSway();
        HandleTrunkSway();
        HandleSound();
    }

    void HandleMovement()
    {
        // Walk forward
        transform.position += transform.forward * walkSpeed * Time.deltaTime;

        // Turn around when too far from start
        float dist = Vector3.Distance(transform.position, startPosition);
        if (dist >= patrolRadius)
        {
            transform.Rotate(0f, 180f, 0f);
        }

        // Set animator walking
        if (animator != null)
            animator.SetBool(walkParam, true);
    }

    void HandleHeadSway()
    {
        if (headBone == null) return;

        float sway = Mathf.Sin(Time.time * headSwaySpeed) * headSwayAmount;
        headBone.localRotation = Quaternion.Euler(sway * 0.3f, sway, 0f);
    }

    void HandleTrunkSway()
    {
        if (trunkBone == null) return;

        float sway = Mathf.Sin(Time.time * trunkSwaySpeed) * trunkSwayAmount;
        trunkBone.localRotation = Quaternion.Euler(sway, 0f, sway * 0.5f);
    }

    void HandleSound()
    {
        if (player == null || mammothSound == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // Fade volume smoothly
        targetVolume = Mathf.InverseLerp(hearDistance, closeDistance, dist);
        currentVolume = Mathf.Lerp(currentVolume, targetVolume, fadeSpeed * Time.deltaTime);
        mammothSound.volume = currentVolume;

        // Trigger sound periodically
        roarTimer += Time.deltaTime;
        if (roarTimer >= roarInterval && dist <= hearDistance)
        {
            roarTimer = 0f;
            if (!mammothSound.isPlaying)
                mammothSound.Play();
        }

        if (dist > hearDistance)
            roarTimer = 0f;
    }
}
