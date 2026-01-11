using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // -----------------------------------------------------------------------------------------------
    // Class Name: LinearEquation
    // Inherits: Question
    // Description: This class generates questions, answers and answer options for the 'Linear Equations' topic.
    //              It creates linear equation solving questions in the form of 'mx + c = y', generates the correct answer,
    //              and provides multiple choice options including common mistakes.
    // -----------------------------------------------------------------------------------------------

    public class LinearEquation : Question
    {
        Random rnd = new Random();
        int y, m, c, negativeOrPositive ;

        string questionStarter = "Find the value of 𝒙 in the linear equation: ";

        // --------------------------------------------------------------------------------
        // Function Name: GenerateQuestion
        // Abstract: Overrides the GenerateQuestion method from the Question base class
        // Inputs: none
        // Output: string - the formatted question string
        // Description: This function randomly generates a linear equation solving question by
        //              selecting random coefficients and a question type. It constructs the
        //              question string based on the selected type and returns it.
        //              Types of questions generated:
        //              mx + c = y
        //              mx - c = y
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

            // Randomly generates the values for y, m and c

            y = rnd.Next(-100, 100);
            y = ValueNot0(y);
            m = rnd.Next(-10, 10);
            m = ValueNot0(m);
            c = rnd.Next(1, 50);

            negativeOrPositive = rnd.Next(0, 2);
            
            // Question formatting based on if the question is addition or subtraction
            if (negativeOrPositive == 0)
            {
                return $"{questionStarter} {m}𝒙 - {c} = {y}";
            }
            else
            {
                return $"Find the value of 𝒙 in the linear equation: {m}𝒙 + {c} = {y}";
            }
        }

        // Generates the correct answer to the question 
        public override string GenerateAnswer()
        {
            Fraction ans;

            if (negativeOrPositive == 0)
            {
                ans = new Fraction(y + c, m);
            }
            else
            {
                ans = new Fraction(y - c, m);
            }
            
            return Convert.ToString(ans);
        }

        // Creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(), 
                    Convert.ToString(new Fraction(y, m) + c), 
                    Convert.ToString(new Fraction(m, y) + c), 
                    Convert.ToString(new Fraction(y, m) - c)];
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
