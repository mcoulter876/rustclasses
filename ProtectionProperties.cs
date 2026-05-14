using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x02000FD6 RID: 4054
[CreateAssetMenu(menuName = "Rust/Protection Properties")]
public class ProtectionProperties : ScriptableObject
{
	// Token: 0x060069B7 RID: 27063 RVA: 0x00267EFC File Offset: 0x002660FC
	public void OnValidate()
	{
		if (this.amounts.Length < 28)
		{
			float[] array = new float[28];
			for (int i = 0; i < array.Length; i++)
			{
				if (i >= this.amounts.Length)
				{
					if (i == 21)
					{
						array[i] = this.amounts[9];
					}
				}
				else
				{
					array[i] = this.amounts[i];
				}
			}
			this.amounts = array;
		}
	}

	// Token: 0x060069B8 RID: 27064 RVA: 0x00267F5C File Offset: 0x0026615C
	public void Clear()
	{
		for (int i = 0; i < this.amounts.Length; i++)
		{
			this.amounts[i] = 0f;
		}
	}

	// Token: 0x060069B9 RID: 27065 RVA: 0x00267F8C File Offset: 0x0026618C
	public void Add(float amount)
	{
		for (int i = 0; i < this.amounts.Length; i++)
		{
			this.amounts[i] += amount;
		}
	}

	// Token: 0x060069BA RID: 27066 RVA: 0x00267FC0 File Offset: 0x002661C0
	public void Add(Rust.DamageType index, float amount)
	{
		this.amounts[(int)index] += amount;
	}

	// Token: 0x060069BB RID: 27067 RVA: 0x00267FD4 File Offset: 0x002661D4
	public void Add(global::ProtectionProperties other, float scale)
	{
		for (int i = 0; i < Mathf.Min(other.amounts.Length, this.amounts.Length); i++)
		{
			this.amounts[i] += other.amounts[i] * scale;
		}
	}

	// Token: 0x060069BC RID: 27068 RVA: 0x0026801C File Offset: 0x0026621C
	public void Add(List<global::Item> items, global::HitArea area = (global::HitArea)-1)
	{
		for (int i = 0; i < items.Count; i++)
		{
			global::Item item = items[i];
			global::ItemModWearable component = item.info.GetComponent<global::ItemModWearable>();
			if (!(component == null) && component.ProtectsArea(area))
			{
				component.CollectProtection(item, this);
			}
		}
	}

	// Token: 0x060069BD RID: 27069 RVA: 0x00268068 File Offset: 0x00266268
	public void Multiply(float multiplier)
	{
		for (int i = 0; i < this.amounts.Length; i++)
		{
			this.amounts[i] *= multiplier;
		}
	}

	// Token: 0x060069BE RID: 27070 RVA: 0x0026809C File Offset: 0x0026629C
	public void Multiply(Rust.DamageType index, float multiplier)
	{
		this.amounts[(int)index] *= multiplier;
	}

	// Token: 0x060069BF RID: 27071 RVA: 0x002680B0 File Offset: 0x002662B0
	public void Scale(Rust.DamageTypeList damageList, float ProtectionAmount = 1f)
	{
		for (int i = 0; i < this.amounts.Length; i++)
		{
			if (this.amounts[i] != 0f)
			{
				damageList.Scale((Rust.DamageType)i, 1f - Mathf.Clamp(this.amounts[i] * ProtectionAmount, -1f, 1f));
			}
		}
	}

	// Token: 0x060069C0 RID: 27072 RVA: 0x00268108 File Offset: 0x00266308
	public float Get(Rust.DamageType damageType)
	{
		return this.amounts[(int)damageType];
	}

	// Token: 0x040059E2 RID: 23010
	[TextArea]
	public string comments;

	// Token: 0x040059E3 RID: 23011
	[Range(0f, 100f)]
	public float density = 1f;

	// Token: 0x040059E4 RID: 23012
	[ArrayIndexIsEnumRanged(enumType = typeof(Rust.DamageType), min = -4f, max = 3f)]
	public float[] amounts = new float[28];
}
