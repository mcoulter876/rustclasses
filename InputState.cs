using System;
using UnityEngine;

// Token: 0x02000BF1 RID: 3057
public class InputState
{
	// Token: 0x060059E3 RID: 23011 RVA: 0x001FE008 File Offset: 0x001FC208
	public bool IsDown(global::BUTTON btn)
	{
		return this.current != null && (this.SwallowedButtons & (int)btn) != (int)btn && (this.current.buttons & (int)btn) == (int)btn;
	}

	// Token: 0x060059E4 RID: 23012 RVA: 0x001FE034 File Offset: 0x001FC234
	public bool WasDown(global::BUTTON btn)
	{
		return this.previous != null && (this.previous.buttons & (int)btn) == (int)btn;
	}

	// Token: 0x060059E5 RID: 23013 RVA: 0x001FE050 File Offset: 0x001FC250
	public bool IsAnyDown()
	{
		return this.current != null && (float)(this.current.buttons & ~(float)this.SwallowedButtons) > 0f;
	}

	// Token: 0x060059E6 RID: 23014 RVA: 0x001FE078 File Offset: 0x001FC278
	public bool WasJustPressed(global::BUTTON btn)
	{
		return this.IsDown(btn) && !this.WasDown(btn);
	}

	// Token: 0x060059E7 RID: 23015 RVA: 0x001FE090 File Offset: 0x001FC290
	public bool WasJustReleased(global::BUTTON btn)
	{
		return !this.IsDown(btn) && this.WasDown(btn);
	}

	// Token: 0x060059E8 RID: 23016 RVA: 0x001FE0A4 File Offset: 0x001FC2A4
	public void SwallowButton(global::BUTTON btn)
	{
		if (this.current == null)
		{
			return;
		}
		this.SwallowedButtons |= (int)btn;
	}

	// Token: 0x060059E9 RID: 23017 RVA: 0x001FE0C0 File Offset: 0x001FC2C0
	public Quaternion AimAngle()
	{
		if (this.current == null)
		{
			return Quaternion.identity;
		}
		return Quaternion.Euler(this.current.aimAngles);
	}

	// Token: 0x060059EA RID: 23018 RVA: 0x001FE0E0 File Offset: 0x001FC2E0
	public Vector3 MouseDelta()
	{
		if (this.current == null)
		{
			return Vector3.zero;
		}
		return this.current.mouseDelta;
	}

	// Token: 0x060059EB RID: 23019 RVA: 0x001FE0FC File Offset: 0x001FC2FC
	public void Flip(InputMessage newcurrent)
	{
		this.SwallowedButtons = 0;
		this.previous.aimAngles = this.current.aimAngles;
		this.previous.buttons = this.current.buttons;
		this.previous.mouseDelta = this.current.mouseDelta;
		this.current.aimAngles = newcurrent.aimAngles;
		this.current.buttons = newcurrent.buttons;
		this.current.mouseDelta = newcurrent.mouseDelta;
	}

	// Token: 0x060059EC RID: 23020 RVA: 0x001FE188 File Offset: 0x001FC388
	public void Clear()
	{
		this.current.buttons = 0;
		this.previous.buttons = 0;
		this.SetMouseDelta(Vector3.zero);
		this.SwallowedButtons = 0;
	}

	// Token: 0x060059ED RID: 23021 RVA: 0x001FE1B4 File Offset: 0x001FC3B4
	public void SetMouseDelta(Vector3 d)
	{
		this.previous.mouseDelta = d;
		this.current.mouseDelta = d;
	}

	// Token: 0x04004828 RID: 18472
	public InputMessage current = new InputMessage
	{
		ShouldPool = false
	};

	// Token: 0x04004829 RID: 18473
	public InputMessage previous = new InputMessage
	{
		ShouldPool = false
	};

	// Token: 0x0400482A RID: 18474
	private int SwallowedButtons;
}
