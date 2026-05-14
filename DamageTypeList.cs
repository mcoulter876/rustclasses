using System;
using System.Collections.Generic;

namespace Rust
{
	// Token: 0x020017DF RID: 6111
	public class DamageTypeList
	{
		// Token: 0x06008E45 RID: 36421 RVA: 0x00329B18 File Offset: 0x00327D18
		public void Set(DamageType index, float amount)
		{
			this.types[(int)index] = amount;
		}

		// Token: 0x06008E46 RID: 36422 RVA: 0x00329B24 File Offset: 0x00327D24
		public float Get(DamageType index)
		{
			return this.types[(int)index];
		}

		// Token: 0x06008E47 RID: 36423 RVA: 0x00329B30 File Offset: 0x00327D30
		public void Add(DamageType index, float amount)
		{
			this.Set(index, this.Get(index) + amount);
		}

		// Token: 0x06008E48 RID: 36424 RVA: 0x00329B44 File Offset: 0x00327D44
		public void Scale(DamageType index, float amount)
		{
			this.Set(index, this.Get(index) * amount);
		}

		// Token: 0x06008E49 RID: 36425 RVA: 0x00329B58 File Offset: 0x00327D58
		public bool Has(DamageType index)
		{
			return this.Get(index) > 0f;
		}

		// Token: 0x06008E4A RID: 36426 RVA: 0x00329B68 File Offset: 0x00327D68
		public float Total()
		{
			float num = 0f;
			for (int i = 0; i < this.types.Length; i++)
			{
				float num2 = this.types[i];
				if (!float.IsNaN(num2) && !float.IsInfinity(num2))
				{
					num += num2;
				}
			}
			return num;
		}

		// Token: 0x06008E4B RID: 36427 RVA: 0x00329BAC File Offset: 0x00327DAC
		public void Clear()
		{
			for (int i = 0; i < this.types.Length; i++)
			{
				this.types[i] = 0f;
			}
		}

		// Token: 0x06008E4C RID: 36428 RVA: 0x00329BDC File Offset: 0x00327DDC
		public void Add(List<DamageTypeEntry> entries)
		{
			foreach (DamageTypeEntry damageTypeEntry in entries)
			{
				this.Add(damageTypeEntry.type, damageTypeEntry.amount);
			}
		}

		// Token: 0x06008E4D RID: 36429 RVA: 0x00329C38 File Offset: 0x00327E38
		public void ScaleAll(float amount)
		{
			for (int i = 0; i < this.types.Length; i++)
			{
				this.Scale((DamageType)i, amount);
			}
		}

		// Token: 0x06008E4E RID: 36430 RVA: 0x00329C60 File Offset: 0x00327E60
		public DamageType GetMajorityDamageType()
		{
			int result = 0;
			float num = 0f;
			for (int i = 0; i < this.types.Length; i++)
			{
				float num2 = this.types[i];
				if (!float.IsNaN(num2) && !float.IsInfinity(num2) && num2 >= num)
				{
					result = i;
					num = num2;
				}
			}
			return (DamageType)result;
		}

		// Token: 0x06008E4F RID: 36431 RVA: 0x00329CAC File Offset: 0x00327EAC
		public bool Contains(DamageType damage)
		{
			if (damage < DamageType.Generic || damage >= (DamageType)this.types.Length)
			{
				return false;
			}
			float num = this.types[(int)damage];
			return !float.IsNaN(num) && !float.IsInfinity(num) && num > 0f;
		}

		// Token: 0x06008E50 RID: 36432 RVA: 0x00329CF0 File Offset: 0x00327EF0
		public bool IsMeleeType()
		{
			return this.GetMajorityDamageType().IsMeleeType();
		}

		// Token: 0x06008E51 RID: 36433 RVA: 0x00329D00 File Offset: 0x00327F00
		public bool IsBleedCausing()
		{
			return this.GetMajorityDamageType().IsBleedCausing();
		}

		// Token: 0x06008E52 RID: 36434 RVA: 0x00329D10 File Offset: 0x00327F10
		public bool IsConsideredAnAttack()
		{
			return this.GetMajorityDamageType().IsConsideredAnAttack();
		}

		// Token: 0x06008E53 RID: 36435 RVA: 0x00329D20 File Offset: 0x00327F20
		public DamageTypeList Clone()
		{
			DamageTypeList damageTypeList = new DamageTypeList();
			for (int i = 0; i < this.types.Length; i++)
			{
				damageTypeList.types[i] = this.types[i];
			}
			return damageTypeList;
		}

		// Token: 0x04008824 RID: 34852
		public float[] types = new float[28];
	}
}
