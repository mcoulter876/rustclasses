using System;
using Rust;
using UnityEngine;

// Token: 0x020009E7 RID: 2535
public class TrainCarUnloadableLoot : global::TrainCarUnloadable
{
	// Token: 0x06005167 RID: 20839 RVA: 0x001D4940 File Offset: 0x001D2B40
	public override void Spawn()
	{
		base.Spawn();
		if (!Rust.Application.isLoadingSave)
		{
			int num = UnityEngine.Random.Range(0, this.lootLayouts.Length);
			for (int i = 0; i < this.lootLayouts[num].crates.Length; i++)
			{
				global::GameObjectRef gameObjectRef = this.lootLayouts[num].crates[i];
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(gameObjectRef.resourcePath, this.lootPositions[i].localPosition, this.lootPositions[i].localRotation, true);
				if (baseEntity != null)
				{
					baseEntity.Spawn();
					baseEntity.SetParent(this, false, false);
				}
			}
		}
	}

	// Token: 0x04003F92 RID: 16274
	[SerializeField]
	private global::TrainCarUnloadableLoot.LootCrateSet[] lootLayouts;

	// Token: 0x04003F93 RID: 16275
	[SerializeField]
	private Transform[] lootPositions;

	// Token: 0x020009E8 RID: 2536
	[Serializable]
	public class LootCrateSet
	{
		// Token: 0x04003F94 RID: 16276
		public global::GameObjectRef[] crates;
	}
}
