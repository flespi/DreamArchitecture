namespace CleanArchitecture.Application.Common.Data;

/// <summary>
/// Represents a source of data that supports transactional operations.
/// </summary>
public interface IDatabaseBase : ITransactional
{
}
