using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls.Embedding.Offscreen;
using Avalonia.Metadata;
using Fractions;

namespace AlgebraRevisionApp
{
    // ExpSingleBrackets class inherits from the Question parent class

    // -----------------------------------------------------------------------------------------------
    // Class Name: ExpSingleBracket
    // Inherits: Question
    // Description: This class generates 'expanding single bracket' questions for the multiple choice quiz
    //              It randomly creates different questions, calculates the correct answer, and generates
    //              a set of answer options including common mistakes.
    // -----------------------------------------------------------------------------------------------
    public class ExpSingleBracket : Question
    {
        Random rnd = new Random();
        int a, b, c, d, questionType;

        string questionStarter = "Expand the brackets: ";

        // -------------------------------------------------------------------------------
        // Function Name: GenerateQuestion
        // Abstract: Overrides the GenerateQuestion method from the Question base class
        // Inputs: none
        // Output: string - the formatted question string
        // Description: This function randomly generates an 'expanding single bracket' question by
        //              selecting random coefficients and a question type. It constructs the
        //              question string based on the selected type and returns it.
        //              Types of questions:
        //              a(bx + c)
        //              ax(bx + c)
        //              a(bx + cy + d)
        //              ax(bx + cy + d)
        //              ax²(bx + c)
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

            questionType = rnd.Next(0, 5);

            // Randomly generates the values for a, b, c, d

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

        // -------------------------------------------------------------------------------
        // Function Name: GenerateAnswer
        // Abstract: Overrides the GenerateAnswer method from the Question base class
        // Inputs: none
        // Output: string - the correct answer string
        // Description: This function calculates the correct answer for the
        //              'expanding single bracket' question based on the randomly
        //              generated coefficients and question type.
        // -------------------------------------------------------------------------------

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

        // -------------------------------------------------------------------------------
        // Function Name: AnswerOptions
        // Abstract: Overrides the AnswerOptions method from the Question base class
        // Inputs: none
        // Output: string[] - an array of answer options
        // Description: This function generates a set of answer options for the
        //              'expanding single bracket' question. It includes the correct answer
        //              and three wrong answers.
        // -------------------------------------------------------------------------------

        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(),
                    $"{a * c}𝒙 {negativeOrPositiveSign(a * b)} {Math.Abs(a * b)}", 
                    $"{b * c}𝒙² {negativeOrPositiveSign(a * b)} {Math.Abs(a * b)}𝒙",
                    $"{a * c}𝒙 {negativeOrPositiveSign(a * b)} {Math.Abs(a * d)}𝒚 {negativeOrPositiveSign(a * b)} {Math.Abs(a * b)}"];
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
