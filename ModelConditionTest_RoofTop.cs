using System;
using UnityEngine;

// Token: 0x020005D3 RID: 1491
public class ModelConditionTest_RoofTop : global::ModelConditionTest
{
	// Token: 0x06003F64 RID: 16228 RVA: 0x00180050 File Offset: 0x0017E250
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.gray;
		Gizmos.DrawWireCube(new Vector3(0f, -1.5f, 3f), new Vector3(3f, 3f, 3f));
	}

	// Token: 0x06003F65 RID: 16229 RVA: 0x001800A4 File Offset: 0x0017E2A4
	public override bool DoTest(global::BaseEntity ent)
	{
		bool flag = false;
		bool flag2 = false;
		global::EntityLink entityLink = ent.FindLink(global::ModelConditionTest_RoofTop.sockets_top_right);
		if (entityLink == null)
		{
			return false;
		}
		for (int i = 0; i < entityLink.connections.Count; i++)
		{
			if (entityLink.connections[i].name.EndsWith("sockets/neighbour/3"))
			{
				flag = true;
				break;
			}
		}
		global::EntityLink entityLink2 = ent.FindLink(global::ModelConditionTest_RoofTop.sockets_top_left);
		if (entityLink2 == null)
		{
			return false;
		}
		for (int j = 0; j < entityLink2.connections.Count; j++)
		{
			if (entityLink2.connections[j].name.EndsWith("sockets/neighbour/4"))
			{
				flag2 = true;
				break;
			}
		}
		return !flag || !flag2;
	}

	// Token: 0x04002BDA RID: 11226
	private const string roof_square = "roof/";

	// Token: 0x04002BDB RID: 11227
	private const string roof_triangle = "roof.triangle/";

	// Token: 0x04002BDC RID: 11228
	private const string socket_bot_right = "sockets/neighbour/3";

	// Token: 0x04002BDD RID: 11229
	private const string socket_bot_left = "sockets/neighbour/4";

	// Token: 0x04002BDE RID: 11230
	private const string socket_top_right = "sockets/neighbour/5";

	// Token: 0x04002BDF RID: 11231
	private const string socket_top_left = "sockets/neighbour/6";

	// Token: 0x04002BE0 RID: 11232
	private static string[] sockets_top_right = new string[]
	{
		"roof/sockets/neighbour/5",
		"roof.triangle/sockets/neighbour/5"
	};

	// Token: 0x04002BE1 RID: 11233
	private static string[] sockets_top_left = new string[]
	{
		"roof/sockets/neighbour/6",
		"roof.triangle/sockets/neighbour/6"
	};
}
