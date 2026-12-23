using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace FloodMaxAlgorithm.core
{
    public class FloodMaxElectionTask
    {
        private int _maxUID;
        private int _round = 0;
        private int _networkDiameter;
        private bool _isLeader = false;
        private bool _isRunning = false;
        private bool newMaxUID = true;
        private HashSet<int> _otherMaxUIDs = new HashSet<int>();
        private Queue<string> _outboundTransmissionLog = new Queue<string>();
        private Queue<string> _inboundTransmissionLog = new Queue<string>();
        public readonly int UID;
        public readonly string ParentNodeName;
        public bool IsLeader { get => _isLeader; private set => _isLeader = value; }
        public int TotalTransmissionCount { get => _outboundTransmissionLog.Count + _inboundTransmissionLog.Count; }
        public bool IsRunning { get => _isRunning; private set => _isRunning = value; }
        public int MaxUID { get => _maxUID; private set => _maxUID = value; }

        public FloodMaxElectionTask(string parentNodeName, int uid, int networkDiameter)
        {
            //Get the parent node name for logging purposes
            ParentNodeName = parentNodeName;
            //Get the network diameter in order to be able to stop
            _networkDiameter = networkDiameter;
            //Unique ID set on instantiation only
            UID = uid;
            MaxUID = UID;

            //Initialise the outboundLog that helps record Outbound Messages
            _outboundTransmissionLog.Enqueue($"--OutboundTransmissionLog Instantiation-- ParentNode \"{ParentNodeName}\" FloodMaxElectionTask UID {UID}\n");

            //Initialise the inboundLog that helps record Inbound Messages
            _inboundTransmissionLog.Enqueue($"--InboundTransmissionLog Instantiation-- ParentNode \"{ParentNodeName}\" FloodMaxElectionTask UID {UID}\n");
        }
        public void RunElectionAlgorithm(List<Node> neighbours)
        {
            IsRunning = true;
            //Optimisation of newMaxUID, to reduce communication complexity.
            if (newMaxUID)
            {
                //Traverse node neigbours to send messages of our _maxUID
                foreach (Node neighbour in neighbours)
                {
                    SendMessage(neighbour.FloodMaxElectionTask, _round, MaxUID);
                }
            }
            //Increment round now that algorithm has been run once for this node
            _round++;


            //After each neighbour has been sent a message of our _maxUID, we compare our _maxUID with all the other UIDs we gathered so far,
            //The max of those two, is our new _maxUID.
            if (_otherMaxUIDs.Count > 0)
            {
                int potentialMaxUID = Math.Max(MaxUID, _otherMaxUIDs.Max());
                if (MaxUID != potentialMaxUID)
                {
                    newMaxUID = true;
                    MaxUID = potentialMaxUID;
                }
                else
                {
                    newMaxUID = false;
                }
            }

            //Check if we have reached round == _networkDiameter
            if (_round == _networkDiameter)
            {
                //The value of IsLeader will be the result of the condition
                //We essentially test if this nodes UID is the _maxUID gathered from all other nodes.
                IsLeader = MaxUID == UID;
                //Notify that this task is not running anymore
                IsRunning = false;
            }
        }
        private void SendMessage(FloodMaxElectionTask neighbourTask, int round, int maxUID)
        {
            //Implied sending, we record the message send in our outbound log
            _outboundTransmissionLog.Enqueue($"--Outbound Message-- Round: {round} Source: Node {ParentNodeName} FloodMaxElectionTask UID {UID}  MaxUID {maxUID} | Destination: Node {neighbourTask.ParentNodeName} FloodMaxElectionTask UID {neighbourTask.UID}\n");
            //Essentially skipping actual sending and making it so each neighbour gets to instantly receive our _maxUID
            //We invoke the ReceveMessage of the neighbour in order to send them OUR(this instance of FloodMaxElectionTask) _maxUID.
            neighbourTask.ReceiveMessage(this, maxUID, round);
        }
        public void ReceiveMessage(FloodMaxElectionTask task, int maxUID, int round)
        {
            //Implied receiving, we record the message received in our inbound log
            _inboundTransmissionLog.Enqueue($"--Inbound Message-- Round: {round} Source: Node {task.ParentNodeName} FloodMaxElectionTask UID {task.UID} MaxUID {maxUID} | Destination: Node {ParentNodeName} FloodMaxElectionTask UID {UID}\n");
            //We add the maxUID we received in our _otherUIDs HashSet, we use a hashset so it keeps unique values.
            _otherMaxUIDs.Add(maxUID);
        }
        public void ProduceStatistics()
        {
            string statString = "";
            //Counts are -1 because we set an initialisation log for the logs.
            int inboundTransmissionCount = _inboundTransmissionLog.Count - 1;
            int outboundTransmissionCount = _outboundTransmissionLog.Count - 1;

            statString += "--OutboundTransmissionLog--\n";
            //Iterate through the OutboundTransmission Queue to consume all log messages into statString
            while (_outboundTransmissionLog.Count > 0)
            {
                statString += _outboundTransmissionLog.Dequeue();
            }
            statString += $"OutboundTransmissionCount: {outboundTransmissionCount}\n";

            statString += "--InboundTransmissionLog--\n";
            //Iterate through the InboundTransmission Queue to consume all log messages into statString
            while (_inboundTransmissionLog.Count > 0)
            {
                statString += _inboundTransmissionLog.Dequeue();
            }
            statString += $"InboundTransmissionCount: {inboundTransmissionCount}\n";

            //Print the statString for this FloodMaxElectionTask
            Console.WriteLine(statString);
        }
    }
}