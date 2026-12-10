using System.ComponentModel.DataAnnotations;

namespace GraGasJM.Models;

public enum ClassificacaoProduto
{
    [Display(Name = "Gás P13")]
    GasP13 = 1,

    [Display(Name = "Vasilhame P13")]
    VasilhameP13 = 2,

    [Display(Name = "Galão de Água")]
    GalaoDeAgua = 3,

    [Display(Name = "Vasilhame de Água")]
    VasilhameDeAgua = 4,

    [Display(Name = "Saco de Carvão Pequeno")]
    SacoCarvaoP = 5,

    [Display(Name = "Saco de Carvão Grande")]
    SacoCarvaoG = 6
}
