using System;
using UnityEngine;

[DisallowMultipleComponent]
public abstract class Mover : MonoBehaviour
{
    [SerializeField, Min(0)] private float _speed = 5f;

    private MovementSource _source;

    private void Awake()
    {
        if (!TryGetComponent(out _source))
            throw new InvalidOperationException($"{name} requires a MovementSource.");

        if (_speed < 0f || float.IsNaN(_speed) || float.IsInfinity(_speed))
            throw new InvalidOperationException($"Invalid movement speed on {name}.");

        Initialize();
    }

    protected abstract void Initialize();

    protected void Move(Vector3 position, float deltaTime)
    {
        MovementCommand command = _source.isActiveAndEnabled
            ? _source.GetMovement(position)
            : default;

        ApplyMovement(command.GetStep(_speed * deltaTime), deltaTime);
    }

    protected abstract void ApplyMovement(Vector3 step, float deltaTime);
}
