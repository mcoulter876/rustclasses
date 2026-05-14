using System;
using UnityEngine;

// Token: 0x020005D5 RID: 1493
public class ModelConditionTest_SpiralStairs : global::ModelConditionTest
{
	// Token: 0x06003F6A RID: 16234 RVA: 0x001801CC File Offset: 0x0017E3CC
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.gray;
		Gizmos.DrawWireCube(new Vector3(0f, 2.35f, 0f), new Vector3(3f, 1.5f, 3f));
	}

	// Token: 0x06003F6B RID: 16235 RVA: 0x00180220 File Offset: 0x0017E420
	public override bool DoTest(global::BaseEntity ent)
	{
		global::BuildingBlock buildingBlock = ent as global::BuildingBlock;
		if (buildingBlock == null)
		{
			return false;
		}
		global::EntityLink entityLink = ent.FindLink(global::ModelConditionTest_SpiralStairs.stairs_sockets_female);
		if (entityLink == null)
		{
			return false;
		}
		for (int i = 0; i < entityLink.connections.Count; i++)
		{
			global::BuildingBlock buildingBlock2 = entityLink.connections[i].owner as global::BuildingBlock;
			if (!(buildingBlock2 == null) && buildingBlock2.grade == buildingBlock.grade)
			{
				return false;
			}
		}
		global::EntityLink entityLink2 = ent.FindLink(global::ModelConditionTest_SpiralStairs.floor_sockets_female);
		return entityLink2 == null || entityLink2.IsEmpty();
	}

	// Token: 0x04002BE3 RID: 11235
	private const string stairs_socket_female = "sockets/stairs-female/1";

	// Token: 0x04002BE4 RID: 11236
	private static string[] stairs_sockets_female = new string[]
	{
		"block.stair.spiral/sockets/stairs-female/1",
		"block.stair.spiral.triangle/sockets/stairs-female/1"
	};

	// Token: 0x04002BE5 RID: 11237
	private const string floor_socket_female = "sockets/floor-female/1";

	// Token: 0x04002BE6 RID: 11238
	private static string[] floor_sockets_female = new string[]
	{
		"block.stair.spiral/sockets/floor-female/1",
		"block.stair.spiral.triangle/sockets/floor-female/1"
	};
}
