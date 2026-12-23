using System;
using UnityEngine;

namespace SBS.Collisions
{
    public sealed class SBSSphereCollider : MonoBehaviour, ISphereCollider
    {
        [SerializeField] private float radius = 1;

        public Vector3 Center => transform.position;
        public float Radius => radius;
        public Vector3 Scale => transform.localScale;

        private void OnValidate()
        {
            if (radius <= 0)
                Debug.LogError("Radius must be greater than 0.");
        }

        private void Awake()
        {
            if (radius <= 0)
                radius = 1.0f;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(Center, radius);
        }
    }
}