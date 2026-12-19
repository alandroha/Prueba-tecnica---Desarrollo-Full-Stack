namespace Logistics.Domain.Exceptions;

public abstract class DomainException(string message) : Exception(message);

public sealed class UnauthorizedDomainException(string message) : DomainException(message);

public sealed class BusinessRuleException(string message) : DomainException(message);

public sealed class NotFoundDomainException(string message) : DomainException(message);
