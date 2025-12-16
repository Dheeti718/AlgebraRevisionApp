using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // LinearEquation class inherits from the Question parent class
    public class LinearEquation : Question
    {
        Random rnd = new Random();
        int y, m, c, negativeOrPositive ;

        string questionStarter = "Find the value of 𝒙 in the linear equation: ";

        // function to generate a 'linear eqaution solving' question and return the formatted question
        // type of question:
        // mx + c = y

        public override string GenerateQuestion()
        {
            // function to handle any of the below integers when 0, 1 or -1

            static int ValueNot0(int x)
            {
                if (x == 0 || x == 1 || x == -1)
                {
                    return 2;
                }
                else return x;
            }

            // randomly generates the values for y, m and c

            y = rnd.Next(-100, 100);
            y = ValueNot0(y);
            m = rnd.Next(-10, 10);
            m = ValueNot0(m);
            c = rnd.Next(1, 50);

            negativeOrPositive = rnd.Next(0, 2);
            
            // question formatting based on if the question is addition or subtraction
            if (negativeOrPositive == 0)
            {
                return $"{questionStarter} {m}𝒙 - {c} = {y}";
            }
            else
            {
                return $"Find the value of 𝒙 in the linear equation: {m}𝒙 + {c} = {y}";
            }
        }

        // generates the correct answer to the question 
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

        // creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(), 
                    Convert.ToString(new Fraction(y, m) + c), 
                    Convert.ToString(new Fraction(m, y) + c), 
                    Convert.ToString(new Fraction(y, m) - c)];
        }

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
