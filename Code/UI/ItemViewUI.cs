using Code.Core.EventSystems;
using TMPro;
using UnityEngine;

namespace Code.UI
{
    public class ItemViewUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO saveChannel;
        [SerializeField] TextMeshProUGUI itemCountingText;
        
        private void Awake()
        {
            saveChannel.AddListener<SavePlayerItemCountEvent>(HandleUpdateItemCount);
        }
        
        private void OnDestroy()
        {
            saveChannel.RemoveListener<SavePlayerItemCountEvent>(HandleUpdateItemCount);
        }

        private void HandleUpdateItemCount(SavePlayerItemCountEvent evt)
        {
            itemCountingText.text = evt.playerItemCount.ToString();
        }
    }
}