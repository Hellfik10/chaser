using System;
using UnityEngine;

public readonly struct MovementCommand
{
    public Vector3 Direction { get; }
    public float MaxDistance { get; }

    private MovementCommand(Vector3 direction, float maxDistance)
    {
        if (float.IsNaN(maxDistance) || maxDistance < 0f)
            throw new ArgumentOutOfRangeException(nameof(maxDistance));

        Direction = direction;
        MaxDistance = maxDistance;
    }

    public static MovementCommand FromInput(Vector2 input)
    {
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        return new MovementCommand(direction.normalized, float.PositiveInfinity);
    }

    public static MovementCommand Towards(Vector3 position, Vector3 target, float stopDistance)
    {
        if (float.IsNaN(stopDistance) || stopDistance < 0f)
            throw new ArgumentOutOfRangeException(nameof(stopDistance));

        target.y = position.y;

        if (position.IsEnoughClose(target, stopDistance))
            return default;

        Vector3 offset = target - position;
        float distance = offset.magnitude;
        return new MovementCommand(offset / distance, distance - stopDistance);
    }

    public Vector3 GetStep(float distance)
    {
        if (float.IsNaN(distance) || float.IsInfinity(distance) || distance < 0f)
            throw new ArgumentOutOfRangeException(nameof(distance));

        return Direction * Mathf.Min(distance, MaxDistance);
    }
}
