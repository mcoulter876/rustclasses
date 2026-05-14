using System;
using UnityEngine;

// Token: 0x020005DC RID: 1500
public class ModelConditionTest_WallTriangleLeft : global::ModelConditionTest
{
	// Token: 0x06003F7C RID: 16252 RVA: 0x00180640 File Offset: 0x0017E840
	public static bool CheckCondition(global::BaseEntity ent)
	{
		if (global::ModelConditionTest_WallTriangleLeft.CheckSocketOccupied(ent, "wall/sockets/wall-female"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleLeft.CheckSocketOccupied(ent, "wall/sockets/floor-female/1"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleLeft.CheckSocketOccupied(ent, "wall/sockets/floor-female/2"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleLeft.CheckSocketOccupied(ent, "wall/sockets/floor-female/3"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleLeft.CheckSocketOccupied(ent, "wall/sockets/floor-female/4"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleLeft.CheckSocketOccupied(ent, "wall/sockets/stability/1"))
		{
			return false;
		}
		global::EntityLink entityLink = ent.FindLink("wall/sockets/neighbour/1");
		if (entityLink == null)
		{
			return false;
		}
		for (int i = 0; i < entityLink.connections.Count; i++)
		{
			global::BuildingBlock buildingBlock = entityLink.connections[i].owner as global::BuildingBlock;
			if (!(buildingBlock == null))
			{
				if (buildingBlock.blockDefinition.info.name.token == "roof" && Vector3.Angle(ent.transform.forward, buildingBlock.transform.forward) < 10f)
				{
					return true;
				}
				if (buildingBlock.blockDefinition.info.name.token == "roof_triangle" && Vector3.Angle(ent.transform.forward, buildingBlock.transform.forward) < 40f)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003F7D RID: 16253 RVA: 0x00180784 File Offset: 0x0017E984
	private static bool CheckSocketOccupied(global::BaseEntity ent, string socket)
	{
		global::EntityLink entityLink = ent.FindLink(socket);
		return entityLink != null && !entityLink.IsEmpty();
	}

	// Token: 0x06003F7E RID: 16254 RVA: 0x001807A8 File Offset: 0x0017E9A8
	public override bool DoTest(global::BaseEntity ent)
	{
		return global::ModelConditionTest_WallTriangleLeft.CheckCondition(ent);
	}

	// Token: 0x04002BF1 RID: 11249
	private const string socket_1 = "wall/sockets/wall-female";

	// Token: 0x04002BF2 RID: 11250
	private const string socket_2 = "wall/sockets/floor-female/1";

	// Token: 0x04002BF3 RID: 11251
	private const string socket_3 = "wall/sockets/floor-female/2";

	// Token: 0x04002BF4 RID: 11252
	private const string socket_4 = "wall/sockets/floor-female/3";

	// Token: 0x04002BF5 RID: 11253
	private const string socket_5 = "wall/sockets/floor-female/4";

	// Token: 0x04002BF6 RID: 11254
	private const string socket_6 = "wall/sockets/stability/1";

	// Token: 0x04002BF7 RID: 11255
	private const string socket = "wall/sockets/neighbour/1";
}
