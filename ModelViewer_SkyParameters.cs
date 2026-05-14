using System;
using UnityEngine;

namespace ModelViewer
{
	// Token: 0x0200165B RID: 5723
	[Serializable]
	public class ModelViewer_SkyParameters
	{
		// Token: 0x04007AB5 RID: 31413
		[Range(0f, 1f)]
		[Header("Sky")]
		public float skyBrightness = 1f;

		// Token: 0x04007AB6 RID: 31414
		[Tooltip("Current hour of the day.")]
		[Header("                ")]
		[Header("Time of Day")]
		public float Hour = 9f;

		// Token: 0x04007AB7 RID: 31415
		[Tooltip("Current day of the month.")]
		public int Day = 20;

		// Token: 0x04007AB8 RID: 31416
		[Tooltip("Current month of the year.")]
		public int Month = 5;

		// Token: 0x04007AB9 RID: 31417
		[TOD_Range(1f, 9999f)]
		[Tooltip("Current year.")]
		public int Year = 2000;

		// Token: 0x04007ABA RID: 31418
		[Tooltip("Latitude of the current location in degrees.")]
		[Range(-90f, 90f)]
		public float Latitude = -10f;

		// Token: 0x04007ABB RID: 31419
		[Range(-180f, 180f)]
		[Tooltip("Longitude of the current location in degrees.")]
		public float Longitude = -25f;

		// Token: 0x04007ABC RID: 31420
		[Range(-14f, 14f)]
		[Tooltip("UTC/GMT time zone of the current location in hours.")]
		public float UTC;

		// Token: 0x04007ABD RID: 31421
		[Header("                ")]
		[Header("Atmosphere")]
		public float skyContrast = 1.2f;

		// Token: 0x04007ABE RID: 31422
		public float skyFogginess = 0.2f;

		// Token: 0x04007ABF RID: 31423
		public float cloudCoverage;
	}
}
