using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{

    // -----------------------------------------------------------------------------------------------
    // Class Name: QuadraticEquation
    // Inherits: Question
    // Description: This class generates questions, answers, and answer options for the 'quadratic
    //              equation solving' question type.
    // -----------------------------------------------------------------------------------------------

    public class QuadraticEquation : Question
    {
        Random rnd = new Random();
        int n, m, b, c;

        string questionStarter = "Find the value(s) of 𝒙 in the linear equation: 𝒙²";

        // --------------------------------------------------------------------------------
        // Function Name: ValueNot0
        // Inputs: int x - the randomly generated integer
        // Output: int - the adjusted integer ensuring it is not 0, 1, or -1
        // Description: This function checks if the input integer is 0, 1, or
        //              -1. If it is, the function returns 2 to avoid trivial cases
        //              in the generated questions. Otherwise, it returns the original integer.
        // --------------------------------------------------------------------------------

        public static int ValueNot0(int x)
        {
            if (x == 0)
            {
                return 1;
            }
            else return x;
        }

        // -------------------------------------------------------------------------------
        // Function Name: GenerateQuestion
        // Abstract: Overrides the GenerateQuestion method from the Question base class
        // Inputs: none
        // Output: string - the formatted question string
        // Description: This function randomly generates a 'quadratic equation solving' question by
        //              selecting random coefficients. It constructs the question string based on
        //              the selected coefficients and returns it.
        // -------------------------------------------------------------------------------

        public override string GenerateQuestion()
        {
            // Randomly generates the values for n and m

            n = rnd.Next(-10, 10);
            n = ValueNot0(n);
            m = rnd.Next(-10, 10);
            m = ValueNot0(m);

            b = m + n;
            c = m * n;

            // --------------------------------------------------------------------------------
            // Function Name: FormatQuadratic
            // Inputs: int b - coefficient of x
            //         int c - constant term
            //         string eq - the initial part of the equation string
            // Output: string - the fully formatted quadratic equation string
            // Description: This function constructs the quadratic equation string in the form
            //              x² + bx + c = 0, handling the signs and coefficients appropriately.
            // --------------------------------------------------------------------------------

            static string FormatQuadratic(int b, int c, string eq)
            {
                // Handles 'b'
                if (b > 0)
                {
                    eq += " + " + ((b == 1) ? "𝒙" : b + "𝒙");
                }
                else if (b < 0)
                {
                    eq += " - " + ((b == -1) ? "𝒙" : Math.Abs(b) + "𝒙");
                }

                // Handles 'c'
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

        // -------------------------------------------------------------------------------
        // Function Name: GenerateAnswer
        // Abstract: Overrides the GenerateAnswer method from the Question base class
        // Inputs: none
        // Output: string - the formatted answer string
        // Description: This function calculates the correct answer for the generated
        //              quadratic equation question using the factors derived from the
        //              randomly generated coefficients and returns it as a string.
        // -------------------------------------------------------------------------------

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

        // -------------------------------------------------------------------------------
        // Function Name: AnswerOptions
        // Abstract: Overrides the AnswerOptions method from the Question base class
        // Inputs: none
        // Output: string[] - an array of answer option strings
        // Description: This function generates an array of answer options for the
        //              quadratic equation question, including the correct answer and
        //              three common mistake answers.
        // -------------------------------------------------------------------------------

        public override string[] AnswerOptions()
        {
            int divider = rnd.Next(-10, 10);

            divider = ValueNot0(divider);

            return [GenerateAnswer(), 
                    $"{c / divider} or {divider / c}", 
                    $"{(0 - n) - rnd.Next(-10,10)} or {(0 - m) - rnd.Next(-10,10)}", 
                    $"{m - n} or {rnd.Next(-10, 10) - (n - m)}"];
        }

        // Returns the question correctly formatted
        public override string questionTemplate
        {
            get { return GenerateQuestion(); }
        }

        // Returns the correct answer
        public override string correctOption
        {
            get { return GenerateAnswer(); }
        }

        // Returns the 4 options for the answer
        public override string[] answerOptions
        {
            get { return AnswerOptions(); }
        }
    }
}
