using System;
using Rust;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011F2 RID: 4594
public class TextEntryCookie : MonoBehaviour
{
	// Token: 0x17000879 RID: 2169
	// (get) Token: 0x06006D75 RID: 28021 RVA: 0x00271F50 File Offset: 0x00270150
	public InputField control
	{
		get
		{
			return base.GetComponent<InputField>();
		}
	}

	// Token: 0x06006D76 RID: 28022 RVA: 0x00271F58 File Offset: 0x00270158
	private void OnEnable()
	{
		string @string = PlayerPrefs.GetString("TextEntryCookie_" + base.name);
		if (!string.IsNullOrEmpty(@string))
		{
			this.control.text = @string;
		}
		this.control.onValueChanged.Invoke(this.control.text);
	}

	// Token: 0x06006D77 RID: 28023 RVA: 0x00271FAC File Offset: 0x002701AC
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		PlayerPrefs.SetString("TextEntryCookie_" + base.name, this.control.text);
	}
}
