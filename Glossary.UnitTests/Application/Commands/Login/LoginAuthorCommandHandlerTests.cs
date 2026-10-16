using Glossary.Application.Abstractions.Security;
using Glossary.Application.Commands.Login;
using Glossary.Domain.Entities;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Glossary.UnitTests.Application.Commands.Login;

public class LoginAuthorCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidCredentials_ReturnsJwtToken()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var author = new Author("author@example.com", "hashed-password");
        dbContext.Authors.Add(author);
        await dbContext.SaveChangesAsync();

        var passwordHasherMock = new Mock<IPasswordHasher>();
        passwordHasherMock
            .Setup(x => x.VerifyPassword(
                "Password123!",
                "hashed-password"))
            .Returns(true);

        var jwtTokenGeneratorMock = new Mock<IJwtTokenGenerator>();
        jwtTokenGeneratorMock
            .Setup(x => x.GenerateToken(author.Id, author.Email))
            .Returns("fake-jwt-token");

        var handler = new LoginAuthorCommandHandler(
            dbContext,
            passwordHasherMock.Object,
            jwtTokenGeneratorMock.Object);

        var command = new LoginAuthorCommand(
            " AUTHOR@EXAMPLE.COM ",
            "Password123!");

        // Act
        var result = await handler.Handle(
            command,
            CancellationToken.None);

        // Assert
        Assert.Equal("fake-jwt-token", result);

        passwordHasherMock.Verify(
            x => x.VerifyPassword("Password123!", "hashed-password"),
            Times.Once);

        jwtTokenGeneratorMock.Verify(
            x => x.GenerateToken(author.Id, author.Email),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenAuthorDoesNotExist_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var passwordHasherMock = new Mock<IPasswordHasher>();
        var jwtTokenGeneratorMock = new Mock<IJwtTokenGenerator>();

        var handler = new LoginAuthorCommandHandler(
            dbContext,
            passwordHasherMock.Object,
            jwtTokenGeneratorMock.Object);

        var command = new LoginAuthorCommand(
            "missing@example.com",
            "Password123!");

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.Handle(command, CancellationToken.None));

        passwordHasherMock.Verify(
            x => x.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);

        jwtTokenGeneratorMock.Verify(
            x => x.GenerateToken(It.IsAny<Guid>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WithIncorrectPassword_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        await using var dbContext = CreateDbContext();

        var author = new Author("author@example.com", "hashed-password");
        dbContext.Authors.Add(author);
        await dbContext.SaveChangesAsync();

        var passwordHasherMock = new Mock<IPasswordHasher>();
        passwordHasherMock
            .Setup(x => x.VerifyPassword(
                "WrongPassword!",
                "hashed-password"))
            .Returns(false);

        var jwtTokenGeneratorMock = new Mock<IJwtTokenGenerator>();

        var handler = new LoginAuthorCommandHandler(
            dbContext,
            passwordHasherMock.Object,
            jwtTokenGeneratorMock.Object);

        var command = new LoginAuthorCommand(
            "author@example.com",
            "WrongPassword!");

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.Handle(command, CancellationToken.None));

        jwtTokenGeneratorMock.Verify(
            x => x.GenerateToken(It.IsAny<Guid>(), It.IsAny<string>()),
            Times.Never);
    }

    private static GlossaryDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GlossaryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GlossaryDbContext(options);
    }
}
