using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Application.Commands.Register;
using Glossary.Domain.Entities;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Glossary.UnitTests.Application.Commands.Register;

public class RegisterAuthorCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidData_RegistersAuthor()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var passwordHasherMock = new Mock<IPasswordHasher>();
        passwordHasherMock
            .Setup(x => x.HashPassword("Password123!"))
            .Returns("hashed-password");

        var handler = new RegisterAuthorCommandHandler(
            dbContext,
            passwordHasherMock.Object);

        var command = new RegisterAuthorCommand(
            "  AUTHOR@EXAMPLE.COM  ",
            "Password123!");

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        var author = await dbContext.Authors
            .SingleAsync(x => x.Id == result);

        Assert.NotEqual(Guid.Empty, result);
        Assert.Equal("author@example.com", author.Email);
        Assert.Equal("hashed-password", author.PasswordHash);

        passwordHasherMock.Verify(
            x => x.HashPassword("Password123!"),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyEmail_ThrowsArgumentException()
    {
        // Arrange
        await using var dbContext = CreateDbContext();
        var passwordHasherMock = new Mock<IPasswordHasher>();

        var handler = new RegisterAuthorCommandHandler(
            dbContext,
            passwordHasherMock.Object);

        var command = new RegisterAuthorCommand(
            "   ",
            "Password123!");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Empty(await dbContext.Authors.ToListAsync());

        passwordHasherMock.Verify(
            x => x.HashPassword(It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithExistingEmail_ThrowsInvalidOperationException()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        dbContext.Authors.Add(
            new Author("author@example.com", "existing-hash"));

        await dbContext.SaveChangesAsync();

        var passwordHasherMock = new Mock<IPasswordHasher>();

        var handler = new RegisterAuthorCommandHandler(
            dbContext,
            passwordHasherMock.Object);

        var command = new RegisterAuthorCommand(
            " AUTHOR@EXAMPLE.COM ",
            "Password123!");

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Single(await dbContext.Authors.ToListAsync());

        passwordHasherMock.Verify(
            x => x.HashPassword(It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenPasswordHasherReturnsEmptyHash_ThrowsArgumentException()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var passwordHasherMock = new Mock<IPasswordHasher>();
        passwordHasherMock
            .Setup(x => x.HashPassword("Password123!"))
            .Returns(" ");

        var handler = new RegisterAuthorCommandHandler(
            dbContext,
            passwordHasherMock.Object);

        var command = new RegisterAuthorCommand(
            "author@example.com",
            "Password123!");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Empty(await dbContext.Authors.ToListAsync());
    }

    private static GlossaryDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GlossaryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GlossaryDbContext(options);
    }
}
