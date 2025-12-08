using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls.Embedding.Offscreen;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // ExpSingleBrackets class inherits from the Question parent class
    public class ExpSingleBracket : Question
    {
        Random rnd = new Random();
        int a, b, c, d, questionType;

        public static string equationOperator;

        string questionStarter = "Expand the brackets: ";

        // function to generate an expanding the brackets question and return the formatted question 
        // types of questions:
        // a(bx + c)
        // ax(bx + c)
        // a(bx + cy + d)
        // ax(bx + cy + d)
        // ax²(bx + c)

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

            // randomly generates the values for a, b, c, d

            a = rnd.Next(-10, 10);
            a = ValueNot0(a);

            b = rnd.Next(-10, 10);
            b = ValueNot0(b);

            c = rnd.Next(-10, 10);
            c = ValueNot0(c);

            d = rnd.Next(-10, 10);
            d = ValueNot0(d);

            switch (questionType)
            {
                case 0:
                    return $"{questionStarter} {a}({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)})";
                case 1:
                    return $"{questionStarter} {a}𝒙({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)})";
                case 2:
                    return $"{questionStarter} {a}({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚 {negativeOrPositiveSign(d)} {Math.Abs(d)})";
                case 3:
                    return $"{questionStarter} {a}𝒙({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚 {negativeOrPositiveSign(d)} {Math.Abs(d)})";
                case 4:
                    return $"{questionStarter} {a}𝒙²({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)})";
                default:
                    return $"{questionStarter} {a}({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)})";
            }
        }

        // generates the correct answer to the question 
        public override string GenerateAnswer()
        {
            if (questionType == 0)
            {
                return $"{a * b}𝒙 {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}";
            }
            else if (questionType == 1)
            {
                return $"{a * b}𝒙² {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}𝒙";
            }
            else if (questionType == 2)
            {
                return $"{a * b}𝒙 {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}𝒚 {negativeOrPositiveSign(a * d)} {Math.Abs(a * d)}";
            }
            else if (questionType == 3)
            {
                return $"{a * b}𝒙² {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}𝒙𝒚 {negativeOrPositiveSign(a * d)} {Math.Abs(a * d)}𝒙";
            }
            else
            {
                return $"{a * b}𝒙³ {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}𝒙²";
            }
        }

        // creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(),
                    $"{a * c}𝒙 {negativeOrPositiveSign(a * b)} {Math.Abs(a * b)}", 
                    $"{b * c}𝒙² {negativeOrPositiveSign(a * b)} {Math.Abs(a * b)}𝒙",
                    $"{a * c}𝒙 {negativeOrPositiveSign(a * b)} {Math.Abs(a * d)}𝒚 {negativeOrPositiveSign(a * b)} {Math.Abs(a * b)}"];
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
