using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200193A RID: 6458
	public class UI_ServerBrowser_ModifyComponentsOnCategory : MonoBehaviour
	{
		// Token: 0x04008E0A RID: 36362
		[SerializeField]
		private List<GameObject> _disableComponentsWhileActive = new List<GameObject>();

		// Token: 0x04008E0B RID: 36363
		[SerializeField]
		private List<GameObject> _enableComponentsWhileActive = new List<GameObject>();
	}
}
