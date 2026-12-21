using System.Reflection;
using FloodMaxAlgorithm.core;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
namespace FloodMaxAlgorithm
{
    class Program
    {
        public static void Main(string[] args)
        {

            Console.WriteLine("--Entry to Algorithm--");
            SimRunner simRunner = InitialiseFloodMaxExample(false);
            simRunner.StartSimulation(true, true);
            AlgorithmTester(10000);
        }

        public static void AlgorithmTester(int testTimes)
        {
            int maxUID;
            bool leaderFound;
            SimRunner testSimRunner;
            Console.WriteLine($"\n--BeginFloodMaxTest-- Iterations {testTimes}\n");
            for (int i = 0; i < testTimes; i++)
            {
                //re-initialise the values
                maxUID = -1;
                leaderFound = false;
                testSimRunner = InitialiseFloodMaxExample(true);
                testSimRunner.StartSimulation(false);
                //Find maxUID
                foreach (Node node in testSimRunner.SimManager.Nodes)
                {
                    if (node.FloodMaxElectionTask.UID > maxUID) maxUID = node.FloodMaxElectionTask.UID;
                }

                //Assert that ONLY the MaxUID task is leader.
                foreach (Node node in testSimRunner.SimManager.Nodes)
                {
                    if (node.FloodMaxElectionTask.IsLeader) leaderFound = true;
                    Debug.Assert(node.FloodMaxElectionTask.IsLeader && node.FloodMaxElectionTask.UID == maxUID && !leaderFound,
                     $"Test Run {i} failed, LeaderFound {leaderFound} Node {node.NodeName}  IsLeader {node.FloodMaxElectionTask.IsLeader} FloodMaxElectionTask UID {node.FloodMaxElectionTask.UID}");
                }
            }
            Console.WriteLine($"All {testTimes} Iterations Passed!\n");
        }
        public static SimRunner InitialiseFloodMaxExample(bool randomTasks)
        {
            Node node2 = new Node("Node2");
            node2.CreateFloodMaxElectionTask(2);
            Node node3 = new Node("Node3");
            node3.CreateFloodMaxElectionTask(3);
            Node node4 = new Node("Node4");
            node4.CreateFloodMaxElectionTask(4);
            Node node9 = new Node("Node9");
            node9.CreateFloodMaxElectionTask(9);
            Node node6 = new Node("Node6");
            node6.CreateFloodMaxElectionTask(6);
            Node node7 = new Node("Node7");
            node7.CreateFloodMaxElectionTask(7);
            //Fully Connected Network
            node2.DiscoverNeighbours(node3, node6, node7);
            node3.DiscoverNeighbours(node2, node4, node9, node6);
            node4.DiscoverNeighbours(node3, node9);
            node9.DiscoverNeighbours(node3, node4, node6);
            node6.DiscoverNeighbours(node9, node3, node2, node7);
            node7.DiscoverNeighbours(node2, node6);

            SimRunner simRunner = new SimRunner(2, 9, 3, randomTasks, node2, node3, node4, node9, node6, node7);
            return simRunner;
        }
    }
}