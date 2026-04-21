using System;
using UnityEngine;

namespace Code.Enemies
{
    public class WayPoints : MonoBehaviour
    {
        private WayPoint[] _wayPoints;

        public int Lenght => _wayPoints.Length;
        public Transform this[int index] => _wayPoints[index].transform;

        public void SetWayPoints(Transform wayPointCollectorTrm)
        {
            _wayPoints = GetComponentsInChildren<WayPoint>();
            transform.SetParent(wayPointCollectorTrm);
        }
    }
}