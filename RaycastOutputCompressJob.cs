using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;

namespace CompanionServer.Cameras
{
	// Token: 0x02001425 RID: 5157
	public struct RaycastOutputCompressJob : IJob
	{
		// Token: 0x060075CE RID: 30158 RVA: 0x00297C74 File Offset: 0x00295E74
		public void Execute()
		{
			int num = this.rayOutputs.Length * 4;
			if (this.data.Length < num)
			{
				throw new InvalidOperationException("Not enough data buffer available to compress rays");
			}
			NativeArray<int> nativeArray = new NativeArray<int>(64, Allocator.Temp, NativeArrayOptions.ClearMemory);
			int value = 0;
			for (int i = 0; i < this.rayOutputs.Length; i++)
			{
				int num2 = this.rayOutputs[i];
				ushort num3 = RaycastOutputCompressJob.RayDistance(num2);
				byte b = RaycastOutputCompressJob.RayAlignment(num2);
				byte b2 = RaycastOutputCompressJob.RayMaterial(num2);
				int num4 = (int)(num3 / 128 * 3 + (ushort)(b / 16 * 5) + (ushort)(b2 * 7) & 63);
				int num5 = nativeArray[num4];
				if (num5 == num2)
				{
					this.data[value++] = (byte)(0 | num4);
				}
				else
				{
					int num6 = (int)(num3 - RaycastOutputCompressJob.RayDistance(num5));
					int num7 = (int)(b - RaycastOutputCompressJob.RayAlignment(num5));
					if (b2 == RaycastOutputCompressJob.RayMaterial(num5) && num6 >= -15 && num6 <= 16 && num7 >= -3 && num7 <= 4)
					{
						this.data[value++] = (byte)(64 | num4);
						this.data[value++] = (byte)(num6 + 15 << 3 | num7 + 3);
					}
					else if (b2 == RaycastOutputCompressJob.RayMaterial(num5) && num7 == 0 && num6 >= -127 && num6 <= 128)
					{
						this.data[value++] = (byte)(128 | num4);
						this.data[value++] = (byte)(num6 + 127);
					}
					else if (b2 < 63)
					{
						nativeArray[num4] = num2;
						this.data[value++] = (192 | b2);
						this.data[value++] = (byte)(num3 >> 2);
						this.data[value++] = (byte)((int)(num3 & 3) << 6 | (int)b);
					}
					else
					{
						nativeArray[num4] = num2;
						this.data[value++] = byte.MaxValue;
						this.data[value++] = (byte)(num3 >> 2);
						this.data[value++] = (byte)((int)(num3 & 3) << 6 | (int)b);
						this.data[value++] = b2;
					}
				}
			}
			nativeArray.Dispose();
			this.dataLength[0] = value;
		}

		// Token: 0x060075CF RID: 30159 RVA: 0x00297ED8 File Offset: 0x002960D8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static ushort RayDistance(int ray)
		{
			return (ushort)(ray >> 16);
		}

		// Token: 0x060075D0 RID: 30160 RVA: 0x00297EE0 File Offset: 0x002960E0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static byte RayAlignment(int ray)
		{
			return (byte)(ray >> 8);
		}

		// Token: 0x060075D1 RID: 30161 RVA: 0x00297EE8 File Offset: 0x002960E8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static byte RayMaterial(int ray)
		{
			return (byte)ray;
		}

		// Token: 0x04006F1D RID: 28445
		[Unity.Collections.ReadOnly]
		public NativeArray<int> rayOutputs;

		// Token: 0x04006F1E RID: 28446
		[WriteOnly]
		public NativeArray<int> dataLength;

		// Token: 0x04006F1F RID: 28447
		[WriteOnly]
		public NativeArray<byte> data;
	}
}
