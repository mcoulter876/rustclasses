using System;
using UnityEngine;

// Token: 0x020005DA RID: 1498
public class ModelConditionTest_WallCornerRight : global::ModelConditionTest
{
	// Token: 0x06003F77 RID: 16247 RVA: 0x001804C0 File Offset: 0x0017E6C0
	public override bool DoTest(global::BaseEntity ent)
	{
		global::EntityLink entityLink = ent.FindLink(global::ModelConditionTest_WallCornerRight.sockets);
		if (entityLink == null)
		{
			return false;
		}
		global::BuildingBlock buildingBlock = ent as global::BuildingBlock;
		if (buildingBlock == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < entityLink.connections.Count; i++)
		{
			global::EntityLink entityLink2 = entityLink.connections[i];
			global::BuildingBlock buildingBlock2 = entityLink2.owner as global::BuildingBlock;
			if (!(buildingBlock2 == null))
			{
				float num = Vector3.SignedAngle(ent.transform.forward, buildingBlock2.transform.forward, Vector3.up);
				if (entityLink2.name.EndsWith("sockets/stability/1"))
				{
					if (num < 10f || num > 100f)
					{
						return false;
					}
				}
				else
				{
					if (num < 10f && num > -10f)
					{
						return false;
					}
					if (num > 10f)
					{
						return false;
					}
					if (buildingBlock2.grade == buildingBlock.grade)
					{
						result = true;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x04002BED RID: 11245
	private const string socket = "sockets/stability/1";

	// Token: 0x04002BEE RID: 11246
	private static string[] sockets = new string[]
	{
		"wall/sockets/stability/1",
		"wall.half/sockets/stability/1",
		"wall.low/sockets/stability/1",
		"wall.doorway/sockets/stability/1",
		"wall.window/sockets/stability/1"
	};
}
