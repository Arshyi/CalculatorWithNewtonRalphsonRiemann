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
    public class PolynomialCalculusTests
    {
        [TestMethod()]
        public void IsValidPolynomialTest1() //should be valid string
        {
            string polynomial = "1 2 3";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(true, result);
        }

        [TestMethod()]
        public void IsValidPolynomialTest2() //should be valid string
        {
            string polynomial = " 2   3.5 0  ";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(true, result);
        }

        [TestMethod()]
        public void IsValidPolynomialTest3() //should be valid string
        {
            string polynomial = "-2 -3.547 0 0";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(true, result);
        }

        [TestMethod()]
        public void IsValidPolynomialTest4() //should be valid string
        {
            string polynomial = "0 .1 -1";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(true, result);
        }

        // Invalid cases

        [TestMethod()]
        public void IsValidPolynomialInvalidTest1() //should be invalid string
        {
            string polynomial = "3 . 5";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(false, result);
        }

        [TestMethod()]
        public void IsValidPolynomialInvalidTest2() //should be invalid string
        {
            string polynomial = "2x^2+1";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(false, result);
        }

        [TestMethod()]
        public void IsValidPolynomialInvalidTest3() //should be invalid string
        {
            string polynomial = "a b c";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(false, result);
        }

        [TestMethod()]
        public void IsValidPolynomialInvalidTest4() //should be invalid string
        {
            string polynomial = "3 - 5";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(false, result);
        }

        [TestMethod()]
        public void IsValidPolynomialInvalidTest5() //should be invalid string
        {
            string polynomial = "1/2 2";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(false, result);
        }

        [TestMethod()]
        public void IsValidPolynomialInvalidTest6() //should be invalid string
        {
            string polynomial = "";

            PolynomialCalculus polynomials = new PolynomialCalculus();

            bool result = polynomials.IsValidPolynomial(polynomial);

            Assert.AreEqual(false, result);
        }
        // get polynomial tests
        [TestMethod()]
        public void GetPolynomialTest1() // "1 1 1" should be "x^2 + x + 1"
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("1 1 1");

            string result = polynomials.GetPolynomial();

            Assert.AreEqual("x^2 + x + 1", result);
        }

        [TestMethod()]
        public void GetPolynomialTest2() // "-1 -1 -1" should be "-x^2 - x - 1"
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("-1 -1 -1");

            string result = polynomials.GetPolynomial();

            Assert.AreEqual("-x^2 - x - 1", result);
        }

        [TestMethod()]
        public void GetPolynomialTest3() // "3 2 1" should be "3x^2 + 2x + 1"
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("3 2 1");

            string result = polynomials.GetPolynomial();

            Assert.AreEqual("3x^2 + 2x + 1", result);
        }

        [TestMethod()]
        public void GetPolynomialTest4() // "0" should be "0"
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("0");

            string result = polynomials.GetPolynomial();

            Assert.AreEqual("0", result);
        }

        [TestMethod()]
        public void GetPolynomialTest5() // "-123.456" should be "-123.456"
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("-123.456");

            string result = polynomials.GetPolynomial();

            Assert.AreEqual("-123.456", result);
        }

        [TestMethod()]
        public void GetPolynomialTest6() // "-1.3 0 -5" should be "-1.3x^2 - 5"
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("-1.3 0 -5");

            string result = polynomials.GetPolynomial();

            Assert.AreEqual("-1.3x^2 - 5", result);
        }

        [TestMethod()]
        public void GetPolynomialTest7() // "0 0 -.55 13 0" should be "-0.55x^2 + 13x"
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("0 0 -.55 13 0");

            string result = polynomials.GetPolynomial();

            Assert.AreEqual("-0.55x^2 + 13x", result);
        }

        [TestMethod()]
        public void GetPolynomialTest8() // "1 0 -2.1 -1 5 12" should be "x^5 - 2.1x^3 - x^2 + 5x + 12"
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("1 0 -2.1 -1 5 12");

            string result = polynomials.GetPolynomial();

            Assert.AreEqual("x^5 - 2.1x^3 - x^2 + 5x + 12", result);
        }

        // Exception case

        [TestMethod()]
        [ExpectedException(typeof(InvalidOperationException))]
        public void GetPolynomialNoPolynomialSetTest() // should throw when empty
        {
            PolynomialCalculus polynomials = new PolynomialCalculus();

            polynomials.GetPolynomial(); // triggers the exception
        }

        [TestMethod()]
        public void EvaluatePolynomialTest1() // x^2 + 2x + 1 at x = 1 should be 4
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("1 2 1");

            double result = polynomials.EvaluatePolynomial(1);

            Assert.AreEqual(4, result);
        }

        [TestMethod()]
        public void EvaluatePolynomialTest2() // x^2 + 2x + 1 at x = 0 should be 1
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("1 2 1");

            double result = polynomials.EvaluatePolynomial(0);

            Assert.AreEqual(1, result);
        }

        [TestMethod()]
        public void EvaluatePolynomialTest3() // x^2 + 2x + 1 at x = -1 should be 0
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("1 2 1");

            double result = polynomials.EvaluatePolynomial(-1);

            Assert.AreEqual(0, result);
        }

        [TestMethod()]
        public void EvaluatePolynomialTest4() // 3x^3 - 2x + 5 at x = 2 should be 3*8 - 4 + 5 = 25
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("3 0 -2 5");

            double result = polynomials.EvaluatePolynomial(2);

            Assert.AreEqual(25, result);
        }

        [TestMethod()]
        public void EvaluatePolynomialTest5() // constant polynomial 7 at x = anything gives 7
        {
            PolynomialCalculus polynomials = new PolynomialCalculus("7");

            double result = polynomials.EvaluatePolynomial(123.45);

            Assert.AreEqual(7, result);
        }

        // Exception: polynomial not set
        [TestMethod()]
        [ExpectedException(typeof(InvalidOperationException))]
        public void EvaluatePolynomialNoPolynomialTest() // should throw
        {
            PolynomialCalculus polynomials = new PolynomialCalculus();

            polynomials.EvaluatePolynomial(1); // no polynomial set so it throws exception
        }

        [TestMethod]
        public void Derivative_ConstantPolynomial_ReturnsZero()
        {
            PolynomialCalculus p = new PolynomialCalculus("5");

            double result = p.EvaluatePolynomialDerivative(10);

            Assert.AreEqual(0.0, result);
        }
        [TestMethod]
        public void Derivative_ReturnsCoefficient()
        {

            PolynomialCalculus p = new PolynomialCalculus("3 2");

            double result = p.EvaluatePolynomialDerivative(100); 

            Assert.AreEqual(3.0, result);
        }
        [TestMethod]
        public void Derivative_QuadraticPolynomial()
        {

            PolynomialCalculus p = new PolynomialCalculus("1 2 1");

            double result = p.EvaluatePolynomialDerivative(3);

            Assert.AreEqual(2 * 3 + 2, result);
        }
        [TestMethod]
        public void Derivative_CubicPolynomial()
        {

            PolynomialCalculus p = new PolynomialCalculus("2 -1 4 -1");

            double result = p.EvaluatePolynomialDerivative(2);

            double expected = 6 * 4 - 2 * 2 + 4; 
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Derivative_NegativeCoefficients()
        {

            PolynomialCalculus p = new PolynomialCalculus("-3 -2 -1");

            double result = p.EvaluatePolynomialDerivative(5);

            double expected = -6 * 5 - 2;
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Derivative_EmptyPolynomial_ThrowsException()
        {
            PolynomialCalculus p = new PolynomialCalculus();
            p.EvaluatePolynomialDerivative(1);
        }

        [TestMethod]
        public void Integral_ConstantPolynomial()
        {
            PolynomialCalculus p = new PolynomialCalculus("5");

            double result = p.EvaluatePolynomialIntegral(0, 3);

            Assert.AreEqual(15.0, result);
        }

        [TestMethod]
        public void Integral_LinearPolynomial()
        {

            PolynomialCalculus p = new PolynomialCalculus("3 2");

            double result = p.EvaluatePolynomialIntegral(1, 4);

            Assert.AreEqual(28.5, result, 1e-9);
        }

        [TestMethod]
        public void Integral_QuadraticPolynomial()
        {
            PolynomialCalculus p = new PolynomialCalculus("1 2 1");

            double result = p.EvaluatePolynomialIntegral(0, 3);

            Assert.AreEqual(21.0, result, 1e-9);
        }

        [TestMethod]
        public void Integral_CubicPolynomial()
        {

            PolynomialCalculus p = new PolynomialCalculus("2 -1 4 -1");

            double result = p.EvaluatePolynomialIntegral(0, 2);

            Assert.AreEqual(34.0 / 3.0, result, 1e-9);
        }

        [TestMethod]
        public void Integral_NegativeCoefficients()
        {

            PolynomialCalculus p = new PolynomialCalculus("-3 -2 -1");

            double result = p.EvaluatePolynomialIntegral(0, 2);

            Assert.AreEqual(-14.0, result);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Integral_EmptyPolynomial_ThrowsException()
        {
            PolynomialCalculus p = new PolynomialCalculus();
            p.EvaluatePolynomialIntegral(0, 1);
        }
    }
}