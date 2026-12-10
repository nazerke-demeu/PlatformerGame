using System.Collections;
using UnityEngine;
using UnityEngine.Localization.Settings;

public class LanguageMenu : MonoBehaviour
{
    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;   // ждём, пока загрузятся таблицы
        SelectLocale(PlayerPrefs.GetString("lang", "kk"));
    }

    public void SelectLocale(string code)   // кнопки передают "kk", "ru" или "en"
    {
        var locale = LocalizationSettings.AvailableLocales.GetLocale(
            new UnityEngine.Localization.LocaleIdentifier(code));
        if (locale == null) return;
        LocalizationSettings.SelectedLocale = locale;
        PlayerPrefs.SetString("lang", code);   // запоминаем выбор после перезапуска
    }
}