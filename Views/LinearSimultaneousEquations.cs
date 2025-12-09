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

        public static string equationOperator;

        string questionStarter = "Find 𝒙 and 𝒚: ";

        // function to generate an expanding the brackets question and return the formatted question 
        // type of question:
        // ax + by = c and dx + ey = f

        static string negativeOrPositiveSign(int num)
        {
            if (num < 0)
            {
                equationOperator = "-";
            }
            else
            {
                equationOperator = "+";
            }

            return equationOperator;
        }
        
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

            // randomly generates the values for a, b, c, d, e, f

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

        // generates the correct answer to the question 
        public override string GenerateAnswer()
        {
            // correctly solves the x value 
            y = new Fraction((c * d) - (a * f), (b * d) - (a * e));

            // correctly solves the y value
            x = new Fraction((f * (int)y.Denominator) - (e * (int)y.Numerator), d * (int)y.Denominator);

            return $"𝒙 = {x}, 𝒚 = {y}";
        }

        // creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(),
                    $"𝒙 = {x + rnd.Next(-10, 10)}, 𝒚 = {y + rnd.Next(-10, 10)}", 
                    $"𝒙 = {x + rnd.Next(-10, 10)}, 𝒚 = {y + rnd.Next(-10, 10)}",
                    $"𝒙 = {x + rnd.Next(-10, 10)}, 𝒚 = {y + rnd.Next(-10, 10)}"];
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
