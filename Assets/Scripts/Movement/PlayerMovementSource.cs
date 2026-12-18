using System;
using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler))]
public sealed class PlayerMovementSource : MovementSource
{
    private PlayerInputHandler _input;

    private void Awake()
    {
        if (!TryGetComponent(out _input))
            throw new InvalidOperationException($"{name} requires a PlayerInputHandler.");
    }

    public override MovementCommand GetMovement(Vector3 position)
    {
        return MovementCommand.FromInput(_input.MoveInput);
    }
}
