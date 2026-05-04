
using System.ComponentModel.DataAnnotations;

public enum Typeofpenishment
{
    [Display(Name ="Fine")]
    Fine=1,
    [Display(Name = "Punishment")]
    Punishment,
    [Display(Name = "Both")]
    Both
}
