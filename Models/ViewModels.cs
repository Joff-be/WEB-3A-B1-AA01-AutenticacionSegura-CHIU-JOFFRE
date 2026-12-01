using System.ComponentModel.DataAnnotations;
namespace AA01_AutenticacionSegura.Models;
public class RegisterViewModel
{
 [Required, StringLength(100)] [Display(Name="Nombre completo")] public string FullName {get;set;}="";
 [Required, EmailAddress] public string Email {get;set;}="";
 [Required(ErrorMessage="La contraseña es obligatoria."), StringLength(100, MinimumLength=8, ErrorMessage="La contraseña debe tener mínimo 8 caracteres."), RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$", ErrorMessage="La contraseña debe incluir mayúscula, minúscula, número y símbolo."), DataType(DataType.Password)] public string Password {get;set;}="";
 [Required(ErrorMessage="Debes confirmar la contraseña."), Compare(nameof(Password), ErrorMessage="Las contraseñas no coinciden."), DataType(DataType.Password)] [Display(Name="Confirmar contraseña")] public string ConfirmPassword {get;set;}="";
}
public class LoginViewModel { [Required,EmailAddress] public string Email{get;set;}=""; [Required,DataType(DataType.Password)] public string Password{get;set;}=""; [Display(Name="Recordarme")] public bool RememberMe{get;set;} }
public class ForgotPasswordViewModel { [Required,EmailAddress] public string Email{get;set;}=""; }
public class ResetPasswordViewModel { [Required,EmailAddress] public string Email{get;set;}=""; [Required] public string Token{get;set;}=""; [Required,MinLength(8),DataType(DataType.Password)] public string Password{get;set;}=""; [Required,Compare(nameof(Password)),DataType(DataType.Password)] public string ConfirmPassword{get;set;}=""; }
public class ChangePasswordViewModel { [Required,DataType(DataType.Password)] public string CurrentPassword{get;set;}=""; [Required,MinLength(8),DataType(DataType.Password)] public string NewPassword{get;set;}=""; [Required,Compare(nameof(NewPassword)),DataType(DataType.Password)] public string ConfirmPassword{get;set;}=""; }
