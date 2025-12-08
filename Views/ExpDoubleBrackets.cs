using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls.Embedding.Offscreen;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // ExpDoubleBrackets class inherits from the Question parent class
    public class ExpDoubleBrackets : Question
    {
        Random rnd = new Random();
        int a, b, c, d, q, r, s, negativeOrPositive, xCoefficient;

        string operatorInAnswer;

        string questionStarter = "Expand the double brackets: ";

        // function to generate an expanding the double brackets question and return the formatted question 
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

            // randomly generates the values for a, b, c, d
            // example of an expression in terms of a, b, c, d
            // (ax + b)(cx + d)

            // variables for bracket 1
            a = rnd.Next(-10, 10);
            a = ValueNot0(a);
            b = rnd.Next(1, 20);

            // variables for bracket 2
            c = rnd.Next(-10, 10);
            c = ValueNot0(c);
            d = rnd.Next(1, 20);

            negativeOrPositive = rnd.Next(0, 2);

            // decides whether or not to include the coefficient of x
            // 0 = 0 coefficient of x so a = 1, c = 1
            // 1 = 1 coefficient of x so c = 1
            // 2 = 1 coefficient of x so a = 1
            // 3 = 2 coefficients of x
            xCoefficient = rnd.Next(0, 4);

            string equationOperator;


            // question formatting based on randomisation of operator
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

        // generates the correct answer to the question 
        public override string GenerateAnswer()
        {
            // qx² + rx + s
            // (ax - b)(cx - d)
            // (ax + b)(cx + d)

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

        // creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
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
