using System;
using Rust.Interpolation;
using UnityEngine;

// Token: 0x02000487 RID: 1159
public struct ServersideMountedWeaponInterpolatorTarget : Rust.Interpolation.ISnapshot<global::ServersideMountedWeaponInterpolatorTarget>
{
	// Token: 0x17000414 RID: 1044
	// (get) Token: 0x06003963 RID: 14691 RVA: 0x00165534 File Offset: 0x00163734
	// (set) Token: 0x06003964 RID: 14692 RVA: 0x0016553C File Offset: 0x0016373C
	public float Time { readonly get; set; }

	// Token: 0x06003965 RID: 14693 RVA: 0x00165548 File Offset: 0x00163748
	public ServersideMountedWeaponInterpolatorTarget(float time, float yaw, float pitch)
	{
		this.Time = time;
		this.yaw = yaw;
		this.pitch = pitch;
	}

	// Token: 0x06003966 RID: 14694 RVA: 0x00165560 File Offset: 0x00163760
	public void MatchValuesTo(global::ServersideMountedWeaponInterpolatorTarget entry)
	{
		this.yaw = entry.yaw;
		this.pitch = entry.pitch;
	}

	// Token: 0x06003967 RID: 14695 RVA: 0x0016557C File Offset: 0x0016377C
	public void Lerp(global::ServersideMountedWeaponInterpolatorTarget prev, global::ServersideMountedWeaponInterpolatorTarget next, float delta)
	{
		this.yaw = Mathf.LerpAngle(prev.yaw, next.yaw, delta);
		this.pitch = Mathf.LerpAngle(prev.pitch, next.pitch, delta);
	}

	// Token: 0x06003968 RID: 14696 RVA: 0x001655B0 File Offset: 0x001637B0
	public global::ServersideMountedWeaponInterpolatorTarget GetNew()
	{
		return default(global::ServersideMountedWeaponInterpolatorTarget);
	}

	// Token: 0x04002551 RID: 9553
	public float yaw;

	// Token: 0x04002552 RID: 9554
	public float pitch;
}
