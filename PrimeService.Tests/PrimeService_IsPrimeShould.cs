namespace PrimeService.Tests
{
    public class PrimeService_IsPrimeShould
    {
        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(1)]
        public void IsPrime_InputIs1_ReturnFalse(int value)
        {
            bool result = PrimeService.IsPrime(value);

            Assert.False(result, $"{value} shouldn't be prime");
        }
    }
}
