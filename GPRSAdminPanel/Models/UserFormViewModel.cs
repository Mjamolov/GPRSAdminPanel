using System.ComponentModel.DataAnnotations;
using GPRSAdminPanel.Constants;

namespace GPRSAdminPanel.Models;

public class UserFormViewModel
{
    public string? Id { get; set; }

    [Required(ErrorMessage = "Введите имя пользователя")]
    [Display(Name = "Логин")]
    public string UserName { get; set; } = string.Empty;

    [Display(Name = "Имя")]
    public string? FirstName { get; set; }

    [Display(Name = "Фамилия")]
    public string? LastName { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Подтверждение пароля")]
    [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
    public string? ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Выберите роль")]
    [Display(Name = "Роль")]
    public string SelectedRole { get; set; } = Roles.Marketing;

    public bool IsEdit => !string.IsNullOrEmpty(Id);

    public static readonly Dictionary<string, string> RoleDisplayNames = new()
    {
        { Roles.Admin, "Администратор" },
        { Roles.Marketing, "Маркетинг" }
    };
}
