using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018F5 RID: 6389
	public static class NavMeshPathEx
	{
		// Token: 0x0600930F RID: 37647 RVA: 0x00344D2C File Offset: 0x00342F2C
		public static void GetCornersNonAllocAsList(this NavMeshPath path, List<Vector3> corners)
		{
			using (TimeWarning.New("GetCornersNonAllocAsList", 0))
			{
				corners.Clear();
				int cornersNonAlloc = path.GetCornersNonAlloc(NavMeshPathEx.cornersBuffer);
				if (cornersNonAlloc >= 1)
				{
					for (int i = 0; i < cornersNonAlloc; i++)
					{
						corners.Add(NavMeshPathEx.cornersBuffer[i]);
					}
				}
			}
		}

		// Token: 0x06009310 RID: 37648 RVA: 0x00344D98 File Offset: 0x00342F98
		public static float GetPathLength(this NavMeshPath path)
		{
			float result;
			using (TimeWarning.New("GetPathLength", 0))
			{
				float num = 0f;
				int cornersNonAlloc = path.GetCornersNonAlloc(NavMeshPathEx.cornersBuffer);
				if (cornersNonAlloc < 2)
				{
					result = num;
				}
				else
				{
					for (int i = 0; i < cornersNonAlloc - 1; i++)
					{
						num += Vector3.Distance(NavMeshPathEx.cornersBuffer[i], NavMeshPathEx.cornersBuffer[i + 1]);
					}
					result = num;
				}
			}
			return result;
		}

		// Token: 0x06009311 RID: 37649 RVA: 0x00344E20 File Offset: 0x00343020
		public static Vector3 GetOrigin(this NavMeshPath path)
		{
			Vector3 result;
			using (TimeWarning.New("GetOrigin", 0))
			{
				if (path.GetCornersNonAlloc(NavMeshPathEx.cornersBuffer) < 1)
				{
					result = Vector3.zero;
				}
				else
				{
					result = NavMeshPathEx.cornersBuffer[0];
				}
			}
			return result;
		}

		// Token: 0x06009312 RID: 37650 RVA: 0x00344E78 File Offset: 0x00343078
		public static Vector3 GetDestination(this NavMeshPath path)
		{
			Vector3 result;
			using (TimeWarning.New("GetDestination", 0))
			{
				int cornersNonAlloc = path.GetCornersNonAlloc(NavMeshPathEx.cornersBuffer);
				if (cornersNonAlloc < 1)
				{
					result = Vector3.zero;
				}
				else
				{
					result = NavMeshPathEx.cornersBuffer[cornersNonAlloc - 1];
				}
			}
			return result;
		}

		// Token: 0x04008C93 RID: 35987
		private static Vector3[] cornersBuffer = new Vector3[128];
	}
}
