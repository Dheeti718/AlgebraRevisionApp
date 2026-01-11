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

        // Takes in four answer options as the inputs and randomly shuffles them 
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

        // Compares the options selected by the user, compares it to the correct answer and returns a boolean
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

        public static implicit operator Question(Type v)
        {
            throw new NotImplementedException();
        }
    }
}
