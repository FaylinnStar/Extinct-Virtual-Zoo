using UnityEngine;

public class MegalodonBehaviour : MonoBehaviour
{
    [Header("Movement")]
    public float swimSpeed = 2f;
    public float circleRadius = 8f;
    public float swimHeight = 3f;
    public float rotationSpeed = 3f;

    [Header("Attack")]
    public float biteDistance = 5f;

    [Header("References")]
    public Animator animator;
    public AudioSource biteSound;

    private Transform player;
    private Vector3 centerPoint;
    private float angle;

    private string currentAnim = "";

    void Start()
    {
        centerPoint = transform.position;

        GameObject xr = GameObject.Find("XR Origin (VR)");

        if (xr != null)
            player = xr.transform;

        PlayAnimation("metarig|swim");
    }

    void Update()
    {
        Swim();

        if (player != null)
            HandleBehaviour();
    }

    void PlayAnimation(string animName)
    {
        if (currentAnim == animName)
            return;

        currentAnim = animName;
        animator.Play(animName);
    }

    void HandleBehaviour()
    {
        float distance =
            Vector3.Distance(transform.position, player.position);

        if (distance <= biteDistance)
        {
            PlayAnimation("metarig|bite");

            if (biteSound != null && !biteSound.isPlaying)
                biteSound.Play();
        }
        else
        {
            PlayAnimation("metarig|swim");

            if (biteSound != null && biteSound.isPlaying)
                biteSound.Stop();
        }
    }

    void Swim()
    {
        angle += swimSpeed * Time.deltaTime;

        float x = centerPoint.x + Mathf.Cos(angle) * circleRadius;
        float z = centerPoint.z + Mathf.Sin(angle) * circleRadius;

        Vector3 targetPos =
            new Vector3(x, centerPoint.y + swimHeight, z);

        Vector3 dir = targetPos - transform.position;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            swimSpeed * Time.deltaTime
        );

        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot =
                Quaternion.LookRotation(dir.normalized);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}