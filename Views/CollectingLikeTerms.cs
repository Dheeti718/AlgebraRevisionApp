using System;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Embedding.Offscreen;
using Avalonia.Media;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // FactSingleBracket class inherits from the Question parent class
    public class CollectingLikeTerms : Question
    {
        Random rnd = new Random();
        int a, b, c, d, e, f, questionType;

        public static string equationOperator;

        string questionStarter = "Simplify the expression: ";

        // function to generate a 'collect the like terms' question and return the formatted question 
        // types of questions:
        // ax + by + cx + dy
        // ax + by + cz + dx + ey + fz
        // ax + bx² + cy + dx + ey
        // ax + by² + cy + dy² + ez
        // ax² + by² + cz + dx² + ez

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

            questionType = rnd.Next(0, 5);

            // randomly generates the values for a, b, c, d, e, f

            a = rnd.Next(-20, 20);
            a = ValueNot0(a);

            b = rnd.Next(-20, 20);
            b = ValueNot0(b);

            c = rnd.Next(-20, 20);
            c = ValueNot0(c);

            d = rnd.Next(-20, 20);
            d = ValueNot0(d);

            e = rnd.Next(-20, 20);
            e = ValueNot0(d);

            f = rnd.Next(-20, 20);
            f = ValueNot0(d);

            // randomly selects the question type to be displayed 

            switch (questionType)
            {
                case 0:
                // ax + by + cx + dy
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒙 {negativeOrPositiveSign(d)} {Math.Abs(d)}𝒚";
                case 1:
                // ax + by + cz + dx + ey + fz
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒛 {negativeOrPositiveSign(d)} {Math.Abs(d)}𝒙 {negativeOrPositiveSign(e)} {Math.Abs(e)}𝒚 {negativeOrPositiveSign(f)} {Math.Abs(f)}𝒛";
                case 2:
                // ax + bx² + cy + dx + ey
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒙² {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚 {negativeOrPositiveSign(d)} {Math.Abs(d)}𝒙 {negativeOrPositiveSign(e)} {Math.Abs(e)}𝒚";
                case 3:
                // ax + by² + cy + dy² + ez
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚² {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚 {negativeOrPositiveSign(d)} {Math.Abs(d)}𝒚² {negativeOrPositiveSign(e)} {Math.Abs(e)}𝒛";
                case 4:
                // ax² + by² + cz + dx² + ez
                    return $"{questionStarter} {a}𝒙² {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚² {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒛 {negativeOrPositiveSign(d)} {Math.Abs(d)}𝒙² {negativeOrPositiveSign(e)} {Math.Abs(e)}𝒛";
                default:
                // ax + by + cx + dy
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒙 {negativeOrPositiveSign(d)} {Math.Abs(d)}𝒚";
            } 
        }

        // generates the correct answer to the question based on the type of question randomly chosen
        public override string GenerateAnswer()
        {
            // ax + by + cx + dy
            if (questionType == 0)
            {
                return $"{a + c}𝒙 {negativeOrPositiveSign(b + e)} {Math.Abs(b + e)}𝒚";
            }
            // ax + by + cz + dx + ey + fz
            else if (questionType == 1)
            {
                return $"{a + d}𝒙 {negativeOrPositiveSign(b + e)} {Math.Abs(b + e)}𝒚 {negativeOrPositiveSign(c + f)} {Math.Abs(c + f)}𝒛";
            }
            // ax + bx² + cy + dx + ey
            else if (questionType == 2)
            {
                return $"{a + d}𝒙 {negativeOrPositiveSign(c + e)} {Math.Abs(c + e)}𝒚 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒙²";
            }
            // ax + by² + cy + dy² + ez
            else if (questionType == 3)
            {
                return $"{a}𝒙 {negativeOrPositiveSign(b + d)} {Math.Abs(b + d)}𝒚² {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚 {negativeOrPositiveSign(e)} {Math.Abs(e)}𝒛";
            }
            // ax² + by² + cz + dx² + ez
            else
            {
                return $"{a + d}𝒙² {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚² {negativeOrPositiveSign(c + e)} {Math.Abs(c + e)}𝒛";
            }
        }

        // creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(),
                    $"{a + d}𝒙 {negativeOrPositiveSign(b + c)} {Math.Abs(b + c)}𝒚",
                    $"{d + e}𝒙 {negativeOrPositiveSign(a + f)} {Math.Abs(a + f)}𝒚 {negativeOrPositiveSign(b + c)} {Math.Abs(b + c)}𝒛",
                    $"{a + e}𝒙 {negativeOrPositiveSign(b + c)} {Math.Abs(b + c)}𝒚² {negativeOrPositiveSign(c)} {Math.Abs(d + f)}𝒚 {negativeOrPositiveSign(d + f)} {Math.Abs(a)}𝒛",
            ];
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
