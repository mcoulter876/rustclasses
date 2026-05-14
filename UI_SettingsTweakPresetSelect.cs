using System;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200196B RID: 6507
	public class UI_SettingsTweakPresetSelect : UI_SettingsTweakDropdown
	{
		// Token: 0x04008F55 RID: 36693
		public string StreamingAssetsFilename = "";

		// Token: 0x04008F56 RID: 36694
		public UI_SettingsTweakConvar[] TargetOptions;

		// Token: 0x04008F57 RID: 36695
		public string[] AdditionalTargetOptions;

		// Token: 0x04008F58 RID: 36696
		public UI_SettingsTweakPresetSelect.Presets[] PresetsArray;

		// Token: 0x04008F59 RID: 36697
		public int CustomIndex;

		// Token: 0x0200196C RID: 6508
		[Serializable]
		public struct Presets
		{
			// Token: 0x04008F5A RID: 36698
			public string[] PresetValues;
		}
	}
}
