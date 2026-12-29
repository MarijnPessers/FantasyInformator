using System.Transactions;

namespace FantasyInformator.Tests.StandIns;

/// <summary>
/// Joins a transaction, remembers whether it was completed or undone, and can make completing it fail.
/// </summary>
public sealed class TransactionListener : IEnlistmentNotification
{
    private string? _joinedTransactionId;

    /// <summary>
    /// Makes completing the transaction fail when true.
    /// </summary>
    public bool FailsOnComplete { get; set; }

    /// <summary>
    /// True when the last joined transaction was completed.
    /// </summary>
    public bool IsCompleted { get; private set; }

    /// <summary>
    /// True when the last joined transaction was undone.
    /// </summary>
    public bool IsUndone { get; private set; }

    /// <summary>
    /// Joins this transaction once, and does nothing without a transaction.
    /// </summary>
    public void Join(Transaction? transaction)
    {
        if (transaction is null || transaction.TransactionInformation.LocalIdentifier == _joinedTransactionId)
        {
            return;
        }

        _joinedTransactionId = transaction.TransactionInformation.LocalIdentifier;
        IsCompleted = false;
        IsUndone = false;
        _ = transaction.EnlistVolatile(this, EnlistmentOptions.None);
    }

    /// <inheritdoc/>
    public void Prepare(PreparingEnlistment preparingEnlistment)
    {
        if (FailsOnComplete)
        {
            // The transaction doesn't call Rollback on the listener that refuses it.
            IsUndone = true;
            preparingEnlistment.ForceRollback();
        }
        else
        {
            preparingEnlistment.Prepared();
        }
    }

    /// <inheritdoc/>
    public void Commit(Enlistment enlistment)
    {
        IsCompleted = true;
        enlistment.Done();
    }

    /// <inheritdoc/>
    public void Rollback(Enlistment enlistment)
    {
        IsUndone = true;
        enlistment.Done();
    }

    /// <inheritdoc/>
    public void InDoubt(Enlistment enlistment) => enlistment.Done();
}
