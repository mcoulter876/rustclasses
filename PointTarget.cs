using System;
using UnityEngine;

// Token: 0x0200054C RID: 1356
public sealed class PointTarget : global::IAITarget
{
	// Token: 0x06003E0B RID: 15883 RVA: 0x00179F34 File Offset: 0x00178134
	public PointTarget(Vector3 pos, float radius = 3f)
	{
		this.Position = new Vector3?(pos);
		this._radius = Mathf.Max(0.1f, radius);
	}

	// Token: 0x17000474 RID: 1140
	// (get) Token: 0x06003E0C RID: 15884 RVA: 0x00179F5C File Offset: 0x0017815C
	public Vector3? Position { get; }

	// Token: 0x06003E0D RID: 15885 RVA: 0x00179F64 File Offset: 0x00178164
	public bool IsValid(global::BoatAI boat)
	{
		return this.Position != null;
	}

	// Token: 0x06003E0E RID: 15886 RVA: 0x00179F80 File Offset: 0x00178180
	public bool IsReached(global::BoatAI boat)
	{
		return this.Position != null && Vector3.Distance(boat.transform.position, this.Position.Value) <= this._radius;
	}

	// Token: 0x040028D6 RID: 10454
	private readonly float _radius;
}
