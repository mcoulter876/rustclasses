using System;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000A3B RID: 2619
public class CargoPlane : global::BaseEntity
{
	// Token: 0x06005322 RID: 21282 RVA: 0x001DBE9C File Offset: 0x001DA09C
	public override void ServerInit()
	{
		base.ServerInit();
		this.Initialize();
	}

	// Token: 0x06005323 RID: 21283 RVA: 0x001DBEAC File Offset: 0x001DA0AC
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.dropPosition == Vector3.zero)
		{
			this.Initialize();
		}
	}

	// Token: 0x06005324 RID: 21284 RVA: 0x001DBECC File Offset: 0x001DA0CC
	private void Initialize()
	{
		if (this.dropPosition == Vector3.zero)
		{
			this.dropPosition = this.RandomDropPosition();
		}
		this.UpdateDropPosition(this.dropPosition);
	}

	// Token: 0x06005325 RID: 21285 RVA: 0x001DBEF8 File Offset: 0x001DA0F8
	public void InitDropPosition(Vector3 newDropPosition)
	{
		this.dropPosition = newDropPosition;
		this.dropPosition.y = 0f;
	}

	// Token: 0x06005326 RID: 21286 RVA: 0x001DBF14 File Offset: 0x001DA114
	public Vector3 RandomDropPosition()
	{
		Vector3 vector = Vector3.zero;
		float num = 100f;
		float x = global::TerrainMeta.Size.x;
		do
		{
			vector = Vector3Ex.Range(-(x / 3f), x / 3f);
		}
		while (this.filter.GetFactor(vector, true, 0f) == 0f && (num -= 1f) > 0f);
		vector.y = 0f;
		return vector;
	}

	// Token: 0x06005327 RID: 21287 RVA: 0x001DBF84 File Offset: 0x001DA184
	public void UpdateDropPosition(Vector3 newDropPosition)
	{
		float x = global::TerrainMeta.Size.x;
		float y = global::TerrainMeta.HighestPoint.y + 250f;
		this.startPos = Vector3Ex.Range(-1f, 1f);
		this.startPos.y = 0f;
		this.startPos.Normalize();
		this.startPos *= x * 2f;
		this.startPos.y = y;
		this.endPos = this.startPos * -1f;
		this.endPos.y = this.startPos.y;
		this.startPos += newDropPosition;
		this.endPos += newDropPosition;
		this.secondsToTake = Vector3.Distance(this.startPos, this.endPos) / 50f;
		this.secondsToTake *= UnityEngine.Random.Range(0.95f, 1.05f);
		base.transform.position = this.startPos;
		base.transform.rotation = Quaternion.LookRotation(this.endPos - this.startPos);
		this.dropPosition = newDropPosition;
		Interface.CallHook("OnAirdrop", this, newDropPosition);
	}

	// Token: 0x06005328 RID: 21288 RVA: 0x001DC0D8 File Offset: 0x001DA2D8
	private void Update()
	{
		if (!base.isServer)
		{
			return;
		}
		this.secondsTaken += Time.deltaTime;
		float num = Mathf.InverseLerp(0f, this.secondsToTake, this.secondsTaken);
		if (!this.dropped && num >= 0.5f)
		{
			this.dropped = true;
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.prefabDrop.resourcePath, base.transform.position, default(Quaternion), true);
			if (baseEntity)
			{
				baseEntity.globalBroadcast = true;
				baseEntity.Spawn();
				Interface.CallHook("OnSupplyDropDropped", baseEntity, this);
			}
		}
		base.transform.position = Vector3.Lerp(this.startPos, this.endPos, num);
		base.transform.hasChanged = true;
		if (num >= 1f)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06005329 RID: 21289 RVA: 0x001DC1B4 File Offset: 0x001DA3B4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (base.isServer && info.forDisk)
		{
			info.msg.cargoPlane = Pool.Get<ProtoBuf.CargoPlane>();
			info.msg.cargoPlane.startPos = this.startPos;
			info.msg.cargoPlane.endPos = this.endPos;
			info.msg.cargoPlane.secondsToTake = this.secondsToTake;
			info.msg.cargoPlane.secondsTaken = this.secondsTaken;
			info.msg.cargoPlane.dropped = this.dropped;
			info.msg.cargoPlane.dropPosition = this.dropPosition;
		}
	}

	// Token: 0x0600532A RID: 21290 RVA: 0x001DC274 File Offset: 0x001DA474
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.fromDisk && info.msg.cargoPlane != null)
		{
			this.startPos = info.msg.cargoPlane.startPos;
			this.endPos = info.msg.cargoPlane.endPos;
			this.secondsToTake = info.msg.cargoPlane.secondsToTake;
			this.secondsTaken = info.msg.cargoPlane.secondsTaken;
			this.dropped = info.msg.cargoPlane.dropped;
			this.dropPosition = info.msg.cargoPlane.dropPosition;
		}
	}

	// Token: 0x0400410D RID: 16653
	public global::GameObjectRef prefabDrop;

	// Token: 0x0400410E RID: 16654
	public global::SpawnFilter filter;

	// Token: 0x0400410F RID: 16655
	public Vector3 startPos;

	// Token: 0x04004110 RID: 16656
	public Vector3 endPos;

	// Token: 0x04004111 RID: 16657
	public float secondsToTake;

	// Token: 0x04004112 RID: 16658
	public float secondsTaken;

	// Token: 0x04004113 RID: 16659
	public bool dropped;

	// Token: 0x04004114 RID: 16660
	public Vector3 dropPosition = Vector3.zero;
}
