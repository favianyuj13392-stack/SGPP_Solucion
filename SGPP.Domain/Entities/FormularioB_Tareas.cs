using SGPP.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGPP.Domain.Entities;

public class FormularioB_Tareas : BaseEntity
{
    public int FormularioBId { get; set; }
    [ForeignKey("FormularioBId")]
    public FormularioB_Empresa FormularioB { get; set; } = null!;

    public string? DescripcionTarea { get; set; }
    public int Cumplimiento { get; set; }
    public string? AspectosPositivos { get; set; }
    public string? AspectosMejorar { get; set; }
}
