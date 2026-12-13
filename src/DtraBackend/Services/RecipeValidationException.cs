namespace DtraBackend.Services;

public sealed class RecipeValidationException(string message) : Exception(message);
