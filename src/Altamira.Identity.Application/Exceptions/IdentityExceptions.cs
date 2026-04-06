namespace Altamira.Identity.Application.Exceptions;

public class TenantNotFoundException(string hint)
    : Exception($"Tenant not found: '{hint}'");

public class UserNotFoundException(Guid id)
    : Exception($"User not found: {id}");

public class ConflictException(string message) : Exception(message);

public class ForbiddenException(string message) : Exception(message);
