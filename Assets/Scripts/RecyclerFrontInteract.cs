using System.Collections;
using UnityEngine;

public class RecyclerFrontInteract : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Assign Recycler_Lever_Pivot from the hierarchy")]
    public Transform leverPivot;

    [Tooltip("Assign the front face direction transform (or leave empty to use root)")]
    public Transform frontReference;

    [Header("Input Keys")]
    public KeyCode primaryKey = KeyCode.E;
    public KeyCode secondaryKey = KeyCode.Q;

    [Header("Lever Animation")]
    public float pullAngle = -65f;
    public float pullDuration = 0.45f;
    public float holdDuration = 0.6f;
    public bool autoReset = true;

    [Header("Front Cone Settings")]
    [Tooltip("1.0 = dead center front, 0.5 = 60-degree front cone, 0.0 = 180-degree front half")]
    [Range(0.2f, 0.95f)]
    public float minFrontDot = 0.55f;

    [Tooltip("Flip to true if the machine's front faces -Forward in Unity")]
    public bool invertForwardAxis = false;

    private Transform playerTransform;
    private bool isBusy = false;

    void Start()
    {
        if (frontReference == null)
            frontReference = transform;
    }

    void Update()
    {
        if (playerTransform == null || isBusy)
            return;

        if (Input.GetKeyDown(primaryKey) || Input.GetKeyDown(secondaryKey))
        {
            if (IsPlayerInFront())
            {
                StartCoroutine(PullLeverRoutine());
            }
        }
    }

    private bool IsPlayerInFront()
    {
        Vector3 machineForward = invertForwardAxis ? -frontReference.forward : frontReference.forward;
        machineForward.y = 0f;
        machineForward.Normalize();

        Vector3 dirToPlayer = playerTransform.position - frontReference.position;
        dirToPlayer.y = 0f;
        dirToPlayer.Normalize();

        // Returns true ONLY when the player is within the front cone (blocks sides & back)
        float dot = Vector3.Dot(machineForward, dirToPlayer);
        return dot >= minFrontDot;
    }

    private IEnumerator PullLeverRoutine()
    {
        isBusy = true;

        Quaternion startRot = Quaternion.Euler(0f, 0f, 0f);
        Quaternion downRot = Quaternion.Euler(pullAngle, 0f, 0f);

        // 1. Pull lever down
        float elapsed = 0f;
        while (elapsed < pullDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / pullDuration);
            leverPivot.localRotation = Quaternion.Slerp(startRot, downRot, t);
            yield return null;
        }
        leverPivot.localRotation = downRot;

        // Trigger recycling logic / shredder spin / energy cell spawn here
        OnRecyclerActivated();

        // 2. Hold and return lever up
        if (autoReset)
        {
            yield return new WaitForSeconds(holdDuration);
            elapsed = 0f;
            while (elapsed < pullDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, elapsed / pullDuration);
                leverPivot.localRotation = Quaternion.Slerp(downRot, startRot, t);
                yield return null;
            }
            leverPivot.localRotation = startRot;
        }

        isBusy = false;
    }

    private void OnRecyclerActivated()
    {
        Debug.Log("Master Recycler RE-01 activated from front!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerTransform = other.transform;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.transform == playerTransform)
            playerTransform = null;
    }
}
