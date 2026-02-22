/* -----------------------------------------------------------------------------
 * Models
 * -------------------------------------------------------------------------- */

using System.ComponentModel.DataAnnotations.Schema;

namespace Dotnet.Samples.AspNetCore.MinimalApi;

[Table("Players")]
public class Player
{
    public int Id { get; set; }

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public int SquadNumber { get; set; }

    public string? Position { get; set; }

    public string? AbbrPosition { get; set; }
    
    public string? League { get; set; }

    public bool Starting11 { get; set; }


}
