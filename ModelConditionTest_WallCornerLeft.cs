using System;
using UnityEngine;

// Token: 0x020005D9 RID: 1497
public class ModelConditionTest_WallCornerLeft : global::ModelConditionTest
{
	// Token: 0x06003F74 RID: 16244 RVA: 0x00180390 File Offset: 0x0017E590
	public override bool DoTest(global::BaseEntity ent)
	{
		global::EntityLink entityLink = ent.FindLink(global::ModelConditionTest_WallCornerLeft.sockets);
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
				if (entityLink2.name.EndsWith("sockets/stability/2"))
				{
					if (num > -10f || num < -100f)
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
					if (num < -10f)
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

	// Token: 0x04002BEB RID: 11243
	private const string socket = "sockets/stability/2";

	// Token: 0x04002BEC RID: 11244
	private static string[] sockets = new string[]
	{
		"wall/sockets/stability/2",
		"wall.half/sockets/stability/2",
		"wall.low/sockets/stability/2",
		"wall.doorway/sockets/stability/2",
		"wall.window/sockets/stability/2"
	};
}
