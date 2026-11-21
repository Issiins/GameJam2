using UnityEngine;
namespace Paper
{
    public interface IPickable
    {
        BoxCollider PickingCollider { get; }
        MeshRenderer ObjectRenderer { get; }
        byte PaperAmount { get; set; }
        PaperType PaperType { get; }
        public void PickUp();
    }
}