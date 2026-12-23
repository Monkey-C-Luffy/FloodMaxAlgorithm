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
            provided in the PDF for the class */
            SimRunner simRunner = InitialiseFloodMaxExample(true);
            simRunner.StartSimulation(true, true);

            AlgorithmTester(1000000, true);
            Console.WriteLine("--Algorithm End Press Enter to exit program--");
            Console.ReadLine();
        }

        public static void AlgorithmTester(int testTimes, bool assignRandomTasks = false, int seed = -1, int minRandomUID = 1, int maxRandomUID = 1000)
        {
            int maxUID;
            int leadersCount = 0;
            SimRunner testSimRunner;
            Console.WriteLine($"\n--BeginFloodMaxTest-- Iterations {testTimes}\n");
            if (assignRandomTasks) Console.WriteLine($"--AssigningRandomTasks-- Seed {(seed == -1 ? "Random" : seed)} MinRandomUID {minRandomUID} MaxRandomUID {maxRandomUID}\n");
            for (int i = 0; i < testTimes; i++)
            {
                //re-initialise the values
                maxUID = -1;
                leadersCount = 0;
                //Create a new simRunner each time in order to re-initialise every node and FloodMaxElectionTask
                testSimRunner = InitialiseFloodMaxExample();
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

                    //Define the Assertion
                    //I assert 1.The value IsLeader is trully correct, that means the task contains the maxUID
                    //2. There are no duplicate leaders, more than one can't exist
                    Debug.Assert((node.FloodMaxElectionTask.UID == node.FloodMaxElectionTask.MaxUID) == node.FloodMaxElectionTask.IsLeader,
                     $"Test Run {i} failed, Node {node.NodeName}  IsLeader {node.FloodMaxElectionTask.IsLeader} FloodMaxElectionTask UID {node.FloodMaxElectionTask.UID}");

                    if (node.FloodMaxElectionTask.IsLeader) leadersCount += 1;
                    //Check for duplicate leader found
                    Debug.Assert(leadersCount <= 1, $"Test run {i} failed,Node {node.NodeName}  IsLeader {node.FloodMaxElectionTask.IsLeader} FloodMaxElectionTask UID {node.FloodMaxElectionTask.UID}, more than one leader elected!");
                }
            }
            Console.WriteLine($"All {testTimes} Iterations Passed!\n");
        }
        public static SimRunner InitialiseFloodMaxExample(bool assignRandomTasks = false, int seed = -1, int minRandomUID = 1, int maxRandomUID = 1000)
        {
            //Configure 6 nodes with UIDs 2,3,4,9,6,7 in clockwise order.
            Node node2 = new Node("Node2");

            Node node3 = new Node("Node3");

            Node node4 = new Node("Node4");

            Node node9 = new Node("Node9");

            Node node6 = new Node("Node6");

            Node node7 = new Node("Node7");


            //Supply the neigbours to each node based on the figure in the FloodMaxExample pdf
            node2.DiscoverNeighbours(node3, node6, node7);
            node3.DiscoverNeighbours(node2, node4, node9, node6);
            node4.DiscoverNeighbours(node3, node9);
            node9.DiscoverNeighbours(node3, node4, node6);
            node6.DiscoverNeighbours(node9, node3, node2, node7);
            node7.DiscoverNeighbours(node2, node6);

            //Initialise the simRunner instance with the network diameter and nodes
            SimRunner simRunner = new SimRunner(3, node2, node3, node4, node9, node6, node7);
            if (assignRandomTasks) simRunner.SimManager.AssignRandomTasks(seed, minRandomUID, maxRandomUID);
            else
            {
                node2.CreateFloodMaxElectionTask(2, 3);
                node3.CreateFloodMaxElectionTask(3, 3);
                node4.CreateFloodMaxElectionTask(4, 3);
                node9.CreateFloodMaxElectionTask(9, 3);
                node6.CreateFloodMaxElectionTask(6, 3);
                node7.CreateFloodMaxElectionTask(7, 3);
            }
            return simRunner;
        }
    }
}