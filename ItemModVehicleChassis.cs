using System;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x02001824 RID: 6180
	public class ItemModVehicleChassis : global::ItemMod, global::VehicleModuleInformationPanel.IVehicleModuleInfo
	{
		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06008F4D RID: 36685 RVA: 0x0032DE60 File Offset: 0x0032C060
		public int SocketsTaken
		{
			get
			{
				return this.socketsTaken;
			}
		}

		// Token: 0x04008934 RID: 35124
		public global::GameObjectRef entityPrefab;

		// Token: 0x04008935 RID: 35125
		[Range(1f, 6f)]
		public int socketsTaken = 1;
	}
}
