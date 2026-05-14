using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace WaterLevelJobs
{
	// Token: 0x020014C3 RID: 5315
	[BurstCompile(FloatMode = FloatMode.Fast)]
	public struct ToUVJobIndirect : IJob
	{
		// Token: 0x06007799 RID: 30617 RVA: 0x002A1E10 File Offset: 0x002A0010
		public void Execute()
		{
			for (int i = 0; i < this.Indices.Length; i++)
			{
				int index = this.Indices[i];
				Vector3 vector = this.Pos[index];
				Vector2 a = new Vector2(vector.x, vector.z);
				this.UV[index] = (a - this.TerrainPos) * this.TerrainOneOverSize;
			}
		}

		// Token: 0x040071F6 RID: 29174
		[WriteOnly]
		public NativeArray<Vector2> UV;

		// Token: 0x040071F7 RID: 29175
		[Unity.Collections.ReadOnly]
		public NativeArray<Vector3>.ReadOnly Pos;

		// Token: 0x040071F8 RID: 29176
		[Unity.Collections.ReadOnly]
		public NativeArray<int>.ReadOnly Indices;

		// Token: 0x040071F9 RID: 29177
		[Unity.Collections.ReadOnly]
		public Vector2 TerrainPos;

		// Token: 0x040071FA RID: 29178
		[Unity.Collections.ReadOnly]
		public Vector2 TerrainOneOverSize;
	}
}
