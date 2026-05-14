using System;
using Rust;
using Rust.UI;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020011F4 RID: 4596
public class ToggleCookie : MonoBehaviour
{
	// Token: 0x06006D7D RID: 28029 RVA: 0x00272064 File Offset: 0x00270264
	public void OnEnable()
	{
		RustButton rustButton;
		if (base.TryGetComponent<RustButton>(out rustButton))
		{
			bool flag;
			bool value = bool.TryParse(PlayerPrefs.GetString("ToggleCookie_" + base.name), out flag) ? flag : rustButton.Value;
			rustButton.Toggle(value, true, true);
			rustButton.OnPressed.AddListener(new UnityAction(this.OnPressed));
			rustButton.OnReleased.AddListener(new UnityAction(this.OnReleased));
		}
	}

	// Token: 0x06006D7E RID: 28030 RVA: 0x002720DC File Offset: 0x002702DC
	public void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		RustButton rustButton;
		if (base.TryGetComponent<RustButton>(out rustButton))
		{
			rustButton.OnPressed.RemoveListener(new UnityAction(this.OnPressed));
			rustButton.OnReleased.RemoveListener(new UnityAction(this.OnReleased));
		}
	}

	// Token: 0x06006D7F RID: 28031 RVA: 0x0027212C File Offset: 0x0027032C
	private void OnPressed()
	{
		this.OnChanged(true);
	}

	// Token: 0x06006D80 RID: 28032 RVA: 0x00272138 File Offset: 0x00270338
	private void OnReleased()
	{
		this.OnChanged(false);
	}

	// Token: 0x06006D81 RID: 28033 RVA: 0x00272144 File Offset: 0x00270344
	private void OnChanged(bool v)
	{
		PlayerPrefs.SetString("ToggleCookie_" + base.name, v.ToString());
	}
}
