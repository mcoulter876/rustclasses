using System;
using UnityEngine;

// Token: 0x02000B1F RID: 2847
[CreateAssetMenu(menuName = "Rust/Damage Properties")]
public class DamageProperties : ScriptableObject
{
	// Token: 0x06005656 RID: 22102 RVA: 0x001EA824 File Offset: 0x001E8A24
	public float GetMultiplier(global::HitArea area)
	{
		for (int i = 0; i < this.bones.Length; i++)
		{
			global::DamageProperties.HitAreaProperty hitAreaProperty = this.bones[i];
			if (hitAreaProperty.area == area)
			{
				return hitAreaProperty.damage;
			}
		}
		if (!this.fallback)
		{
			return 1f;
		}
		return this.fallback.GetMultiplier(area);
	}

	// Token: 0x06005657 RID: 22103 RVA: 0x001EA87C File Offset: 0x001E8A7C
	public void ScaleDamage(global::HitInfo info)
	{
		global::HitArea boneArea = info.boneArea;
		if (boneArea == (global::HitArea)-1 || boneArea == (global::HitArea)0)
		{
			return;
		}
		info.damageTypes.ScaleAll(this.GetMultiplier(boneArea));
	}

	// Token: 0x04004489 RID: 17545
	public global::DamageProperties fallback;

	// Token: 0x0400448A RID: 17546
	[Horizontal(1, 0)]
	public global::DamageProperties.HitAreaProperty[] bones;

	// Token: 0x02000B20 RID: 2848
	[Serializable]
	public class HitAreaProperty
	{
		// Token: 0x0400448B RID: 17547
		public global::HitArea area = global::HitArea.Head;

		// Token: 0x0400448C RID: 17548
		public float damage = 1f;
	}
}
