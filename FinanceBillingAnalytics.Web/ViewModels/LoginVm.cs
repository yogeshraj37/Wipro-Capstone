using System.ComponentModel.DataAnnotations;
namespace FinanceBillingAnalytics.Web.ViewModels;
public class LoginVm { [Required, EmailAddress] public string Email { get; set; } = ""; [Required, DataType(DataType.Password)] public string Password { get; set; } = ""; }
