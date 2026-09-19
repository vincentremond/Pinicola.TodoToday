namespace Pinicola.TodoToday.TestUtils;

public static class StrictMock
{
    public static Mock<T> For<T>() where T : class
        => new(MockBehavior.Strict);
}
