using System;
using UnityEngine;

namespace Paper
{
    public interface IOrigami : IPickable
    {
        PaperData paperData { get; }
        void SetPaperData(PaperData paperData, byte paperAmount);
        event Action<Collider> Removed;
    }
}