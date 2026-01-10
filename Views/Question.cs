using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using Fractions;

namespace AlgebraRevisionApp
{
    abstract public class Question
    {
        private static string equationOperator;

        // Contains the wording and template for the question
        public abstract string questionTemplate { get; }

        // Array of 4 options for the answer
        public abstract string[] answerOptions { get; }
        public abstract string correctOption { get; }

        // Abstract functions to allow the child classes to override it
        public abstract string GenerateQuestion();
        public abstract string GenerateAnswer();
        public abstract string[] AnswerOptions();

        // -------------------------------------------------------------------------------
        // Function Name: negativeOrPositiveSign
        // Inputs: int num - the number to check the sign of
        // Output: string - "+" if the number is positive, "-" if negative
        // Description: This static method checks the sign of the input number
        //              and returns the corresponding string representation.
        // -------------------------------------------------------------------------------

        public static string negativeOrPositiveSign(int num)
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

        // -------------------------------------------------------------------------------
        // Function Name: ShuffleOptions
        // Inputs: string[] options - the array of answer options to shuffle
        // Output: string[] - the shuffled array of answer options
        // Description: This method shuffles the input array of answer options
        //              using the Fisher-Yates algorithm and returns the shuffled array.
        // -------------------------------------------------------------------------------

        public string[] ShuffleOptions(string[] options)
        {
            // Fisher-Yates shuffle
            
            Random rnd = new Random();

            for (int i = 0; i < 3; i++)
            {
                int r = rnd.Next(i + 1, 4);
                string temp = options[i];
                options[i] = options[r];
                options[r] = temp;
            }

            return options;
        }

        // -------------------------------------------------------------------------------
        // Function Name: CheckAnswer
        // Inputs: string optionSelectedByUser - the answer option selected by the user
        //         string correctAnswerToQuestion - the correct answer to the question
        // Output: bool - true if the user's answer is correct, false otherwise
        // Description: This method compares the user's selected answer option
        //              with the correct answer and returns true if they match,
        //              or false if they do not.
        // -------------------------------------------------------------------------------
        
        public bool CheckAnswer(string optionSelectedByUser, string correctAnswerToQuestion)
        {
            if (optionSelectedByUser == correctAnswerToQuestion)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // public static implicit operator Question(Type v)
        // {
        //     throw new NotImplementedException();
        // }
    }
}
