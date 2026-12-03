namespace DesignPatterns.Behavioral.ChainOfResponsibility;

public sealed record Expense(string Employee, decimal Amount, string Reason);

public sealed record ApprovalResult(bool Approved, string ApprovedBy);

/// <summary>
/// Handler: approves what it can, otherwise passes the request to the next handler.
/// The sender does not know who will finally handle it.
/// </summary>
public abstract class Approver
{
    private Approver? _next;

    /// <summary>Links the next handler and returns it, so chains read left to right.</summary>
    public Approver SetNext(Approver next) => _next = next;

    public ApprovalResult Handle(Expense expense)
        => CanApprove(expense)
            ? new ApprovalResult(true, Title)
            : _next?.Handle(expense) ?? new ApprovalResult(false, "Nobody (limit exceeded)");

    protected abstract string Title { get; }
    protected abstract bool CanApprove(Expense expense);
}

public sealed class TeamLead : Approver
{
    protected override string Title => "Team Lead";
    protected override bool CanApprove(Expense expense) => expense.Amount <= 1_000m;
}

public sealed class Manager : Approver
{
    protected override string Title => "Manager";
    protected override bool CanApprove(Expense expense) => expense.Amount <= 10_000m;
}

public sealed class Director : Approver
{
    protected override string Title => "Director";
    protected override bool CanApprove(Expense expense) => expense.Amount <= 100_000m;
}
