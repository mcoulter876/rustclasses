using System;

// Token: 0x02000805 RID: 2053
public class HeadDispenser : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x1700055E RID: 1374
	// (get) Token: 0x06004811 RID: 18449 RVA: 0x001A8D7C File Offset: 0x001A6F7C
	// (set) Token: 0x06004812 RID: 18450 RVA: 0x001A8D84 File Offset: 0x001A6F84
	public global::BaseEntity overrideEntity { get; set; }

	// Token: 0x06004813 RID: 18451 RVA: 0x001A8D90 File Offset: 0x001A6F90
	public void DispenseHead(global::HitInfo info, global::BaseCorpse corpse)
	{
		if (this.hasDispensed)
		{
			return;
		}
		global::BaseMelee baseMelee = info.Weapon as global::BaseMelee;
		if (baseMelee == null || !baseMelee.gathering.ProduceHeadItem)
		{
			return;
		}
		if (info.InitiatorPlayer != null)
		{
			global::Item item = global::ItemManager.CreateByItemID(this.HeadDef.itemid, 1, 0UL);
			item.SetItemOwnership(info.InitiatorPlayer, global::ItemOwnershipPhrases.Beheaded);
			global::HeadEntity associatedEntity = global::ItemModAssociatedEntity<global::HeadEntity>.GetAssociatedEntity(item, true);
			global::BaseEntity baseEntity = (this.overrideEntity != null) ? this.overrideEntity : this.SourceEntity.GetEntity();
			this.overrideEntity = null;
			if (associatedEntity != null && baseEntity != null)
			{
				associatedEntity.SetupSourceId(baseEntity.prefabID);
				global::PlayerCorpse playerCorpse = corpse as global::PlayerCorpse;
				if (playerCorpse != null)
				{
					associatedEntity.SetupPlayerId(playerCorpse.playerName, playerCorpse.playerSteamID);
					associatedEntity.AssignClothing(playerCorpse.containers[1]);
				}
				else
				{
					global::HorseCorpse horseCorpse = corpse as global::HorseCorpse;
					if (horseCorpse != null)
					{
						associatedEntity.AssignHorseBreed(horseCorpse.breedIndex);
					}
				}
			}
			if (info.InitiatorPlayer.inventory.GiveItem(item, null, global::GiveItemOptions.None))
			{
				info.InitiatorPlayer.Command("note.inv", new object[]
				{
					this.HeadDef.itemid,
					1
				});
			}
			else
			{
				item.DropAndTossUpwards(info.HitPositionWorld, 2f);
			}
		}
		this.hasDispensed = true;
	}

	// Token: 0x0400348E RID: 13454
	public global::ItemDefinition HeadDef;

	// Token: 0x0400348F RID: 13455
	public global::GameObjectRef SourceEntity;

	// Token: 0x04003490 RID: 13456
	private bool hasDispensed;
}
