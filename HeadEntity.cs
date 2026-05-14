using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020003C9 RID: 969
public class HeadEntity : global::BaseEntity
{
	// Token: 0x060035FC RID: 13820 RVA: 0x00155CF0 File Offset: 0x00153EF0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.headData == null && this.CurrentTrophyData != null)
		{
			info.msg.headData = Pool.Get<HeadData>();
			this.CurrentTrophyData.CopyTo(info.msg.headData);
		}
	}

	// Token: 0x060035FD RID: 13821 RVA: 0x00155D40 File Offset: 0x00153F40
	public void SetupSourceId(uint sourceID)
	{
		this.InitTrophyData();
		this.CurrentTrophyData.entitySource = sourceID;
		this.CurrentTrophyData.horseBreed = 0;
		this.CurrentTrophyData.playerId = 0UL;
		this.CurrentTrophyData.playerName = string.Empty;
		List<int> clothing = this.CurrentTrophyData.clothing;
		if (clothing == null)
		{
			return;
		}
		clothing.Clear();
	}

	// Token: 0x060035FE RID: 13822 RVA: 0x00155DA0 File Offset: 0x00153FA0
	public void SetupPlayerId(string playerName, ulong playerId)
	{
		this.InitTrophyData();
		this.CurrentTrophyData.playerName = playerName;
		this.CurrentTrophyData.playerId = playerId;
	}

	// Token: 0x060035FF RID: 13823 RVA: 0x00155DC0 File Offset: 0x00153FC0
	public void AssignClothing(global::ItemContainer container)
	{
		this.InitTrophyData();
		if (this.CurrentTrophyData.clothing == null)
		{
			this.CurrentTrophyData.clothing = Pool.Get<List<int>>();
		}
		foreach (global::Item item in container.itemList)
		{
			global::ItemModWearable itemModWearable;
			if (item.info.TryGetComponent<global::ItemModWearable>(out itemModWearable) && itemModWearable.entityPrefab.isValid)
			{
				global::Wearable component = itemModWearable.entityPrefab.Get().GetComponent<global::Wearable>();
				if ((component.occupationOver & (global::Wearable.OccupationSlots.HeadTop | global::Wearable.OccupationSlots.Face | global::Wearable.OccupationSlots.HeadBack | global::Wearable.OccupationSlots.Mouth | global::Wearable.OccupationSlots.Eyes)) != (global::Wearable.OccupationSlots)0 || component.occupationOver == (global::Wearable.OccupationSlots)0)
				{
					this.CurrentTrophyData.clothing.Add(item.info.itemid);
				}
			}
		}
	}

	// Token: 0x06003600 RID: 13824 RVA: 0x00155E90 File Offset: 0x00154090
	public void AssignHorseBreed(int breed)
	{
		this.InitTrophyData();
		this.CurrentTrophyData.horseBreed = breed;
	}

	// Token: 0x06003601 RID: 13825 RVA: 0x00155EA4 File Offset: 0x001540A4
	private void InitTrophyData()
	{
		if (this.CurrentTrophyData == null)
		{
			this.CurrentTrophyData = Pool.Get<HeadData>();
		}
	}

	// Token: 0x06003602 RID: 13826 RVA: 0x00155EBC File Offset: 0x001540BC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.headData != null)
		{
			this.InitTrophyData();
			info.msg.headData.CopyTo(this.CurrentTrophyData);
			return;
		}
		if (this.CurrentTrophyData != null)
		{
			Pool.Free<HeadData>(ref this.CurrentTrophyData);
		}
	}

	// Token: 0x06003603 RID: 13827 RVA: 0x00155F10 File Offset: 0x00154110
	public GameObject GetHeadSource()
	{
		if (this.CurrentTrophyData == null)
		{
			return null;
		}
		return global::GameManager.server.FindPrefab(this.CurrentTrophyData.entitySource);
	}

	// Token: 0x0400217F RID: 8575
	public HeadData CurrentTrophyData;

	// Token: 0x04002180 RID: 8576
	private const global::Wearable.OccupationSlots HeadMask = global::Wearable.OccupationSlots.HeadTop | global::Wearable.OccupationSlots.Face | global::Wearable.OccupationSlots.HeadBack | global::Wearable.OccupationSlots.Mouth | global::Wearable.OccupationSlots.Eyes;
}
