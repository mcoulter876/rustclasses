using System;
using UnityEngine;

// Token: 0x020005B1 RID: 1457
public class ConditionalModel : global::PrefabAttribute
{
	// Token: 0x06003EF0 RID: 16112 RVA: 0x0017CFE8 File Offset: 0x0017B1E8
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		this.conditions = base.GetComponentsInChildren<global::ModelConditionTest>(true);
	}

	// Token: 0x06003EF1 RID: 16113 RVA: 0x0017D004 File Offset: 0x0017B204
	public bool RunTests(global::BaseEntity parent)
	{
		for (int i = 0; i < this.conditions.Length; i++)
		{
			if (!this.conditions[i].DoTest(parent))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003EF2 RID: 16114 RVA: 0x0017D038 File Offset: 0x0017B238
	public bool RunTestsExceptFoundationSide(global::BaseEntity parent)
	{
		for (int i = 0; i < this.conditions.Length; i++)
		{
			if (!(this.conditions[i] is global::ModelConditionTest_FoundationSide) && !this.conditions[i].DoTest(parent))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003EF3 RID: 16115 RVA: 0x0017D07C File Offset: 0x0017B27C
	public virtual GameObject InstantiateSkin(global::BaseEntity parent)
	{
		if (!this.onServer && this.isServer)
		{
			return null;
		}
		GameObject gameObject = this.gameManager.CreatePrefab(this.prefab.resourcePath, parent.transform, false, true);
		if (gameObject)
		{
			gameObject.transform.localPosition = this.worldPosition;
			gameObject.transform.localRotation = this.worldRotation;
			gameObject.AwakeFromInstantiate();
		}
		return gameObject;
	}

	// Token: 0x06003EF4 RID: 16116 RVA: 0x0017D0EC File Offset: 0x0017B2EC
	protected override Type GetIndexedType()
	{
		return typeof(global::ConditionalModel);
	}

	// Token: 0x04002AD7 RID: 10967
	public global::GameObjectRef prefab;

	// Token: 0x04002AD8 RID: 10968
	public bool onClient = true;

	// Token: 0x04002AD9 RID: 10969
	public bool onServer = true;

	// Token: 0x04002ADA RID: 10970
	public bool IsImportant;

	// Token: 0x04002ADB RID: 10971
	[NonSerialized]
	public global::ModelConditionTest[] conditions;
}
