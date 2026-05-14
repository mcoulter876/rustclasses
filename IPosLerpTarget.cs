using System;
using System.Collections.Generic;
using Rust.Interpolation;
using UnityEngine;

// Token: 0x0200067A RID: 1658
public interface IPosLerpTarget : global::ILerpInfo
{
	// Token: 0x06004116 RID: 16662
	float GetInterpolationInertia();

	// Token: 0x06004117 RID: 16663
	Vector3 GetNetworkPosition();

	// Token: 0x06004118 RID: 16664
	Quaternion GetNetworkRotation();

	// Token: 0x06004119 RID: 16665
	void SetNetworkPosition(Vector3 pos);

	// Token: 0x0600411A RID: 16666
	void SetNetworkRotation(Quaternion rot);

	// Token: 0x0600411B RID: 16667
	void DrawInterpolationState(Rust.Interpolation.Interpolator<Rust.Interpolation.TransformSnapshot>.Segment segment, List<Rust.Interpolation.TransformSnapshot> entries);

	// Token: 0x0600411C RID: 16668
	void LerpIdleDisable();
}
