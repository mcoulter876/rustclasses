using System;
using UnityEngine;

// Token: 0x020005C7 RID: 1479
public class ModelConditionTest_FoundationSide : global::ModelConditionTest
{
	// Token: 0x06003F45 RID: 16197 RVA: 0x0017F7A0 File Offset: 0x0017D9A0
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.gray;
		Gizmos.DrawWireCube(new Vector3(1.5f, 1.5f, 0f), new Vector3(3f, 3f, 3f));
	}

	// Token: 0x06003F46 RID: 16198 RVA: 0x0017F7F4 File Offset: 0x0017D9F4
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		Vector3 vector = this.worldRotation * Vector3.right;
		if (name.Contains("foundation.triangle"))
		{
			if (vector.z < -0.9f)
			{
				this.socket = "foundation.triangle/sockets/foundation-top/1";
			}
			if (vector.x < -0.1f)
			{
				this.socket = "foundation.triangle/sockets/foundation-top/2";
			}
			if (vector.x > 0.1f)
			{
				this.socket = "foundation.triangle/sockets/foundation-top/3";
				return;
			}
		}
		else
		{
			if (vector.z < -0.9f)
			{
				this.socket = "foundation/sockets/foundation-top/1";
			}
			if (vector.z > 0.9f)
			{
				this.socket = "foundation/sockets/foundation-top/3";
			}
			if (vector.x < -0.9f)
			{
				this.socket = "foundation/sockets/foundation-top/2";
			}
			if (vector.x > 0.9f)
			{
				this.socket = "foundation/sockets/foundation-top/4";
			}
		}
	}

	// Token: 0x06003F47 RID: 16199 RVA: 0x0017F8C8 File Offset: 0x0017DAC8
	public override bool DoTest(global::BaseEntity ent)
	{
		global::EntityLink entityLink = ent.FindLink(this.socket);
		if (entityLink == null)
		{
			return false;
		}
		for (int i = 0; i < entityLink.connections.Count; i++)
		{
			global::BuildingBlock buildingBlock = entityLink.connections[i].owner as global::BuildingBlock;
			if (!(buildingBlock == null) && !(buildingBlock.blockDefinition.info.name.token == "foundation_steps"))
			{
				if (buildingBlock.grade == global::BuildingGrade.Enum.TopTier)
				{
					return false;
				}
				if (buildingBlock.grade == global::BuildingGrade.Enum.Metal)
				{
					return false;
				}
				if (buildingBlock.grade == global::BuildingGrade.Enum.Stone)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x04002B9E RID: 11166
	private const string square_south = "foundation/sockets/foundation-top/1";

	// Token: 0x04002B9F RID: 11167
	private const string square_north = "foundation/sockets/foundation-top/3";

	// Token: 0x04002BA0 RID: 11168
	private const string square_west = "foundation/sockets/foundation-top/2";

	// Token: 0x04002BA1 RID: 11169
	private const string square_east = "foundation/sockets/foundation-top/4";

	// Token: 0x04002BA2 RID: 11170
	private const string triangle_south = "foundation.triangle/sockets/foundation-top/1";

	// Token: 0x04002BA3 RID: 11171
	private const string triangle_northwest = "foundation.triangle/sockets/foundation-top/2";

	// Token: 0x04002BA4 RID: 11172
	private const string triangle_northeast = "foundation.triangle/sockets/foundation-top/3";

	// Token: 0x04002BA5 RID: 11173
	private string socket = string.Empty;
}
