using System.ComponentModel.DataAnnotations;

namespace GPRSAdminPanel.Models;

public class MegaBytePackage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите количество МБ")]
    [Display(Name = "Мегабайты")]
    public int MegaBytes { get; set; }

    [Display(Name = "Дата добавления")]
    public DateTime? AddedDate { get; set; }
}
