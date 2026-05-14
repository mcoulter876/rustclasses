using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005BB RID: 1467
public class ConstructionSkin : global::BasePrefab
{
	// Token: 0x06003F1E RID: 16158 RVA: 0x0017EB94 File Offset: 0x0017CD94
	public ulong DetermineConditionalModelState(global::BuildingBlock parent)
	{
		global::ConditionalModel[] array = global::PrefabAttribute.server.FindAll<global::ConditionalModel>(this.prefabID);
		if (array.Length > 64)
		{
			Debug.LogError("Too many ConditionalModels on " + parent.name + "! Maximum supported is 64");
		}
		ulong num = 0UL;
		int num2 = 0;
		while (num2 < array.Length && num2 < 64)
		{
			if (array[num2].RunTests(parent))
			{
				num |= 1UL << num2;
			}
			num2++;
		}
		return num;
	}

	// Token: 0x06003F1F RID: 16159 RVA: 0x0017EC00 File Offset: 0x0017CE00
	private void CreateConditionalModels(global::BuildingBlock parent)
	{
		global::ConditionalModel[] array = global::PrefabAttribute.server.FindAll<global::ConditionalModel>(this.prefabID);
		for (int i = 0; i < array.Length; i++)
		{
			if (parent.GetConditionalModel(i))
			{
				GameObject gameObject = array[i].InstantiateSkin(parent);
				if (!(gameObject == null))
				{
					if (this.conditionals == null)
					{
						this.conditionals = new List<GameObject>();
					}
					this.conditionals.Add(gameObject);
				}
			}
		}
	}

	// Token: 0x06003F20 RID: 16160 RVA: 0x0017EC68 File Offset: 0x0017CE68
	private void DestroyConditionalModels(global::BuildingBlock parent)
	{
		if (this.conditionals == null)
		{
			return;
		}
		for (int i = 0; i < this.conditionals.Count; i++)
		{
			parent.gameManager.Retire(this.conditionals[i]);
		}
		this.conditionals.Clear();
	}

	// Token: 0x06003F21 RID: 16161 RVA: 0x0017ECB8 File Offset: 0x0017CEB8
	public virtual void Refresh(global::BuildingBlock parent)
	{
		this.DestroyConditionalModels(parent);
		this.CreateConditionalModels(parent);
	}

	// Token: 0x06003F22 RID: 16162 RVA: 0x0017ECC8 File Offset: 0x0017CEC8
	public void Destroy(global::BuildingBlock parent)
	{
		this.DestroyConditionalModels(parent);
		parent.gameManager.Retire(base.gameObject);
	}

	// Token: 0x06003F23 RID: 16163 RVA: 0x0017ECE4 File Offset: 0x0017CEE4
	public virtual uint GetStartingDetailColour(uint playerColourIndex)
	{
		return 0U;
	}

	// Token: 0x04002B71 RID: 11121
	public List<GameObject> conditionals;
}
