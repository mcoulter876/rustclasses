using System;
using UnityEngine;

namespace ConVar.Misc
{
	// Token: 0x020017D8 RID: 6104
	public class NoBuildZoneMaterialController : SingletonComponent<NoBuildZoneMaterialController>
	{
		// Token: 0x06008E35 RID: 36405 RVA: 0x00329974 File Offset: 0x00327B74
		[ClientVar(ClientAdmin = true, Help = "[0.0-1.0]")]
		public static void SetStrengthDay(ConsoleSystem.Arg arg)
		{
			float @float = SingletonComponent<NoBuildZoneMaterialController>.Instance.noBuildZoneMaterial.GetFloat(NoBuildZoneMaterialController.DistanceWarningStrength);
			float float2 = arg.GetFloat(0, @float);
			SingletonComponent<NoBuildZoneMaterialController>.Instance.noBuildZoneMaterial.SetFloat(NoBuildZoneMaterialController.DistanceWarningStrength, float2);
		}

		// Token: 0x06008E36 RID: 36406 RVA: 0x003299B4 File Offset: 0x00327BB4
		[ClientVar(ClientAdmin = true, Help = "[0.0-1.0]")]
		public static void SetStrengthNight(ConsoleSystem.Arg arg)
		{
			float @float = SingletonComponent<NoBuildZoneMaterialController>.Instance.noBuildZoneMaterial.GetFloat(NoBuildZoneMaterialController.DistanceWarningStrengthNight);
			float float2 = arg.GetFloat(0, @float);
			SingletonComponent<NoBuildZoneMaterialController>.Instance.noBuildZoneMaterial.SetFloat(NoBuildZoneMaterialController.DistanceWarningStrengthNight, float2);
		}

		// Token: 0x06008E37 RID: 36407 RVA: 0x003299F4 File Offset: 0x00327BF4
		[ClientVar(ClientAdmin = true, Help = "[0.0-10]")]
		public static void SetHeight(ConsoleSystem.Arg arg)
		{
			float @float = SingletonComponent<NoBuildZoneMaterialController>.Instance.noBuildZoneMaterial.GetFloat(NoBuildZoneMaterialController.DistanceWarningMinHeight);
			float float2 = arg.GetFloat(0, @float);
			SingletonComponent<NoBuildZoneMaterialController>.Instance.noBuildZoneMaterial.SetFloat(NoBuildZoneMaterialController.DistanceWarningMinHeight, float2);
		}

		// Token: 0x040087F9 RID: 34809
		[SerializeField]
		private Material noBuildZoneMaterial;

		// Token: 0x040087FA RID: 34810
		private static readonly int DistanceWarningStrength = Shader.PropertyToID("_DistanceWarningStrength");

		// Token: 0x040087FB RID: 34811
		private static readonly int DistanceWarningStrengthNight = Shader.PropertyToID("_DistanceWarningStrengthNight");

		// Token: 0x040087FC RID: 34812
		private static readonly int DistanceWarningMinHeight = Shader.PropertyToID("_DistanceWarningMinHeight");
	}
}
