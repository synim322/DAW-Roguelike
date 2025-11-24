using UnityEngine;

/// <summary>
/// Базовый класс плагина (модификатора забега/раунда).
/// Это ScriptableObject, из него будем делать ассеты.
/// </summary>
public abstract class RunPluginDefinition : ScriptableObject
{
    [Header("Базовая инфа")]
    public string pluginName = "New Plugin";   // имя плагина (для UI)
    [TextArea]
    public string description;                // описание эффекта

    [Header("Тип плагина (для подсказок в UI)")]
    public bool isPositive;                   // улучшает игрока
    public bool isNegative;                   // ухудшает условия

    /// <summary>
    /// Короткий тег для UI, например "Buff", "Debuff", "Mixed".
    /// </summary>
    public virtual string GetTag()
    {
        if (isPositive && isNegative) return "Mixed";
        if (isPositive) return "Buff";
        if (isNegative) return "Debuff";
        return string.Empty;
    }

    /// <summary>
    /// Применить эффект плагина к текущему забегу.
    /// Вызывается ОДИН раз в момент выбора плагина.
    /// </summary>
    public abstract void Apply(
        GrooveScoreManager groove,
        SequencerPlayer sequencer,
        PatternController pattern
    );
}
