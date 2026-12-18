using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class PlayerInputHandler : MonoBehaviour
{
    private InputSystem _inputActions;
    private InputSystem.PlayerActions _playerActions;

    public event Action<Vector2> MoveInputChanged;

    public Vector2 MoveInput { get; private set; }

    private void Awake()
    {
        _inputActions = new InputSystem();
        _playerActions = _inputActions.Player;
    }

    private void OnEnable()
    {
        _playerActions.Move.performed += HandleMove;
        _playerActions.Move.canceled += HandleMove;
        _playerActions.Move.Enable();
    }

    private void OnDisable()
    {
        _playerActions.Move.Disable();
        _playerActions.Move.performed -= HandleMove;
        _playerActions.Move.canceled -= HandleMove;
    }

    private void OnDestroy()
    {
        _inputActions.Dispose();
    }

    private void HandleMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
        MoveInputChanged?.Invoke(MoveInput);
    }
}
