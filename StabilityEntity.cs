using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000931 RID: 2353
public class StabilityEntity : global::DecayEntity
{
	// Token: 0x06004DAF RID: 19887 RVA: 0x001C27F8 File Offset: 0x001C09F8
	public override void ResetState()
	{
		base.ResetState();
		this.cachedStability = 0f;
		this.cachedDistanceFromGround = int.MaxValue;
		if (base.isServer)
		{
			this.supports = null;
			this.stabilityStrikes = 0;
			this.dirty = false;
		}
	}

	// Token: 0x06004DB0 RID: 19888 RVA: 0x001C2834 File Offset: 0x001C0A34
	public void InitializeSupports()
	{
		this.supports = new List<global::StabilityEntity.Support>();
		if (this.grounded || (base.HasParent() && !base.GetParentEntity().AllowInitChildSupports()))
		{
			return;
		}
		List<global::EntityLink> entityLinks = base.GetEntityLinks(true);
		for (int i = 0; i < entityLinks.Count; i++)
		{
			global::EntityLink entityLink = entityLinks[i];
			if (entityLink.IsMale())
			{
				if (entityLink.socket is global::StabilitySocket)
				{
					this.supports.Add(new global::StabilityEntity.Support(this, entityLink, (entityLink.socket as global::StabilitySocket).support));
				}
				if (entityLink.socket is global::ConstructionSocket)
				{
					this.supports.Add(new global::StabilityEntity.Support(this, entityLink, (entityLink.socket as global::ConstructionSocket).support));
				}
			}
		}
	}

	// Token: 0x06004DB1 RID: 19889 RVA: 0x001C28F4 File Offset: 0x001C0AF4
	public int DistanceFromGround(global::StabilityEntity ignoreEntity = null)
	{
		if (this.grounded || base.HasParent())
		{
			return 1;
		}
		if (this.supports == null)
		{
			return 1;
		}
		if (ignoreEntity == null)
		{
			ignoreEntity = this;
		}
		int num = int.MaxValue;
		for (int i = 0; i < this.supports.Count; i++)
		{
			global::StabilityEntity stabilityEntity = this.supports[i].SupportEntity(ignoreEntity);
			if (!(stabilityEntity == null))
			{
				int num2 = stabilityEntity.CachedDistanceFromGround(ignoreEntity);
				if (num2 != 2147483647)
				{
					num = Mathf.Min(num, num2 + 1);
				}
			}
		}
		return num;
	}

	// Token: 0x06004DB2 RID: 19890 RVA: 0x001C297C File Offset: 0x001C0B7C
	public float SupportValue(out global::StabilityEntity supportEntity, global::StabilityEntity ignoreEntity = null)
	{
		supportEntity = null;
		if (this.grounded || base.HasParent())
		{
			return 1f;
		}
		if (this.supports == null)
		{
			return 1f;
		}
		if (ignoreEntity == null)
		{
			ignoreEntity = this;
		}
		float num = 0f;
		for (int i = 0; i < this.supports.Count; i++)
		{
			global::StabilityEntity.Support support = this.supports[i];
			supportEntity = support.SupportEntity(ignoreEntity);
			if (!(supportEntity == null))
			{
				float num2 = supportEntity.CachedSupportValue(ignoreEntity);
				if (num2 != 0f)
				{
					num += num2 * support.factor;
				}
			}
		}
		return Mathf.Clamp01(num);
	}

	// Token: 0x06004DB3 RID: 19891 RVA: 0x001C2A1C File Offset: 0x001C0C1C
	public int CachedDistanceFromGround(global::StabilityEntity ignoreEntity = null)
	{
		if (this.grounded || base.HasParent())
		{
			return 1;
		}
		if (this.supports == null)
		{
			return 1;
		}
		if (ignoreEntity == null)
		{
			ignoreEntity = this;
		}
		int num = int.MaxValue;
		for (int i = 0; i < this.supports.Count; i++)
		{
			global::StabilityEntity stabilityEntity = this.supports[i].SupportEntity(ignoreEntity);
			if (!(stabilityEntity == null))
			{
				int num2 = stabilityEntity.cachedDistanceFromGround;
				if (num2 != 2147483647)
				{
					num = Mathf.Min(num, num2 + 1);
				}
			}
		}
		return num;
	}

