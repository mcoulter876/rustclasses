using System;
using System.Collections.Generic;
using System.Linq;
using Rust.UI.MainMenu;
using UnityEngine;

// Token: 0x02001161 RID: 4449
public class KeybindCategory : MonoBehaviour
{
	// Token: 0x06006C4C RID: 27724 RVA: 0x0026EB00 File Offset: 0x0026CD00
	private void Awake()
	{
		for (int i = base.transform.GetSiblingIndex() + 1; i < base.transform.parent.childCount; i++)
		{
			Transform child = base.transform.parent.GetChild(i);
			if (child.GetComponent<global::KeybindCategory>() != null)
			{
				break;
			}
			Rust.UI.MainMenu.UI_SettingsTweakKeyBind component = child.GetComponent<Rust.UI.MainMenu.UI_SettingsTweakKeyBind>();
			if (!(component == null))
			{
				this.keybinds.Add(component);
			}
		}
	}

	// Token: 0x06006C4D RID: 27725 RVA: 0x0026EB70 File Offset: 0x0026CD70
	public void UpdateVisibility()
	{
		base.gameObject.SetActive(this.keybinds.Any((Rust.UI.MainMenu.UI_SettingsTweakKeyBind x) => x.isActiveAndEnabled));
	}

	// Token: 0x04006353 RID: 25427
	private List<Rust.UI.MainMenu.UI_SettingsTweakKeyBind> keybinds = new List<Rust.UI.MainMenu.UI_SettingsTweakKeyBind>();
}
