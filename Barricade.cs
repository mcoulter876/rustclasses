using System;
using Rust;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200080F RID: 2063
public class Barricade : global::DecayEntity
{
	// Token: 0x0600483A RID: 18490 RVA: 0x001A9D80 File Offset: 0x001A7F80
	public override void ServerInit()
	{
		base.ServerInit();
		if (global::Barricade.nonWalkableArea < 0)
		{
			global::Barricade.nonWalkableArea = NavMesh.GetAreaFromName("Not Walkable");
		}
		if (global::Barricade.animalAgentTypeId < 0)
		{
			global::Barricade.animalAgentTypeId = NavMesh.GetSettingsByIndex(1).agentTypeID;
		}
		if (this.NavMeshVolumeAnimals == null)
		{
			this.NavMeshVolumeAnimals = base.gameObject.AddComponent<NavMeshModifierVolume>();
			this.NavMeshVolumeAnimals.area = global::Barricade.nonWalkableArea;
			this.NavMeshVolumeAnimals.AddAgentType(global::Barricade.animalAgentTypeId);
			this.NavMeshVolumeAnimals.center = Vector3.zero;
			this.NavMeshVolumeAnimals.size = Vector3.one;
		}
		if (!this.canNpcSmash)
		{
			if (global::Barricade.humanoidAgentTypeId < 0)
			{
				global::Barricade.humanoidAgentTypeId = NavMesh.GetSettingsByIndex(0).agentTypeID;
			}
			if (this.NavMeshVolumeHumanoids == null)
			{
				this.NavMeshVolumeHumanoids = base.gameObject.AddComponent<NavMeshModifierVolume>();
				this.NavMeshVolumeHumanoids.area = global::Barricade.nonWalkableArea;
				this.NavMeshVolumeHumanoids.AddAgentType(global::Barricade.humanoidAgentTypeId);
				this.NavMeshVolumeHumanoids.center = Vector3.zero;
				this.NavMeshVolumeHumanoids.size = Vector3.one;
				return;
			}
		}
		else if (this.NpcTriggerBox == null)
		{
			this.NpcTriggerBox = new GameObject("NpcTriggerBox").AddComponent<global::NPCBarricadeTriggerBox>();
			this.NpcTriggerBox.Setup(this);
		}
	}

	// Token: 0x0600483B RID: 18491 RVA: 0x001A9EDC File Offset: 0x001A80DC
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer && info.WeaponPrefab is global::BaseMelee && !info.IsProjectile())
		{
			global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
			if (basePlayer && this.reflectDamage > 0f)
			{
				basePlayer.Hurt(this.reflectDamage * UnityEngine.Random.Range(0.75f, 1.25f), Rust.DamageType.Stab, this, true);
				if (this.reflectEffect.isValid)
				{
					global::Effect.server.Run(this.reflectEffect.resourcePath, basePlayer, global::StringPool.closest, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
				}
			}
		}
		base.OnAttacked(info);
	}

	// Token: 0x040034B3 RID: 13491
	public float reflectDamage = 5f;

	// Token: 0x040034B4 RID: 13492
	public global::GameObjectRef reflectEffect;

	// Token: 0x040034B5 RID: 13493
	public bool canNpcSmash = true;

	// Token: 0x040034B6 RID: 13494
	public NavMeshModifierVolume NavMeshVolumeAnimals;

	// Token: 0x040034B7 RID: 13495
	public NavMeshModifierVolume NavMeshVolumeHumanoids;

	// Token: 0x040034B8 RID: 13496
	[NonSerialized]
	public global::NPCBarricadeTriggerBox NpcTriggerBox;

	// Token: 0x040034B9 RID: 13497
	private static int nonWalkableArea = -1;

	// Token: 0x040034BA RID: 13498
	private static int animalAgentTypeId = -1;

	// Token: 0x040034BB RID: 13499
	private static int humanoidAgentTypeId = -1;
}
