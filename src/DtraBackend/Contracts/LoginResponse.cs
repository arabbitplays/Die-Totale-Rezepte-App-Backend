namespace DtraBackend.Contracts;

public sealed record LoginResponse(bool Authenticated, string? Name);
