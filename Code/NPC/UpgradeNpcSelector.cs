using System.Collections.Generic;
using Code.Core.EventSystems;
using Code.Core.StatSystem;
using Code.Entities;
using Code.Players;
using PmLib.Dependencies;
using UnityEngine;

namespace Code.NPC
{
    public class UpgradeNpcSelector : NPCSelector
    {
        private List<Object> _tempList;
        [SerializeField] private StatSO upgradeAttackStat;
        [SerializeField] private EntityFinderSO playerFinder;
        private Player _player;
        
        public int DefaultWantCoin
        {
            get => defaultWantCoin;
            set
            {
                defaultWantCoin = value;
                
                var evt = NPCEvents.UpdateUpgradeValueEvent;
                evt.wantCoin = defaultWantCoin;
                evt.curAttackStatValue = (int)_player.GetCompo<EntityStatCompo>().GetStat(upgradeAttackStat).Value;
                npcChannel.RaiseEvent(evt);
            }
        }
        
        protected override void Awake()
        {
            base.Awake();
            
            _tempList = new List<Object>();
            _player = playerFinder.target as Player;
        }

        protected override void HandleSuccessBuyEvent(SuccessBuyEvent evt)
        {
            if (!_isActiveShop) return;
            
            _player.GetCompo<EntityStatCompo>().AddModifier(upgradeAttackStat, this, 10);

            DefaultWantCoin *= 2;

            OnSuccessBuyEvent?.Invoke();
        }

        protected override void HandleOpenNPCTalkPopup()
        {
            if (!CheckPlayerInRange()) return;

            _isActiveShop = true;

            ChangePlayerInputEnable(false);

            var evt = NPCEvents.OpenUpgradePopupEvent;
            evt.wantCoin = defaultWantCoin;
            evt.curAttackStatValue = (int)_player.GetCompo<EntityStatCompo>().GetStat(upgradeAttackStat).Value;
            npcChannel.RaiseEvent(evt);
        }
    }
}