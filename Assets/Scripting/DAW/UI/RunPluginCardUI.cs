using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Карточка выбора плагина на экране конца раунда.
/// Показывает название, описание и тег (Buff/Debuff/Mixed),
/// и умеет сообщать RunManager, что плагин выбран.
/// </summary>
public class RunPluginCardUI : MonoBehaviour
{
    [Header("UI элементы")]
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public TMP_Text tagText;
    public Button selectButton;

    private RunPluginDefinition plugin;
    private RunManager runManager;

    /// <summary>
    /// Привязать данные плагина и RunManager к этой карточке.
    /// </summary>
    public void Bind(RunPluginDefinition plugin, RunManager manager)
    {
        this.plugin = plugin;
        this.runManager = manager;

        if (plugin == null)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);

        if (titleText != null)
            titleText.text = plugin.pluginName;

        if (descriptionText != null)
            descriptionText.text = plugin.description;

        if (tagText != null)
        {
            string tag = plugin.GetTag();
            tagText.text = string.IsNullOrEmpty(tag) ? "" : tag;
        }

        if (selectButton != null)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(OnSelectClicked);
        }
    }

    private void OnSelectClicked()
    {
        if (runManager != null && plugin != null)
        {
            runManager.OnPluginChosen(plugin);
        }
    }
}
