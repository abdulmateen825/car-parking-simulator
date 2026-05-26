using UnityEngine;

public class CarController : MonoBehaviour
{
    public Rigidbody rb;
    public float speed = 10f;
    public float turnSpeed = 100f;

    [Header("Effects Settings")]
    public bool useEffects = true;
    public ParticleSystem rearLeftSmoke;
    public ParticleSystem rearRightSmoke;
    public TrailRenderer rearLeftTrail;
    public TrailRenderer rearRightTrail;

    // These are still used internally
    private bool forward;
    private bool backward;
    private bool left;
    private bool right;

    void Start()
    {
        // Ensure everything starts in an off state
        ToggleEffects(false);
    }

    void FixedUpdate()
    {
        if (forward)
            rb.MovePosition(rb.position + transform.forward * speed * Time.fixedDeltaTime);

        if (backward)
            rb.MovePosition(rb.position - transform.forward * speed * Time.fixedDeltaTime);

        if (left)
            transform.Rotate(Vector3.up * -turnSpeed * Time.fixedDeltaTime);

        if (right)
            transform.Rotate(Vector3.up * turnSpeed * Time.fixedDeltaTime);

        // Handle smoke and skid marks based on movement
        UpdateEffects();
    }

    private void UpdateEffects()
    {
        if (!useEffects)
        {
            ToggleEffects(false);
            return;
        }

        // If the player is pressing forward or backward, turn effects on
        if (forward || backward)
        {
            ToggleEffects(true);
        }
        else
        {
            ToggleEffects(false);
        }
    }

    private void ToggleEffects(bool state)
    {
        // Handle Particle Systems (Smoke)
        if (rearLeftSmoke != null)
        {
            if (state && !rearLeftSmoke.isPlaying) rearLeftSmoke.Play();
            else if (!state && rearLeftSmoke.isPlaying) rearLeftSmoke.Stop();
        }

        if (rearRightSmoke != null)
        {
            if (state && !rearRightSmoke.isPlaying) rearRightSmoke.Play();
            else if (!state && rearRightSmoke.isPlaying) rearRightSmoke.Stop();
        }

        // Handle Trail Renderers (Skid marks)
        if (rearLeftTrail != null) rearLeftTrail.emitting = state;
        if (rearRightTrail != null) rearRightTrail.emitting = state;
    }

    // --- These are the PUBLIC METHODS your buttons will call ---

    public void SetForward(bool value)   { forward = value; }
    public void SetBackward(bool value)  { backward = value; }
    public void SetLeft(bool value)      { left = value; }
    public void SetRight(bool value)     { right = value; }
}