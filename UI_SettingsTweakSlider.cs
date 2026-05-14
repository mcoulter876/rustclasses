using System;
using UnityEngine.Events;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200196D RID: 6509
	public class UI_SettingsTweakSlider : UI_SettingsTweakConvar
	{
		// Token: 0x06009444 RID: 37956 RVA: 0x0034A0FC File Offset: 0x003482FC
		private float GetSliderValue()
		{
			return this.rustSliderControl.Value;
		}

		// Token: 0x04008F5B RID: 36699
		public RustSlider rustSliderControl;

		// Token: 0x04008F5C RID: 36700
		public RustInput rustInput;

		// Token: 0x04008F5D RID: 36701
		public bool applyOnMouseUp;

		// Token: 0x04008F5E RID: 36702
		private TimeSince mouseDown;

		// Token: 0x04008F5F RID: 36703
		public UnityEvent OnMouseUp;
	}
}
