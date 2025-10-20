using Xunit;
using FluentAssertions;
using Todo.Api.Services;

namespace Todo.Api.Tests;

public class InMemoryTodoServiceTests
{
    [Fact]
    public void Add_creates_item_and_lists_it()
    {
        // Arrange
        var svc = new InMemoryTodoService();

        // Act
        var item = svc.Add("Write tests");

        // Assert
        item.Title.Should().Be("Write tests");
        svc.GetAll().Should().ContainEquivalentOf(item);
    }

    [Fact]
    public void Delete_removes_item()
    {
        // Arrange
        var svc = new InMemoryTodoService();
        var item = svc.Add("Temp");

        // Act
        var removed = svc.Delete(item.Id);

        // Assert
        removed.Should().BeTrue();
        svc.GetAll().Should().NotContain(i => i.Id == item.Id);
    }
}
