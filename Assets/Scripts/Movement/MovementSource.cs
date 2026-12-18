using UnityEngine;

[DisallowMultipleComponent]
public abstract class MovementSource : MonoBehaviour
{
    public abstract MovementCommand GetMovement(Vector3 position);
}
