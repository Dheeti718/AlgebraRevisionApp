using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls.Embedding.Offscreen;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // FactSingleBracket class inherits from the Question parent class
    public class FactIntoSingleBracket : Question
    {
        Random rnd = new Random();
        int a, b, c, d, questionType;

        public static string equationOperator;

        string questionStarter = "Factorise the equation: ";

        // function to generate a factorise the equation questions and return the formatted question 
        // types of questions:
        // abx + ac
        // abx² + acx
        // abx + acy + ad
        // abx² + acxy + adx
        // abx³ + acx²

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

            // randomly selects the question type to be displayed 
            switch (questionType)
            {
                case 0:
                    return $"{questionStarter} {a * b}𝒙 {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}";
                case 1:
                    return $"{questionStarter} {a * b}𝒙² {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}𝒙";
                case 2:
                    return $"{questionStarter} {a * b}𝒙 {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}𝒚 {negativeOrPositiveSign(a * d)} {Math.Abs(a * d)}";
                case 3:
                    return $"{questionStarter} {a * b}𝒙² {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}𝒙𝒚 {negativeOrPositiveSign(a * d)} {Math.Abs(a * d)}𝒙";
                case 4:
                    return $"{questionStarter} {a * b}𝒙³ {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}𝒙²";
                default:
                    return $"{questionStarter} {a * b}𝒙 {negativeOrPositiveSign(a * c)} {Math.Abs(a * c)}";
            }
        }

        // generates the correct answer to the question based on the type of question randomly chosen
        public override string GenerateAnswer()
        {
            if (questionType == 0)
            {
                return $"{a}({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)})";
            }
            else if (questionType == 1)
            {
                return $"{a}𝒙({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)})";
            }
            else if (questionType == 2)
            {
                return $"{a}({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚 {negativeOrPositiveSign(d)} {Math.Abs(d)})";
            }
            else if (questionType == 3)
            {
                return $"{a}𝒙({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚 {negativeOrPositiveSign(d)} {Math.Abs(d)})";
            }
            else
            {
                return $"{a}𝒙²({b}𝒙 {negativeOrPositiveSign(c)} {Math.Abs(c)})";
            }
        }

        // creates an array of the answer option containing the correct answer and 3 other answers generated through replicating common mistakes
        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(),
                    $"{c}({a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)})",
                    $"{b}𝒙({c}𝒙 {negativeOrPositiveSign(a)} {Math.Abs(a)})",
                    $"{d}({c}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(a)} {Math.Abs(a)})"];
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
