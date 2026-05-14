using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018FE RID: 6398
	public static class NPCOverwatchSpot
	{
		// Token: 0x06009329 RID: 37673 RVA: 0x00345498 File Offset: 0x00343698
		[return: TupleElementNames(new string[]
		{
			"loc",
			"dir"
		})]
		public static ValueTuple<Vector3, Vector3>? Find(Vector3[] corners)
		{
			if (corners.Length < 3)
			{
				return null;
			}
			for (int i = corners.Length - 1; i >= 2; i--)
			{
				Vector3 vector = corners[i];
				Vector3 vector2 = corners[i - 1];
				Vector3 a = corners[i - 2];
				Vector3 a2 = (vector - vector2).NormalizeXZ();
				Vector3 b = (a - vector2).NormalizeXZ();
				Vector3 b2 = -(a2 + b).NormalizeXZ() * 0.01f;
				vector += b2;
				vector2 += b2;
				Vector3 b3 = (vector2 - vector).NormalizeXZ() * 100f;
				NavMeshHit navMeshHit;
				if (NavMesh.Raycast(vector, vector + b3, out navMeshHit, -1) && navMeshHit.distance >= 7f)
				{
					Vector3 a3 = corners[corners.Length - 1];
					Vector3 position = navMeshHit.position;
					RaycastHit raycastHit;
					RaycastHit raycastHit2;
					if (Physics.Linecast(a3 + 1.7f * Vector3.up, position + 1.7f * Vector3.up, out raycastHit, 1218652417) && Physics.Linecast(a3 + 0.2f * Vector3.up, position + 0.2f * Vector3.up, out raycastHit2, 1218652417))
					{
						return new ValueTuple<Vector3, Vector3>?(new ValueTuple<Vector3, Vector3>(navMeshHit.position, (vector - navMeshHit.position).normalized));
					}
				}
			}
			return null;
		}
	}
}
