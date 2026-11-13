namespace Transaction_BlazorApp.Models;

using System.ComponentModel.DataAnnotations.Schema;

[Table("accounts")]
public class Account
{
    public int Id { get; set; }

    [Column("amount")]
    public int Amount { get; set; }
}