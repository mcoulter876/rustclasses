using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000322 RID: 802
public class ZiplineArrivalPoint : global::BaseEntity
{
	// Token: 0x0600335C RID: 13148 RVA: 0x0014B0EC File Offset: 0x001492EC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.ZiplineArrival == null)
		{
			info.msg.ZiplineArrival = Pool.Get<ProtoBuf.ZiplineArrivalPoint>();
		}
		info.msg.ZiplineArrival.linePoints = Pool.Get<List<VectorData>>();
		foreach (Vector3 v in this.linePositions)
		{
			info.msg.ZiplineArrival.linePoints.Add(v);
		}
	}

	// Token: 0x0600335D RID: 13149 RVA: 0x0014B16C File Offset: 0x0014936C
	public void SetPositions(List<Vector3> points)
	{
		this.linePositions = new Vector3[points.Count];
		for (int i = 0; i < points.Count; i++)
		{
			this.linePositions[i] = points[i];
		}
	}

	// Token: 0x0600335E RID: 13150 RVA: 0x0014B1B0 File Offset: 0x001493B0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ZiplineArrival != null && this.linePositions == null)
		{
			this.linePositions = new Vector3[info.msg.ZiplineArrival.linePoints.Count];
			for (int i = 0; i < info.msg.ZiplineArrival.linePoints.Count; i++)
			{
				this.linePositions[i] = info.msg.ZiplineArrival.linePoints[i];
			}
		}
	}

	// Token: 0x0600335F RID: 13151 RVA: 0x0014B240 File Offset: 0x00149440
	public override void ResetState()
	{
		base.ResetState();
		this.linePositions = null;
	}

	// Token: 0x04001E3A RID: 7738
	public LineRenderer Line;

	// Token: 0x04001E3B RID: 7739
	private Vector3[] linePositions;
}
