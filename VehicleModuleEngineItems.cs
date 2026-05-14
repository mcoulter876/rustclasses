using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x02001820 RID: 6176
	[CreateAssetMenu(fileName = "Vehicle Module Engine Items", menuName = "Scriptable Object/Vehicles/Module Engine Items")]
	public class VehicleModuleEngineItems : ScriptableObject
	{
		// Token: 0x06008F44 RID: 36676 RVA: 0x0032DCBC File Offset: 0x0032BEBC
		public bool TryGetItem(int tier, EngineStorage.EngineItemTypes type, out ItemModEngineItem output)
		{
			List<ItemModEngineItem> list = Pool.Get<List<ItemModEngineItem>>();
			bool result = false;
			output = null;
			foreach (ItemModEngineItem itemModEngineItem in this.engineItems)
			{
				if (itemModEngineItem.tier == tier && itemModEngineItem.engineItemType == type)
				{
					list.Add(itemModEngineItem);
				}
			}
			if (list.Count > 0)
			{
				output = list.GetRandom<ItemModEngineItem>();
				result = true;
			}
			Pool.FreeUnmanaged<ItemModEngineItem>(ref list);
			return result;
		}

		// Token: 0x04008927 RID: 35111
		[SerializeField]
		private ItemModEngineItem[] engineItems;
	}
}
