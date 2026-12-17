using Voidstrap.Models.Attributes;

namespace Voidstrap.Enums.FlagPresets;

public enum ProfileMode
{
    [EnumName(FromTranslation = "Common.Automatic")]
    Default,
    [EnumName(StaticName = "Featherstrap Performance")]
    Performance,
    [EnumName(StaticName = "Featherstrap Balanced")]
    Balanced,
    [EnumName(StaticName = "Featherstrap Quality")]
    Quality
}
