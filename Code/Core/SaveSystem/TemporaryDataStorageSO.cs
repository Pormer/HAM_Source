using UnityEngine;

namespace Code.Core.SaveSystem
{
    [CreateAssetMenu(fileName = "DataStorage", menuName = "SO/SaveSystem/TempData", order = 0)]
    public class TemporaryDataStorageSO : ScriptableObject
    {
        public int PlayerCoinCount { get; set; }
        public int PlayerAttackPower{ get; set; }
        public int PlayerHealth{ get; set; }
        public int PlayerItemCount{ get; set; }
    }
}