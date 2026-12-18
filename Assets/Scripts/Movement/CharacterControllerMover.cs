using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class CharacterControllerMover : Mover
{
    private CharacterController _controller;
    private float _verticalSpeed;

    protected override void Initialize()
    {
        if (!TryGetComponent(out _controller))
            throw new System.InvalidOperationException($"{name} requires a CharacterController.");
    }

    private void Update()
    {
        Move(transform.position, Time.deltaTime);
    }

    protected override void ApplyMovement(Vector3 step, float deltaTime)
    {
        if (_controller.isGrounded)
        {
            _verticalSpeed = 0f;

            if (_controller.slopeLimit < 90f)
                step.y = -step.magnitude * Mathf.Tan(_controller.slopeLimit * Mathf.Deg2Rad);
        }

        _verticalSpeed += Physics.gravity.y * deltaTime;
        step.y += _verticalSpeed * deltaTime;
        _controller.Move(step);
    }
}
