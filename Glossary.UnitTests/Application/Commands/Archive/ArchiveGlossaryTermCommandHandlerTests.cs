using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Application.Commands.Archive;
using Glossary.Application.Exceptions;
using Glossary.Domain.Entities;
using Glossary.Domain.Enums;
using Glossary.Domain.Exceptions;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Glossary.UnitTests.Application.Commands.Archive;

public class ArchiveGlossaryTermCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithOwnPublishedTerm_ArchivesTerm()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var term = CreatePublishedTerm(authorId);

        await using var dbContext = CreateDbContext();
        dbContext.GlossaryTerms.Add(term);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, authorId);

        // Act
        await handler.Handle(
            new ArchiveGlossaryTermCommand(term.Id),
            CancellationToken.None);

        // Assert
        var archivedTerm = await dbContext.GlossaryTerms
            .SingleAsync(x => x.Id == term.Id);

        Assert.Equal(GlossaryStatus.Archived, archivedTerm.Status);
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
                new ArchiveGlossaryTermCommand(Guid.NewGuid()),
                CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WhenTermBelongsToAnotherUser_ThrowsForbiddenAccessException()
    {
        // Arrange
        var ownerId = Guid.NewGuid();
        var anotherUserId = Guid.NewGuid();
        var term = CreatePublishedTerm(ownerId);

        await using var dbContext = CreateDbContext();
        dbContext.GlossaryTerms.Add(term);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, anotherUserId);

        // Act & Assert
        await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => handler.Handle(
                new ArchiveGlossaryTermCommand(term.Id),
                CancellationToken.None));

        Assert.Equal(GlossaryStatus.Published, term.Status);
    }

    [Fact]
    public async Task Handle_WhenTermIsDraft_ThrowsDomainException()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var term = new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            authorId);

        await using var dbContext = CreateDbContext();
        dbContext.GlossaryTerms.Add(term);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, authorId);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(
                new ArchiveGlossaryTermCommand(term.Id),
                CancellationToken.None));

        Assert.Equal(GlossaryStatus.Draft, term.Status);
    }

    private static GlossaryTerm CreatePublishedTerm(Guid authorId)
    {
        var term = new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            authorId);

        term.Publish();

        return term;
    }

    private static GlossaryDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GlossaryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GlossaryDbContext(options);
    }

    private static ArchiveGlossaryTermCommandHandler CreateHandler(
        IApplicationDbContext dbContext,
        Guid userId)
    {
        var currentUserMock = new Mock<ICurrentUser>();
        currentUserMock
            .Setup(user => user.UserId)
            .Returns(userId);

        return new ArchiveGlossaryTermCommandHandler(
            dbContext,
            currentUserMock.Object);
    }
}
