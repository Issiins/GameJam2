using System;
using Paper;
using UnityEngine;

namespace Enviroment
{
    public class Water : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out IOrigami origami)) return;
            var data = origami.paperData;
            if(!data.IsBreakable) return;
            if(data.IsFloating) return;
            origami.DestroyObject();
        }
    }
}