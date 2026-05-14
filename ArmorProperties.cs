using System;
using UnityEngine;

// Token: 0x02000B1D RID: 2845
[CreateAssetMenu(menuName = "Rust/Armor Properties")]
public class ArmorProperties : ScriptableObject
{
	// Token: 0x06005653 RID: 22099 RVA: 0x001EA804 File Offset: 0x001E8A04
	public bool Contains(global::HitArea hitArea)
	{
		return (this.area & hitArea) > (global::HitArea)0;
	}

	// Token: 0x04004486 RID: 17542
	[InspectorFlags]
	public global::HitArea area;
}
