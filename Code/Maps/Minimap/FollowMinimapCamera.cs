using System;
using Code.Players;
using PmLib.Dependencies;
using UnityEngine;

namespace Code.Maps.Minimap
{
    public class FollowMinimapCamera : MonoBehaviour
    {
        [SerializeField] private float height = 10f;
        [Inject] private Player _player;
        private Transform _targetTrm;

        private void Awake()
        {
            _targetTrm = _player.transform;
        }

        private void LateUpdate()
        {
            Vector3 newPos = new Vector3(_targetTrm.position.x, height, _targetTrm.position.z);
            transform.position = newPos;
        }
    }
}