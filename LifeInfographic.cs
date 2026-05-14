using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001164 RID: 4452
public class LifeInfographic : SingletonComponent<global::LifeInfographic>, IPrefabPreProcess
{
	// Token: 0x1700085E RID: 2142
	// (get) Token: 0x06006C53 RID: 27731 RVA: 0x0026EBE0 File Offset: 0x0026CDE0
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06006C54 RID: 27732 RVA: 0x0026EBE4 File Offset: 0x0026CDE4
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (!bundling && FileSystem.IsBundled)
		{
			return;
		}
		this.EntityNameToItemDefinitions = global::LifeInfographic.BuildEntityNameToItemDefinitionTable();
	}

	// Token: 0x06006C55 RID: 27733 RVA: 0x0026EC00 File Offset: 0x0026CE00
	private static global::LifeInfographic.EntityNameToItemDefinition[] BuildEntityNameToItemDefinitionTable()
	{
		List<global::ItemDefinition> list = global::LifeInfographic.<BuildEntityNameToItemDefinitionTable>g__GetItemList|19_2();
		Dictionary<string, global::ItemDefinition> dictionary = new Dictionary<string, global::ItemDefinition>(StringComparer.OrdinalIgnoreCase);
		foreach (global::ItemDefinition itemDefinition in list)
		{
			dictionary.TryAdd(itemDefinition.shortname, itemDefinition);
			try
			{
				global::ItemModEntity itemModEntity;
				if (itemDefinition.TryGetComponent<global::ItemModEntity>(out itemModEntity) && itemModEntity.entityPrefab.isValid)
				{
					GameObject gameObject = itemModEntity.entityPrefab.Get();
					dictionary.TryAdd(gameObject.name, itemDefinition);
					global::ThrownWeapon thrownWeapon;
					if (gameObject.TryGetComponent<global::ThrownWeapon>(out thrownWeapon) && thrownWeapon.prefabToThrow.isValid)
					{
						dictionary.TryAdd(thrownWeapon.prefabToThrow.Get().name, itemDefinition);
					}
				}
				global::ItemModDeployable itemModDeployable;
				if (itemDefinition.TryGetComponent<global::ItemModDeployable>(out itemModDeployable) && itemModDeployable.entityPrefab != null && itemModDeployable.entityPrefab.isValid)
				{
					dictionary.TryAdd(itemModDeployable.entityPrefab.Get().name, itemDefinition);
				}
				foreach (global::ItemModProjectile itemModProjectile in itemDefinition.GetComponents<global::ItemModProjectile>())
				{
					if (itemModProjectile.projectileObject != null && itemModProjectile.projectileObject.isValid)
					{
						dictionary.TryAdd(itemModProjectile.projectileObject.Get().name, itemDefinition);
					}
					if (itemModProjectile.SkinOverrides != null)
					{
						foreach (global::ItemModProjectile.SkinOverride skinOverride in itemModProjectile.SkinOverrides)
						{
							if (skinOverride.OverrideProjectile.Get() != null)
							{
								dictionary.TryAdd(skinOverride.OverrideProjectile.Get().name, itemDefinition);
							}
						}
					}
				}
			}
			catch (Exception message)
			{
				Debug.LogError("Invalid entity found in LifeInfographic.PreProcess - likely a corrupt prefab: " + itemDefinition.shortname);
				Debug.LogError(message);
			}
		}
		return (from kvp in dictionary
		select new global::LifeInfographic.EntityNameToItemDefinition
		{
			Name = kvp.Key,
			ItemDefinition = kvp.Value
		}).OrderBy((global::LifeInfographic.EntityNameToItemDefinition x) => x.Name, StringComparer.OrdinalIgnoreCase).ToArray<global::LifeInfographic.EntityNameToItemDefinition>();
	}

	// Token: 0x06006C57 RID: 27735 RVA: 0x0026EE5C File Offset: 0x0026D05C
	[CompilerGenerated]
	internal static List<global::ItemDefinition> <BuildEntityNameToItemDefinitionTable>g__GetItemList|19_2()
	{
		return global::ItemManager.itemList;
	}

	// Token: 0x04006358 RID: 25432
	[NonSerialized]
	public PlayerLifeStory life;

	// Token: 0x04006359 RID: 25433
	public GameObject container;

	// Token: 0x0400635A RID: 25434
	public RawImage AttackerAvatarImage;

	// Token: 0x0400635B RID: 25435
	public Image DamageSourceImage;

	// Token: 0x0400635C RID: 25436
	public global::LifeInfographicStat[] Stats;

	// Token: 0x0400635D RID: 25437
	public Animator[] AllAnimators;

	// Token: 0x0400635E RID: 25438
	public GameObject WeaponRoot;

	// Token: 0x0400635F RID: 25439
	public GameObject DistanceRoot;

	// Token: 0x04006360 RID: 25440
	public GameObject DistanceDivider;

	// Token: 0x04006361 RID: 25441
	public Image WeaponImage;

	// Token: 0x04006362 RID: 25442
	public global::LifeInfographic.DamageSetting[] DamageDisplays;

	// Token: 0x04006363 RID: 25443
	public Texture2D defaultAvatarTexture;

	// Token: 0x04006364 RID: 25444
	public bool ShowDebugData;

	// Token: 0x04006365 RID: 25445
	[Tooltip("Automatically filled in by prefab preprocess")]
	[ReadOnly]
	public global::LifeInfographic.EntityNameToItemDefinition[] EntityNameToItemDefinitions;

	// Token: 0x02001165 RID: 4453
	[Serializable]
	public struct DamageSetting
	{
		// Token: 0x04006366 RID: 25446
		public Rust.DamageType ForType;

		// Token: 0x04006367 RID: 25447
		public string Display;

		// Token: 0x04006368 RID: 25448
		public Sprite DamageSprite;
	}

	// Token: 0x02001166 RID: 4454
	[Serializable]
	public struct EntityNameToItemDefinition
	{
		// Token: 0x04006369 RID: 25449
		public string Name;

		// Token: 0x0400636A RID: 25450
		public global::ItemDefinition ItemDefinition;
	}
}
