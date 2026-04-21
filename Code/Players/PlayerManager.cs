using System;
using Code.Entities;
using PmLib.Dependencies;
using UnityEngine;

namespace Code.Players
{
    public class PlayerManager : MonoBehaviour
    {
        [Inject] private Player _player;
        [SerializeField] private EntityFinderSO playerFinder;

        private void Awake()
        {
            playerFinder.SetEntity(_player);
        }
    }
}