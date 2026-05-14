using System;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x02001825 RID: 6181
	public class ItemModVehicleModule : global::ItemMod, global::VehicleModuleInformationPanel.IVehicleModuleInfo
	{
		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06008F4F RID: 36687 RVA: 0x0032DE78 File Offset: 0x0032C078
		public int SocketsTaken
		{
			get
			{
				return this.socketsTaken;
			}
		}

		// Token: 0x06008F50 RID: 36688 RVA: 0x0032DE80 File Offset: 0x0032C080
		public global::BaseVehicleModule CreateModuleEntity(global::BaseEntity parent, Vector3 position, Quaternion rotation)
		{
			if (!this.entityPrefab.isValid)
			{
				Debug.LogError("Invalid entity prefab for module");
				return null;
			}
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.entityPrefab.resourcePath, position, rotation, true);
			global::BaseVehicleModule result = null;
			if (baseEntity != null)
			{
				if (parent != null)
				{
					baseEntity.SetParent(parent, true, false);
					baseEntity.canTriggerParent = false;
				}
				baseEntity.Spawn();
				result = baseEntity.GetComponent<global::BaseVehicleModule>();
			}
			return result;
		}

		// Token: 0x04008936 RID: 35126
		public global::GameObjectRef entityPrefab;

		// Token: 0x04008937 RID: 35127
		[Range(1f, 2f)]
		public int socketsTaken = 1;
	}
}
