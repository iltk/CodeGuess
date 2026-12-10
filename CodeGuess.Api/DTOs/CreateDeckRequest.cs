using System.ComponentModel.DataAnnotations;

namespace CodeGuess.Api.DTOs;

// POST api/deck   body: { "name": "C# Basics" }
public class CreateDeckRequest
{
    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;
}
