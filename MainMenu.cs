using System;
using Development.Attributes;
using Rust.UI.MainMenu;
using UnityEngine;

// Token: 0x0200002F RID: 47
[Development.Attributes.ResetStaticFields]
public static class MainMenu
{
	// Token: 0x060000B7 RID: 183 RVA: 0x000047D0 File Offset: 0x000029D0
	public static bool IsOpen()
	{
		return Rust.UI.MainMenu.UI_MenuManager.IsOpen;
	}

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x060000B8 RID: 184 RVA: 0x000047D8 File Offset: 0x000029D8
	public static Canvas Canvas
	{
		get
		{
			if (SingletonComponent<Rust.UI.MainMenu.UI_MenuManager>.Instance == null)
			{
				return null;
			}
			if (global::MainMenu._canvas == null)
			{
				global::MainMenu._canvas = SingletonComponent<Rust.UI.MainMenu.UI_MenuManager>.Instance.GetComponent<Canvas>();
			}
			return global::MainMenu._canvas;
		}
	}

	// Token: 0x0400008A RID: 138
	private static Canvas _canvas;
}
