using Xunit;
using CalculatorApp.Services;
using System;

namespace CalculatorApp.Tests
{
    public class CalculatorServiceTests
    {
        private readonly CalculatorService _service;

        public CalculatorServiceTests()
        {
            _service = new CalculatorService();
        }

        [Fact]
        public void Add_ReturnsCorrectResult()
        {
            var result = _service.Add(2, 3);
            Assert.Equal(5, result);
        }

        [Fact]
        public void Subtract_ReturnsCorrectResult()
        {
            var result = _service.Subtract(5, 2);
            Assert.Equal(3, result);
        }

        [Fact]
        public void Multiply_ReturnsCorrectResult()
        {
            var result = _service.Multiply(4, 3);
            Assert.Equal(12, result);
        }

        [Fact]
        public void Divide_ReturnsCorrectResult()
        {
            var result = _service.Divide(10, 2);
            Assert.Equal(5, result);
        }

        [Fact]
        public void Divide_ByZero_ThrowsException()
        {
            Assert.Throws<DivideByZeroException>(() => _service.Divide(5, 0));
        }
    }
}
