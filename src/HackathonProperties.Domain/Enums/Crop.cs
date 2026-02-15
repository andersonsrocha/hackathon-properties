using System.ComponentModel;

namespace HackathonProperties.Domain.Enums;

public enum Crop
{
    [Description("Nenhuma")]
    None = 0,
    [Description("Soja")]
    Soybean = 1,
    [Description("Milho")]
    Corn = 2,
    [Description("Trigo")]
    Wheat = 3,
    [Description("Algodão")]
    Cotton = 4,
    [Description("Arroz")]
    Rice = 5,
    [Description("Cevada")]
    Barley = 6,
    [Description("Aveia")]
    Oats = 7,
    [Description("Sorgo")]
    Sorghum = 8,
    [Description("Canola")]
    Canola = 9,
    [Description("Girassol")]
    Sunflower = 10
}
