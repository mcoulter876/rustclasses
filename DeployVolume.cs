using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000A80 RID: 2688
public abstract class DeployVolume : global::PrefabAttribute
{
	// Token: 0x17000690 RID: 1680
	// (get) Token: 0x0600544B RID: 21579 RVA: 0x001E2180 File Offset: 0x001E0380
	// (set) Token: 0x0600544C RID: 21580 RVA: 0x001E2188 File Offset: 0x001E0388
	public bool IsBuildingBlock { get; set; }

	// Token: 0x0600544D RID: 21581 RVA: 0x001E2194 File Offset: 0x001E0394
	protected override Type GetIndexedType()
	{
		return typeof(global::DeployVolume);
	}

	// Token: 0x0600544E RID: 21582 RVA: 0x001E21A0 File Offset: 0x001E03A0
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		this.IsBuildingBlock = (rootObj.GetComponent<global::BuildingBlock>() != null);
	}

	// Token: 0x0600544F RID: 21583
	protected abstract bool Check(Vector3 position, Quaternion rotation, int mask = -1);

	// Token: 0x06005450 RID: 21584
	protected abstract bool Check(Vector3 position, Quaternion rotation, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, int mask = -1, bool ignoreChildrenOfEntity = false);

	// Token: 0x06005451 RID: 21585
	protected abstract bool Check(Vector3 position, Quaternion rotation, OBB test, int mask = -1);

	// Token: 0x06005452 RID: 21586 RVA: 0x001E21C4 File Offset: 0x001E03C4
	public static bool Check(Vector3 position, Quaternion rotation, global::DeployVolume[] volumes, int mask = -1)
	{
		for (int i = 0; i < volumes.Length; i++)
		{
			if (volumes[i].Check(position, rotation, mask))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005453 RID: 21587 RVA: 0x001E21F0 File Offset: 0x001E03F0
	public static bool Check(Vector3 position, Quaternion rotation, global::DeployVolume[] volumes, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, int mask = -1, bool ignoreChildrenOfEntity = false)
	{
		for (int i = 0; i < volumes.Length; i++)
		{
			if (volumes[i].Check(position, rotation, types, filterMode, ignoredEntity, mask, ignoreChildrenOfEntity))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005454 RID: 21588 RVA: 0x001E2224 File Offset: 0x001E0424
	public static bool Check(Vector3 position, Quaternion rotation, List<global::DeployVolume> volumes, OBB test, int mask = -1)
	{
		for (int i = 0; i < volumes.Count; i++)
		{
			if (volumes[i].Check(position, rotation, test, mask))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005455 RID: 21589 RVA: 0x001E2258 File Offset: 0x001E0458
	public static bool CheckSphere(Vector3 pos, float radius, int layerMask, global::DeployVolume volume)
	{
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(pos, radius, list, layerMask, QueryTriggerInteraction.Collide);
		bool result = global::DeployVolume.CheckFlags(list, volume, null, global::DeployVolume.TypeFilterMode.Include, null, false);
		Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x06005456 RID: 21590 RVA: 0x001E2288 File Offset: 0x001E0488
	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, global::DeployVolume volume)
	{
		return global::DeployVolume.CheckCapsule(start, end, radius, layerMask, volume, null, global::DeployVolume.TypeFilterMode.Include, null);
	}

	// Token: 0x06005457 RID: 21591 RVA: 0x001E2298 File Offset: 0x001E0498
	public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, global::DeployVolume volume, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null)
	{
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapCapsule(start, end, radius, list, layerMask, QueryTriggerInteraction.Collide);
		bool result = global::DeployVolume.CheckFlags(list, volume, types, filterMode, ignoredEntity, false);
		Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x06005458 RID: 21592 RVA: 0x001E22CC File Offset: 0x001E04CC
	public static bool CheckOBB(OBB obb, int layerMask, global::DeployVolume volume)
	{
		return global::DeployVolume.CheckOBB(obb, layerMask, volume, null, global::DeployVolume.TypeFilterMode.Include, null, false);
	}

	// Token: 0x06005459 RID: 21593 RVA: 0x001E22DC File Offset: 0x001E04DC
	public static bool CheckOBB(OBB obb, int layerMask, global::DeployVolume volume, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, bool ignoreChildrenOfEntity = false)
	{
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapOBB(obb, list, layerMask, QueryTriggerInteraction.Collide);
		bool result = global::DeployVolume.CheckFlags(list, volume, types, filterMode, ignoredEntity, ignoreChildrenOfEntity);
		Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x0600545A RID: 21594 RVA: 0x001E2310 File Offset: 0x001E0510
	public static bool CheckBounds(Bounds bounds, int layerMask, global::DeployVolume volume)
	{
		List<Collider> list = Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapBounds(bounds, list, layerMask, QueryTriggerInteraction.Collide);
		bool result = global::DeployVolume.CheckFlags(list, volume, null, global::DeployVolume.TypeFilterMode.Include, null, false);
		Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x17000691 RID: 1681
	// (get) Token: 0x0600545B RID: 21595 RVA: 0x001E2340 File Offset: 0x001E0540
	// (set) Token: 0x0600545C RID: 21596 RVA: 0x001E2348 File Offset: 0x001E0548
	public static Collider LastDeployHit { get; set; }

	// Token: 0x0600545D RID: 21597 RVA: 0x001E2350 File Offset: 0x001E0550
	private static bool CheckFlags(List<Collider> list, global::DeployVolume volume, List<Type> types = null, global::DeployVolume.TypeFilterMode filterMode = global::DeployVolume.TypeFilterMode.Include, global::BaseEntity ignoredEntity = null, bool ignoreChildrenOfEntity = false)
	{
		if (volume == null)
		{
			return true;
		}
		global::DeployVolume.LastDeployHit = null;
		for (int i = 0; i < list.Count; i++)
		{
			global::DeployVolume.LastDeployHit = list[i];
			global::BaseEntity baseEntity = global::DeployVolume.LastDeployHit.ToBaseEntity(false);
			if (!(ignoredEntity != null) || !(baseEntity != null) || (!(baseEntity == ignoredEntity) && (!ignoreChildrenOfEntity || !(baseEntity.GetRootParentEntity() == ignoredEntity))))
			{
				if (volume.includeAllDoors && list[i] != null)
				{
					global::BaseEntity baseEntity2 = list[i].ToBaseEntity(false);
					if (baseEntity2 != null && baseEntity2 is global::Door)
					{
						return true;
					}
				}
				if (baseEntity != null && types != null)
				{
					Type type = baseEntity.GetType();
					bool flag = types.Contains(type);
					if ((filterMode == global::DeployVolume.TypeFilterMode.Include && !flag) || (filterMode == global::DeployVolume.TypeFilterMode.Ignore && flag))
					{
						goto IL_1FB;
					}
				}
				GameObject gameObject = list[i].gameObject;
				if (!gameObject.CompareTag("DeployVolumeIgnore"))
				{
					global::ColliderInfo component = gameObject.GetComponent<global::ColliderInfo>();
					if ((!(component != null) || !component.HasFlag(global::ColliderInfo.Flags.OnlyBlockBuildingBlock) || volume.IsBuildingBlock) && (!(component != null) || !component.HasFlag(global::ColliderInfo.Flags.OnlyBlockDeployables) || !volume.IsBuildingBlock))
					{
						if (gameObject.HasCustomTag(global::GameObjectTag.BlockPlacement))
						{
							return true;
						}
						global::MonumentInfo monument = list[i].GetMonument(true);
						if ((!(monument != null) || monument.IsSafeZone || !volume.ignore.HasFlag(global::ColliderInfo.Flags.Monument)) && (!(monument == null) || (volume.layers & 536870912) == 0 || !volume.ignore.HasFlag(global::ColliderInfo.Flags.OnlyEvaluatePreventBuildingInMonuments)) && (!(component != null) || (volume.ignore & component.flags) == (global::ColliderInfo.Flags)0))
						{
							if (component != null && volume.ignore != (global::ColliderInfo.Flags)0 && component.HasFlag(volume.ignore))
							{
								return false;
							}
							if (global::DeployVolume.ShouldApplyVolumeForEntity(volume, baseEntity))
							{
								return true;
							}
						}
					}
				}
			}
			IL_1FB:;
		}
		return false;
	}

	// Token: 0x0600545E RID: 21598 RVA: 0x001E256C File Offset: 0x001E076C
	public static bool ShouldApplyVolumeForEntity(global::DeployVolume volume, global::BaseEntity entity)
	{
		if (volume.entityList == null || volume.entityGroups == null || (volume.entityList.Length == 0 && volume.entityGroups.Length == 0))
		{
			return true;
		}
		if (volume.entityGroups.Length != 0)
		{
			foreach (global::EntityListScriptableObject entityListScriptableObject in volume.entityGroups)
			{
				if (entityListScriptableObject.entities.IsNullOrEmpty<global::BaseEntity>())
				{
					Debug.LogWarning("Skipping entity group '" + entityListScriptableObject.name + "' when checking volume: there are no entities");
				}
				else if (global::DeployVolume.CheckEntityList(entity, entityListScriptableObject.entities, true))
				{
					return true;
				}
			}
		}
		return volume.entityList.Length != 0 && global::DeployVolume.CheckEntityList(entity, volume.entityList, volume.entityMode == global::DeployVolume.EntityMode.IncludeList);
	}

	// Token: 0x0600545F RID: 21599 RVA: 0x001E261C File Offset: 0x001E081C
	public static bool CheckEntityList(global::BaseEntity entity, global::BaseEntity[] entities, bool trueIfAnyFound)
	{
		if (entities == null || entities.Length == 0)
		{
			return true;
		}
		bool flag = false;
		if (entity != null)
		{
			foreach (global::BaseEntity baseEntity in entities)
			{
				if (entity.prefabID == baseEntity.prefabID)
				{
					flag = true;
					break;
				}
				if (entity is global::ModularCar && baseEntity is global::ModularCar)
				{
					flag = true;
					break;
				}
			}
		}
		if (trueIfAnyFound)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0400422A RID: 16938
	public LayerMask layers = 537001984;

	// Token: 0x0400422B RID: 16939
	[global::InspectorFlags]
	public global::ColliderInfo.Flags ignore;

	// Token: 0x0400422C RID: 16940
	public global::DeployVolume.EntityMode entityMode;

	// Token: 0x0400422D RID: 16941
	[FormerlySerializedAs("entities")]
	public global::BaseEntity[] entityList;

	// Token: 0x0400422E RID: 16942
	[SerializeField]
	public global::EntityListScriptableObject[] entityGroups;

	// Token: 0x0400422F RID: 16943
	[SerializeField]
	public bool includeAllDoors;

	// Token: 0x02000A81 RID: 2689
	public enum EntityMode
	{
		// Token: 0x04004233 RID: 16947
		ExcludeList,
		// Token: 0x04004234 RID: 16948
		IncludeList
	}

	// Token: 0x02000A82 RID: 2690
	public enum TypeFilterMode
	{
		// Token: 0x04004236 RID: 16950
		Include,
		// Token: 0x04004237 RID: 16951
		Ignore
	}
}
