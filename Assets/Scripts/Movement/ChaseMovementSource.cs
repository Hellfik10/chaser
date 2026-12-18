using System;
using UnityEngine;

public sealed class ChaseMovementSource : MovementSource
{
    [SerializeField] private Transform _target;
    [SerializeField, Min(0)] private float _stopDistance = 2f;

    private void Awake()
    {
        if (_target == null)
            throw new InvalidOperationException($"Assign a chase target on {name}.");

        if (_stopDistance < 0f || float.IsNaN(_stopDistance) || float.IsInfinity(_stopDistance))
            throw new InvalidOperationException($"Invalid stop distance on {name}.");
    }

    public override MovementCommand GetMovement(Vector3 position)
    {
        return MovementCommand.Towards(position, _target.position, _stopDistance);
    }
}
