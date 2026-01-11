using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls.Embedding.Offscreen;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{

    // -----------------------------------------------------------------------------------------------
    // Class Name: ExpDoubleBrackets
    // Inherits: Question
    // Description: This class generates 'expand the double brackets' questions for the multiple choice quiz
    //              It randomly creates different questions, calculates the correct answer, and generates
    //              a set of answer options including common mistakes.
    // -----------------------------------------------------------------------------------------------

    public class ExpDoubleBrackets : Question
    {
        Random rnd = new Random();
        int a, b, c, d, q, r, s, negativeOrPositive, xCoefficient;

        string operatorInAnswer;

        string questionStarter = "Expand the double brackets: ";

        // -------------------------------------------------------------------------------
        // Function Name: GenerateQuestion
        // Abstract: Overrides the GenerateQuestion method from the Question base class
        // Inputs: none
        // Output: string - the formatted question string
        // Description: This function randomly generates an 'expand the double brackets' question by
        //              selecting random coefficients and a question type. It constructs the
        //              question string based on the selected type and returns it.
        //              Types of questions generated:
        //              (ax + b)(cx + d) => Ans: (a * c)x² + ((a * d) + (b * c))x + (b * d)
        // -------------------------------------------------------------------------------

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

            // Randomly generates the values for a, b, c, d
            // Example of an expression in terms of a, b, c, d
            
            // Variables for bracket 1
            a = rnd.Next(-10, 10);
            a = ValueNot0(a);
            b = rnd.Next(1, 20);

            // Variables for bracket 2
            c = rnd.Next(-10, 10);
            c = ValueNot0(c);
            d = rnd.Next(1, 20);

            negativeOrPositive = rnd.Next(0, 2);

            // Decides whether or not to include the coefficient of x
            // 0 = 0 coefficient of x so a = 1, c = 1
            // 1 = 1 coefficient of x so c = 1
            // 2 = 1 coefficient of x so a = 1
            // 3 = 2 coefficients of x
            xCoefficient = rnd.Next(0, 4);

            string equationOperator;


            // Question formatting based on randomisation of operator
            if (negativeOrPositive == 0)
            {
                equationOperator = "-";
            }
            else
            {
                equationOperator = "+";
            }

            switch (xCoefficient)
            {
                case 0:
                    return $"{questionStarter} (𝒙 {equationOperator} {b})(𝒙 {equationOperator} {d})";
                case 1:
                    return $"{questionStarter} ({a}𝒙 {equationOperator} {b})(𝒙 {equationOperator} {d})";
                case 2:
                    return $"{questionStarter} (𝒙 {equationOperator} {b})({c}𝒙 {equationOperator} {d})";
                case 3:
                    return $"{questionStarter} ({a}𝒙 {equationOperator} {b})({c}𝒙 {equationOperator} {d})";
                default:
                    return $"{questionStarter} (𝒙 {equationOperator} {b})(𝒙 {equationOperator} {d})";
            }
        }

        // Generates the correct answer to the question 
        public override string GenerateAnswer()
        {
            if (xCoefficient == 0)
            {
                q = 1;
                a = 1;
                c = 1;
            }
            else if (xCoefficient == 1)
            {
                q = a;
                c = 1;
            }
            else if (xCoefficient == 2)
            {
                q = c;
                a = 1;
            }
            else
            {
                q = a * c;
            }

            if (negativeOrPositive == 0)
            {
                r = -1 * ((a * d) + (b * c)); 
            }
            else
            {
                r = (a * d) + (b * c); 
            }

            if (r < 0)
            {
                operatorInAnswer = "-";
            }
            else
            {
                operatorInAnswer = "+";
            }
            
            s = b * d;

            if (r == 0)
            {
                return $"{q}𝒙² + {s}";
            }
            else
            {
                return $"{q}𝒙² {operatorInAnswer} {Math.Abs(r)}𝒙 + {s}";
            }
        }

        // Creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
        public override string[] AnswerOptions()
        {
            string inverseOfOperatorInAnswer;

            if (operatorInAnswer == "-")
            {
                inverseOfOperatorInAnswer = "+";
            }
            else
            {
                inverseOfOperatorInAnswer = "-";
            }

            return [GenerateAnswer(), 
                    $"{q}𝒙² {operatorInAnswer} {Math.Abs(Math.Abs(r) + Math.Abs(a * d))}𝒙 - {s}", 
                    $"{q}𝒙² {inverseOfOperatorInAnswer} {Math.Abs(Math.Abs(r) - Math.Abs(a * d))}𝒙 + {s}", 
                    $"{q}𝒙² {inverseOfOperatorInAnswer} {Math.Abs(Math.Abs(r) + Math.Abs(b * c))}𝒙 - {s}"];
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
