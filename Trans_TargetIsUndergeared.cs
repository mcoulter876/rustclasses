using System;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001881 RID: 6273
	public class Trans_TargetIsUndergeared : FSMTransitionBase
	{
		// Token: 0x060090EF RID: 37103 RVA: 0x0033784C File Offset: 0x00335A4C
		protected override bool EvaluateInternal()
		{
			bool result;
			using (TimeWarning.New("Trans_TargetIsUndergeared", 0))
			{
				global::BaseEntity entity;
				global::BasePlayer basePlayer;
				if (!base.Senses.FindTarget(out entity))
				{
					result = false;
				}
				else if (!entity.ToNonNpcPlayer(out basePlayer))
				{
					result = false;
				}
				else
				{
					foreach (global::Item item in basePlayer.inventory.containerBelt.itemList)
					{
						if (this.IsItemHighLevelWeapon(item))
						{
							return false;
						}
					}
					foreach (global::Item item2 in basePlayer.inventory.containerMain.itemList)
					{
						if (this.IsItemHighLevelWeapon(item2))
						{
							return false;
						}
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060090F0 RID: 37104 RVA: 0x00337958 File Offset: 0x00335B58
		private bool IsItemHighLevelWeapon(global::Item item)
		{
			global::ItemMod[] itemMods = item.info.itemMods;
			for (int i = 0; i < itemMods.Length; i++)
			{
				global::ItemModEntity itemModEntity;
				global::BaseProjectile baseProjectile;
				if (itemMods[i].Is(out itemModEntity) && itemModEntity.entityPrefab.GetEntity().Is(out baseProjectile) && (baseProjectile.primaryMagazine.definition.ammoTypes.HasFlag(AmmoTypes.PISTOL_9MM) || baseProjectile.primaryMagazine.definition.ammoTypes.HasFlag(AmmoTypes.SHOTGUN_12GUAGE) || baseProjectile.primaryMagazine.definition.ammoTypes.HasFlag(AmmoTypes.RIFLE_556MM) || baseProjectile.primaryMagazine.definition.ammoTypes.HasFlag(AmmoTypes.ROCKET) || baseProjectile.primaryMagazine.definition.ammoTypes.HasFlag(AmmoTypes.MISSILE_SEEKING)))
				{
					return true;
				}
			}
			return false;
		}
	}
}
