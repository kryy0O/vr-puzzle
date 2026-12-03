using UnityEngine;

public class LeverDoorTrigger : MonoBehaviour
{
    [Header("Lever")]
    public HingeJoint leverHinge;

    [Header("Door")]
    public Transform doorTransform;
    public float doorOpenAngle = 120f;

    [Header("Trigger Logic")]
    public float openTriggerAngle = -5f;
    public float resetAngle = -2f;

    [Header("Audio")]
    public AudioClip doorOpenClip;
    public AudioClip doorCloseClip;
    public AudioSource leverAudioSource;

    private Quaternion doorClosedRot;
    private Quaternion doorOpenRot;
    private AudioSource doorAudio;

    private bool doorOpened = false;
    private bool leverLocked = false;
    private bool isReady = false;

    void Start()
    {
        // Auto-find components if they were left empty in the Inspector
        if (leverHinge == null) leverHinge = GetComponent<HingeJoint>();
        if (leverAudioSource == null) leverAudioSource = GetComponent<AudioSource>();

        if (leverHinge == null)
        {
            Debug.LogError("[LeverDoorTrigger] No HingeJoint assigned or found on " + name);
            return;
        }
        if (doorTransform == null)
        {
            Debug.LogError("[LeverDoorTrigger] Door Transform is not assigned on " + name);
            return;
        }

        doorAudio = doorTransform.GetComponent<AudioSource>();

        doorClosedRot = doorTransform.localRotation;
        doorOpenRot = doorClosedRot * Quaternion.Euler(0f, doorOpenAngle, 0f);

        isReady = true;
    }

    void Update()
    {
        if (!isReady) return;

        float angle = leverHinge.angle;

        // Lever movement sound
        if (leverAudioSource != null && leverAudioSource.clip != null)
        {
            if (Mathf.Abs(angle) > 2f && !leverAudioSource.isPlaying)
                leverAudioSource.Play();
            else if (Mathf.Abs(angle) <= 2f && leverAudioSource.isPlaying)
                leverAudioSource.Stop();
        }

        // Lever pulled past trigger angle -> toggle door once
        if (!leverLocked && angle < openTriggerAngle)
        {
            doorOpened = !doorOpened;
            doorTransform.localRotation = doorOpened ? doorOpenRot : doorClosedRot;
            PlayDoorSound(doorOpened ? doorOpenClip : doorCloseClip);
            leverLocked = true;
        }

        // Lever returned -> allow next toggle
        if (leverLocked && angle > resetAngle)
        {
            leverLocked = false;
        }
    }

    void PlayDoorSound(AudioClip clip)
    {
        if (doorAudio == null || clip == null) return;
        doorAudio.clip = clip;
        doorAudio.Play();
    }
}
