using System;
using System.Collections.Generic;
using ConVar;
using UnityEngine;

// Token: 0x020005B8 RID: 1464
public class ConstructionGrade : global::PrefabAttribute
{
	// Token: 0x17000491 RID: 1169
	// (get) Token: 0x06003F15 RID: 16149 RVA: 0x0017E8A4 File Offset: 0x0017CAA4
	public float maxHealth
	{
		get
		{
			if (!this.gradeBase || !this.construction)
			{
				return 0f;
			}
			return this.gradeBase.baseHealth * this.construction.healthMultiplier;
		}
	}

	// Token: 0x06003F16 RID: 16150 RVA: 0x0017E8E0 File Offset: 0x0017CAE0
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		this._costs = new Dictionary<global::BuildingGrade.Enum, global::ConstructionGrade.CachedAmount>();
		foreach (object obj in Enum.GetValues(typeof(global::BuildingGrade.Enum)))
		{
			global::BuildingGrade.Enum grade = (global::BuildingGrade.Enum)obj;
			this.UpdateCosts(grade);
		}
	}

	// Token: 0x06003F17 RID: 16151 RVA: 0x0017E95C File Offset: 0x0017CB5C
	private void UpdateCosts(global::BuildingGrade.Enum grade)
	{
		List<global::ItemAmount> list = new List<global::ItemAmount>();
		float num = (grade == this.gradeBase.type) ? 0.2f : 1f;
		float costMultiplier = ConVar.Decay.GetCostMultiplier(this.gradeBase.type);
		foreach (global::ItemAmount itemAmount in this.gradeBase.baseCost)
		{
			list.Add(new global::ItemAmount(itemAmount.itemDef, Mathf.Ceil(itemAmount.amount * this.construction.costMultiplier * num * costMultiplier)));
		}
		this._costs[grade] = new global::ConstructionGrade.CachedAmount
		{
			cachedConVarMultiplier = costMultiplier,
			costs = list
		};
	}

	// Token: 0x06003F18 RID: 16152 RVA: 0x0017EA34 File Offset: 0x0017CC34
	public List<global::ItemAmount> CostToBuild(global::BuildingGrade.Enum fromGrade = global::BuildingGrade.Enum.None)
	{
		float costMultiplier = ConVar.Decay.GetCostMultiplier(this.gradeBase.type);
		global::ConstructionGrade.CachedAmount cachedAmount = this._costs[fromGrade];
		if (costMultiplier != cachedAmount.cachedConVarMultiplier)
		{
			this.UpdateCosts(fromGrade);
		}
		return this._costs[fromGrade].costs;
	}

	// Token: 0x06003F19 RID: 16153 RVA: 0x0017EA80 File Offset: 0x0017CC80
	protected override Type GetIndexedType()
	{
		return typeof(global::ConstructionGrade);
	}

	// Token: 0x04002B63 RID: 11107
	[NonSerialized]
	public global::Construction construction;

	// Token: 0x04002B64 RID: 11108
	public global::BuildingGrade gradeBase;

	// Token: 0x04002B65 RID: 11109
	public global::GameObjectRef skinObject;

	// Token: 0x04002B66 RID: 11110
	private Dictionary<global::BuildingGrade.Enum, global::ConstructionGrade.CachedAmount> _costs;

	// Token: 0x04002B67 RID: 11111
	private float _costBuildPercent;

	// Token: 0x020005B9 RID: 1465
	private struct CachedAmount
	{
		// Token: 0x04002B68 RID: 11112
		public List<global::ItemAmount> costs;

		// Token: 0x04002B69 RID: 11113
		public float cachedConVarMultiplier;
	}
}
