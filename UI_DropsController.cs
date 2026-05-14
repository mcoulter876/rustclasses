using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200192A RID: 6442
	public class UI_DropsController : FacepunchBehaviour
	{
		// Token: 0x04008DB1 RID: 36273
		[SerializeField]
		private GameObject _dropPrefab;

		// Token: 0x04008DB2 RID: 36274
		[SerializeField]
		private Transform _dropsParent;

		// Token: 0x04008DB3 RID: 36275
		[ClientVar(Saved = true)]
		public static bool show_placeholder_drop_data;

		// Token: 0x04008DB4 RID: 36276
		private const int MAX_DROPS = 3;
	}
}
