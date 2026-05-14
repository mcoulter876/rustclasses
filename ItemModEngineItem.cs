using System;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x02001823 RID: 6179
	public class ItemModEngineItem : global::ItemMod
	{
		// Token: 0x04008932 RID: 35122
		public EngineStorage.EngineItemTypes engineItemType;

		// Token: 0x04008933 RID: 35123
		[Range(1f, 3f)]
		public int tier = 1;
	}
}
