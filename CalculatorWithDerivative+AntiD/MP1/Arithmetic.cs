//MP1  
//This file contains the Arithmethic class.

//You should implement the requesed methods.

using System;
using System.Dynamic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;

namespace MP1
{
    public class Arithmetic
    {
        /// <summary>
        /// Use this method as is.
        /// It is called by Main and is used to get an expression from console.
        /// The method calls the EvaluateExpression and OutputExpression methods. 
        /// </summary>
        /// <returns>
        /// A string formed from the formatted expression and the evaluation 
        /// result, or the error message "Invalid expression".
        /// </returns>
        public static string BasicArithmetic()
        {
            Console.WriteLine();
            Console.WriteLine("Basic arithmetic opertions with + - * / ^");
            Console.WriteLine("Enter an expression:");
            string expression = Console.ReadLine().Trim();

            double result = EvaluateExpression(expression);
            if (double.IsNaN(result))
                return "Invalid expression";
            return $"{OutputExpression(expression)} = {result}";
        }

        /// <summary>
        /// Return the numerical evaluation of the arithmetic expression passed to it.
        /// 
        /// Prcedence of the operators (from highest to lowest):
        ///    parenthesis
        ///    power
        ///    multiplication and division (equal precedence)
        ///    addition and subtraction (equal precedence)
        /// An inner parentheses has higher precedence.
        /// * and / have the same precedence.
        /// + and - have the same precedence.
        /// 
        /// All rithmetic operators are left-associative.
        /// 
        /// - can be used as the negative sign as well as subtraction.
        /// There must not be any space between the negative sign and the number.
        /// + is only used for addition (i.e. is not allowed to be used as a positive sign)
        /// </summary>
        /// <param name="expression">
        /// The user input string (with Trim() already applied)
        /// </param>
        /// <returns>
        /// Returns the result of a successful evaluation of the expression,
        /// or double.NaN if the expression is not valid.
        /// </returns>
        /// <example>
        /// If the user expression is "2.1 + 3" or "2.1+ 3" or "2.1 +3", 
        /// then the method returns 5.1
        /// If the user expression is "(8 + -3) * (2 ^ 5)" or "(8 + -3) * 2 ^ 5", 
        /// then the method returns 160 
        /// If the user expression is "2 + ((3 * 2) * 5)" it returns 32 
        /// A 0 before decimal point is not mandatory, so .52 is equivalent to 0.52
        /// Any extra spaces are fine, so if the user enters "  2   ^ 3 ", then 
        /// the method returns 8
        /// If the user input is any incorrect or unbalanced expression, for example,
        /// "4 5" or "4 +" or "+4" or " (4 + 5" or "4 + 5 * 4)", then the method 
        /// returns double.NaN
        /// </example>
        public static double EvaluateExpression(string expression)
        {

            // I’m using string.IsNullOrWhiteSpace here based on the Microsoft .NET.
            // It safely catches null and empty expressions.
            if (string.IsNullOrWhiteSpace(expression))
                return double.NaN;

            //Create stacks to store our values and operators
            Stack<double> values = new Stack<double>();
            Stack<char> operators = new Stack<char>();


            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                // Skip spaces completely
                if (c == ' ')
                {
                    continue; // skip it
                }

                // Unary operator handling
                if (c == '-')
                {
                    // Look backwards ( but skip spaces) to see what comes before the '-'
                    int j = i - 1;
                    while (j >= 0 && expression[j] == ' ')
                        j--;

                    // This is a unary minus if:
                    // It's at the very start
                    // It comes after '('
                    // It comes after another operator
                    if (i == 0 || j < 0 || expression[j] == '(' || IsOperator(expression[j]))
                    {
                        i++; // move past '-'

                        // next char should not be space
                        if (i >= expression.Length || expression[i] == ' ')
                            return double.NaN;


                        // Read the number after the minus
                        if (!TryReadNumber(expression, ref i, out double negValue))
                            return double.NaN;

                        i--; // loop adjustment because for-loop will increment again
                        values.Push(-negValue);
                        continue;
                    }
                }

                // If it's a number or decimal point, start reading the full number
                if (char.IsDigit(c) || c == '.')
                {
                    if (!TryReadNumber(expression, ref i, out double number))
                        return double.NaN;


                    // Move back one because for loop will move forward again
                    i--;

                    values.Push(number);
                    continue;
                }

                // Opening parenthesis
                if (c == '(')
                {
                    operators.Push(c);
                    continue;
                }

                // Closing parenthesis
                if (c == ')')
                {
                    // No matching '(' is invalid
                    if (!operators.Contains('('))
                        return double.NaN;

                    while (operators.Peek() != '(')
                    {
                        //meeds to solve everything before the bracket
                        //keep applying operators until we reach the matching bracket
                        if (!ApplyOperator(values, operators.Pop()))
                            return double.NaN;
                    }
                    operators.Pop(); // remobves '('
                    continue;
                }

                // Regular operator
                else if (IsOperator(c))
                {
 
                    // Apply operators already on the stack if they have
                    // higher or equal precedence
                    while (operators.Count > 0 && operators.Peek() != '(' && GetPrecedence(operators.Peek()) >= GetPrecedence(c))
                    {
                        if (!ApplyOperator(values, operators.Pop()))
                            return double.NaN;
                    }

                    operators.Push(c);
                    continue;
                }

                // Anything else is invalid input
                else
                {
                    return double.NaN;
                }
            }




            // Apply any remaining operators
            while (operators.Count > 0)
            {
                if (!ApplyOperator(values, operators.Pop()))
                    return double.NaN;
            }

