using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200195B RID: 6491
	public abstract class UI_SettingsGestureDraggable : global::BaseMonoBehaviour
	{
		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x0600942C RID: 37932 RVA: 0x00349FE4 File Offset: 0x003481E4
		// (set) Token: 0x0600942D RID: 37933 RVA: 0x00349FEC File Offset: 0x003481EC
		public global::GestureConfig gestureConfig { get; private set; }

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x0600942E RID: 37934 RVA: 0x00349FF8 File Offset: 0x003481F8
		// (set) Token: 0x0600942F RID: 37935 RVA: 0x0034A000 File Offset: 0x00348200
		public UI_SettingsGestureWheel wheel { get; private set; }

		// Token: 0x04008EFC RID: 36604
		[SerializeField]
		public RustButton button;

		// Token: 0x04008EFD RID: 36605
		[SerializeField]
		private GameObject draggedPrefab;
	}
}
