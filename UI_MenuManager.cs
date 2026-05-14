using System;
using System.Collections.Generic;
using Development.Attributes;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001925 RID: 6437
	[Development.Attributes.ResetStaticFields]
	public class UI_MenuManager : SingletonComponent<UI_MenuManager>
	{
		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x060093E7 RID: 37863 RVA: 0x00349804 File Offset: 0x00347A04
		public Transform GenericPopupParent
		{
			get
			{
				return this._genericPopupParent;
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x060093E8 RID: 37864 RVA: 0x0034980C File Offset: 0x00347A0C
		public static bool IsOpen
		{
			get
			{
				return UI_MenuManager._isOpen;
			}
		}

		// Token: 0x04008DA0 RID: 36256
		[SerializeField]
		private UI_Popup _genericPopupPrefab;

		// Token: 0x04008DA1 RID: 36257
		[SerializeField]
		private Transform _genericPopupParent;

		// Token: 0x04008DA2 RID: 36258
		[Header("Drops")]
		[SerializeField]
		private UI_DropsController _dropsController;

		// Token: 0x04008DA3 RID: 36259
		[SerializeField]
		[Header("Background Image Settings")]
		private CanvasGroup _homeVideoOverlay;

		// Token: 0x04008DA4 RID: 36260
		[SerializeField]
		private float _homeVideoOverlayAlpha = 1f;

		// Token: 0x04008DA5 RID: 36261
		[SerializeField]
		private float _otherPageVideoOverlayAlpha = 0.98f;

		// Token: 0x04008DA6 RID: 36262
		[SerializeField]
		private CanvasGroup _pageBackgroundOverlay;

		// Token: 0x04008DA7 RID: 36263
		[SerializeField]
		private float _pageBackgroundOverlayAlpha = 0.98f;

		// Token: 0x04008DA8 RID: 36264
		public static Action OnOpenStateChanged;

		// Token: 0x04008DA9 RID: 36265
		private static bool _isOpen = true;

		// Token: 0x04008DAA RID: 36266
		public List<GameObject> HideInMenu = new List<GameObject>();

		// Token: 0x04008DAB RID: 36267
		public List<GameObject> HideInGame = new List<GameObject>();

		// Token: 0x04008DAC RID: 36268
		private UI_MenuNavigationGroup _navGroup;
	}
}
