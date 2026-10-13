using Glossary.Domain.Enums;
using Glossary.Domain.Exceptions;

namespace Glossary.Domain.Entities;

public class GlossaryTerm
{
    private static readonly string[] ForbiddenWords =
    [
        "lorem",
        "test",
        "sample"
    ];

    private GlossaryTerm()
    {
    }

    public Guid Id { get; private set; }

    public string Term { get; private set; } = string.Empty;

    public string Definition { get; private set; } = string.Empty;

    public GlossaryStatus Status { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTimeOffset? DeletedAt { get; private set; }

    // main operations

    public static GlossaryTerm Create(
        string term,
        string definition,
        Guid createdByUserId)
    {
        EnsureTermIsNotEmpty(term);
        EnsureDefinitionIsNotEmpty(definition);
        EnsureCreatorIdIsValid(createdByUserId);

        return new GlossaryTerm
        {
            Id = Guid.NewGuid(),
            Term = term.Trim(),
            Definition = definition.Trim(),
            Status = GlossaryStatus.Draft,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Update(string term, string definition)
    {
        EnsureNotDeleted();
        EnsureDraft();

        EnsureTermIsNotEmpty(term);
        EnsureDefinitionIsNotEmpty(definition);

        Term = term.Trim();
        Definition = definition.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Publish()
    {
        EnsureNotDeleted();
        EnsureDraft();

        EnsureTermIsNotEmpty(Term);
        EnsureDefinitionIsAtLeast30Characters();
        EnsureDefinitionContainsNoForbiddenWords();

        Status = GlossaryStatus.Published;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Archive()
    {
        EnsureNotDeleted();

        if (Status != GlossaryStatus.Published)
        {
            throw new DomainException(
                "Only published terms can be archived.");
        }

        Status = GlossaryStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsDeleted()
    {
        EnsureNotDeleted();
        EnsureDraft();

        IsDeleted = true;
        DeletedAt = DateTimeOffset.UtcNow;
    }

    // Validation helpers

    private static void EnsureTermIsNotEmpty(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            throw new DomainException("Term cannot be empty.");
        }
    }

    private static void EnsureDefinitionIsNotEmpty(string definition)
    {
        if (string.IsNullOrWhiteSpace(definition))
        {
            throw new DomainException("Definition cannot be empty.");
        }
    }

    private static void EnsureCreatorIdIsValid(Guid createdByUserId)
    {
        if (createdByUserId == Guid.Empty)
        {
            throw new DomainException("Creator ID cannot be empty.");
        }
    }

    private void EnsureDefinitionIsAtLeast30Characters()
    {
        if (Definition.Length < 30)
        {
            throw new DomainException(
                "Definition must contain at least 30 characters.");
        }
    }

    private void EnsureDefinitionContainsNoForbiddenWords()
    {
        if (ContainsForbiddenWord(Definition))
        {
            throw new DomainException(
                "Definition contains a forbidden word.");
        }
    }

    private void EnsureDraft()
    {
        if (Status != GlossaryStatus.Draft)
        {
            throw new DomainException(
                "Only draft terms can be modified or deleted.");
        }
    }

    private void EnsureNotDeleted()
    {
        if (IsDeleted)
        {
            throw new DomainException(
                "A deleted term cannot be modified.");
        }
    }

    private static bool ContainsForbiddenWord(string definition)
    {
        return ForbiddenWords.Any(word =>
            definition.Contains(
                word,
                StringComparison.OrdinalIgnoreCase));
    }
}