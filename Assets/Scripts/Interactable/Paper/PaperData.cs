using UnityEngine;

namespace Paper
{
    [CreateAssetMenu(fileName = "PaperData", menuName = "Data/Paper Data", order = 1)]
    public class PaperData : ScriptableObject
    {
        [field:SerializeField]public PaperType Type { get; private set; }
        [field:SerializeField]public float Mass { get; private set; }
        [field:SerializeField]public bool IsBreakable { get; private set; }
        [field:SerializeField]public bool IsFloating { get; private set; }
        [field:SerializeField]public Material Material { get; private set; }
        public override string ToString()
        {
            return $"Current selected data: {name}";
        }
    }
}