namespace PrimeService.Tests
{
    public class PrimeService_IsPrimeShould
    {
        [Fact]
        public void IsPrime_InputIs1_ReturnFalse()
        {
            bool result = PrimeService.IsPrime(1);

            Assert.False(result, "1 shouldn't be prime");
        }
    }
}
