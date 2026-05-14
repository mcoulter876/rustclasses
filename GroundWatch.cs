using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;

// Token: 0x02000AC1 RID: 2753
public class GroundWatch : global::EntityComponent<global::BaseEntity>, IServerComponent
{
	// Token: 0x170006A5 RID: 1701
	// (get) Token: 0x0600555C RID: 21852 RVA: 0x001E65BC File Offset: 0x001E47BC
	// (set) Token: 0x0600555D RID: 21853 RVA: 0x001E65C4 File Offset: 0x001E47C4
	public global::BaseCombatEntity cachedGround { get; private set; }

	// Token: 0x0600555E RID: 21854 RVA: 0x001E65D0 File Offset: 0x001E47D0
	public override void InitShared()
	{
		base.InitShared();
		this.CacheGround();
	}

	// Token: 0x0600555F RID: 21855 RVA: 0x001E65E0 File Offset: 0x001E47E0
	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(this.groundPosition, this.radius);
	}

	// Token: 0x06005560 RID: 21856 RVA: 0x001E6610 File Offset: 0x001E4810
	public static void PhysicsChanged(GameObject obj)
	{
		if (obj == null)
		{
			return;
		}
		Collider component = obj.GetComponent<Collider>();
		if (!component)
		{
			return;
		}
		Bounds bounds = component.bounds;
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(bounds.center, bounds.extents.magnitude + 1f, list, 136481024, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			if (!baseEntity.IsDestroyed && !baseEntity.isClient && !(baseEntity is global::BuildingBlock))
			{
				baseEntity.BroadcastMessage("OnPhysicsNeighbourChanged", SendMessageOptions.DontRequireReceiver);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x06005561 RID: 21857 RVA: 0x001E66D8 File Offset: 0x001E48D8
	public static void PhysicsChanged(Vector3 origin, float radius, int layerMask)
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(origin, radius, list, layerMask, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			if (!baseEntity.IsDestroyed && !baseEntity.isClient && !(baseEntity is global::BuildingBlock))
			{
				baseEntity.BroadcastMessage("OnPhysicsNeighbourChanged", SendMessageOptions.DontRequireReceiver);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x06005562 RID: 21858 RVA: 0x001E675C File Offset: 0x001E495C
	public void DirectCallOnPhysicsNeighbourChanged()
	{
		this.OnPhysicsNeighbourChanged();
	}

	// Token: 0x06005563 RID: 21859 RVA: 0x001E6764 File Offset: 0x001E4964
	public void OnPhysicsNeighbourChanged()
	{
		bool flag = this.OnGround();
		if (flag && this.needBuildingBlock)
		{
			flag = this.HasBuildingBlock();
		}
		if (!flag)
		{
			this.fails++;
			if (this.fails < ConVar.Physics.groundwatchfails)
			{
				if (ConVar.Physics.groundwatchdebug)
				{
					Debug.Log("GroundWatch retry: " + this.fails.ToString());
				}
				base.Invoke(new Action(this.OnPhysicsNeighbourChanged), ConVar.Physics.groundwatchdelay);
				return;
			}
			global::BaseEntity baseEntity = base.gameObject.ToBaseEntity(false);
			if (baseEntity)
			{
				baseEntity.transform.BroadcastMessage("OnGroundMissing", this.cachedGround, SendMessageOptions.DontRequireReceiver);
				return;
			}
		}
		else
		{
			this.fails = 0;
		}
	}

	// Token: 0x06005564 RID: 21860 RVA: 0x001E6818 File Offset: 0x001E4A18
	private bool HasBuildingBlock()
	{
		global::BaseEntity component = base.GetComponent<global::BaseEntity>();
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		if (component != null && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(component))
		{
			global::Vis.Colliders<Collider>(base.transform.TransformPoint(this.groundPosition), this.radius, list, 2097152, QueryTriggerInteraction.Collide);
		}
		else
		{
			global::Vis.Colliders<Collider>(base.transform.TransformPoint(this.groundPosition), this.radius, list, 136314880, QueryTriggerInteraction.Collide);
		}
		bool result = false;
		foreach (Collider collider in list)
		{
			global::BaseEntity baseEntity = collider.gameObject.ToBaseEntity(false);
			if (!(baseEntity == null) && !baseEntity.IsDestroyed && !baseEntity.isClient && baseEntity is global::BuildingBlock)
			{
				result = true;
				break;
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x06005565 RID: 21861 RVA: 0x001E6904 File Offset: 0x001E4B04
	public bool OnGround()
	{
		global::BaseEntity component = base.GetComponent<global::BaseEntity>();
		if (component && component.isServer)
		{
			if (component.HasParent() && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(component))
			{
				return true;
			}
			global::Construction construction = global::PrefabAttribute.server.Find<global::Construction>(component.prefabID);
			if (construction)
			{
				global::Socket_Base[] allSockets = construction.allSockets;
				for (int i = 0; i < allSockets.Length; i++)
				{
					global::SocketMod[] socketMods = allSockets[i].socketMods;
					for (int j = 0; j < socketMods.Length; j++)
					{
						global::SocketMod_AreaCheck socketMod_AreaCheck = socketMods[j] as global::SocketMod_AreaCheck;
						if (socketMod_AreaCheck && socketMod_AreaCheck.wantsInside)
						{
							if (this.needOnlyOneAreaCheckValid)
							{
								if (socketMod_AreaCheck.DoCheck(component.transform.position, component.transform.rotation, component))
								{
									return true;
								}
							}
							else if (!socketMod_AreaCheck.DoCheck(component.transform.position, component.transform.rotation, component))
							{
								if (ConVar.Physics.groundwatchdebug)
								{
									Debug.Log("GroundWatch failed: " + socketMod_AreaCheck.hierachyName);
								}
								return false;
							}
						}
					}
				}
			}
		}
		if (ConVar.Physics.groundwatchdebug)
		{
			Debug.Log("GroundWatch failed: Legacy radius check");
		}
		return this.LegacyRadiusCheck(component);
	}

	// Token: 0x06005566 RID: 21862 RVA: 0x001E6A40 File Offset: 0x001E4C40
	private void CacheGround()
	{
		global::BaseEntity baseEntity = this.GetBaseEntity();
		if (baseEntity != null && baseEntity.isServer)
		{
			this.LegacyRadiusCheck(baseEntity);
		}
	}

	// Token: 0x06005567 RID: 21863 RVA: 0x001E6A70 File Offset: 0x001E4C70
	private bool LegacyRadiusCheck(global::BaseEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::Vis.Colliders<Collider>(base.transform.TransformPoint(this.groundPosition), this.radius, list, this.layers, QueryTriggerInteraction.Collide);
		foreach (Collider collider in list)
		{
			global::BaseEntity baseEntity = collider.gameObject.ToBaseEntity(false);
			if (baseEntity == null)
			{
				Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
				return true;
			}
			if (!(baseEntity != null) || (!(baseEntity == entity) && !baseEntity.IsDestroyed && !baseEntity.isClient))
			{
				if (this.whitelist != null && this.whitelist.Length != 0)
				{
					bool flag = false;
					foreach (global::BaseEntity baseEntity2 in this.whitelist)
					{
						if (baseEntity.prefabID == baseEntity2.prefabID)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
				}
				global::DecayEntity decayEntity = entity as global::DecayEntity;
				global::DecayEntity decayEntity2 = baseEntity as global::DecayEntity;
				if (!(decayEntity != null) || decayEntity.buildingID == 0U || !(decayEntity2 != null) || decayEntity2.buildingID == 0U || decayEntity.buildingID == decayEntity2.buildingID)
				{
					this.cachedGround = (baseEntity as global::BaseCombatEntity);
					Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
					return true;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return false;
	}

	// Token: 0x0400434B RID: 17227
	public Vector3 groundPosition = Vector3.zero;

	// Token: 0x0400434C RID: 17228
	public LayerMask layers = 161546240;

	// Token: 0x0400434D RID: 17229
	public float radius = 0.1f;

	// Token: 0x0400434E RID: 17230
	public bool needBuildingBlock;

	// Token: 0x04004350 RID: 17232
	[Tooltip("By default, we consider a deployable as not grounded when at least one AreaCheck fails. This allows you to consider it grounded as long as one AreaCheck passes.")]
	public bool needOnlyOneAreaCheckValid;

	// Token: 0x04004351 RID: 17233
	[Header("Whitelist")]
	public global::BaseEntity[] whitelist;

	// Token: 0x04004352 RID: 17234
	public int fails;
}
