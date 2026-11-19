using UnityEngine;
namespace Paper
{
    public interface IPickable
    {
        BoxCollider PickingCollider { get; }
        byte PaperAmount { get; }
        PaperType PaperType { get; }
        public void PickUp();
    }
}