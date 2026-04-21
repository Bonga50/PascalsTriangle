using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace PascalsTriangle
{
    internal class PascalsTriangleSolution
    {
        public IList<IList<int>> Generate(int numRows)
        {

            List<IList<int>> result = new List<IList<int>>();
            

            for (int i = 0; i < numRows; i++) { 
                int l = 0; int r = 1;
                if (i == 0)
                {
                    result.Add(new List<int> { 1 });
                }
                else if (i == 1)
                {
                    result.Add(new List<int> { 1, 1 });
                }
                else {
                    IList<int> current = result.ElementAt(i - 1);
                    List<int> next = new List<int>();
                    next.Add(1);
                    while (r < current.Count) {

                        next.Add(current[r] + current[l]);
                        r++;
                        l++;
                    }
                    next.Add(1);
                    result.Add(next);
                }
                
            }

            return result;

        }
    }
}
