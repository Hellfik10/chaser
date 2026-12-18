using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(GroundDetector))]
public sealed class RigidbodyMover : Mover
{
    private Rigidbody _body;
    private GroundDetector _detector;

    protected override void Initialize()
    {
        if (!TryGetComponent(out _body) || !TryGetComponent(out _detector))
            throw new InvalidOperationException($"{name} requires a Rigidbody and GroundDetector.");

        if (!_body.isKinematic || _body.useGravity)
            throw new InvalidOperationException($"{name} requires a kinematic Rigidbody with gravity disabled.");
    }

    private void FixedUpdate()
    {
        Move(_body.position, Time.fixedDeltaTime);
    }

    protected override void ApplyMovement(Vector3 step, float deltaTime)
    {
        if (step != Vector3.zero && _detector.TryGetDestination(_body.position, step, out Vector3 destination))
            _body.MovePosition(destination);
    }
}
