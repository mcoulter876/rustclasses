using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000A87 RID: 2695
public class DeployVolumeRequireBoatBuildingVolume : global::DeployVolume
{
	// Token: 0x06005473 RID: 21619 RVA: 0x001E2BF4 File Offset: 0x001E0DF4
	protected override bool Check(Vector3 position, Quaternion rotation, int mask = -1)
	{
		List<global::TriggerBoatBuildingArea> list = Pool.Get<List<global::TriggerBoatBuildingArea>>();
		global::Vis.Components<global::TriggerBoatBuildingArea>(position, 3f, list, 262144, QueryTriggerInteraction.Collide);
		using (List<global::TriggerBoatBuildingArea>.Enumerator enumerator = list.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				global::TriggerBoatBuildingArea triggerBoatBuildingArea = enumerator.Current;
				Vector3 position2 = triggerBoatBuildingArea.transform.position;
				Vector3 lossyScale = triggerBoatBuildingArea.transform.lossyScale;
				Quaternion rotation2 = triggerBoatBuildingArea.transform.rotation;
				OBB obb = new OBB(position2, lossyScale, rotation2);
				foreach (Transform transform in this.Points)
				{
					Vector3 target = position + rotation * transform.position;
					if (!obb.Contains(target))
					{
						Pool.FreeUnmanaged<global::TriggerBoatBuildingArea>(ref list);
						return true;
					}
				}
				Pool.FreeUnmanaged<global::TriggerBoatBuildingArea>(ref list);
				return false;
			}
		}
		Pool.FreeUnmanaged<global::TriggerBoatBuildingArea>(ref list);
		return true;
	}

	// Token: 0x06005474 RID: 21620 RVA: 0x001E2D08 File Offset: 0x001E0F08
	protected override bool Check(Vector3 position, Quaternion rotation, List<Type> types, global::DeployVolume.TypeFilterMode filterMode, global::BaseEntity ignoredEntity = null, int mask = -1, bool ignoreChildrenOfEntity = false)
	{
		return this.Check(position, rotation, mask);
	}

	// Token: 0x06005475 RID: 21621 RVA: 0x001E2D14 File Offset: 0x001E0F14
	protected override bool Check(Vector3 position, Quaternion rotation, OBB obb, int mask = -1)
	{
		return false;
	}

	// Token: 0x06005476 RID: 21622 RVA: 0x001E2D18 File Offset: 0x001E0F18
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
	}

	// Token: 0x0400423F RID: 16959
	public List<Transform> Points = new List<Transform>();
}
