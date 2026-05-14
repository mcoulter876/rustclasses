using System;
using UnityEngine;

// Token: 0x020005DD RID: 1501
public class ModelConditionTest_WallTriangleRight : global::ModelConditionTest
{
	// Token: 0x06003F80 RID: 16256 RVA: 0x001807B8 File Offset: 0x0017E9B8
	public static bool CheckCondition(global::BaseEntity ent)
	{
		if (global::ModelConditionTest_WallTriangleRight.CheckSocketOccupied(ent, "wall/sockets/wall-female"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleRight.CheckSocketOccupied(ent, "wall/sockets/floor-female/1"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleRight.CheckSocketOccupied(ent, "wall/sockets/floor-female/2"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleRight.CheckSocketOccupied(ent, "wall/sockets/floor-female/3"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleRight.CheckSocketOccupied(ent, "wall/sockets/floor-female/4"))
		{
			return false;
		}
		if (global::ModelConditionTest_WallTriangleRight.CheckSocketOccupied(ent, "wall/sockets/stability/2"))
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
				if (buildingBlock.blockDefinition.info.name.token == "roof" && Vector3.Angle(ent.transform.forward, -buildingBlock.transform.forward) < 10f)
				{
					return true;
				}
				if (buildingBlock.blockDefinition.info.name.token == "roof_triangle" && Vector3.Angle(ent.transform.forward, -buildingBlock.transform.forward) < 40f)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003F81 RID: 16257 RVA: 0x00180904 File Offset: 0x0017EB04
	private static bool CheckSocketOccupied(global::BaseEntity ent, string socket)
	{
		global::EntityLink entityLink = ent.FindLink(socket);
		return entityLink != null && !entityLink.IsEmpty();
	}

	// Token: 0x06003F82 RID: 16258 RVA: 0x00180928 File Offset: 0x0017EB28
	public override bool DoTest(global::BaseEntity ent)
	{
		return global::ModelConditionTest_WallTriangleRight.CheckCondition(ent);
	}

	// Token: 0x04002BF8 RID: 11256
	private const string socket_1 = "wall/sockets/wall-female";

	// Token: 0x04002BF9 RID: 11257
	private const string socket_2 = "wall/sockets/floor-female/1";

	// Token: 0x04002BFA RID: 11258
	private const string socket_3 = "wall/sockets/floor-female/2";

	// Token: 0x04002BFB RID: 11259
	private const string socket_4 = "wall/sockets/floor-female/3";

	// Token: 0x04002BFC RID: 11260
	private const string socket_5 = "wall/sockets/floor-female/4";

	// Token: 0x04002BFD RID: 11261
	private const string socket_6 = "wall/sockets/stability/2";

	// Token: 0x04002BFE RID: 11262
	private const string socket = "wall/sockets/neighbour/1";
}
