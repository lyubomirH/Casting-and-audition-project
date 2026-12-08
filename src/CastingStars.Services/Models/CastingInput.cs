namespace CastingStars.Services.Models;

/// <summary>Данни за създаване/редакция на кастинг.</summary>
public record CastingInput(
    string Title,
    string Description,
    string Requirements,
    string Location,
    DateTime Deadline);
