using System;
using System.Collections.Generic;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x020007E1 RID: 2017
public class BuildingPrivilegeRetro : global::BuildingPrivlidge
{
	// Token: 0x060047B2 RID: 18354 RVA: 0x001A783C File Offset: 0x001A5A3C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.buildingPrivilegeRetro = Pool.Get<ProtoBuf.BuildingPrivilegeRetro>();
		if (!info.forDisk)
		{
			Connection forConnection = info.forConnection;
			if (((forConnection != null) ? forConnection.player : null) != null && base.IsAuthed(info.forConnection.player as global::BasePlayer))
			{
				List<float> list = Pool.Get<List<float>>();
				list.Add(this.GetResourceProportion(-151838493));
				list.Add(this.GetResourceProportion(-2099697608));
				list.Add(this.GetResourceProportion(69511070));
				list.Add(this.GetResourceProportion(317398316));
				info.msg.buildingPrivilegeRetro.resources = list;
				info.msg.buildingPrivilegeRetro.tools = Pool.Get<List<BuildingPrivilegeRetroTool>>();
				for (int i = 24; i <= 28; i++)
				{
					global::Item slot = base.inventory.GetSlot(i);
					BuildingPrivilegeRetroTool buildingPrivilegeRetroTool = Pool.Get<BuildingPrivilegeRetroTool>();
					if (slot != null)
					{
						foreach (global::ItemDefinition itemDefinition in this.allowedConstructionItems)
						{
							if (slot.info.itemid == itemDefinition.itemid)
							{
								buildingPrivilegeRetroTool.itemID = itemDefinition.itemid;
								buildingPrivilegeRetroTool.skinid = slot.skin;
							}
						}
					}
					info.msg.buildingPrivilegeRetro.tools.Add(buildingPrivilegeRetroTool);
				}
			}
		}
	}

	// Token: 0x060047B3 RID: 18355 RVA: 0x001A79C4 File Offset: 0x001A5BC4
	private float GetResourceProportion(int id)
	{
		float amount = (float)base.inventory.GetAmount(id, false);
		float num = (float)global::ItemManager.FindItemDefinition(id).stackable;
		return amount / ((float)(base.inventory.capacity - 5) * num);
	}

	// Token: 0x060047B4 RID: 18356 RVA: 0x001A7A00 File Offset: 0x001A5C00
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		ProtoBuf.BuildingPrivilegeRetro buildingPrivilegeRetro = info.msg.buildingPrivilegeRetro;
	}

	// Token: 0x04003420 RID: 13344
	public global::BuildingPrivilegeRetroScreen screens;

	// Token: 0x04003421 RID: 13345
	public global::GameObjectRef[] boxPrefabs;

	// Token: 0x04003422 RID: 13346
	public global::GameObjectRef[] doubleBoxPrefabs;

	// Token: 0x04003423 RID: 13347
	public int boxesAmount = 12;

	// Token: 0x04003424 RID: 13348
	public Transform boxesParent;

	// Token: 0x04003425 RID: 13349
	public Vector3 boxSpacing = new Vector3(0.33f, 0.3f, 0.3f);

	// Token: 0x04003426 RID: 13350
	public global::BuildingPrivilegeRetro.ToolSetting[] toolSettings;

	// Token: 0x04003427 RID: 13351
	public global::BuildingPrivilegeRetro.ToolModel[] toolCustomModels;

	// Token: 0x04003428 RID: 13352
	public Material hammerOriginalMaterial;

	// Token: 0x020007E2 RID: 2018
	[Serializable]
	public struct ToolSetting
	{
		// Token: 0x04003429 RID: 13353
		public global::ItemDefinition item;

		// Token: 0x0400342A RID: 13354
		public Transform[] parents;
	}

	// Token: 0x020007E3 RID: 2019
	[Serializable]
	public struct ToolModel
	{
		// Token: 0x0400342B RID: 13355
		public global::ItemDefinition item;

		// Token: 0x0400342C RID: 13356
		public global::GameObjectRef model;
	}
}
