using UnityEngine;

public class PteranodonRoar : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource roarSound;

    [Header("Distance")]
    public float triggerDistance = 8f;

    [Header("Cooldown")]
    public float roarCooldown = 10f;

    private Transform player;
    private float timer;

    void Start()
    {
        GameObject playerObj = GameObject.Find("XR Origin (VR)");

        if (playerObj != null)
            player = playerObj.transform;

        timer = roarCooldown;

        if (roarSound != null)
        {
            roarSound.playOnAwake = false;
            roarSound.loop = false;
            roarSound.spatialBlend = 1f;
        }
    }

    void Update()
    {
        if (player == null || roarSound == null)
            return;

        timer += Time.deltaTime;

        float distance =
            Vector3.Distance(transform.position, player.position);

        if (distance <= triggerDistance &&
            timer >= roarCooldown)
        {
            roarSound.Play();

            timer = 0f;
        }
    }
}