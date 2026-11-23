using System;
using Paper;
using UnityEngine;

namespace Enviroment
{
    [RequireComponent(typeof(Collider))]
    public class DestroyZone : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if(!other.TryGetComponent(out IOrigami origami)) return;
            origami.DestroyObject();
        }
    }
}