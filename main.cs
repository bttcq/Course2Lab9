using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course2Lab9
{
    internal class main
    {
        public static void Main()
        {
            int[,] G;
            int numG, current;
            int[] dist;
            Random rand = new Random();

            Console.WriteLine("Введите количество вершин в графе: ");
            numG = Convert.ToInt32(Console.ReadLine());

            dist = new int[numG];
            G = new int[numG, numG];

            for (int i = 0; i < numG; i++)
            {
                dist[i] = -1;
                for (int j = i; j < numG; j++)
                {
                    G[i, j] = G[j, i] = (i == j ? 0 : rand.Next(0, 2));
                }
            }

            Console.WriteLine("\nСгенерированная матрица:");
            for (int i = 0; i < numG; i++)
            {
                for (int j = 0; j < numG; j++)
                {
                    Console.Write(G[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("Введите вершину, с которой начать обход в ширину: ");
             current = Convert.ToInt32(Console.ReadLine());
            
            BFSD(G, numG, dist, current);
        }

        public static void BFSD(int[,] G, int numG, int[] dist, int s)
        {
            Queue<int> q = new Queue<int>();
            dist[s] = 0;
            q.Enqueue(s);

            while (q.Count != 0)
            {
                int v = q.Dequeue();
                Console.Write(v + " ");

                for (int i = 0; i < numG; i++)
                {
                    if (G[v, i] == 1 && dist[i] == -1)
                    {
                        q.Enqueue(i);
                        dist[i] = dist[v] + 1;
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Расстояние от текущей вершины {s} до следующих вершин графа:");
            Console.WriteLine();
            for(int i = 0; i < numG; i++)
            {
                Console.Write(dist[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
