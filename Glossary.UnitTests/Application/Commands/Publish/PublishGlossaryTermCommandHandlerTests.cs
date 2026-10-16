using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Application.Commands.Publish;
using Glossary.Application.Exceptions;
using Glossary.Domain.Entities;
using Glossary.Domain.Enums;
using Glossary.Domain.Exceptions;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Glossary.UnitTests.Application.Commands.Publish;

public class PublishGlossaryTermCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithOwnDraftTerm_PublishesTerm()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var term = CreateDraftTerm(authorId);
        await using var dbContext = CreateDbContext();
        dbContext.GlossaryTerms.Add(term);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, authorId);

        // Act
        await handler.Handle(
            new PublishGlossaryTermCommand(term.Id),
            CancellationToken.None);

        // Assert
        var publishedTerm = await dbContext.GlossaryTerms
            .SingleAsync(x => x.Id == term.Id);

        Assert.Equal(GlossaryStatus.Published, publishedTerm.Status);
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
                new PublishGlossaryTermCommand(Guid.NewGuid()),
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
                new PublishGlossaryTermCommand(term.Id),
                CancellationToken.None));

        var unchangedTerm = await dbContext.GlossaryTerms
            .SingleAsync(x => x.Id == term.Id);

        Assert.Equal(GlossaryStatus.Draft, unchangedTerm.Status);
    }

    [Fact]
    public async Task Handle_WhenDefinitionIsInvalid_ThrowsDomainException()
    {
        // Arrange
        var authorId = Guid.NewGuid();
        var term = new GlossaryTerm(
            "Clean Architecture",
            "Too short.",
            authorId);

        await using var dbContext = CreateDbContext();
        dbContext.GlossaryTerms.Add(term);
        await dbContext.SaveChangesAsync();

        var handler = CreateHandler(dbContext, authorId);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(
                new PublishGlossaryTermCommand(term.Id),
                CancellationToken.None));

        Assert.Equal(GlossaryStatus.Draft, term.Status);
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

    private static PublishGlossaryTermCommandHandler CreateHandler(
        IApplicationDbContext dbContext,
        Guid userId)
    {
        var currentUserMock = new Mock<ICurrentUser>();
        currentUserMock
            .Setup(user => user.UserId)
            .Returns(userId);

        return new PublishGlossaryTermCommandHandler(
            dbContext,
            currentUserMock.Object);
    }
}
