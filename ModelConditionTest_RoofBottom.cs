using System;
using UnityEngine;

// Token: 0x020005CC RID: 1484
public class ModelConditionTest_RoofBottom : global::ModelConditionTest
{
	// Token: 0x06003F54 RID: 16212 RVA: 0x0017FACC File Offset: 0x0017DCCC
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.gray;
		Gizmos.DrawWireCube(new Vector3(0f, -1.5f, 3f), new Vector3(3f, 3f, 3f));
	}

	// Token: 0x06003F55 RID: 16213 RVA: 0x0017FB20 File Offset: 0x0017DD20
	public override bool DoTest(global::BaseEntity ent)
	{
		bool flag = false;
		bool flag2 = false;
		global::EntityLink entityLink = ent.FindLink(global::ModelConditionTest_RoofBottom.sockets_bot_right);
		if (entityLink == null)
		{
			return false;
		}
		for (int i = 0; i < entityLink.connections.Count; i++)
		{
			if (entityLink.connections[i].name.EndsWith("sockets/neighbour/5"))
			{
				flag = true;
				break;
			}
		}
		global::EntityLink entityLink2 = ent.FindLink(global::ModelConditionTest_RoofBottom.sockets_bot_left);
		if (entityLink2 == null)
		{
			return false;
		}
		for (int j = 0; j < entityLink2.connections.Count; j++)
		{
			if (entityLink2.connections[j].name.EndsWith("sockets/neighbour/6"))
			{
				flag2 = true;
				break;
			}
		}
		return !flag || !flag2;
	}

	// Token: 0x04002BA8 RID: 11176
	private const string roof_square = "roof/";

	// Token: 0x04002BA9 RID: 11177
	private const string roof_triangle = "roof.triangle/";

	// Token: 0x04002BAA RID: 11178
	private const string socket_bot_right = "sockets/neighbour/3";

	// Token: 0x04002BAB RID: 11179
	private const string socket_bot_left = "sockets/neighbour/4";

	// Token: 0x04002BAC RID: 11180
	private const string socket_top_right = "sockets/neighbour/5";

	// Token: 0x04002BAD RID: 11181
	private const string socket_top_left = "sockets/neighbour/6";

	// Token: 0x04002BAE RID: 11182
	private static string[] sockets_bot_right = new string[]
	{
		"roof/sockets/neighbour/3",
		"roof.triangle/sockets/neighbour/3"
	};

	// Token: 0x04002BAF RID: 11183
	private static string[] sockets_bot_left = new string[]
	{
		"roof/sockets/neighbour/4",
		"roof.triangle/sockets/neighbour/4"
	};
}
