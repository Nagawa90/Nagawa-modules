using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpensesModule.Models;

public class Expense
{
    public int Id { get; set; }

    [Required]
    public decimal Amount { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string? PayMethod { get; set; }
    public string? Status { get; set; }
    public string? Mcc { get; set; }
    public string? SenderPhone { get; set; }
    public string? SenderBank { get; set; }
    public string? OperationCode { get; set; }
    public string? Time { get; set; }

    public string? UserEmail { get; set; }

    public string? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public AppUser? User { get; set; }
}