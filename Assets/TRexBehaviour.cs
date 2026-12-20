using UnityEngine;

public class TRexBehaviour : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 2f;
    public float turnSpeed = 90f;
    public float patrolRadius = 8f;

    [Header("Roar")]
    public AudioSource roarSound;
    public float roarInterval = 6f;

    [Header("Animation")]
    public Animation animationComponent;
    public string walkAnimName = "01_Walk_02";
    public string roarAnimName = "Action";

    private float roarTimer = 0f;
    private bool isRoaring = false;
    private float roarDuration = 2f;
    private float roarElapsed = 0f;
    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;

        if (animationComponent == null)
            animationComponent = GetComponentInChildren<Animation>();

        PlayWalk();
    }

    void Update()
    {
        if (isRoaring)
        {
            roarElapsed += Time.deltaTime;
            if (roarElapsed >= roarDuration)
            {
                isRoaring = false;
                PlayWalk();
            }
            return; // don't move while roaring
        }

        // Walk forward
        transform.position += transform.forward * walkSpeed * Time.deltaTime;

        // If too far from start, turn around
        float distFromStart = Vector3.Distance(transform.position, startPosition);
        if (distFromStart >= patrolRadius)
        {
            transform.Rotate(0f, 180f, 0f);
        }

        // Roar timer
        roarTimer += Time.deltaTime;
        if (roarTimer >= roarInterval)
        {
            TriggerRoar();
            roarTimer = 0f;
        }
    }

    void TriggerRoar()
    {
        isRoaring = true;
        roarElapsed = 0f;

        if (roarSound != null)
            roarSound.Play();

        if (animationComponent != null && animationComponent[roarAnimName] != null)
            animationComponent.Play(roarAnimName);
    }

    void PlayWalk()
    {
        if (animationComponent != null && animationComponent[walkAnimName] != null)
            animationComponent.Play(walkAnimName);
    }
}