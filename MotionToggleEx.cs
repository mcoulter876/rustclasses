using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

namespace Rust.Rendering.IndirectInstancing
{
	// Token: 0x02001805 RID: 6149
	public static class MotionToggleEx
	{
		// Token: 0x06008EBD RID: 36541 RVA: 0x0032B2A8 File Offset: 0x003294A8
		public static void BroadcastMotionStartSlow(this GameObject go)
		{
			List<IMotionToggle> list = Pool.Get<List<IMotionToggle>>();
			go.GetComponentsInChildren<IMotionToggle>(list);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].MotionStart();
			}
			Pool.FreeUnmanaged<IMotionToggle>(ref list);
		}

		// Token: 0x06008EBE RID: 36542 RVA: 0x0032B2E8 File Offset: 0x003294E8
		public static void BroadcastBeforeMaterialChange(this GameObject go)
		{
			List<IMotionToggle> list = Pool.Get<List<IMotionToggle>>();
			go.GetComponentsInChildren<IMotionToggle>(list);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].OnBeforeMaterialChange();
			}
			Pool.FreeUnmanaged<IMotionToggle>(ref list);
		}

		// Token: 0x06008EBF RID: 36543 RVA: 0x0032B328 File Offset: 0x00329528
		public static void BroadcastAfterMaterialChange(this GameObject go)
		{
			List<IMotionToggle> list = Pool.Get<List<IMotionToggle>>();
			go.GetComponentsInChildren<IMotionToggle>(list);
			for (int i = 0; i < list.Count; i++)
			{
				list[i].OnAfterMaterialChange();
			}
			Pool.FreeUnmanaged<IMotionToggle>(ref list);
		}
	}
}
