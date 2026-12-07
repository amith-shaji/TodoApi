using Xunit;
using TodoApi;
namespace TodoApi.Tests
{
    public class TaskRulesTests
    {

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("    ")]
        public void Invalid_title_returns_error(string? title)
        {
            string? error = TaskRules.ValidateTitle(title);

            Assert.Equal("Title must not be empty", error);
        }

        [Theory]
        [InlineData("Learn C#")]
        [InlineData("Hello")]
        [InlineData("Test")]
        public void Valid_title_returns_null(string title)
        {
            string? error = TaskRules.ValidateTitle(title);

            Assert.Null(error);
        }

        [Fact]
        public void Title_longer_than_100_characters_returns_error()
        {
            string title = new string('a', 101);
            string? error = TaskRules.ValidateTitle(title.ToString());
            Assert.Equal("Title must be less than or equal to 100 characters", error);
        }

        [Fact]
        public void Title_containing_100_characters_returns_null()

        {
            string title = new string('a', 100);
            string? error = TaskRules.ValidateTitle(title.ToString());
            Assert.Null(error);
        }

        [Theory]
        [InlineData("a")]
        [InlineData("1")]
        public void One_character_title_returns_null(string title)
        {
            string? error = TaskRules.ValidateTitle(title);
            Assert.Null(error);
        }

    }
}
