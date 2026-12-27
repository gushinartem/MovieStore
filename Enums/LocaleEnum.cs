using System.ComponentModel.DataAnnotations;

namespace MovieStore.Enums
{
    public enum LocaleEnum
    {
        [Display(Name ="English(USA)")]
        en_US,
        [Display(Name = "Français")]
        fr
    }
}
