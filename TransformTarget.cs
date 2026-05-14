using System;
using UnityEngine;

// Token: 0x0200054D RID: 1357
public sealed class TransformTarget : global::IAITarget
{
	// Token: 0x17000475 RID: 1141
	// (get) Token: 0x06003E0F RID: 15887 RVA: 0x00179FC8 File Offset: 0x001781C8
	public Transform Transform
	{
		get
		{
			return this._t;
		}
	}

	// Token: 0x06003E10 RID: 15888 RVA: 0x00179FD0 File Offset: 0x001781D0
	public TransformTarget(Transform t, float radius = 0.5f)
	{
		this._t = t;
		this._radius = Mathf.Max(0.1f, radius);
	}

	// Token: 0x17000476 RID: 1142
	// (get) Token: 0x06003E11 RID: 15889 RVA: 0x00179FF0 File Offset: 0x001781F0
	public Vector3? Position
	{
		get
		{
			if (!this._t)
			{
				return null;
			}
			return new Vector3?(this._t.position);
		}
	}

	// Token: 0x06003E12 RID: 15890 RVA: 0x0017A024 File Offset: 0x00178224
	public bool IsValid(global::BoatAI self)
	{
		return this._t != null && this.Position != null;
	}

	// Token: 0x06003E13 RID: 15891 RVA: 0x0017A050 File Offset: 0x00178250
	public bool IsReached(global::BoatAI self)
	{
		return this._t != null && Vector3Ex.Distance2D(self.transform.position, this._t.position) <= this._radius;
	}

	// Token: 0x040028D8 RID: 10456
	private readonly Transform _t;

	// Token: 0x040028D9 RID: 10457
	private readonly float _radius;
}
