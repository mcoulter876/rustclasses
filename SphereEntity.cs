using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020008B4 RID: 2228
public class SphereEntity : global::BaseEntity
{
	// Token: 0x06004B66 RID: 19302 RVA: 0x001B8518 File Offset: 0x001B6718
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.sphereEntity = Pool.Get<ProtoBuf.SphereEntity>();
		info.msg.sphereEntity.radius = this.currentRadius;
	}

	// Token: 0x06004B67 RID: 19303 RVA: 0x001B8548 File Offset: 0x001B6748
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer)
		{
			if (info.msg.sphereEntity != null)
			{
				this.currentRadius = (this.lerpRadius = info.msg.sphereEntity.radius);
			}
			this.UpdateScale();
		}
	}

	// Token: 0x06004B68 RID: 19304 RVA: 0x001B8598 File Offset: 0x001B6798
	public void LerpRadiusTo(float radius, float speed)
	{
		this.lerpRadius = radius;
		this.lerpSpeed = speed;
	}

	// Token: 0x06004B69 RID: 19305 RVA: 0x001B85A8 File Offset: 0x001B67A8
	public void UpdateScale()
	{
		base.transform.localScale = new Vector3(this.currentRadius, this.currentRadius, this.currentRadius);
	}

	// Token: 0x06004B6A RID: 19306 RVA: 0x001B85CC File Offset: 0x001B67CC
	public void Update()
	{
		if (this.currentRadius == this.lerpRadius)
		{
			return;
		}
		if (base.isServer)
		{
			this.currentRadius = Mathf.MoveTowards(this.currentRadius, this.lerpRadius, Time.deltaTime * this.lerpSpeed);
			this.UpdateScale();
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x04003803 RID: 14339
	public float currentRadius = 1f;

	// Token: 0x04003804 RID: 14340
	public float lerpRadius = 1f;

	// Token: 0x04003805 RID: 14341
	public float lerpSpeed = 1f;
}
