using System.Collections.Generic;
using UnityEngine;

namespace Script
{
    public class Command : MonoBehaviour
    {
        public int numOfTreatsInScene = 0;
        public List<Vector3> TreatPositions, hotSpots;
        [SerializeField] private Hand[] hands = new Hand[2];
        private TrainerBody trainerBody;
        
        
    }

}