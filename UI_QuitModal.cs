using System;
using Rust.UI.MainMenu;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class UI_QuitModal : Rust.UI.MainMenu.UI_Window
{
	// Token: 0x060000BA RID: 186 RVA: 0x00004814 File Offset: 0x00002A14
	protected override void Awake()
	{
		if (global::UI_QuitModal.Instance == null)
		{
			global::UI_QuitModal.Instance = this;
		}
		else if (global::UI_QuitModal.Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		base.Awake();
		this.SetUI(false);
		this._capture.enabled = false;
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00004868 File Offset: 0x00002A68
	protected override void OnOpened()
	{
		base.OnOpened();
		this._capture.enabled = true;
	}

	// Token: 0x060000BC RID: 188 RVA: 0x0000487C File Offset: 0x00002A7C
	protected override void OnClosed()
	{
		base.OnClosed();
		this._capture.enabled = false;
	}

	// Token: 0x060000BD RID: 189 RVA: 0x00004890 File Offset: 0x00002A90
	public void Quit()
	{
		ConsoleSystem.Run(ConsoleSystem.Option.Client, "quit", Array.Empty<object>());
	}

	// Token: 0x0400008D RID: 141
	public static global::UI_QuitModal Instance;

	// Token: 0x0400008E RID: 142
	[SerializeField]
	private global::UIEscapeCapture _capture;
}
