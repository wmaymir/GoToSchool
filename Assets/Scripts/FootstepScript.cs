using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(CharacterController))]
public class FootstepScript : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip[] footstepClips;
    [Range(0.8f, 1.2f)] public float minPitch = 0.9f;
    [Range(0.8f, 1.2f)] public float maxPitch = 1.1f;

    [Header("Footstep Length")]
    public float stepDistance = 1.5f;
    public LayerMask groundLayer;

    private AudioSource audioSource;
    private CharacterController controller;
    private Vector3 lastPosition;
    private float distanceTraveled;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        controller = GetComponent<CharacterController>();
        lastPosition = transform.position;
    }

    private void Update()
    {
        Vector3 currentPosition = transform.position;
        float frameDistance = Vector3.Distance(new Vector3(currentPosition.x, 0, currentPosition.z), new Vector3(lastPosition.x, 0, lastPosition.z));

        if (controller.isGrounded && frameDistance > 0.001f)
        {
            distanceTraveled += frameDistance;

            if (distanceTraveled >= stepDistance)
            {
                PlayFootstep();
                distanceTraveled = 0f;
            }
        }

        lastPosition = currentPosition;
    }

    private void PlayFootstep()
    {
        if (footstepClips.Length == 0) return;

        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clip);
    }
}
