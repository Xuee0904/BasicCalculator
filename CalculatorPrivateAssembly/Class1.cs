using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorPrivateAssembly
{

    public class BasicComputation
    {
        float num1;
        float num2;
        float answer;

        public static float Addition(float num1, float num2, float answer)
        {
            answer = num1 + num2;
            return answer;
        }

        public static float Subtraction(float num1, float num2, float answer)
        {
            answer = num1 - num2;
            return answer;
        }

        public static float Multiplication(float num1, float num2, float answer)
        {
            answer = num1 * num2;
            return answer;
        }

        public static float Division(float num1, float num2, float answer)
        {
            answer = num1 / num2;
            return answer;
        }
    }

}
