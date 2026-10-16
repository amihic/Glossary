using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Application.Commands.Update;
using Glossary.Application.Exceptions;
using Glossary.Domain.Entities;
using Glossary.Domain.Enums;
using Glossary.Domain.Exceptions;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Glossary.UnitTests.Application.Commands.Update;

public class UpdateGlossaryTermCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithOwnDraftTerm_UpdatesTerm()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var term = CreateDraftTerm(authorId);

        await using var dbContext = CreateDbContext();
        dbContext.GlossaryTerms.Add(term);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, authorId);

        var command = new UpdateGlossaryTermCommand(
            term.Id,
            "Updated term",
            "An updated definition that contains enough information.");

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        var updatedTerm = await dbContext.GlossaryTerms
            .SingleAsync(x => x.Id == term.Id);

        Assert.Equal("Updated term", updatedTerm.Term);
        Assert.Equal(
            "An updated definition that contains enough information.",
            updatedTerm.Definition);
        Assert.Equal(GlossaryStatus.Draft, updatedTerm.Status);
    }

    [Fact]
    public async Task Handle_WhenTermDoesNotExist_ThrowsKeyNotFoundException()
    {
        // Arrange
        await using var dbContext = CreateDbContext();
        var handler = CreateHandler(dbContext, Guid.NewGuid());

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(
                new UpdateGlossaryTermCommand(
                    Guid.NewGuid(),
                    "Updated term",
                    "An updated definition."),
                CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenTermBelongsToAnotherUser_ThrowsForbiddenAccessException()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();
        var term = CreateDraftTerm(ownerId);

        await using var dbContext = CreateDbContext();
        dbContext.GlossaryTerms.Add(term);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, anotherUserId);

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => handler.Handle(
                new UpdateGlossaryTermCommand(
                    term.Id,
                    "Updated term",
                    "An updated definition."),
                CancellationToken.None));

        Assert.Equal("Clean Architecture", term.Term);
        Assert.False(term.IsDeleted);
    }

    [Fact]
    public async Task Handle_WhenTermIsPublished_ThrowsDomainException()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var term = CreateDraftTerm(authorId);
        term.Publish();

        await using var dbContext = CreateDbContext();
        dbContext.GlossaryTerms.Add(term);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, authorId);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(
                new UpdateGlossaryTermCommand(
                    term.Id,
                    "Updated term",
                    "An updated definition that contains enough information."),
                CancellationToken.None));

        Assert.Equal("Clean Architecture", term.Term);
        Assert.Equal(GlossaryStatus.Published, term.Status);
    }

    private static GlossaryTerm CreateDraftTerm(Guid authorId)
    {
        return new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            authorId);
    }

    private static GlossaryDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GlossaryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GlossaryDbContext(options);
    }

    private static UpdateGlossaryTermCommandHandler CreateHandler(
        IApplicationDbContext dbContext,
        Guid userId)
    {
        var currentUserMock = new Mock<ICurrentUser>();
        currentUserMock
            .Setup(user => user.UserId)
            .Returns(userId);

        return new UpdateGlossaryTermCommandHandler(
            dbContext,
            currentUserMock.Object);
    }
}