	// Token: 0x06004DB4 RID: 19892 RVA: 0x001C2AA4 File Offset: 0x001C0CA4
	public float CachedSupportValue(global::StabilityEntity ignoreEntity = null)
	{
		if (this.grounded || base.HasParent())
		{
			return 1f;
		}
		if (this.supports == null)
		{
			return 1f;
		}
		if (ignoreEntity == null)
		{
			ignoreEntity = this;
		}
		float num = 0f;
		for (int i = 0; i < this.supports.Count; i++)
		{
			global::StabilityEntity.Support support = this.supports[i];
			global::StabilityEntity stabilityEntity = support.SupportEntity(ignoreEntity);
			if (!(stabilityEntity == null))
			{
				float num2 = stabilityEntity.cachedStability;
				if (num2 != 0f)
				{
					num += num2 * support.factor;
				}
			}
		}
		return Mathf.Clamp01(num);
	}

	// Token: 0x06004DB5 RID: 19893 RVA: 0x001C2B40 File Offset: 0x001C0D40
	public void LogStabilityUpdate(string reason)
	{
		DebugEx.Log(string.Format("[Stability] [Depth:{0}] Updating {1} at position {2} with distance {3} and building ID {4} due to ({5})", new object[]
		{
			this.stabilityUpdateDepth,
			this,
			base.transform.position,
			this.cachedDistanceFromGround,
			this.buildingID,
			reason
		}), StackTraceLogType.None);
	}

	// Token: 0x06004DB6 RID: 19894 RVA: 0x001C2BA8 File Offset: 0x001C0DA8
	public virtual void StabilityCheck()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		if (Interface.CallHook("OnEntityStabilityCheck", this) != null)
		{
			return;
		}
		if (this.supports == null)
		{
			this.InitializeSupports();
		}
		bool flag = false;
		int num = this.DistanceFromGround(null);
		if (num != this.cachedDistanceFromGround)
		{
			float num2 = (float)this.cachedDistanceFromGround;
			this.cachedDistanceFromGround = num;
			if (!ConVar.Stability.support_highest_stability)
			{
				if (ConVar.Stability.log_stability_updates)
				{
					this.LogStabilityUpdate(string.Format("old distance : {0} != new distance {1}", num2, num));
				}
				flag = true;
			}
		}
		global::StabilityEntity stabilityEntity;
		float num3 = this.SupportValue(out stabilityEntity, null);
		if (Mathf.Abs(this.cachedStability - num3) > ConVar.Stability.accuracy)
		{
			if (ConVar.Stability.log_stability_updates)
			{
				this.LogStabilityUpdate(string.Format("old stability: {0} new stability: {1} support entity: {2}", this.cachedStability, num3, (stabilityEntity == null) ? "null" : stabilityEntity.ToString()));
			}
			this.cachedStability = num3;
			flag = true;
		}
		if (flag)
		{
			this.dirty = true;
			this.UpdateConnectedEntities();
			this.UpdateStability(this.stabilityUpdateDepth + 1);
		}
		else if (this.dirty)
		{
			this.dirty = false;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		if (num3 >= ConVar.Stability.collapse)
		{
			this.stabilityStrikes = 0;
			return;
		}
		if (this.stabilityStrikes < ConVar.Stability.strikes)
		{
			if (ConVar.Stability.log_stability_updates)
			{
				this.LogStabilityUpdate(string.Format("stability strikes {0} / {1}", this.stabilityStrikes, ConVar.Stability.strikes));
			}
			this.UpdateStability(this.stabilityUpdateDepth + 1);
			this.stabilityStrikes++;
			return;
		}
		if (ConVar.Stability.log_stability_death)
		{
			Debug.Log(string.Format("Killing '{0}' at position {1} due to low stability: {2} < {3}%", new object[]
			{
				this.ToString(),
				base.transform.position,
				Math.Round((double)(num3 * 100f), 2),
				Math.Round((double)(ConVar.Stability.collapse * 100f), 1)
			}));
		}
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06004DB7 RID: 19895 RVA: 0x001C2DA0 File Offset: 0x001C0FA0
	public void UpdateStability(int depth = 0)
	{
		this.stabilityUpdateDepth = depth;
		global::StabilityEntity.stabilityCheckQueue.Add(this);
	}

	// Token: 0x06004DB8 RID: 19896 RVA: 0x001C2DB4 File Offset: 0x001C0FB4
	public void UpdateSurroundingEntities()
	{
		global::StabilityEntity.updateSurroundingsQueue.Add(this.WorldSpaceBounds().ToBounds());
	}

	// Token: 0x06004DB9 RID: 19897 RVA: 0x001C2DDC File Offset: 0x001C0FDC
	public void UpdateConnectedEntities()
	{
		List<global::EntityLink> entityLinks = base.GetEntityLinks(true);
		for (int i = 0; i < entityLinks.Count; i++)
		{
			global::EntityLink entityLink = entityLinks[i];
			if (entityLink.IsFemale())
			{
				for (int j = 0; j < entityLink.connections.Count; j++)
				{
					global::StabilityEntity stabilityEntity = entityLink.connections[j].owner as global::StabilityEntity;
					if (!(stabilityEntity == null) && !stabilityEntity.isClient && !stabilityEntity.IsDestroyed)
					{
						stabilityEntity.UpdateStability(this.stabilityUpdateDepth + 1);
					}
				}
			}
		}
	}

	// Token: 0x06004DBA RID: 19898 RVA: 0x001C2E6C File Offset: 0x001C106C
	protected void OnPhysicsNeighbourChanged()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		this.StabilityCheck();
	}

