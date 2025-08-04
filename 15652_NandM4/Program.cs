using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15652_NandM4
{
    internal class Program
    {
        static Int32 n;
        static Int32 m;
        static Int32[] result;
        static StringBuilder sb = new StringBuilder();
        static void Main(string[] args)
        {
            String[] nm = Console.ReadLine().Split();
            n = Int32.Parse(nm[0]);
            m = Int32.Parse(nm[1]);
            result = new Int32[m];

            DFS(1, 0);

            Console.WriteLine(sb.ToString().TrimEnd());
        }

        static void DFS(Int32 start, Int32 depth)
        {
            if(depth == m)
            {
                for (Int32 i = 0; i < m; i++)
                    sb.Append(result[i] + " ");
                sb.AppendLine();
                return;
            }

            else
            {
                for(Int32 i = start; i <= n; i++)
                {
                    result[depth] = i;
                    DFS(i, depth + 1);
                }
            }
        }
    }
}
