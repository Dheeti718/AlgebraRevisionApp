using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // LinearEquation class inherits from the Question parent class
    public class QuadraticEquation : Question
    {
        Random rnd = new Random();
        int n, m, b, c;

        string questionStarter = "Find the value(s) of 𝒙 in the linear equation: 𝒙²";

        // function to handle any of the below integers when 0
        public static int ValueNot0(int x)
        {
            if (x == 0)
            {
                return 1;
            }
            else return x;
        }

        // function to generate a quadratic eqaution solving question and return the formatted question 
        public override string GenerateQuestion()
        {
            // randomly generates the values for n and m

            n = rnd.Next(-10, 10);
            n = ValueNot0(n);
            m = rnd.Next(-10, 10);
            m = ValueNot0(m);

            b = m + n;
            c = m * n;

            static string FormatQuadratic(int b, int c, string eq)
            {
                // handles 'b'
                if (b > 0)
                {
                    eq += " + " + ((b == 1) ? "𝒙" : b + "𝒙");
                }
                else if (b < 0)
                {
                    eq += " - " + ((b == -1) ? "𝒙" : Math.Abs(b) + "𝒙");
                }

                // handles 'c'
                if (c > 0)
                {
                    eq += " + " + c;
                }
                else if (c < 0)
                {
                    eq += " - " + Math.Abs(c);
                }

                eq += " = 0";

                return eq;
            }

            return FormatQuadratic(b, c, questionStarter);
            
        }

        // generates the correct answer(s) to the question 
        public override string GenerateAnswer()
        {
            if ((0 - n) == (0 - m))
            {
                return $"{0 - n}";
            }
            else
            {
                return $"{0 - n} or {0 - m}";
            }
        }

        // creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
        public override string[] AnswerOptions()
        {
            int divider = rnd.Next(-10, 10);

            divider = ValueNot0(divider);

            return [GenerateAnswer(), 
                    $"{c / divider} or {divider / c}", 
                    $"{(0 - n) - rnd.Next(-10,10)} or {(0 - m) - rnd.Next(-10,10)}", 
                    $"{m - n} or {rnd.Next(-10, 10) - (n - m)}"];
        }

        internal void Show()
        {
            throw new NotImplementedException();
        }

        //$"{n - m} or {m - n}", $"{0 - (n - m)} or {1 - (m - n)}"

        // returns the question correctly formatted
        public override string questionTemplate
        {
            get { return GenerateQuestion(); }
        }

        // returns the correct answer
        public override string correctOption
        {
            get { return GenerateAnswer(); }
        }

        // returns the 4 options for the answer
        public override string[] answerOptions
        {
            get { return AnswerOptions(); }
        }
    }
}
