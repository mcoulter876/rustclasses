using System;
using System.Collections.Generic;
using Development.Attributes;
using Facepunch;
using UnityEngine;

// Token: 0x02000A95 RID: 2709
[Development.Attributes.ResetStaticFields]
public class EnvironmentManager : SingletonComponent<global::EnvironmentManager>
{
	// Token: 0x06005492 RID: 21650 RVA: 0x001E31B0 File Offset: 0x001E13B0
	private void Update()
	{
		foreach (global::EnvironmentVolume environmentVolume in global::EnvironmentManager.dynamicVolumes)
		{
			environmentVolume.UpdateVolumeTransformationAndBounds();
		}
	}

	// Token: 0x06005493 RID: 21651 RVA: 0x001E3200 File Offset: 0x001E1400
	public void RegisterDynamicVolume(global::EnvironmentVolume volume)
	{
		global::EnvironmentManager.dynamicVolumes.Add(volume);
	}

	// Token: 0x06005494 RID: 21652 RVA: 0x001E3210 File Offset: 0x001E1410
	public void UnregisterDynamicVolume(global::EnvironmentVolume volume)
	{
		global::EnvironmentManager.dynamicVolumes.Remove(volume);
	}

	// Token: 0x06005495 RID: 21653 RVA: 0x001E3220 File Offset: 0x001E1420
	public static global::EnvironmentType Get(OBB obb)
	{
		global::EnvironmentType environmentType = (global::EnvironmentType)0;
		List<global::EnvironmentVolume> list = Pool.Get<List<global::EnvironmentVolume>>();
		global::GamePhysics.OverlapOBB<global::EnvironmentVolume>(obb, list, 262144, QueryTriggerInteraction.Collide);
		for (int i = 0; i < list.Count; i++)
		{
			environmentType |= list[i].Type;
		}
		Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
		return environmentType;
	}

	// Token: 0x06005496 RID: 21654 RVA: 0x001E326C File Offset: 0x001E146C
	public static global::EnvironmentType Get(Vector3 pos, ref List<global::EnvironmentVolume> list, float radius = 0.01f)
	{
		global::EnvironmentType environmentType = (global::EnvironmentType)0;
		global::GamePhysics.OverlapSphere<global::EnvironmentVolume>(pos, radius, list, 262144, QueryTriggerInteraction.Collide);
		for (int i = 0; i < list.Count; i++)
		{
			environmentType |= list[i].Type;
		}
		return environmentType;
	}

	// Token: 0x06005497 RID: 21655 RVA: 0x001E32B0 File Offset: 0x001E14B0
	public static global::EnvironmentType Get(Vector3 pos, float radius = 0.01f)
	{
		List<global::EnvironmentVolume> list = Pool.Get<List<global::EnvironmentVolume>>();
		global::EnvironmentType result = global::EnvironmentManager.Get(pos, ref list, radius);
		Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
		return result;
	}

	// Token: 0x06005498 RID: 21656 RVA: 0x001E32D4 File Offset: 0x001E14D4
	public static bool Check(OBB obb, global::EnvironmentType type)
	{
		int mask = global::GamePhysics.HandleIgnoreCollision(obb.position, 262144);
		int num = Physics.OverlapBoxNonAlloc(obb.position, obb.extents, global::EnvironmentManager.check_colliderBuffer, obb.rotation, mask, QueryTriggerInteraction.Collide);
		for (int i = 0; i < num; i++)
		{
			global::EnvironmentVolume environmentVolume;
			if (global::EnvironmentManager.check_colliderBuffer[i].TryGetComponent<global::EnvironmentVolume>(out environmentVolume) && (environmentVolume.Type & type) != (global::EnvironmentType)0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005499 RID: 21657 RVA: 0x001E333C File Offset: 0x001E153C
	public static bool Check(Vector3 pos, global::EnvironmentType type, float radius = 0.01f)
	{
		int layerMask = global::GamePhysics.HandleIgnoreCollision(pos, 262144);
		int num = Physics.OverlapSphereNonAlloc(pos, radius, global::EnvironmentManager.check_colliderBuffer, layerMask, QueryTriggerInteraction.Collide);
		for (int i = 0; i < num; i++)
		{
			global::EnvironmentVolume environmentVolume;
			if (global::EnvironmentManager.check_colliderBuffer[i].TryGetComponent<global::EnvironmentVolume>(out environmentVolume) && (environmentVolume.Type & type) != (global::EnvironmentType)0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0400425A RID: 16986
	private static ListHashSet<global::EnvironmentVolume> dynamicVolumes = new ListHashSet<global::EnvironmentVolume>();

	// Token: 0x0400425B RID: 16987
	private static Collider[] check_colliderBuffer = new Collider[32768];
}
