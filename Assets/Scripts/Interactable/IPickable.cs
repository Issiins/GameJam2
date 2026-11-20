using UnityEngine;
namespace Paper
{
    public interface IPickable
    {
        BoxCollider PickingCollider { get; }
        byte PaperAmount { get; set; }
        PaperType PaperType { get; }
        public void PickUp();
    }
}