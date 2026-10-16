using Glossary.Application.Abstractions;
using Glossary.Application.Abstractions.Security;
using Glossary.Application.Commands.Delete;
using Glossary.Application.Exceptions;
using Glossary.Domain.Entities;
using Glossary.Domain.Enums;
using Glossary.Domain.Exceptions;
using Glossary.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace Glossary.UnitTests.Application.Commands.Delete;

public class DeleteGlossaryTermCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithOwnDraftTerm_SoftDeletesTerm()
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
            new DeleteGlossaryTermCommand(term.Id),
            CancellationToken.None);

        // Assert
        Assert.True(term.IsDeleted);
        Assert.NotNull(term.DeletedAt);

        // IgnoreQueryFilters simulates inspecting the database directly,
        // because normal queries hide soft-deleted records.
        var storedTerm = await dbContext.GlossaryTerms
            .IgnoreQueryFilters()
            .SingleAsync(x => x.Id == term.Id);

        Assert.True(storedTerm.IsDeleted);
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
                new DeleteGlossaryTermCommand(Guid.NewGuid()),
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
                new DeleteGlossaryTermCommand(term.Id),
                CancellationToken.None));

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
                new DeleteGlossaryTermCommand(term.Id),
                CancellationToken.None));

        Assert.False(term.IsDeleted);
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

    private static DeleteGlossaryTermCommandHandler CreateHandler(
        IApplicationDbContext dbContext,
        Guid userId)
    {
        var currentUserMock = new Mock<ICurrentUser>();
        currentUserMock
            .Setup(user => user.UserId)
            .Returns(userId);

        return new DeleteGlossaryTermCommandHandler(
            dbContext,
            currentUserMock.Object);
    }
}