            // At the end, we should only have exactly one value left
            if (values.Count != 1 || operators.Count != 0)
                return double.NaN;

            return values.Pop();

        }

        //Helper methods

        private static bool ApplyOperator(Stack<double> values, char op)
        {
            // Safely attempt to pop the two operands and reject invalid input
            if (!TryPopTwo(values, out double a, out double b))
                return false; // not enough numbers, invalid expression

            // Basic operations
            if (op == '+')
                values.Push(a + b);
            else if (op == '-')
                values.Push(a - b);
            else if (op == '*')
                values.Push(a * b);
            else if (op == '/')
            {
                if (b == 0)
                    return false; // can't divide by zero

                values.Push(a / b);
            }

            else if (op == '^')
            {
                values.Push(Math.Pow(a, b)); //using Pow

            }

            return true;
        }

        private static int GetPrecedence(char op)
        {
            // Higher number = higher precedence
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/') return 2;
            if (op == '^') return 3; //highest precedence
            return 0;
        }

        private static bool TryPopTwo(Stack<double> values, out double a, out double b)
        {
            // Required initialization for our parameters
            a = 0;
            b = 0;

            // You can not apply the operator if we do not have two operands ( reject 4 +)
            if (values.Count < 2)
                return false;

            // pop safely here by making sure ApplyOperator never touches the stack unless it's valid.
            b = values.Pop(); // second operand
            a = values.Pop(); // first operand

            return true;
        }

        // Check if char is one of the allowed operators
        private static bool IsOperator(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/' || c == '^';
        }
        private static bool TryReadNumber(string expr, ref int i, out double value)
        {
            value = 0;
            string num = "";
            int decimalCount = 0;

            // Keep reading while next characters are digits or decimal points
            while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
            {
                if (expr[i] == '.')
                {
                    decimalCount++;
                    if (decimalCount > 1)
                    {
                        return false; // invalid number
                    }
                }
                num += expr[i]; // add this character to the number
                i++; // move to the next character
            }


            // No digits found = not a valid number
            if (num.Length == 0)
                return false;

            // Convert the number string into a double
            value = Convert.ToDouble(num);
            return true;


        }

        /// <summary>
        /// Returns a modestly cleaned up version of the input expression 
        /// </summary>
        /// <param name="expression">
        /// The user input string (with Trim() already applied)
        /// </param>
        /// <returns>
        /// Returns a string that is rather similar to the expression the user entered, with: 
        /// All extra spaces are removed, but it is ensured that a space is on the either sides of any binary arithmetic operator.
        /// For any negative number being subtracted from another number, it is changed to the addition with its absolute value.
        /// for any negative number being added to another number, it is changed to the subtraction of its absolute value.
        /// </returns>
        /// <example>
        /// If the expression is "2.1 + 3" or "2.1+3" or "2.1+ 3" or "2.1 +3" or "2.1 +    3" 
        ///       then the method returns "2.1 + 3".
        /// If the expression is "2.1 - 3" or "2.1-3" or "2.1- 3" or "2.1 -3" or "2.1 -    3" 
        ///       then the method returns "2.1 - 3".
        /// If the expression is "2.1 + -3" or "2.1+-3" or "2.1 - 3"  
        ///       then the method returns "2.1 - 3".
        /// If the expression is "2.1 - -3" or "2.1--3" or "2.1 + 3"  
        ///       then the method returns "2.1 + 3".
        /// If the expression is "2.1 *   -3" or "2.1*-3"  
        ///       then the method returns "2.1 * -3".
        /// If the expression is "( 2 +  3 )   * 2 ^ 5"
        ///       it returns "(2 + 3) * 2 ^ 5" 
        /// If the expression is "2 + ( ( 3 * 2) *  5)" it returns "2 + ((3 * 2) * 5)" 
        /// Any extra spaces are fine, so if the original user input is "  2   ^ 3 " then 
        ///     the method returns "2 ^ 3".
        /// </example>

        public static string OutputExpression(string expression)
        {
            // this will handle null inputs
            if (string.IsNullOrWhiteSpace(expression))
            {
                return ""; //returns nothing
            }

            StringBuilder sb = new StringBuilder();
            expression = expression.Trim();
            bool expectUnary = true; //Track if next '-' is unary


            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                if (c == ' ')
                    continue; //skip all original spaces

                if (c == '(')
                {
                    sb.Append('(');
                    expectUnary = true;
                    continue;
                }

                else if (c == ')')
                {
                    sb.Append(')');
                    expectUnary = false;
                    continue;
                }

                else if (IsOperator(c))
                {
                    if (c == '-' && expectUnary)
                    {
                        //Unary minus stays attached
                        sb.Append('-');
                        expectUnary = true;
                        continue;
                    }

                    else
                    {
                        //Binary operator - add spaces around
                        sb.Append(' ');
                        sb.Append(c);
                        sb.Append(' ');
                    }

                        
                    expectUnary = true; //After an operator, next '-' could be unary
                    continue;
                }

                 // number or decimal point
                
                    sb.Append(c);
                    expectUnary = false;
                



            }

            string cleaned = sb.ToString().Trim();


            //Replace patterns like "+ - " with "-" and "- -" with "+"
            while (cleaned.Contains("+ -") || cleaned.Contains("- -"))
            {
                cleaned = cleaned.Replace("+ -", "- ");
                cleaned = cleaned.Replace("- -", "+ ");
            }

            //Clean extra spaces - in case replacements create double spaces
            while (cleaned.Contains("  "))
                cleaned = cleaned.Replace("  ", " ");

            return cleaned;

        }

    }
}
           
         
          
