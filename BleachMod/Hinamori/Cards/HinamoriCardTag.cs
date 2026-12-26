
namespace HinamoriMod.HinamoriModCode.Cards;

/// <summary>
/// 雛森専用カードを破道・縛道などの効果対象として分類するタグ。
/// </summary>
[Flags]
public enum HinamoriCardTag
{
    None = 0,
    Hado = 1,
    Bakudo = 2,
    Kido = 4
}
