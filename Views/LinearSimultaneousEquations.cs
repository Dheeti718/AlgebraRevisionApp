using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls.Embedding.Offscreen;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // SimultaneousEquations class inherits from the Question parent class
    public class LinearSimultaneousEquations : Question
    {
        Random rnd = new Random();
        int a, b, c, d, e, f;
        Fraction x, y;

        string questionStarter = "Find 𝒙 and 𝒚: ";

        // --------------------------------------------------------------------------------
        // Function Name: GenerateQuestion
        // Abstract: Overrides the GenerateQuestion method from the Question base class
        // Inputs: none
        // Output: string - the formatted question string
        // Description: This function randomly generates a 'linear simultaneous equations' question by
        //              selecting random coefficients. It constructs the question string based on the
        //              selected type and returns it.
        //              Types of questions generated:
        //              ax + by = c
        //              dx + ey = f
        // --------------------------------------------------------------------------------
        
        public override string GenerateQuestion()
        {
            // --------------------------------------------------------------------------------
            // Function Name: ValueNot0
            // Inputs: int x - the randomly generated integer
            // Output: int - the adjusted integer ensuring it is not 0, 1, or -1
            // Description: This function checks if the input integer is 0, 1, or
            //              -1. If it is, the function returns 2 to avoid trivial cases
            //              in the generated questions. Otherwise, it returns the original integer.
            // --------------------------------------------------------------------------------

            static int ValueNot0(int x)
            {
                if (x == 0 || x == 1 || x == -1)
                {
                    return 2;
                }
                else return x;
            }

            // Randomly generates the values for a, b, c, d, e, f

            a = rnd.Next(-10, 10);
            a = ValueNot0(a);

            b = rnd.Next(-10, 10);
            b = ValueNot0(b);

            c = rnd.Next(-20, 20);
            c = ValueNot0(c);

            d = rnd.Next(-10, 10);
            d = ValueNot0(d);

            e = rnd.Next(-10, 10);
            e = ValueNot0(e);

            f = rnd.Next(-20, 20);
            f = ValueNot0(f);

            return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 = {c} and {d}𝒙 {negativeOrPositiveSign(e)} {Math.Abs(e)}𝒚 = {f}";
        }

        // --------------------------------------------------------------------------------
        // Function Name: GenerateAnswer
        // Abstract: Overrides the GenerateAnswer method from the Question base class
        // Inputs: none
        // Output: string - the formatted answer string
        // Description: This function calculates the correct values of 𝒙 and
        //              𝒚 for the generated simultaneous equations using the
        //              elimination method. It returns the answer as a formatted string.
        // --------------------------------------------------------------------------------

        public override string GenerateAnswer()
        {
            // correctly solves the x value 
            y = new Fraction((c * d) - (a * f), (b * d) - (a * e));

            // correctly solves the y value
            x = new Fraction((f * (int)y.Denominator) - (e * (int)y.Numerator), d * (int)y.Denominator);

            return $"𝒙 = {x}, 𝒚 = {y}";
        }

        // --------------------------------------------------------------------------------
        // Function Name: AnswerOptions
        // Abstract: Overrides the AnswerOptions method from the Question base class
        // Inputs: none
        // Output: string[] - an array of answer options
        // Description: This function generates an array of answer options
        //              including the correct answer and three common mistakes.
        // --------------------------------------------------------------------------------

        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(),
                    $"𝒙 = {x + rnd.Next(-10, 10)}, 𝒚 = {y + rnd.Next(-10, 10)}", 
                    $"𝒙 = {x + rnd.Next(-10, 10)}, 𝒚 = {y + rnd.Next(-10, 10)}",
                    $"𝒙 = {x + rnd.Next(-10, 10)}, 𝒚 = {y + rnd.Next(-10, 10)}"];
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
