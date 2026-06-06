using System.ComponentModel.DataAnnotations;
namespace FinanceBillingAnalytics.Web.ViewModels;
public class RegisterVm { [Required, EmailAddress] public string Email { get; set; } = ""; [Required, MinLength(6), DataType(DataType.Password)] public string Password { get; set; } = ""; }
