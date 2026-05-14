using System;
using UnityEngine;

// Token: 0x02000B2B RID: 2859
public class RepositionOnGroundMissing : global::EntityComponent<global::BaseEntity>, IServerComponent
{
	// Token: 0x06005674 RID: 22132 RVA: 0x001EADD4 File Offset: 0x001E8FD4
	private void OnGroundMissing()
	{
		base.Invoke(new Action(this.Process), 0.1f);
	}

	// Token: 0x06005675 RID: 22133 RVA: 0x001EADF0 File Offset: 0x001E8FF0
	private void Process()
	{
		global::BaseEntity baseEntity = base.gameObject.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return;
		}
		global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
		Vector3 vector = baseCombatEntity.transform.position;
		Quaternion quaternion = baseCombatEntity.transform.rotation;
		RaycastHit raycastHit;
		if (global::GamePhysics.Trace(new Ray(base.transform.position, Vector3.down), 0f, out raycastHit, 100f, this.castLayers, QueryTriggerInteraction.UseGlobal, null))
		{
			vector = raycastHit.point;
			quaternion = Quaternion.FromToRotation(baseEntity.transform.up, raycastHit.normal) * baseCombatEntity.transform.rotation;
		}
		else
		{
			float height = global::TerrainMeta.HeightMap.GetHeight(base.transform.position);
			Vector3 normal = global::TerrainMeta.HeightMap.GetNormal(base.transform.position);
			vector = baseEntity.ServerPosition.WithY(height);
			quaternion = Quaternion.LookRotation(baseEntity.transform.forward, normal);
		}
		uint prefabID = this.originalPrefab.isValid ? this.originalPrefab.resourceID : baseEntity.prefabID;
		global::ContainerCorpse containerCorpse = baseEntity as global::ContainerCorpse;
		if (containerCorpse != null)
		{
			prefabID = containerCorpse.entityToSpawn.resourceID;
		}
		if (!global::ContainerCorpse.IsValidPointForEntity(prefabID, vector, quaternion, baseEntity, 536870912, false) && this.killIfInvalid)
		{
			Debug.LogWarning(string.Format("Killing {0} instead of repositioning as we couldn't find a valid position for {1}", baseCombatEntity.ShortPrefabName, vector));
			baseCombatEntity.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		baseEntity.ServerPosition = vector;
		baseEntity.ServerRotation = quaternion;
		baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x040044A8 RID: 17576
	public global::GameObjectRef originalPrefab;

	// Token: 0x040044A9 RID: 17577
	public bool killIfInvalid;

	// Token: 0x040044AA RID: 17578
	public LayerMask castLayers = 10551552;
}
