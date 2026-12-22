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
            /*We initialise the class simrunner that runs the simulation with the FloodMaxExample
            provided in the PDF for the class 
            The variable is for the option of providing random task UIDs for the example configuration*/
            SimRunner simRunner = InitialiseFloodMaxExample(false);
            NetworkGenerator networkGenerator = new NetworkGenerator();
            networkGenerator.GenerateRandomNetwork(6, 4, true);
            //simRunner.StartSimulation(true, true);
            //AlgorithmTester(10000, true);
        }

        public static void AlgorithmTester(int testTimes, bool assignRandomTasks = false, int seed = -1, int minRandomUID = 1, int maxRandomUID = 1000)
        {
            int maxUID;
            bool leaderFound;
            SimRunner testSimRunner;
            Console.WriteLine($"\n--BeginFloodMaxTest-- Iterations {testTimes}\n");
            if (assignRandomTasks) Console.WriteLine($"--AssigningRandomTasks-- Seed {(seed == -1 ? "Random" : seed)} MinRandomUID {minRandomUID} MaxRandomUID {maxRandomUID}\n");
            for (int i = 0; i < testTimes; i++)
            {
                //re-initialise the values
                maxUID = -1;
                leaderFound = false;
                //Create a new simRunner each time in order to re-initialise every node and FloodMaxElectionTask
                testSimRunner = InitialiseFloodMaxExample(true);
                //Potentially assign random UIDs to FloodMaxElectionTasks
                if (assignRandomTasks)
                {
                    testSimRunner.SimManager.AssignRandomTasks(seed, minRandomUID, maxRandomUID);
                }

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
        public static SimRunner InitialiseFloodMaxExample(bool makeRandomTasks)
        {
            //Configure 6 nodes with UIDs 2,3,4,9,6,7 in clockwise order.
            Node node2 = new Node("Node2");
            node2.CreateFloodMaxElectionTask(2, 3);
            Node node3 = new Node("Node3");
            node3.CreateFloodMaxElectionTask(3, 3);
            Node node4 = new Node("Node4");
            node4.CreateFloodMaxElectionTask(4, 3);
            Node node9 = new Node("Node9");
            node9.CreateFloodMaxElectionTask(9, 3);
            Node node6 = new Node("Node6");
            node6.CreateFloodMaxElectionTask(6, 3);
            Node node7 = new Node("Node7");
            node7.CreateFloodMaxElectionTask(7, 3);
            //Supply the neigbours to each node based on the figure in the FloodMaxExample pdf
            node2.DiscoverNeighbours(node3, node6, node7);
            node3.DiscoverNeighbours(node2, node4, node9, node6);
            node4.DiscoverNeighbours(node3, node9);
            node9.DiscoverNeighbours(node3, node4, node6);
            node6.DiscoverNeighbours(node9, node3, node2, node7);
            node7.DiscoverNeighbours(node2, node6);

            //Initialise the simRunner instance with the network diameter and nodes
            SimRunner simRunner = new SimRunner(3, node2, node3, node4, node9, node6, node7);
            return simRunner;
        }
    }
}