using Glossary.Domain.Entities;
using Glossary.Domain.Enums;
using Glossary.Domain.Exceptions;

namespace Glossary.UnitTests.Domain.Entities;

public class GlossaryTermTests
{
    [Fact]
    public void Constructor_WithValidData_SetsDraftStatus()
    {
        // Arrange
        var term = "Clean Architecture";
        var definition = "An architectural approach that separates concerns.";
        var authorId = Guid.NewGuid();

        // Act
        var glossaryTerm = new GlossaryTerm(
            term,
            definition,
            authorId);

        // Assert
        Assert.Equal(term, glossaryTerm.Term);
        Assert.Equal(definition, glossaryTerm.Definition);
        Assert.Equal(authorId, glossaryTerm.CreatedByUserId);
        Assert.Equal(GlossaryStatus.Draft, glossaryTerm.Status);
        Assert.NotEqual(default, glossaryTerm.Id);
    }

    // publish tests

    [Fact]
    public void Publish_WithDefinitionShorterThan30Characters_ThrowsDomainException()
    {
        // Arrange
        var glossaryTerm = new GlossaryTerm(
            "Clean Architecture",
            "Too short definition.",
            Guid.NewGuid());

        // Act & Assert
        Assert.Throws<DomainException>(() => glossaryTerm.Publish());
    }

    [Theory]
    [InlineData("lorem")]
    [InlineData("TEST")]
    [InlineData("Sample")]
    public void Publish_WithForbiddenWordInDefinition_ThrowsDomainException(
        string forbiddenWord)
    {
        // Arrange
        var definition = $"This is a definition containing {forbiddenWord} and enough text to pass the length requirement.";
        var glossaryTerm = new GlossaryTerm(
            "Clean Architecture",
            definition,
            Guid.NewGuid());

        // Act & Assert
        Assert.Throws<DomainException>(() => glossaryTerm.Publish());
    }

    [Fact]
    public void Publish_WithValidData_ChangesStatusToPublished()
    {
        // Arrange
        var glossaryTerm = new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            Guid.NewGuid());

        // Act
        glossaryTerm.Publish();

        // Assert
        Assert.Equal(GlossaryStatus.Published, glossaryTerm.Status);
    }

    // archive tests


    [Fact]
    public void Archive_WhenTermIsDraft_ThrowsDomainException()
    {
        // Arrange
        var glossaryTerm = new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            Guid.NewGuid());

        // Act & Assert
        Assert.Throws<DomainException>(() => glossaryTerm.Archive());
    }

    [Fact]
    public void Archive_WhenTermIsPublished_ChangesStatusToArchived()
    {
        // Arrange
        var glossaryTerm = new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            Guid.NewGuid());

        glossaryTerm.Publish();

        // Act
        glossaryTerm.Archive();

        // Assert
        Assert.Equal(GlossaryStatus.Archived, glossaryTerm.Status);
    }

    // mark as deleted tests

    [Fact]
    public void MarkAsDeleted_WhenTermIsDraft_SetsDeletionProperties()
    {
        // Arrange
        var glossaryTerm = new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            Guid.NewGuid());

        // Act
        glossaryTerm.MarkAsDeleted();

        // Assert
        Assert.True(glossaryTerm.IsDeleted);
        Assert.NotNull(glossaryTerm.DeletedAt);
    }

    [Fact]
    public void MarkAsDeleted_WhenTermIsPublished_ThrowsDomainException()
    {
        // Arrange
        var glossaryTerm = new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            Guid.NewGuid());

        glossaryTerm.Publish();

        // Act & Assert
        Assert.Throws<DomainException>(() => glossaryTerm.MarkAsDeleted());
    }

    // update tests


    [Fact]
    public void Update_WhenTermIsDraft_UpdatesTermAndDefinition()
    {
        // Arrange
        var glossaryTerm = new GlossaryTerm(
            "Old term",
            "Old definition",
            Guid.NewGuid());

        // Act
        glossaryTerm.Update(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.");

        // Assert
        Assert.Equal("Clean Architecture", glossaryTerm.Term);
        Assert.Equal(
            "An architectural approach that separates concerns into independent layers.",
            glossaryTerm.Definition);
    }

    [Fact]
    public void Update_WhenTermIsPublished_ThrowsDomainException()
    {
        // Arrange
        var glossaryTerm = new GlossaryTerm(
            "Clean Architecture",
            "An architectural approach that separates concerns into independent layers.",
            Guid.NewGuid());

        glossaryTerm.Publish();

        // Act & Assert
        Assert.Throws<DomainException>(() =>
            glossaryTerm.Update(
                "Updated term",
                "An updated definition that is long enough to meet the minimum length."));
    }



}