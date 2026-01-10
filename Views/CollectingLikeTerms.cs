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

    // -----------------------------------------------------------------------------------------------
    // Class Name: CollectingLikeTerms
    // Inherits: Question
    // Description: This class generates 'collect the like terms' questions for the multiple choice quiz
    //              It randomly creates different questions, calculates the correct answer, and generates
    //              a set of answer options including common mistakes.
    // -----------------------------------------------------------------------------------------------

    public class CollectingLikeTerms : Question
    {
        Random rnd = new Random();
        int a, b, c, d, e, f, questionType;

        string questionStarter = "Simplify the expression: ";

        // -------------------------------------------------------------------------------
        // Function Name: GenerateQuestion
        // Abstract: Overrides the GenerateQuestion method from the Question base class
        // Inputs: none
        // Output: string - the formatted question string
        // Description: This function randomly generates a 'collect the like terms' question by
        //              selecting random coefficients and a question type. It constructs the
        //              question string based on the selected type and returns it.
        //              Below are the types of questions generated:
        //              ax + by + cx + dy
        //              ax + by + cz + dx + ey + fz
        //              ax + bx² + cy + dx + ey
        //              ax + by² + cy + dy² + ez
        //              ax² + by² + cz + dx² + ez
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

            // Randomly generates the values for a, b, c, d, e, f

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

            // Randomly selects the question type to be displayed 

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

        // -------------------------------------------------------------------------------
        // Function Name: GenerateAnswer
        // Abstract: Overrides the GenerateAnswer method from the Question base class
        // Inputs: none
        // Output: string - the correct answer string
        // Description: This function calculates the correct answer for the generated
        //              'collect the like terms' question based on the selected question type. 
        //              It sums the coefficients of like terms and formats the answer string accordingly.
        // -------------------------------------------------------------------------------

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

        // -------------------------------------------------------------------------------
        // Function Name: AnswerOptions
        // Abstract: Overrides the AnswerOptions method from the Question base class
        // Inputs: none
        // Output: string[] - an array of answer options
        // Description: This function generates an array of answer options for the
        //              'collect the like terms' question. It includes the correct answer
        //              and three wrong answers based on typical errors students could
        //              make when collecting like terms.
        // -------------------------------------------------------------------------------

        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(),
                    $"{a + d}𝒙 {negativeOrPositiveSign(b + c)} {Math.Abs(b + c)}𝒚",
                    $"{d + e}𝒙 {negativeOrPositiveSign(a + f)} {Math.Abs(a + f)}𝒚 {negativeOrPositiveSign(b + c)} {Math.Abs(b + c)}𝒛",
                    $"{a + e}𝒙 {negativeOrPositiveSign(b + c)} {Math.Abs(b + c)}𝒚² {negativeOrPositiveSign(c)} {Math.Abs(d + f)}𝒚 {negativeOrPositiveSign(d + f)} {Math.Abs(a)}𝒛",
            ];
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

        // Returns the 4 options for the answer in the form of an array
        public override string[] answerOptions
        {
            get { return AnswerOptions(); }
        }
    }
}
