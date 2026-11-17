using UnityEngine;

namespace Paper.Crafting
{
    [CreateAssetMenu(fileName = "Origami", menuName = "Data/Origami", order = 1)]
    public class OrigamiData : ScriptableObject
    {
        [field: SerializeField]public Sprite Icon { get; private set; }
        [field: SerializeField]public string Title { get; private set; }
        [field: SerializeField] public int Price { get; private set; } // Paper count
        [field: SerializeField] public GameObject CraftableObject { get; private set; }
    }
}