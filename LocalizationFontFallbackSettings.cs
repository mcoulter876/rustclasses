using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;

// Token: 0x020010A2 RID: 4258
public class LocalizationFontFallbackSettings : global::BaseScriptableObject
{
	// Token: 0x06006B13 RID: 27411 RVA: 0x0026B298 File Offset: 0x00269498
	public static global::LocalizationFontFallbackSettings Get()
	{
		return FileSystem.Load<global::LocalizationFontFallbackSettings>("Assets/Content/UI/Fonts/Localization Font Fallback Settings.asset", true);
	}

	// Token: 0x06006B14 RID: 27412 RVA: 0x0026B2A8 File Offset: 0x002694A8
	public static void UpdateFonts()
	{
		string language = Translate.GetLanguage();
		global::LocalizationFontFallbackSettings localizationFontFallbackSettings = global::LocalizationFontFallbackSettings.Get();
		if (localizationFontFallbackSettings == null)
		{
			return;
		}
		Predicate<global::LocalizationFontFallbackSettings.FontConfig.LanguageFallbackFonts> <>9__0;
		foreach (global::LocalizationFontFallbackSettings.FontConfig fontConfig in localizationFontFallbackSettings.fontConfigs)
		{
			if (!(fontConfig.baseFont == null))
			{
				List<global::LocalizationFontFallbackSettings.FontConfig.LanguageFallbackFonts> fallbacksPerLanguage = fontConfig.fallbacksPerLanguage;
				Predicate<global::LocalizationFontFallbackSettings.FontConfig.LanguageFallbackFonts> match;
				if ((match = <>9__0) == null)
				{
					match = (<>9__0 = ((global::LocalizationFontFallbackSettings.FontConfig.LanguageFallbackFonts x) => x.languageName == language));
				}
				global::LocalizationFontFallbackSettings.FontConfig.LanguageFallbackFonts languageFallbackFonts = fallbacksPerLanguage.Find(match);
				if (languageFallbackFonts.fallbackFonts != null && languageFallbackFonts.fallbackFonts.Length != 0)
				{
					fontConfig.baseFont.fallbackFontAssetTable = languageFallbackFonts.fallbackFonts.Concat(fontConfig.baseFallback).Distinct<TMP_FontAsset>().ToList<TMP_FontAsset>();
				}
				else
				{
					fontConfig.baseFont.fallbackFontAssetTable = fontConfig.baseFallback;
				}
			}
		}
	}

	// Token: 0x04005E88 RID: 24200
	public List<global::LocalizationFontFallbackSettings.FontConfig> fontConfigs;

	// Token: 0x020010A3 RID: 4259
	[Serializable]
	public class FontConfig
	{
		// Token: 0x04005E89 RID: 24201
		public TMP_FontAsset baseFont;

		// Token: 0x04005E8A RID: 24202
		public List<TMP_FontAsset> baseFallback;

		// Token: 0x04005E8B RID: 24203
		public List<global::LocalizationFontFallbackSettings.FontConfig.LanguageFallbackFonts> fallbacksPerLanguage;

		// Token: 0x020010A4 RID: 4260
		[Serializable]
		public struct LanguageFallbackFonts
		{
			// Token: 0x04005E8C RID: 24204
			public string languageName;

			// Token: 0x04005E8D RID: 24205
			public TMP_FontAsset[] fallbackFonts;
		}
	}
}
