using System;
using Facepunch.Rust;
using UnityEngine;

// Token: 0x02000C39 RID: 3129
public class ItemModCookable : global::ItemMod
{
	// Token: 0x06005B9B RID: 23451 RVA: 0x00207044 File Offset: 0x00205244
	public void OnValidate()
	{
		if (this.amountOfBecome < 1)
		{
			this.amountOfBecome = 1;
		}
		if (this.becomeOnCooked == null)
		{
			Debug.LogWarning("[ItemModCookable] becomeOnCooked is unset! [" + base.name + "]", base.gameObject);
		}
	}

	// Token: 0x06005B9C RID: 23452 RVA: 0x00207084 File Offset: 0x00205284
	public bool CanBeCookedByAtTemperature(float temperature)
	{
		return temperature > (float)this.lowTemp && temperature < (float)this.highTemp;
	}

	// Token: 0x06005B9D RID: 23453 RVA: 0x0020709C File Offset: 0x0020529C
	private void CycleCooking(global::Item item, float delta)
	{
		using (TimeWarning.New("ItemModCookable:CycleCooking", 0))
		{
			if (!this.CanBeCookedByAtTemperature(item.temperature) || item.cookTimeLeft < 0f)
			{
				if (this.setCookingFlag && item.HasFlag(global::Item.Flag.Cooking))
				{
					item.SetFlag(global::Item.Flag.Cooking, false);
					item.MarkDirty();
				}
			}
			else
			{
				if (this.setCookingFlag && !item.HasFlag(global::Item.Flag.Cooking))
				{
					item.SetFlag(global::Item.Flag.Cooking, true);
					item.MarkDirty();
				}
				int num = Mathf.FloorToInt(item.cookTimeLeft / 5f);
				item.cookTimeLeft -= delta;
				if (item.cookTimeLeft > 0f)
				{
					int num2 = Mathf.FloorToInt(item.cookTimeLeft / 5f);
					if (num != num2)
					{
						item.MarkDirty();
					}
				}
				else
				{
					float num3 = item.cookTimeLeft * -1f;
					int num4 = 1 + Mathf.FloorToInt(num3 / this.cookTime);
					item.cookTimeLeft = this.cookTime - num3 % this.cookTime;
					global::BaseOven baseOven = item.GetEntityOwner() as global::BaseOven;
					num4 = Mathf.Min(num4, item.amount);
					if (item.amount > num4)
					{
						item.amount -= num4;
						item.MarkDirty();
					}
					else
					{
						item.Remove(0f);
					}
					Facepunch.Rust.Analytics.Azure.AddPendingItems(baseOven, item.info.shortname, num4, "smelt", true, false);
					if (this.becomeOnCooked != null)
					{
						int num5 = this.amountOfBecome * num4;
						bool flag = false;
						foreach (global::Item item2 in item.parent.itemList)
						{
							if (this.becomeOnCooked == item2.info && item2.amount + num5 < this.becomeOnCooked.stackable)
							{
								item2.amount += num5;
								item2.MarkDirty();
								flag = true;
								break;
							}
						}
						Facepunch.Rust.Analytics.Azure.AddPendingItems(baseOven, this.becomeOnCooked.shortname, num5, "smelt", false, false);
						if (item.parent.entityOwner != null && item.parent.entityOwner.net.group.restricted)
						{
							global::TutorialIsland closestTutorialIsland = global::TutorialIsland.GetClosestTutorialIsland(item.parent.entityOwner.transform.position, 50f);
							if (closestTutorialIsland != null)
							{
								global::BasePlayer basePlayer = closestTutorialIsland.ForPlayer.Get(true);
								if (basePlayer != null)
								{
									basePlayer.ProcessMissionEvent(global::BaseMission.MissionEventType.COOK, new global::BaseMission.MissionEventPayload
									{
										IntIdentifier = this.becomeOnCooked.itemid,
										WorldPosition = item.parent.entityOwner.transform.position,
										NetworkIdentifier = item.parent.entityOwner.net.ID
									}, (float)num5);
								}
							}
						}
						if (!flag)
						{
							global::Item item3 = global::ItemManager.Create(this.becomeOnCooked, num5, 0UL, true);
							if (item3 != null && !item3.MoveToContainer(item.parent, -1, true, false, null, true) && !item3.MoveToContainer(item.parent, -1, true, false, null, true))
							{
								item3.Drop(item.parent.dropPosition, item.parent.dropVelocity, default(Quaternion));
								if (item.parent.entityOwner && baseOven != null)
								{
									baseOven.OvenFull();
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06005B9E RID: 23454 RVA: 0x00207458 File Offset: 0x00205658
	public override void OnItemCreated(global::Item itemcreated)
	{
		itemcreated.cookTimeLeft = this.cookTime;
		itemcreated.onCycle += this.CycleCooking;
	}

	// Token: 0x040049B4 RID: 18868
	[global::ItemSelector]
	public global::ItemDefinition becomeOnCooked;

	// Token: 0x040049B5 RID: 18869
	public float cookTime = 30f;

	// Token: 0x040049B6 RID: 18870
	public int amountOfBecome = 1;

	// Token: 0x040049B7 RID: 18871
	public int lowTemp;

	// Token: 0x040049B8 RID: 18872
	public int highTemp;

	// Token: 0x040049B9 RID: 18873
	public bool setCookingFlag;
}
