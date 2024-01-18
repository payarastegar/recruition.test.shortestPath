using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    class FileApi
    {
        public static Dictionary<string, int> GetInputs(string path, string fileName, out int len)
        {
            len = 0;
            Dictionary<string, int> route = new Dictionary<string, int>();
            string fullPath = Path.Combine(path, fileName);
            bool line1 = true;
            using (StreamReader sr = File.OpenText(fullPath))
            {
                string s;
                while ((s = sr.ReadLine()) != null)
                {
                    if (line1)
                    {
                        len = int.Parse(s);
                        line1 = false;
                    }
                    else
                    {
                        string[] splitedInput = s.Split();
                        route.Add(splitedInput[0], int.Parse(splitedInput[1]));
                    }
                }
            }
            return route;
        }
        public static void CreateOutput(string path, string fileName, string[] edges, int[] W)
        {
            string fullPath = Path.Combine(path, fileName);

            using (StreamWriter sw = File.CreateText(fullPath))
            {
                for (int i = 0; i < edges.Length; i++)
                {
                    sw.WriteLine(edges[i] + " " + W[i].ToString());
                }
            }
        }

        public static void CreateOutput(string path, string fileName, Dictionary<string, int> edges)
        {
            string fullPath = Path.Combine(path, fileName);

            using (StreamWriter sw = File.CreateText(fullPath))
            {
                foreach (var item in edges)
                {
                    sw.WriteLine(item.Key + " " + item.Value.ToString());
                }
            }
        }

        public static void CreateOutput(string path, string fileName, IOrderedEnumerable<KeyValuePair<string,int>> edges)
        {
            string fullPath = Path.Combine(path, fileName);

            using (StreamWriter sw = File.CreateText(fullPath))
            {
                foreach (var item in edges)
                {
                    sw.WriteLine(item.Key + " " + item.Value.ToString());
                }
            }
        }
    }
}
