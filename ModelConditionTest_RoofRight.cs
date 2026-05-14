using System;
using UnityEngine;

// Token: 0x020005D0 RID: 1488
public class ModelConditionTest_RoofRight : global::ModelConditionTest
{
	// Token: 0x17000494 RID: 1172
	// (get) Token: 0x06003F5E RID: 16222 RVA: 0x0017FE30 File Offset: 0x0017E030
	private bool IsConvex
	{
		get
		{
			return this.angle > (global::ModelConditionTest_RoofRight.AngleType)10;
		}
	}

	// Token: 0x17000495 RID: 1173
	// (get) Token: 0x06003F5F RID: 16223 RVA: 0x0017FE3C File Offset: 0x0017E03C
	private bool IsConcave
	{
		get
		{
			return this.angle < (global::ModelConditionTest_RoofRight.AngleType)(-10);
		}
	}

	// Token: 0x06003F60 RID: 16224 RVA: 0x0017FE48 File Offset: 0x0017E048
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.gray;
		Gizmos.DrawWireCube(new Vector3(-3f, 1.5f, 0f), new Vector3(3f, 3f, 3f));
	}

	// Token: 0x06003F61 RID: 16225 RVA: 0x0017FE9C File Offset: 0x0017E09C
	public override bool DoTest(global::BaseEntity ent)
	{
		global::BuildingBlock buildingBlock = ent as global::BuildingBlock;
		if (buildingBlock == null)
		{
			return false;
		}
		global::EntityLink entityLink = ent.FindLink(global::ModelConditionTest_RoofRight.sockets_right);
		if (entityLink == null)
		{
			return false;
		}
		if (this.angle == global::ModelConditionTest_RoofRight.AngleType.None)
		{
			for (int i = 0; i < entityLink.connections.Count; i++)
			{
				if (entityLink.connections[i].name.EndsWith("sockets/neighbour/4"))
				{
					return false;
				}
			}
			return true;
		}
		if (entityLink.IsEmpty())
		{
			return false;
		}
		bool result = false;
		for (int j = 0; j < entityLink.connections.Count; j++)
		{
			global::EntityLink entityLink2 = entityLink.connections[j];
			if (entityLink2.name.EndsWith("sockets/neighbour/4") && (this.shape != global::ModelConditionTest_RoofRight.ShapeType.Square || entityLink2.name.StartsWith("roof/")) && (this.shape != global::ModelConditionTest_RoofRight.ShapeType.Triangle || entityLink2.name.StartsWith("roof.triangle/")))
			{
				global::BuildingBlock buildingBlock2 = entityLink2.owner as global::BuildingBlock;
				if (!(buildingBlock2 == null) && buildingBlock2.grade == buildingBlock.grade)
				{
					int num = (int)this.angle;
					float num2 = -Vector3.SignedAngle(ent.transform.forward, buildingBlock2.transform.forward, Vector3.up);
					if (num2 < (float)(num - 10))
					{
						if (this.IsConvex)
						{
							return false;
						}
					}
					else if (num2 > (float)(num + 10))
					{
						if (this.IsConvex)
						{
							return false;
						}
					}
					else
					{
						result = true;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x04002BC5 RID: 11205
	public global::ModelConditionTest_RoofRight.AngleType angle = global::ModelConditionTest_RoofRight.AngleType.None;

	// Token: 0x04002BC6 RID: 11206
	public global::ModelConditionTest_RoofRight.ShapeType shape = global::ModelConditionTest_RoofRight.ShapeType.Any;

	// Token: 0x04002BC7 RID: 11207
	private const string roof_square = "roof/";

	// Token: 0x04002BC8 RID: 11208
	private const string roof_triangle = "roof.triangle/";

	// Token: 0x04002BC9 RID: 11209
	private const string socket_right = "sockets/neighbour/3";

	// Token: 0x04002BCA RID: 11210
	private const string socket_left = "sockets/neighbour/4";

	// Token: 0x04002BCB RID: 11211
	private static string[] sockets_right = new string[]
	{
		"roof/sockets/neighbour/3",
		"roof.triangle/sockets/neighbour/3"
	};

	// Token: 0x020005D1 RID: 1489
	public enum AngleType
	{
		// Token: 0x04002BCD RID: 11213
		None = -1,
		// Token: 0x04002BCE RID: 11214
		Straight,
		// Token: 0x04002BCF RID: 11215
		Convex60 = 60,
		// Token: 0x04002BD0 RID: 11216
		Convex90 = 90,
		// Token: 0x04002BD1 RID: 11217
		Convex120 = 120,
		// Token: 0x04002BD2 RID: 11218
		Concave30 = -30,
		// Token: 0x04002BD3 RID: 11219
		Concave60 = -60,
		// Token: 0x04002BD4 RID: 11220
		Concave90 = -90,
		// Token: 0x04002BD5 RID: 11221
		Concave120 = -120
	}

	// Token: 0x020005D2 RID: 1490
	public enum ShapeType
	{
		// Token: 0x04002BD7 RID: 11223
		Any = -1,
		// Token: 0x04002BD8 RID: 11224
		Square,
		// Token: 0x04002BD9 RID: 11225
		Triangle
	}
}
