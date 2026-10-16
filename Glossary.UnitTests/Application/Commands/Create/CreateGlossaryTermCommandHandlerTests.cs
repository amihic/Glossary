using Glossary.Application.Abstractions.Security;
using Glossary.Application.Commands.Create;
using Glossary.Domain.Enums;
using Glossary.Domain.Exceptions;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Glossary.UnitTests.Application.Commands.Create;

public class CreateGlossaryTermCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidData_CreatesDraftTermAndSavesChanges()
    {
        // Arrange
        var authorId = Guid.NewGuid();

        var options = new DbContextOptionsBuilder<GlossaryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new GlossaryDbContext(options);

        var currentUserMock = new Mock<ICurrentUser>();
        currentUserMock
            .Setup(user => user.UserId)
            .Returns(authorId);

        var handler = new CreateGlossaryTermCommandHandler(
            dbContext,
            currentUserMock.Object);

        var command = new CreateGlossaryTermCommand(
            "  Clean Architecture  ",
            "  An architectural approach that separates concerns.  ");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        var createdTerm = await dbContext.GlossaryTerms
            .SingleAsync(term => term.Id == result);

        Assert.NotEqual(Guid.Empty, result);
        Assert.Equal("Clean Architecture", createdTerm.Term);
        Assert.Equal(
            "An architectural approach that separates concerns.",
            createdTerm.Definition);
        Assert.Equal(authorId, createdTerm.CreatedByUserId);
        Assert.Equal(GlossaryStatus.Draft, createdTerm.Status);
    }

    [Fact]
    public async Task Handle_WithEmptyTerm_ThrowsDomainException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<GlossaryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new GlossaryDbContext(options);

        var currentUserMock = new Mock<ICurrentUser>();
        currentUserMock
            .Setup(user => user.UserId)
            .Returns(Guid.NewGuid());

        var handler = new CreateGlossaryTermCommandHandler(
            dbContext,
            currentUserMock.Object);

        var command = new CreateGlossaryTermCommand(
            "   ",
            "A valid definition.");

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Empty(await dbContext.GlossaryTerms.ToListAsync());
    }


    [Fact]
    public async Task Handle_WithEmptyDefinition_ThrowsDomainException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<GlossaryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new GlossaryDbContext(options);

        var currentUserMock = new Mock<ICurrentUser>();
        currentUserMock
            .Setup(user => user.UserId)
            .Returns(Guid.NewGuid());

        var handler = new CreateGlossaryTermCommandHandler(
            dbContext,
            currentUserMock.Object);

        var command = new CreateGlossaryTermCommand(
            "Clean Architecture",
            "   ");

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Empty(await dbContext.GlossaryTerms.ToListAsync());
    }

    [Fact]
    public async Task Handle_WithEmptyCreatorId_ThrowsDomainException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<GlossaryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new GlossaryDbContext(options);

        var currentUserMock = new Mock<ICurrentUser>();
        currentUserMock
            .Setup(user => user.UserId)
            .Returns(Guid.Empty);

        var handler = new CreateGlossaryTermCommandHandler(
            dbContext,
            currentUserMock.Object);

        var command = new CreateGlossaryTermCommand(
            "Clean Architecture",
            "A valid definition for this glossary term.");

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Empty(await dbContext.GlossaryTerms.ToListAsync());
    }

}
