using System;
using UnityEngine;

namespace AmplifyOcclusion
{
	// Token: 0x020013AF RID: 5039
	[Serializable]
	public class VersionInfo
	{
		// Token: 0x060073C2 RID: 29634 RVA: 0x0028DD30 File Offset: 0x0028BF30
		public static string StaticToString()
		{
			return string.Format("{0}.{1}.{2}", 2, 0, 0) + VersionInfo.StageSuffix;
		}

		// Token: 0x060073C3 RID: 29635 RVA: 0x0028DD58 File Offset: 0x0028BF58
		public override string ToString()
		{
			return string.Format("{0}.{1}.{2}", this.m_major, this.m_minor, this.m_release) + VersionInfo.StageSuffix;
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060073C4 RID: 29636 RVA: 0x0028DD90 File Offset: 0x0028BF90
		public int Number
		{
			get
			{
				return this.m_major * 100 + this.m_minor * 10 + this.m_release;
			}
		}

		// Token: 0x060073C5 RID: 29637 RVA: 0x0028DDAC File Offset: 0x0028BFAC
		private VersionInfo()
		{
			this.m_major = 2;
			this.m_minor = 0;
			this.m_release = 0;
		}

		// Token: 0x060073C6 RID: 29638 RVA: 0x0028DDCC File Offset: 0x0028BFCC
		private VersionInfo(byte major, byte minor, byte release)
		{
			this.m_major = (int)major;
			this.m_minor = (int)minor;
			this.m_release = (int)release;
		}

		// Token: 0x060073C7 RID: 29639 RVA: 0x0028DDEC File Offset: 0x0028BFEC
		public static VersionInfo Current()
		{
			return new VersionInfo(2, 0, 0);
		}

		// Token: 0x060073C8 RID: 29640 RVA: 0x0028DDF8 File Offset: 0x0028BFF8
		public static bool Matches(VersionInfo version)
		{
			return 2 == version.m_major && version.m_minor == 0 && version.m_release == 0;
		}

		// Token: 0x04006D98 RID: 28056
		public const byte Major = 2;

		// Token: 0x04006D99 RID: 28057
		public const byte Minor = 0;

		// Token: 0x04006D9A RID: 28058
		public const byte Release = 0;

		// Token: 0x04006D9B RID: 28059
		private static string StageSuffix = "_dev002";

		// Token: 0x04006D9C RID: 28060
		[SerializeField]
		private int m_major;

		// Token: 0x04006D9D RID: 28061
		[SerializeField]
		private int m_minor;

		// Token: 0x04006D9E RID: 28062
		[SerializeField]
		private int m_release;
	}
}
