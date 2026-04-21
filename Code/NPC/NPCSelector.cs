using System;
using Code.Core.EventSystems;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Code.NPC
{
    public abstract class NPCSelector : MonoBehaviour
    {
        public UnityEvent OnSuccessBuyEvent;

        [SerializeField] protected GameEventChannelSO npcChannel;
        [SerializeField] protected GameEventChannelSO pointChannel;
        [SerializeField] protected GameEventChannelSO itemChannel;
        [SerializeField] protected InputReaderSO playerInput;

        [SerializeField] private float talkRadius;
        [SerializeField] private Transform offsetTrm;

        [SerializeField] private LayerMask playerLayerMask;

        [SerializeField] protected int defaultWantCoin = 5;
        
        protected bool _isActiveShop;
        protected bool _isActiveInShopFront;
        private Collider[] _results;

        protected virtual void Awake()
        {
            _results = new Collider[1];

            pointChannel.AddListener<SuccessBuyEvent>(HandleSuccessBuyEvent);
            pointChannel.AddListener<ClickBuyEvent>(HandleClickBuyEvent);
            npcChannel.AddListener<ClosePopupEvent>(HandleClosePopupEvent);
            playerInput.OnSelectPressed += HandleOpenNPCTalkPopup;
        }

        protected virtual void OnDestroy()
        {
            pointChannel.RemoveListener<SuccessBuyEvent>(HandleSuccessBuyEvent);
            pointChannel.RemoveListener<ClickBuyEvent>(HandleClickBuyEvent);
            npcChannel.RemoveListener<ClosePopupEvent>(HandleClosePopupEvent);
            playerInput.OnSelectPressed -= HandleOpenNPCTalkPopup;
        }

        private void LateUpdate()
        {
            if (_isActiveShop)
            {
                SelectKeyGuidActive(false);
                return;
            }
            
            if (CheckPlayerInRange() && !_isActiveInShopFront)
            {
                SelectKeyGuidActive(true);
                _isActiveInShopFront = true;
            }
            else if (!CheckPlayerInRange() && _isActiveInShopFront)
            {
                _isActiveInShopFront = false;
                SelectKeyGuidActive(false);
            }
        }

        private void SelectKeyGuidActive(bool isActive)
        {
            var evt = NPCEvents.SelectInNpcEvent;
            evt.isSelected = isActive;
            npcChannel.RaiseEvent(evt);
        }

        protected bool CheckPlayerInRange()
        {
            var col = Physics.OverlapSphereNonAlloc(offsetTrm.position, talkRadius, _results, playerLayerMask);

            return col > 0;
        }

        public void BuyEvent()
        {
            if (!_isActiveShop) return;

            var evt = PointEvents.BuyEvent;
            evt.wantCoin = defaultWantCoin;
            pointChannel.RaiseEvent(evt);
        }

        protected abstract void HandleSuccessBuyEvent(SuccessBuyEvent evt);

        private void HandleClickBuyEvent(ClickBuyEvent evt)
        {
            BuyEvent();
        }

        private void HandleClosePopupEvent(ClosePopupEvent evt)
        {
            _isActiveShop = false;
            playerInput.EnablePlayerInput(true);
        }

        protected abstract void HandleOpenNPCTalkPopup();

        protected void ChangePlayerInputEnable(bool enable)
        {
            playerInput.EnablePlayerInput(enable);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            if (offsetTrm == null) return;

            Gizmos.DrawWireSphere(offsetTrm.position, talkRadius);
        }
    }
}