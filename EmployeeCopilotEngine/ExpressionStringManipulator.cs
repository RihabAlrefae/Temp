using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCopilotEngine
{
    public static class ExpressionStringManipulator
    {
        // Extension method to reverse a string
        public static string CleanString(this string str)
        {
            str = str.Replace("أ", "ا").Replace("ة","ه").Replace("إ","ا").Replace("ي","ى");

            return str;
        }
    }
}
