using System;
using UnityEngine;

namespace Prototype
{
    public class GizmosDrawer : MonoBehaviour
    {
        public float Radius;
        private void OnDrawGizmos()
        {
            UnityEngine.Gizmos.color = Color.green;
            UnityEngine.Gizmos.DrawWireSphere(transform.position, Radius);
        }
    }
}
