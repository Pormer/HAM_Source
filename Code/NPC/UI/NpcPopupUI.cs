using System;
using Code.Core.EventSystems;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Code.NPC.UI
{
    public abstract class NpcPopupUI : MonoBehaviour
    {
        public UnityEvent OnFailBuyEvent;

        [SerializeField] protected GameEventChannelSO pointChannel;
        [SerializeField] protected GameEventChannelSO npcChannel;

        [SerializeField] protected InputReaderSO playerInput;
        
        [SerializeField] protected Image npcPopupPanel;
        [SerializeField] protected TextMeshProUGUI wantCoinText;

        [SerializeField] private TextMeshProUGUI warningText;
        
        [Header("Select Key Guid")]
        [SerializeField] private Transform selectKeyGuidTrm;
        [SerializeField] private float selectKeyGuidMoveYOffset;
        
        private float _selectKeyGuidYPos;

        protected virtual void Awake()
        {
            playerInput.OnCancelPressed += HandleCancelUI;
            pointChannel.AddListener<FailBuyEvent>(HandleFailBuyEvent);
            npcChannel.AddListener<SelectInNpcEvent>(HandleSelectNpcEvent);
            npcPopupPanel.gameObject.SetActive(false);
            _selectKeyGuidYPos = selectKeyGuidTrm.position.y;
        }

        protected virtual void OnDestroy()
        {
            playerInput.OnCancelPressed -= HandleCancelUI;
            pointChannel.RemoveListener<FailBuyEvent>(HandleFailBuyEvent);
            npcChannel.RemoveListener<SelectInNpcEvent>(HandleSelectNpcEvent);
        }

        public void BuyEvent()
        {
            var evt = PointEvents.ClickBuyEvent;
            pointChannel.RaiseEvent(evt);
        }

        public virtual void ClosePopup()
        {
            npcPopupPanel.transform.DOScale(0, 0.5f).OnComplete(() =>
            {
                npcPopupPanel.gameObject.SetActive(false);
                var evt = NPCEvents.ClosePopupEvent;
                npcChannel.RaiseEvent(evt);
            });
        }
        
        private void HandleCancelUI()
        {
            ClosePopup();
        }

        protected virtual void HandleFailBuyEvent(FailBuyEvent evt)
        {
            OnFailBuyEvent?.Invoke();

            warningText.gameObject.SetActive(true);
            Vector3 strengthVec = new Vector3(2, 0, 2);
            warningText.transform.DOShakeRotation(0.5f, strengthVec).OnComplete(() =>
            {
                warningText.transform.rotation = Quaternion.identity;
                warningText.gameObject.SetActive(false);
            });
        }
        
        private void HandleSelectNpcEvent(SelectInNpcEvent evt)
        {
            if (evt.isSelected)
            {
                selectKeyGuidTrm.DOMoveY(_selectKeyGuidYPos + selectKeyGuidMoveYOffset, 0.5f);
            }
            else
            {
                selectKeyGuidTrm.DOMoveY(_selectKeyGuidYPos, 0.5f);
            }
        }
    }
}