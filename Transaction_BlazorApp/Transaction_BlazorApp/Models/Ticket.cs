using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Transaction_BlazorApp.Models;

[Table("tickets")]
public class Ticket
{
    public int Id { get; set; }

    // ConcurrencyCheck auf die bestehende Spalte setzen
    [ConcurrencyCheck]
    [Column("available")]
    public int Available { get; set; }
    
    [Column("is_locked")]
    public bool IsLocked { get; set; }
}