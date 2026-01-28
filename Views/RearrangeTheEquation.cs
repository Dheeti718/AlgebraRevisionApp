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
    // Class Name: RearrangeTheEquation
    // Inherits: Question
    // Description: This class represents the 'Rearranging the Equation' topic. It generates
    //              questions that require the user to rearrange equations to make a specific
    //              variable the subject. The class includes methods to generate questions,
    //              calculate the correct answers, and provide multiple-choice options.
    // -----------------------------------------------------------------------------------------------

    public class RearrangeTheEquation : Question
    {
        Random rnd = new Random();
        int a, b, c, d, e, f, questionType;

        string questionStarter = "Make 𝒙 the subject: ";

        // -------------------------------------------------------------------------------
        // Function Name: GenerateQuestion
        // Abstract: Overrides the GenerateQuestion method from the Question base class
        // Inputs: none
        // Output: string - the formatted question string
        // Description: This function randomly generates a 'rearrange the equation' question by
        //              selecting random coefficients and a question type. It constructs the
        //              question string based on the selected type and returns it.
        //              Types of questions generated:
        //              ax + by + cz = d => Ans: x = (d - cz - by) / a
        //              ax² + by + cz + d = 0 => Ans: x = ±√((-d - cz - by) / a)
        //              ax + by + c = dx + ez => Ans: x = (ez - by - c) / (a - d)
        //              ax + bxy + cy = d => Ans: x = (d - cy) / (a + by)
        //              √(ax + by) = cz + d => Ans: x = ((cz + d)² - by) / a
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

            // Randomly generates the values for a, b, c, d, e

            a = rnd.Next(-20, 20);
            a = ValueNot0(a);

            b = rnd.Next(-20, 20);
            b = ValueNot0(b);

            c = rnd.Next(-20, 20);
            c = ValueNot0(c);

            d = rnd.Next(-20, 20);
            d = ValueNot0(d);

            e = rnd.Next(-20, 20);
            e = ValueNot0(e);

            // Randomly selects the question type to be displayed 

            switch (questionType)
            {
                case 0:
                // ax + by + cz = d => Ans: x = (d - cz - by) / a
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒛 = {d}";
                case 1:
                // ax² + by + cz + d = 0 => Ans: x = ±√((-d - cz - by) / a)
                    return $"{questionStarter} {a}𝒙² {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒛 {negativeOrPositiveSign(d)} {Math.Abs(d)} = 0";
                case 2:
                // ax + by + c = dx + ez => Ans: x = (ez - by - c) / (a - d)
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(c)} {Math.Abs(c)} = {d}𝒙 {negativeOrPositiveSign(e)} {Math.Abs(e)}𝒛";
                case 3:
                // ax + bxy + cy = d => Ans: x = (d - cy) / (a + by)
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒙𝒚 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚 = {d}";
                case 4:
                // √(ax + by) = cz + d => Ans: x = ((cz + d)² - by) / a
                    return $"{questionStarter} √({a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚) = {c}𝒛 {negativeOrPositiveSign(d)} {Math.Abs(d)}";
                default:
                // ax + by + cz = d => Ans: x = (d - cz - by) / a
                    return $"{questionStarter} {a}𝒙 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒛 = {d}";
            } 
        }

        // -------------------------------------------------------------------------------
        // Function Name: GenerateAnswer
        // Abstract: Overrides the GenerateAnswer method from the Question base class
        // Inputs: none
        // Output: string - the correct answer string
        // Description: This function calculates the correct answer for the
        //              generated question based on its type and returns it.
        // -------------------------------------------------------------------------------

        public override string GenerateAnswer()
        {
            // ax + by + cz = d => Ans: x = (d - cz - by) / a
            if (questionType == 0)
            {
                return $"𝒙 = ({d} {negativeOrPositiveSign(-1 * c)} {Math.Abs(c)}𝒛 {negativeOrPositiveSign(-1 * b)} {Math.Abs(b)}𝒚) / {a}";
            }
            // ax² + by + cz + d = 0 => Ans: x = ±√((-d - cz - by) / a)
            else if (questionType == 1)
            {
                return $"𝒙 = ±√({-1 * d} {negativeOrPositiveSign(-1 * c)} {Math.Abs(c)}𝒛 {negativeOrPositiveSign(-1 * b)} {Math.Abs(b)}𝒚 / {a})";
            }
            // ax + by + c = dx + ez => Ans: x = (ez - by - c) / (a - d)
            else if (questionType == 2)
            {
                return $"𝒙 = ({e}𝒛 {negativeOrPositiveSign(-1 * b)} {Math.Abs(b)}𝒚 {negativeOrPositiveSign(-1 * c)} {Math.Abs(c)}) / {a - d}";
            }
            // ax + bxy + cy = d => Ans: x = (d - cy) / (a + by)
            else if (questionType == 3)
            {
                return $"𝒙 = ({d} {negativeOrPositiveSign(-1 * c)} {Math.Abs(c)}𝒚) / ({negativeOrPositiveSign(a)} {Math.Abs(a)} {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚)";
            }
            // √(ax + by) = cz + d => Ans: x = ((cz + d)² - by) / a
            else
            {
                return $"𝒙 = (({c}𝒛 {negativeOrPositiveSign(d)} {Math.Abs(d)})² {negativeOrPositiveSign(-1 * b)} {Math.Abs(b)}𝒚) / {a}";
            }
        }

        // ---------------------------------------------------------------
        // Function Name: AnswerOptions
        // Abstract: Overrides the AnswerOptions method from the Question base class
        // Inputs: none
        // Output: string[] - array of answer options
        // Description: This function generates an array of answer options
        //              including the correct answer and three common mistakes.
        // ---------------------------------------------------------------

        public override string[] AnswerOptions()
        {
            return [GenerateAnswer(),
                    $"𝒙 = ({-1 * d} {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒛 {negativeOrPositiveSign(b)} {Math.Abs(b)}𝒚) / {-1 * a}",
                    $"𝒙 = ±√({d} {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒛 {negativeOrPositiveSign(b)} {Math.Abs(c)}𝒚 / {-1 * a})",
                    $"𝒙 = ({d} {negativeOrPositiveSign(c)} {Math.Abs(c)}𝒚) / ({negativeOrPositiveSign(a)} {Math.Abs(a)} {negativeOrPositiveSign(-1 * b)} {Math.Abs(b)}𝒚)",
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

        // Returns the 4 options for the answer
        public override string[] answerOptions
        {
            get { return AnswerOptions(); }
        }
    }
}
