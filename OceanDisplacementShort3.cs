using System;
using Unity.Mathematics;
using UnityEngine;

namespace Rust.Water5
{
	// Token: 0x02001807 RID: 6151
	public struct OceanDisplacementShort3
	{
		// Token: 0x06008EC1 RID: 36545 RVA: 0x0032B400 File Offset: 0x00329600
		public static implicit operator Vector3(OceanDisplacementShort3 v)
		{
			return new Vector3
			{
				x = 3.051944E-05f * (float)v.x * 20f,
				y = 3.051944E-05f * (float)v.y * 20f,
				z = 3.051944E-05f * (float)v.z * 20f
			};
		}

		// Token: 0x06008EC2 RID: 36546 RVA: 0x0032B464 File Offset: 0x00329664
		public static implicit operator OceanDisplacementShort3(Vector3 v)
		{
			return new OceanDisplacementShort3
			{
				x = (short)(v.x / 20f * 32766f + 0.5f),
				y = (short)(v.y / 20f * 32766f + 0.5f),
				z = (short)(v.z / 20f * 32766f + 0.5f)
			};
		}

		// Token: 0x06008EC3 RID: 36547 RVA: 0x0032B4DC File Offset: 0x003296DC
		public static implicit operator OceanDisplacementShort3(float3 v)
		{
			return new OceanDisplacementShort3
			{
				x = (short)(v.x / 20f * 32766f + 0.5f),
				y = (short)(v.y / 20f * 32766f + 0.5f),
				z = (short)(v.z / 20f * 32766f + 0.5f)
			};
		}

		// Token: 0x06008EC4 RID: 36548 RVA: 0x0032B554 File Offset: 0x00329754
		public static implicit operator float3(OceanDisplacementShort3 v)
		{
			return new float3
			{
				x = 3.051944E-05f * (float)v.x * 20f,
				y = 3.051944E-05f * (float)v.y * 20f,
				z = 3.051944E-05f * (float)v.z * 20f
			};
		}

		// Token: 0x04008865 RID: 34917
		private const float precision = 20f;

		// Token: 0x04008866 RID: 34918
		private const float float2short = 32766f;

		// Token: 0x04008867 RID: 34919
		private const float short2float = 3.051944E-05f;

		// Token: 0x04008868 RID: 34920
		public short x;

		// Token: 0x04008869 RID: 34921
		public short y;

		// Token: 0x0400886A RID: 34922
		public short z;
	}
}
