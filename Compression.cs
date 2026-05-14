using System;
using Ionic.Zlib;
using UnityEngine;

namespace Facepunch.Utility
{
	// Token: 0x02001607 RID: 5639
	public class Compression
	{
		// Token: 0x06007DC1 RID: 32193 RVA: 0x002C52EC File Offset: 0x002C34EC
		public static byte[] Compress(byte[] data)
		{
			byte[] result;
			try
			{
				result = GZipStream.CompressBuffer(data);
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06007DC2 RID: 32194 RVA: 0x002C5318 File Offset: 0x002C3518
		public static byte[] Uncompress(byte[] data)
		{
			return GZipStream.UncompressBuffer(data);
		}

		// Token: 0x06007DC3 RID: 32195 RVA: 0x002C5320 File Offset: 0x002C3520
		public static int PackVector3ToInt(Vector3 vector, float minValue, float maxValue)
		{
			Vector3 vector2 = new Vector3(Mathf.InverseLerp(minValue, maxValue, vector.x), Mathf.InverseLerp(minValue, maxValue, vector.y), Mathf.InverseLerp(minValue, maxValue, vector.z));
			return 0 | (int)(vector2.x * 1023f) << 20 | (int)(vector2.y * 1023f) << 10 | (int)(vector2.z * 1023f);
		}

		// Token: 0x06007DC4 RID: 32196 RVA: 0x002C538C File Offset: 0x002C358C
		public static Vector3 UnpackVector3FromInt(int packed, float minValue, float maxValue)
		{
			Vector3 vector = new Vector3((float)(packed >> 20 & 1023), (float)(packed >> 10 & 1023), (float)(packed & 1023)) / 1023f;
			return new Vector3(Mathf.Lerp(minValue, maxValue, vector.x), Mathf.Lerp(minValue, maxValue, vector.y), Mathf.Lerp(minValue, maxValue, vector.z));
		}
	}
}