	// Token: 0x06004DBB RID: 19899 RVA: 0x001C2E80 File Offset: 0x001C1080
	protected void DebugNudge()
	{
		this.StabilityCheck();
	}

	// Token: 0x06004DBC RID: 19900 RVA: 0x001C2E88 File Offset: 0x001C1088
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.UpdateStability(0);
		}
	}

	// Token: 0x06004DBD RID: 19901 RVA: 0x001C2EA0 File Offset: 0x001C10A0
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		this.UpdateSurroundingEntities();
	}

	// Token: 0x06004DBE RID: 19902 RVA: 0x001C2EB0 File Offset: 0x001C10B0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.stabilityEntity = Facepunch.Pool.Get<ProtoBuf.StabilityEntity>();
		info.msg.stabilityEntity.stability = this.cachedStability;
		info.msg.stabilityEntity.distanceFromGround = this.cachedDistanceFromGround;
	}

	// Token: 0x06004DBF RID: 19903 RVA: 0x001C2F00 File Offset: 0x001C1100
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.stabilityEntity != null)
		{
			this.cachedStability = info.msg.stabilityEntity.stability;
			this.cachedDistanceFromGround = info.msg.stabilityEntity.distanceFromGround;
			if (this.cachedStability <= 0f)
			{
				this.cachedStability = 0f;
			}
			if (this.cachedDistanceFromGround <= 0)
			{
				this.cachedDistanceFromGround = int.MaxValue;
			}
		}
	}

	// Token: 0x04003AEB RID: 15083
	public bool grounded;

	// Token: 0x04003AEC RID: 15084
	[NonSerialized]
	public float cachedStability;

	// Token: 0x04003AED RID: 15085
	[NonSerialized]
	public int cachedDistanceFromGround = int.MaxValue;

	// Token: 0x04003AEE RID: 15086
	private int stabilityUpdateDepth;

	// Token: 0x04003AEF RID: 15087
	private List<global::StabilityEntity.Support> supports;

	// Token: 0x04003AF0 RID: 15088
	private int stabilityStrikes;

	// Token: 0x04003AF1 RID: 15089
	private bool dirty;

	// Token: 0x04003AF2 RID: 15090
	public static global::StabilityEntity.StabilityCheckWorkQueue stabilityCheckQueue = new global::StabilityEntity.StabilityCheckWorkQueue();

	// Token: 0x04003AF3 RID: 15091
	public static global::StabilityEntity.UpdateSurroundingsQueue updateSurroundingsQueue = new global::StabilityEntity.UpdateSurroundingsQueue();

	// Token: 0x02000932 RID: 2354
	public class StabilityCheckWorkQueue : ObjectWorkQueue<global::StabilityEntity>
	{
		// Token: 0x06004DC2 RID: 19906 RVA: 0x001C2FA8 File Offset: 0x001C11A8
		protected override void RunJob(global::StabilityEntity entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.StabilityCheck();
		}

		// Token: 0x06004DC3 RID: 19907 RVA: 0x001C2FBC File Offset: 0x001C11BC
		protected override bool ShouldAdd(global::StabilityEntity entity)
		{
			return ConVar.Server.stability && entity.IsValid() && entity.isServer;
		}
	}

	// Token: 0x02000933 RID: 2355
	public class UpdateSurroundingsQueue : ObjectWorkQueue<Bounds>
	{
		// Token: 0x06004DC5 RID: 19909 RVA: 0x001C2FE4 File Offset: 0x001C11E4
		protected override void RunJob(Bounds bounds)
		{
			global::StabilityEntity.UpdateSurroundingsQueue.NotifyNeighbours(bounds);
		}

		// Token: 0x06004DC6 RID: 19910 RVA: 0x001C2FEC File Offset: 0x001C11EC
		public static void NotifyNeighbours(Bounds bounds)
		{
			if (!ConVar.Server.stability)
			{
				return;
			}
			List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
			global::Vis.Entities<global::BaseEntity>(bounds.center, bounds.extents.magnitude + 1f, list, -2010478334, QueryTriggerInteraction.Collide);
			foreach (global::BaseEntity baseEntity in list)
			{
				if (!baseEntity.IsDestroyed && !baseEntity.isClient)
				{
					global::StabilityEntity stabilityEntity = baseEntity as global::StabilityEntity;
					if (stabilityEntity != null)
					{
						stabilityEntity.OnPhysicsNeighbourChanged();
					}
					else
					{
						baseEntity.BroadcastMessage("OnPhysicsNeighbourChanged", SendMessageOptions.DontRequireReceiver);
					}
				}
			}
			Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}
	}

	// Token: 0x02000934 RID: 2356
	public class Support
	{
		// Token: 0x06004DC8 RID: 19912 RVA: 0x001C30AC File Offset: 0x001C12AC
		public Support(global::StabilityEntity parent, global::EntityLink link, float factor)
		{
			this.parent = parent;
			this.link = link;
			this.factor = factor;
		}

		// Token: 0x06004DC9 RID: 19913 RVA: 0x001C30D4 File Offset: 0x001C12D4
		public global::StabilityEntity SupportEntity(global::StabilityEntity ignoreEntity = null)
		{
			global::StabilityEntity stabilityEntity = null;
			for (int i = 0; i < this.link.connections.Count; i++)
			{
				global::StabilityEntity stabilityEntity2 = this.link.connections[i].owner as global::StabilityEntity;
				global::Socket_Base socket = this.link.connections[i].socket;
				if (!(stabilityEntity2 == null) && !(stabilityEntity2 == this.parent) && !(stabilityEntity2 == ignoreEntity) && !stabilityEntity2.isClient && !stabilityEntity2.IsDestroyed)
				{
					global::ConstructionSocket constructionSocket = socket as global::ConstructionSocket;
					if (constructionSocket == null || !constructionSocket.femaleNoStability)
					{
						if (stabilityEntity == null)
						{
							stabilityEntity = stabilityEntity2;
						}
						else if (ConVar.Stability.support_highest_stability)
						{
							if (stabilityEntity2.cachedStability > stabilityEntity.cachedStability)
							{
								stabilityEntity = stabilityEntity2;
							}
						}
						else if (stabilityEntity2.cachedDistanceFromGround < stabilityEntity.cachedDistanceFromGround)
						{
							stabilityEntity = stabilityEntity2;
						}
					}
				}
			}
			return stabilityEntity;
		}

		// Token: 0x04003AF4 RID: 15092
		public global::StabilityEntity parent;

		// Token: 0x04003AF5 RID: 15093
		public global::EntityLink link;

		// Token: 0x04003AF6 RID: 15094
		public float factor = 1f;
	}
}
