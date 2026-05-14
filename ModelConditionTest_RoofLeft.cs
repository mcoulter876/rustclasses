using System;
using UnityEngine;

// Token: 0x020005CD RID: 1485
public class ModelConditionTest_RoofLeft : global::ModelConditionTest
{
	// Token: 0x17000492 RID: 1170
	// (get) Token: 0x06003F58 RID: 16216 RVA: 0x0017FC14 File Offset: 0x0017DE14
	private bool IsConvex
	{
		get
		{
			return this.angle > (global::ModelConditionTest_RoofLeft.AngleType)10;
		}
	}

	// Token: 0x17000493 RID: 1171
	// (get) Token: 0x06003F59 RID: 16217 RVA: 0x0017FC20 File Offset: 0x0017DE20
	private bool IsConcave
	{
		get
		{
			return this.angle < (global::ModelConditionTest_RoofLeft.AngleType)(-10);
		}
	}

	// Token: 0x06003F5A RID: 16218 RVA: 0x0017FC2C File Offset: 0x0017DE2C
	protected void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.gray;
		Gizmos.DrawWireCube(new Vector3(3f, 1.5f, 0f), new Vector3(3f, 3f, 3f));
	}

	// Token: 0x06003F5B RID: 16219 RVA: 0x0017FC80 File Offset: 0x0017DE80
	public override bool DoTest(global::BaseEntity ent)
	{
		global::BuildingBlock buildingBlock = ent as global::BuildingBlock;
		if (buildingBlock == null)
		{
			return false;
		}
		global::EntityLink entityLink = ent.FindLink(global::ModelConditionTest_RoofLeft.sockets_left);
		if (entityLink == null)
		{
			return false;
		}
		if (this.angle == global::ModelConditionTest_RoofLeft.AngleType.None)
		{
			for (int i = 0; i < entityLink.connections.Count; i++)
			{
				if (entityLink.connections[i].name.EndsWith("sockets/neighbour/3"))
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
			if (entityLink2.name.EndsWith("sockets/neighbour/3") && (this.shape != global::ModelConditionTest_RoofLeft.ShapeType.Square || entityLink2.name.StartsWith("roof/")) && (this.shape != global::ModelConditionTest_RoofLeft.ShapeType.Triangle || entityLink2.name.StartsWith("roof.triangle/")))
			{
				global::BuildingBlock buildingBlock2 = entityLink2.owner as global::BuildingBlock;
				if (!(buildingBlock2 == null) && buildingBlock2.grade == buildingBlock.grade)
				{
					int num = (int)this.angle;
					float num2 = Vector3.SignedAngle(ent.transform.forward, buildingBlock2.transform.forward, Vector3.up);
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

	// Token: 0x04002BB0 RID: 11184
	public global::ModelConditionTest_RoofLeft.AngleType angle = global::ModelConditionTest_RoofLeft.AngleType.None;

	// Token: 0x04002BB1 RID: 11185
	public global::ModelConditionTest_RoofLeft.ShapeType shape = global::ModelConditionTest_RoofLeft.ShapeType.Any;

	// Token: 0x04002BB2 RID: 11186
	private const string roof_square = "roof/";

	// Token: 0x04002BB3 RID: 11187
	private const string roof_triangle = "roof.triangle/";

	// Token: 0x04002BB4 RID: 11188
	private const string socket_right = "sockets/neighbour/3";

	// Token: 0x04002BB5 RID: 11189
	private const string socket_left = "sockets/neighbour/4";

	// Token: 0x04002BB6 RID: 11190
	private static string[] sockets_left = new string[]
	{
		"roof/sockets/neighbour/4",
		"roof.triangle/sockets/neighbour/4"
	};

	// Token: 0x020005CE RID: 1486
	public enum AngleType
	{
		// Token: 0x04002BB8 RID: 11192
		None = -1,
		// Token: 0x04002BB9 RID: 11193
		Straight,
		// Token: 0x04002BBA RID: 11194
		Convex60 = 60,
		// Token: 0x04002BBB RID: 11195
		Convex90 = 90,
		// Token: 0x04002BBC RID: 11196
		Convex120 = 120,
		// Token: 0x04002BBD RID: 11197
		Concave30 = -30,
		// Token: 0x04002BBE RID: 11198
		Concave60 = -60,
		// Token: 0x04002BBF RID: 11199
		Concave90 = -90,
		// Token: 0x04002BC0 RID: 11200
		Concave120 = -120
	}

	// Token: 0x020005CF RID: 1487
	public enum ShapeType
	{
		// Token: 0x04002BC2 RID: 11202
		Any = -1,
		// Token: 0x04002BC3 RID: 11203
		Square,
		// Token: 0x04002BC4 RID: 11204
		Triangle
	}
}
