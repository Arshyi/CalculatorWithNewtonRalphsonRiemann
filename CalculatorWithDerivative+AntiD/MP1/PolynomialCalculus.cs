//MP1  
//This file contains the PolynomialCalculus class.

//You should implement the requesed methods.


using System;
using System.Collections.Generic;
using System.Text;

namespace MP1
{
    public class PolynomialCalculus
    {
        List<double> coefficientList = new List<double>(); //the only field of this class

        // The following two constructors are used for unit testing.
        public PolynomialCalculus() //Needed for unit testing and for Main(). Do not remove or modify.
        {
            // Default constructor has an empty body
        }
        public PolynomialCalculus(string testInput) //Needed for unit testing. Do not remove or modify.
        {
            string[] coefficients = testInput.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string item in coefficients)
            {
                coefficientList.Add(Convert.ToDouble(item));
            }
        }

        /// <summary>
        /// Prompts the user for the coefficients of a polynomial, and sets the 
        /// the coefficientList field of the object.
        /// The isValidPolynomial method is used to check for the validity
        /// of the polynomial entered by the user, otherwise the field must 
        /// not change.
        /// The acceptable format of the coefficients received from the user is 
        /// a series of numbers (one for each coefficient) separated by spaces.
        /// All coefficients values must be entered even those that are zero.
        /// </summary>
        /// <returns>True if the polynomial is succeffully set, false otherwise.</returns>
        public bool SetPolynomial()
        {
            // Ask the user to type the coefficients of the polynomial (highest power first)
            Console.WriteLine("Enter the coeficients for the polynomial, separated by a space (descending order).");
            Console.WriteLine("Example: Enter 1.13 0 -3 1 0 for the polynomial 1.13x^4 - 3x^2 + x");
            
            // Read what the user typed in and remove any extra spaces at the start or end
            string coefficientEntry = Console.ReadLine().Trim();

            // Check if what the user entered looks like a valid polynomial (only numbers and spaces.)
            
            if (IsValidPolynomial(coefficientEntry)) 
            {
                // Clear any previous coefficients that might be stored from before
                coefficientList.Clear();

                // Split the user input into separate pieces wherever there is a space
                string[] parts = coefficientEntry.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);


                // Go through each piece (each number) one by one
                foreach (string item in parts)
                {

                    // Turn each piece of text into a number we can use
                    double num = Convert.ToDouble(item);

                    // Add the number to our list of coefficients
                    coefficientList.Add(num);

                }

                // Everything worked and polynomial successfully set
                return true;
            }
            else
            {
                // If the input was invalid
                return false;
            }

        }

        /// <summary>
        /// Checks if the passed polynomial string is valid.
        /// The acceptable format of the coefficient string is a series of 
        /// numbers (one for each coefficient) separated by spaces. 
        /// Any number of extra spaces is allowed.
        /// </summary>
        /// <example>
        /// Examples of valid strings: 
        ///       "1 2 3", or " 2   3.5 0  ", or "-2 -3.547 0 0", or "0 .1 -1"
        /// Examples of invalid strings: 
        ///       "3 . 5", or "2x^2+1", or "a b c", or "3 - 5", or "1/2 2", or ""
        /// </example>
        /// <param name="polynomial">
        /// A string containing the coefficient of a polynomial. The first value is the
        /// highest order, and all coefficients exist (even 0's).
        /// </param>
        /// <returns>True if a valid polynomial, false otherwise.</returns>
        public bool IsValidPolynomial(string polynomial)
        {
            //to implement
           if (string.IsNullOrWhiteSpace(polynomial)) //checks for empty spaces
            {
                return false; //rejects empty strings
            }
            foreach (char character in polynomial)
            {
                if (character != '-' && //allow negatives
                    character != '.' && //allow decimals
                    character != ' ' && //allow extra spaces
                    character != '1' &&
                    character != '2' &&
                    character != '3' &&
                    character != '4' &&
                    character != '5' &&
                    character != '6' &&
                    character != '7' &&
                    character != '8' &&
                    character != '9' &&
                    character != '0')
                {
                    return false;
                }
            } //outside of for each loop
            for (int index = 0; index < polynomial.Length - 1; index++)
            {
                //inside for loop
                if (polynomial[index] == '.' && polynomial[index + 1] == '.' ||
                    polynomial[index] == '-' && polynomial[index + 1] == '-' ||
                    polynomial[index] == '.' && polynomial[index + 1] == '-')
                {
                    return false; //disallow '..' and '--' and '.-'
                }
            }
            // Split the polynomial string into individual parts (numbers or terms)
            // and remove any empty entries caused by multiple spaces.
            string[] pieces = polynomial.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

            // If there are no tokens, the string was empty or just spaces.
            if (pieces.Length == 0)
                return false;

            // Check each token individually
            foreach (string piece in pieces)
            {
                // Reject tokens that are just a sign or dot — not actual numbers
                if (piece == "." || piece == "-" || piece == "-.")
                    return false;
                // This ensures proper decimal placement and catches cases like "3 . 5"
                if (!double.TryParse(piece, out _))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Returns a string representing this polynomial.
        /// </summary>
        /// <returns>
        /// A string containing the polynomial in the format:
        /// a_nx^n +- a_n_1x^n_1 +- ... +- a1x +- a0
        /// Formatting rules:
        /// The +- operator will be + if the associated coefficient is positive, and - if negative.
        /// There is a space on either side of the binary operator.
        /// Do not display the associated term of a coefficient if it is 0.
        /// Do not display a coefficient if it is 1, except for a0.
        /// Do not display the power of x, if it is 1.
        /// If all coefficients are 0, then it returns "0".
        /// <example>
        /// For a user input "1 1 1", the method returns "x^2 + x + 1"
        /// For a user input "-1 -1 -1", the method returns "-x^2 - x - 1"
        /// For a user input "3 2 1", the method returns "3x^2 + 2x + 1"
        /// For a user input "0", the method returns "0"
        /// For a user input "-123.456", the method returns "-123.456"
        /// For a user input "-1.3 0 -5", the method returns "-1.3x^2 - 5"
        /// For a user input "0 0 -.55 13 0", the method returns "-0.55x^2 + 13x"
        /// For a user input "1 0 -2.1 -1 5 12", the method returns "x^5 - 2.1x^3 - x^2 + 5x + 12"
        /// </example>
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the coefficientList field is empty. 
        /// Exception message used: "No polynomial is set."
        /// </exception>
        public string GetPolynomial()
        {
            if (coefficientList.Count == 0)
                throw new InvalidOperationException("No polynomial is set."); //throws argument for empty set

            //build the polynomial as a string
            string result = "";

            bool zeroAll = true; // to check if all coefficients are 0

            // Go through each coefficient
            for (int i = 0; i < coefficientList.Count; i++)
            {
                double coef = coefficientList[i];

                int power = coefficientList.Count - i - 1; // Highest power first

                // Skip terms with 0 coefficient
                if(coef != 0)
                {
                    zeroAll = false; // Found at least one non-zero term

                    // If it is not the first coefficient
                    if ( result != "")
                    {
                        // Add sign (+ or -)
                        if (coef > 0)
                        {
                            result += " + ";
                        }
                        else
                        {
                            result += " - ";
                        }
                    }

                    //If it is the first coefficient but it is negative then add the sign
                    else if ( coef < 0)
                    {
                        result += "-";
                    }

                    //Initialize the absolute value of the number for the coefficient
                    double absCoef = Math.Abs(coef);

                    // Only show number if not 1 or if it is 1 and a constant term
                    if (absCoef != 1 || power == 0)
                        result += absCoef.ToString();

                    // Add x or x^power, ignore if the power is 0
                    if (power > 1)
                        result += "x^" + power;
                    else if (power == 1)
                        result += "x";

                }

            }

            // Return "0" if all terms were zero
            if (zeroAll)
                return "0";

            // return the result
            else
                return result;
        }

        /// <summary>
        /// Evaluates this polynomial at the x passed to the method.
        /// </summary>
        /// <param name="x">The x at which we are evaluating the polynomial.</param>
        /// <returns>The result of the polynomial evaluation.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the coefficientList field is empty. 
        /// Exception message used: "No polynomial is set."
        /// </exception>
        public double EvaluatePolynomial(double x)
        {
            // Make sure a polynomial exists
            if (coefficientList == null || coefficientList.Count == 0)
                throw new InvalidOperationException("No polynomial is set.");

            double result = 0.0; // Final calculated value

            foreach (var c in coefficientList) // coefficients in descending power order
                result = result * x + c;

            return result; // return f(x)
        }

        /// <summary>
        /// Finds a root of this polynomial using the provided guess.
        /// </summary>
        /// <param name="guess">The initial value for the Newton method.</param>
        /// <param name="epsilon">The desired accuracy: stops when |f(result)| is
        /// less than or equal epsilon.</param>
        /// <param name="iterationMax">A max cap on the number of iterations in the
        /// Newton-Raphson method. This is to also guarantee no infinite loops.
        /// If this iterationMax is reached, a double.NaN is returned.</param>
        /// <returns>
        /// The root found using the Netwon-Raphson method. 
        /// A double.NaN is returned if a root cannot be found.
        /// The return value is rounded to have 4 digits after the decimal point.
        /// </returns>
        public double NewtonRaphson(double guess, double epsilon, int iterationMax)
        {
            int count;
            double x = guess;

            // Repeat until close enough to zero or we reach the max number of tries
            for (count = 0; Math.Abs(EvaluatePolynomial(x)) > epsilon && count < iterationMax; count++)
            {
                // Apply Newton-Raphson formula
                x -= EvaluatePolynomial(x) / EvaluatePolynomialDerivative(x);
            }

            // If max tries reached, give up and return NaN
            if (count == iterationMax)
            {
                return double.NaN;
            }

            // Otherwise, return the root rounded to 4 decimals
            return Math.Round(x, 4); 
        }

        /// <summary>
        /// Calculates and returns all unique real roots of this polynomial 
        /// that can be found using the NewtonRaphson method. 
        /// The method uses all initial guesses between -50 and 50 (inclusive) with 
        /// steps of 0.5 to find all unique roots it can find. 
        /// A root is considered unique, if there is no root already found 
        /// that is within an accuracy level of 0.001 (since we rounded the roots).
        /// Uses 10 as the max number of iterations used by Newton-Raphson method.
        /// </summary>
        /// <param name="epsilon">The desired accuracy used for NewtonRaphson.</param>
        /// <returns>A list containing all the unique roots that the method finds.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the coefficientList field is empty. 
        /// Exception message used: "No polynomial is set."
        /// </exception>
        public List<double> GetAllRoots(double epsilon)
        {

            if (coefficientList == null || coefficientList.Count == 0)
                throw new InvalidOperationException("No polynomial is set.");

            List<double> roots = new List<double>();

            //Try guesses from -50 to 50, inclusive, with step size 0.5
            for (double guess = -50; guess <= 50; guess += 0.5)
            {
                double root = NewtonRaphson(guess, epsilon, 10);

                //Ignore if NewtonRaphson failed (returned NaN)
                if (double.IsNaN(root))
                    continue;

                bool isUnique = true;

                //Check if root is unique within tolerance of 0.001
                foreach(double existingRoot in roots)
                {
                    if (Math.Abs(existingRoot - root) < 0.001)
                    {
                        isUnique = false;
                        break;
                    }
                }

                //Add to list if it's a new unique root
                if (isUnique)
                    roots.Add(root);
            }

            return roots;

        }

        /// <summary>
        /// Evaluates the 1st derivative of this polynomial at x (passed to the method).
        /// The method uses the exact numerical technique, since it is easy to obtain the 
        /// derivative of a polynomial.
        /// </summary>
        /// <param name="x">The x at which we are evaluating the polynomial derivative.</param>
        /// <returns>The result of the polynomial derivative evaluation.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the coefficientList field is empty.
        /// Exception message used: "No polynomial is set."
        /// </exception>
        public double EvaluatePolynomialDerivative(double x)
        {
            // Make sure polynomial exists
            if (coefficientList == null || coefficientList.Count == 0)
                throw new InvalidOperationException("No polynomial is set."); //exception handler

            int n = coefficientList.Count;
            if (n == 1) return 0.0;                 // this is the constant polynomial (no x to compute)

            double result = 0.0;
            for (int i = 0; i < n - 1; i++) //iterates through the polynomial
            {
                int power = n - 1 - i;              // this is calculating the power of this term

                // Derivative of (coef * x^power) = coef * power * x^(power - 1)
                result += coefficientList[i] * power * Math.Pow(x,power-1) ; //actually computes the derivative
            } 
            return result;
        }

        /// <summary>
        /// Evaluates the definite integral of this polynomial from a to b.
        /// The method uses the exact numerical technique, since it is easy to obtain the 
        /// indefinite integral of a polynomial.
        /// </summary>
        /// <param name="a">The lower limit of the integral.</param>
        /// <param name="b">The upper limit of the integral.</param>
        /// <returns>The result of the integral evaluation.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the coefficientList field is empty.
        /// Exception message used: "No polynomial is set."
        /// </exception>
        public double EvaluatePolynomialIntegral(double a, double b)
        {
            if (coefficientList == null || coefficientList.Count == 0)
                throw new InvalidOperationException("No polynomial is set."); //exception handler

            //Local function to evaluate the antiderivative of the polynomial at a given x
            double EvalAntiderivative(double x)
            {
                double sum = 0.0; //Running total for the antiderivative
                int n = coefficientList.Count; //Number of coefficients in the polynomial
                
                //Loop through each coefficient
                for (int i = 0; i < n; ++i)
                {
                    int power = n - 1 - i; //Determine the current power of x for this term
                    
                    //Compute the integral of coef * x^power: coef/(power + 1) * x^(power + 1)
                    sum += coefficientList[i] * Math.Pow(x, power + 1) / (power + 1);
                }

                return sum; //Return antiderivative evaluated at x
            }

            //Applying fundamental theorem of calculus: ∫[a, b] P(x) dx = F(b) - F(a)
            return EvalAntiderivative(b) - EvalAntiderivative(a); //applies a and b bounds to integral
        }
    }
}
