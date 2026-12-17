using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class FloodMaxElectionTask
    {
        readonly int UID;
        private int _maxUID;
        private int _round;
        private int _networkDiameter;
        private bool _isLeader;

        public bool IsLeader { get => _isLeader; private set => _isLeader = value; }
        public FloodMaxElectionTask(int networkDiameter, int uid)
        {
            //Required in instantiation to know the max rounds performed, which is _networkDiameter rounds.
            _networkDiameter = networkDiameter;
            //Unique ID set on instantiation only
            UID = uid;
        }
        public void RunAlgorithm()
        {

        }
    }
}