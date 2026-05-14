using System;
using System.Runtime.InteropServices;
using Unity.Mathematics;

namespace Instancing
{
	// Token: 0x02001446 RID: 5190
	[StructLayout(LayoutKind.Explicit)]
	public struct InstancedCullData
	{
		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600760D RID: 30221 RVA: 0x002995C8 File Offset: 0x002977C8
		// (set) Token: 0x0600760E RID: 30222 RVA: 0x002995D8 File Offset: 0x002977D8
		public bool IsVisible
		{
			get
			{
				return (this.Flags & InstancedCullData.BitFlags.Visible) == InstancedCullData.BitFlags.Visible;
			}
			set
			{
				if (value)
				{
					this.Flags |= InstancedCullData.BitFlags.Visible;
					return;
				}
				this.Flags &= ~InstancedCullData.BitFlags.Visible;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600760F RID: 30223 RVA: 0x002995FC File Offset: 0x002977FC
		// (set) Token: 0x06007610 RID: 30224 RVA: 0x0029960C File Offset: 0x0029780C
		public bool HasShadow
		{
			get
			{
				return (this.Flags & InstancedCullData.BitFlags.HasShadow) == InstancedCullData.BitFlags.HasShadow;
			}
			set
			{
				if (value)
				{
					this.Flags |= InstancedCullData.BitFlags.HasShadow;
					return;
				}
				this.Flags &= ~InstancedCullData.BitFlags.HasShadow;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06007611 RID: 30225 RVA: 0x00299630 File Offset: 0x00297830
		// (set) Token: 0x06007612 RID: 30226 RVA: 0x00299640 File Offset: 0x00297840
		public bool HasMesh
		{
			get
			{
				return (this.Flags & InstancedCullData.BitFlags.HasMesh) == InstancedCullData.BitFlags.HasMesh;
			}
			set
			{
				if (value)
				{
					this.Flags |= InstancedCullData.BitFlags.HasMesh;
					return;
				}
				this.Flags &= ~InstancedCullData.BitFlags.HasMesh;
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06007613 RID: 30227 RVA: 0x00299664 File Offset: 0x00297864
		// (set) Token: 0x06007614 RID: 30228 RVA: 0x00299674 File Offset: 0x00297874
		public bool LastLOD
		{
			get
			{
				return (this.Flags & InstancedCullData.BitFlags.LastLOD) == InstancedCullData.BitFlags.LastLOD;
			}
			set
			{
				if (value)
				{
					this.Flags |= InstancedCullData.BitFlags.LastLOD;
					return;
				}
				this.Flags &= ~InstancedCullData.BitFlags.LastLOD;
			}
		}

		// Token: 0x04006F97 RID: 28567
		[FieldOffset(0)]
		public float3 CullPosition;

		// Token: 0x04006F98 RID: 28568
		[FieldOffset(12)]
		public float3 BoundsMin;

		// Token: 0x04006F99 RID: 28569
		[FieldOffset(24)]
		public float3 BoundsMax;

		// Token: 0x04006F9A RID: 28570
		[FieldOffset(36)]
		public float MinDistance;

		// Token: 0x04006F9B RID: 28571
		[FieldOffset(40)]
		public float MaxDistance;

		// Token: 0x04006F9C RID: 28572
		[FieldOffset(44)]
		public int RendererId;

		// Token: 0x04006F9D RID: 28573
		[FieldOffset(48)]
		public int SliceIndex;

		// Token: 0x04006F9E RID: 28574
		[FieldOffset(52)]
		public InstancedCullData.BitFlags Flags;

		// Token: 0x04006F9F RID: 28575
		[FieldOffset(56)]
		public long VirtualMeshId;

		// Token: 0x02001447 RID: 5191
		[Flags]
		public enum BitFlags : uint
		{
			// Token: 0x04006FA1 RID: 28577
			Visible = 1U,
			// Token: 0x04006FA2 RID: 28578
			HasShadow = 2U,
			// Token: 0x04006FA3 RID: 28579
			HasMesh = 4U,
			// Token: 0x04006FA4 RID: 28580
			LastLOD = 8U
		}
	}
}
