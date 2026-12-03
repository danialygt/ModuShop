using ModuShop.BuildingBlocks.Domain.Abstractions;
using ModuShop.BuildingBlocks.Domain.ValueObjects;

namespace ModuShop.Modules.Accounting.Domain.Entities;

/// <summary>
/// Immutable double-entry journal entry. Once posted, lines cannot change.
/// </summary>
public sealed class JournalEntry : AggregateRoot<Guid>
{
    private readonly List<JournalLine> _lines = [];

    private JournalEntry()
    {
    }

    public string Description { get; private set; } = string.Empty;
    public string IdempotencyKey { get; private set; } = string.Empty;
    public DateTime PostedAtUtc { get; private set; }
    public Guid? ReferenceId { get; private set; }
    public string? ReferenceType { get; private set; }
    public IReadOnlyCollection<JournalLine> Lines => _lines.AsReadOnly();

    public static JournalEntry Post(
        string description,
        string idempotencyKey,
        IEnumerable<(string AccountCode, Money Debit, Money Credit)> lines,
        Guid? referenceId = null,
        string? referenceType = null)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new DomainException("accounting.idempotency_required", "Idempotency key is required.");

        var entry = new JournalEntry
        {
            Id = Guid.NewGuid(),
            Description = description.Trim(),
            IdempotencyKey = idempotencyKey.Trim(),
            PostedAtUtc = DateTime.UtcNow,
            ReferenceId = referenceId,
            ReferenceType = referenceType
        };

        foreach (var (accountCode, debit, credit) in lines)
            entry._lines.Add(JournalLine.Create(entry.Id, accountCode, debit, credit));

        entry.EnsureBalanced();
        return entry;
    }

    private void EnsureBalanced()
    {
        if (_lines.Count < 2)
            throw new DomainException("accounting.min_lines", "At least two journal lines are required.");

        var currency = _lines[0].Debit.Currency;
        var totalDebit = Money.Zero(currency);
        var totalCredit = Money.Zero(currency);

        foreach (var line in _lines)
        {
            totalDebit = totalDebit.Add(line.Debit);
            totalCredit = totalCredit.Add(line.Credit);
        }

        if (totalDebit != totalCredit)
            throw new DomainException("accounting.unbalanced", $"Journal is unbalanced: debit {totalDebit} credit {totalCredit}");
    }
}

public sealed class JournalLine : Entity<Guid>
{
    private JournalLine()
    {
    }

    public Guid JournalEntryId { get; private set; }
    public string AccountCode { get; private set; } = string.Empty;
    public Money Debit { get; private set; } = Money.Zero();
    public Money Credit { get; private set; } = Money.Zero();

    public static JournalLine Create(Guid journalEntryId, string accountCode, Money debit, Money credit)
    {
        if (string.IsNullOrWhiteSpace(accountCode))
            throw new DomainException("accounting.account_required", "Account code is required.");
        if (debit.Amount > 0 && credit.Amount > 0)
            throw new DomainException("accounting.line_both_sides", "A line cannot have both debit and credit.");
        if (debit.Amount == 0 && credit.Amount == 0)
            throw new DomainException("accounting.line_empty", "A line must have debit or credit.");

        return new JournalLine
        {
            Id = Guid.NewGuid(),
            JournalEntryId = journalEntryId,
            AccountCode = accountCode.Trim(),
            Debit = debit,
            Credit = credit
        };
    }
}
