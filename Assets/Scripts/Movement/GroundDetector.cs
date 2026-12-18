using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CapsuleCollider))]
public sealed class GroundDetector : MonoBehaviour
{
    private const float Skin = 0.001f;

    [SerializeField, Min(0)] private float _stepHeight = 0.3f;
    [SerializeField, Range(0, 89)] private float _slopeLimit = 35f;
    [SerializeField] private LayerMask _ground = 1;
    [SerializeField] private LayerMask _obstacles = 1;

    private CapsuleCollider _capsule;

    private void Awake()
    {
        if (!TryGetComponent(out _capsule) || !_capsule.enabled || _capsule.isTrigger)
            throw new InvalidOperationException($"{name} requires an enabled, solid CapsuleCollider.");

        if (_capsule.direction != 1 || transform.up != Vector3.up)
            throw new InvalidOperationException($"{name} requires an upright Y-axis capsule.");

        if (_ground.value == 0 || _obstacles.value == 0 ||
            ((_ground.value | _obstacles.value) & (1 << gameObject.layer)) != 0)
            throw new InvalidOperationException($"Set ground and obstacle masks on {name} and exclude its own layer.");

        if (!(_stepHeight >= 0f && _stepHeight < float.PositiveInfinity && _slopeLimit >= 0f && _slopeLimit < 90f))
            throw new InvalidOperationException($"Invalid step height or slope limit on {name}.");
    }

    public bool TryGetDestination(Vector3 position, Vector3 step, out Vector3 destination)
    {
        Vector3 scale = transform.lossyScale;
        float radius = _capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        float halfHeight = Mathf.Max(radius, _capsule.height * Mathf.Abs(scale.y) * 0.5f);
        float offset = halfHeight - radius;
        Vector3 center = position + transform.TransformVector(_capsule.center);
        Vector3 bottom = center - Vector3.up * offset;
        Vector3 top = center + Vector3.up * offset;
        destination = position;

        if (radius <= Skin)
            throw new InvalidOperationException($"Capsule radius on {name} is too small.");

        // Leave room for a step below the horizontal sweep.
        Vector3 lower = bottom + Vector3.up * Mathf.Min(_stepHeight, 2f * offset);
        float length = step.magnitude;

        if (length == 0f || Physics.CapsuleCast(lower, top, radius - Skin, step / length,
            length, _obstacles, QueryTriggerInteraction.Ignore))
            return false;

        float lift = _stepHeight + Skin;
        Vector3 origin = bottom + step + Vector3.up * lift;

        if (!Physics.SphereCast(origin, radius, Vector3.down, out RaycastHit hit,
            2f * lift, _ground, QueryTriggerInteraction.Ignore))
            return false;

        if (!IsWalkable(hit, bottom.y - radius))
            return false;

        Vector3 displacement = step + Vector3.up * (lift - hit.distance);

        // A sweep alone misses initial overlaps and low ceilings above a step.
        if (Physics.CheckCapsule(bottom + displacement, top + displacement, radius - Skin,
            _obstacles, QueryTriggerInteraction.Ignore))
            return false;

        destination = position + displacement;
        return true;
    }

    private bool IsWalkable(RaycastHit hit, float footHeight)
    {
        float minNormalY = Mathf.Cos(_slopeLimit * Mathf.Deg2Rad);

        if (hit.normal.y >= minNormalY)
            return true;

        // At an edge the sphere normal points towards its center. Sample the face just inside the edge.
        Vector3 inward = new Vector3(-hit.normal.x, 0f, -hit.normal.z);
        Vector3 origin = hit.point + inward.normalized * (2f * Skin);
        origin.y = footHeight + _stepHeight + Skin;

        Ray probe = new Ray(origin, Vector3.down);

        return hit.collider.Raycast(probe, out RaycastHit surface, 2f * (_stepHeight + Skin))
            && surface.normal.y >= minNormalY
            && Mathf.Abs(surface.point.y - hit.point.y) <= 4f * Skin;
    }
}
