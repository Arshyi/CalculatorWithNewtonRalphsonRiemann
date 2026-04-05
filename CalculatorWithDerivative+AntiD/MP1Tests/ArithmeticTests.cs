using Microsoft.VisualStudio.TestTools.UnitTesting;
using MP1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MP1.Tests
{
    [TestClass()]
    public class ArithmeticTests
    {
        [TestMethod()]
        public void EvaluateExpression_EmptyString()
        {
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("")));
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("   ")));
        }
        [TestMethod()]
        public void EvaluateExpression_SingleNumber()
        {
            Assert.AreEqual(5.2, Arithmetic.EvaluateExpression("5.2"));
            Assert.AreEqual(-3, Arithmetic.EvaluateExpression("-3"));
            Assert.AreEqual(.75, Arithmetic.EvaluateExpression(".75"));
        }
        [TestMethod()]

        public void EvaluateExpression_BasicBinaryOperations()
        {
            Assert.AreEqual(8, Arithmetic.EvaluateExpression("5 + 3"));
            Assert.AreEqual(2, Arithmetic.EvaluateExpression("5 - 3"));
            Assert.AreEqual(15, Arithmetic.EvaluateExpression("5 * 3"));
            Assert.AreEqual(2, Arithmetic.EvaluateExpression("6 / 3"));
        }
        [TestMethod]
        public void EvaluateExpression_OperatorPrecedence()
        {
            Assert.AreEqual(11, Arithmetic.EvaluateExpression("5 + 3 * 2"));  
            Assert.AreEqual(16, Arithmetic.EvaluateExpression("2 * 3 + 10"));
            Assert.AreEqual(14, Arithmetic.EvaluateExpression("2 + 3 * 4"));
        }
        [TestMethod]
        public void EvaluateExpression_PowerLeftAssociative()
        {
            Assert.AreEqual(64, Arithmetic.EvaluateExpression("2 ^ 3 ^ 2"));
        }
        [TestMethod]
        public void EvaluateExpression_UnaryMinusValidCases()
        {
            Assert.AreEqual(-3, Arithmetic.EvaluateExpression("-3"));
            Assert.AreEqual(5, Arithmetic.EvaluateExpression("8 + -3"));
            Assert.AreEqual(-6, Arithmetic.EvaluateExpression("3 * -2"));
        }
        [TestMethod]
        public void EvaluateExpression_UnaryMinusInvalidSpacing()
        {
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("1 - - 2")));
        }
        [TestMethod]
        public void EvaluateExpression_ParenthesesCorrect()
        {
            Assert.AreEqual(32, Arithmetic.EvaluateExpression("2 + ((3 * 2) * 5)"));
            Assert.AreEqual(160, Arithmetic.EvaluateExpression("(8 + -3) * 2 ^ 5"));
        }
        [TestMethod]
        public void EvaluateExpression_UnbalancedParentheses_ReturnsNaN()
        {
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("(4 + 3")));
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("4 + 3)")));
        }
        [TestMethod]
        public void EvaluateExpression_ExtraSpaces()
        {
            Assert.AreEqual(8, Arithmetic.EvaluateExpression("  2   ^   3 "));
            Assert.AreEqual(6, Arithmetic.EvaluateExpression(" 1   +    5 "));
        }
        [TestMethod]
        public void EvaluateExpression_InvalidTokens_ReturnsNaN()
        {
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("4 5")));
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("+4")));
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("2x+1")));
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("4 +")));
        }
        [TestMethod]
        public void EvaluateExpression_DivideByZero_ReturnsNaN()
        {
            Assert.IsTrue(double.IsNaN(Arithmetic.EvaluateExpression("5 / 0")));
        }

        [TestMethod]
        public void OutputExpression_SpacingCleanup()
        {
            Assert.AreEqual("2.1 + 3", Arithmetic.OutputExpression("2.1 + 3"));
            Assert.AreEqual("2.1 + 3", Arithmetic.OutputExpression("2.1+3"));
            Assert.AreEqual("2.1 + 3", Arithmetic.OutputExpression("2.1+ 3"));
            Assert.AreEqual("2.1 + 3", Arithmetic.OutputExpression("2.1 +    3"));
            Assert.AreEqual("2 ^ 3", Arithmetic.OutputExpression("   2   ^    3  "));
        }

        [TestMethod]
        public void OutputExpression_BinaryOperators()
        {
            // Addition
            Assert.AreEqual("10 + 2", Arithmetic.OutputExpression("10+2"));

            // Subtraction
            Assert.AreEqual("10 - 2", Arithmetic.OutputExpression("10-2"));

            // Multiplication
            Assert.AreEqual("5 * 4", Arithmetic.OutputExpression("5*4"));

            // Division
            Assert.AreEqual("8 / 2", Arithmetic.OutputExpression("8/2"));

            // Power
            Assert.AreEqual("3 ^ 2", Arithmetic.OutputExpression("3^2"));
        }

        [TestMethod]
        public void OutputExpression_UnaryMinus_Negatives()
        {
            Assert.AreEqual("-3", Arithmetic.OutputExpression("-3"));
            Assert.AreEqual("2 * -3", Arithmetic.OutputExpression("2*-3"));
            Assert.AreEqual("(-3)", Arithmetic.OutputExpression("( -3 )"));
            Assert.AreEqual("2.5 * -0.3", Arithmetic.OutputExpression("2.5*-0.3"));
        }

        [TestMethod]
        public void PutputExpression_UnaryBinaryMix()
        {
           
            Assert.AreEqual("2 - 3", Arithmetic.OutputExpression("2 + -3"));
            Assert.AreEqual("2 - 3", Arithmetic.OutputExpression("2+-3"));

           
            Assert.AreEqual("2 + 3", Arithmetic.OutputExpression("2 - -3"));
            Assert.AreEqual("2 + 3", Arithmetic.OutputExpression("2--3"));

            
            Assert.AreEqual("4 - 2 - 3 + 6", Arithmetic.OutputExpression("4-2+-3--6"));
        }

        [TestMethod]
        public void OutputExpression_ParenthesesFormatting()
        {
            Assert.AreEqual("(2 + 3) * 4", Arithmetic.OutputExpression("( 2 + 3 ) * 4"));
            Assert.AreEqual("2 + ((3 * 2) * 5)", Arithmetic.OutputExpression("2 + (( 3 * 2 ) * 5)"));
            Assert.AreEqual("((2 + 3))", Arithmetic.OutputExpression("((2+3))"));
        }

        [TestMethod]
        public void OutputExpression_DecimalValues()
        {
            Assert.AreEqual("1 + .52", Arithmetic.OutputExpression("1 + .52"));
            Assert.AreEqual(".52 + .48", Arithmetic.OutputExpression(".52 + .48"));
            Assert.AreEqual("-.5 * 3", Arithmetic.OutputExpression(" -.5*3"));
        }

        [TestMethod]
        public void OutputExpression_EdgeCases()
        {
            Assert.AreEqual("", Arithmetic.OutputExpression(""));
            Assert.AreEqual("", Arithmetic.OutputExpression("     "));

        }
    }
}