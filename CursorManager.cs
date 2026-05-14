using System;
using Development.Attributes;
using UnityEngine;

// Token: 0x0200105A RID: 4186
[Development.Attributes.ResetStaticFields]
public class CursorManager : SingletonComponent<global::CursorManager>
{
	// Token: 0x06006AAA RID: 27306 RVA: 0x0026A9E0 File Offset: 0x00268BE0
	private void Update()
	{
		if (SingletonComponent<global::CursorManager>.Instance != this)
		{
			return;
		}
		if (global::CursorManager.iHoldOpen == 0 && global::CursorManager.iPreviousOpen == 0)
		{
			this.SwitchToGame();
		}
		else
		{
			this.SwitchToUI();
		}
		global::CursorManager.iPreviousOpen = global::CursorManager.iHoldOpen;
		global::CursorManager.iHoldOpen = 0;
	}

	// Token: 0x06006AAB RID: 27307 RVA: 0x0026AA1C File Offset: 0x00268C1C
	public void SwitchToGame()
	{
		if (Cursor.lockState != CursorLockMode.Locked)
		{
			Cursor.lockState = CursorLockMode.Locked;
		}
		if (Cursor.visible)
		{
			Cursor.visible = false;
		}
		global::CursorManager.lastTimeInvisible = Time.time;
	}

	// Token: 0x06006AAC RID: 27308 RVA: 0x0026AA44 File Offset: 0x00268C44
	private void SwitchToUI()
	{
		if (Cursor.lockState != CursorLockMode.None)
		{
			Cursor.lockState = CursorLockMode.None;
		}
		if (!Cursor.visible)
		{
			Cursor.visible = true;
		}
		global::CursorManager.lastTimeVisible = Time.time;
	}

	// Token: 0x06006AAD RID: 27309 RVA: 0x0026AA6C File Offset: 0x00268C6C
	public static void HoldOpen(int frames = 1)
	{
		global::CursorManager.iHoldOpen += frames;
	}

	// Token: 0x06006AAE RID: 27310 RVA: 0x0026AA7C File Offset: 0x00268C7C
	public static bool WasVisible(float deltaTime)
	{
		return Time.time - global::CursorManager.lastTimeVisible <= deltaTime;
	}

	// Token: 0x06006AAF RID: 27311 RVA: 0x0026AA90 File Offset: 0x00268C90
	public static bool WasInvisible(float deltaTime)
	{
		return Time.time - global::CursorManager.lastTimeInvisible <= deltaTime;
	}

	// Token: 0x04005C87 RID: 23687
	private static int iHoldOpen;

	// Token: 0x04005C88 RID: 23688
	private static int iPreviousOpen;

	// Token: 0x04005C89 RID: 23689
	private static float lastTimeVisible;

	// Token: 0x04005C8A RID: 23690
	private static float lastTimeInvisible;
}
