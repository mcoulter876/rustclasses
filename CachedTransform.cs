using System;
using UnityEngine;

// Token: 0x02001247 RID: 4679
public struct CachedTransform<T> where T : Component
{
	// Token: 0x06006E3B RID: 28219 RVA: 0x00273BFC File Offset: 0x00271DFC
	public CachedTransform(T instance)
	{
		this.component = instance;
		if (this.component)
		{
			this.position = this.component.transform.position;
			this.rotation = this.component.transform.rotation;
			this.localScale = this.component.transform.localScale;
			return;
		}
		this.position = Vector3.zero;
		this.rotation = Quaternion.identity;
		this.localScale = Vector3.one;
	}

	// Token: 0x06006E3C RID: 28220 RVA: 0x00273C98 File Offset: 0x00271E98
	public void Apply()
	{
		if (this.component)
		{
			this.component.transform.SetPositionAndRotation(this.position, this.rotation);
			this.component.transform.localScale = this.localScale;
		}
	}

	// Token: 0x06006E3D RID: 28221 RVA: 0x00273CF4 File Offset: 0x00271EF4
	public void RotateAround(Vector3 center, Vector3 axis, float angle)
	{
		Quaternion rhs = Quaternion.AngleAxis(angle, axis);
		Vector3 b = rhs * (this.position - center);
		this.position = center + b;
		this.rotation *= Quaternion.Inverse(this.rotation) * rhs * this.rotation;
	}

	// Token: 0x17000887 RID: 2183
	// (get) Token: 0x06006E3E RID: 28222 RVA: 0x00273D58 File Offset: 0x00271F58
	public Matrix4x4 localToWorldMatrix
	{
		get
		{
			return Matrix4x4.TRS(this.position, this.rotation, this.localScale);
		}
	}

	// Token: 0x17000888 RID: 2184
	// (get) Token: 0x06006E3F RID: 28223 RVA: 0x00273D74 File Offset: 0x00271F74
	public Matrix4x4 worldToLocalMatrix
	{
		get
		{
			return this.localToWorldMatrix.inverse;
		}
	}

	// Token: 0x17000889 RID: 2185
	// (get) Token: 0x06006E40 RID: 28224 RVA: 0x00273D90 File Offset: 0x00271F90
	public Vector3 forward
	{
		get
		{
			return this.rotation * Vector3.forward;
		}
	}

	// Token: 0x1700088A RID: 2186
	// (get) Token: 0x06006E41 RID: 28225 RVA: 0x00273DA4 File Offset: 0x00271FA4
	public Vector3 up
	{
		get
		{
			return this.rotation * Vector3.up;
		}
	}

	// Token: 0x1700088B RID: 2187
	// (get) Token: 0x06006E42 RID: 28226 RVA: 0x00273DB8 File Offset: 0x00271FB8
	public Vector3 right
	{
		get
		{
			return this.rotation * Vector3.right;
		}
	}

	// Token: 0x06006E43 RID: 28227 RVA: 0x00273DCC File Offset: 0x00271FCC
	public static implicit operator bool(global::CachedTransform<T> instance)
	{
		return instance.component != null;
	}

	// Token: 0x040067A1 RID: 26529
	public T component;

	// Token: 0x040067A2 RID: 26530
	public Vector3 position;

	// Token: 0x040067A3 RID: 26531
	public Quaternion rotation;

	// Token: 0x040067A4 RID: 26532
	public Vector3 localScale;
}
