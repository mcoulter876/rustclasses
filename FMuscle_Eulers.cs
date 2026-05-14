using System;
using System.Collections;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x02001680 RID: 5760
	[Serializable]
	public class FMuscle_Eulers
	{
		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x060081FA RID: 33274 RVA: 0x002DDF28 File Offset: 0x002DC128
		// (set) Token: 0x060081FB RID: 33275 RVA: 0x002DDF30 File Offset: 0x002DC130
		public Vector3 ProceduralEulerAngles { get; private set; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x060081FC RID: 33276 RVA: 0x002DDF3C File Offset: 0x002DC13C
		public Quaternion ProceduralRotation
		{
			get
			{
				return Quaternion.Euler(this.ProceduralEulerAngles);
			}
		}

		// Token: 0x060081FD RID: 33277 RVA: 0x002DDF4C File Offset: 0x002DC14C
		public void Initialize(Vector3 initEulerAngles)
		{
			this.x = new FMuscle_Angle();
			this.y = new FMuscle_Angle();
			this.z = new FMuscle_Angle();
			this.x.Initialize(initEulerAngles.x);
			this.y.Initialize(initEulerAngles.y);
			this.z.Initialize(initEulerAngles.z);
			this.ProceduralEulerAngles = initEulerAngles;
		}

		// Token: 0x060081FE RID: 33278 RVA: 0x002DDFB4 File Offset: 0x002DC1B4
		public void Initialize(Quaternion initRotation)
		{
			this.Initialize(initRotation.eulerAngles);
		}

		// Token: 0x060081FF RID: 33279 RVA: 0x002DDFC4 File Offset: 0x002DC1C4
		public bool IsWorking()
		{
			return this.x.IsWorking() || this.y.IsWorking() || this.z.IsWorking();
		}

		// Token: 0x06008200 RID: 33280 RVA: 0x002DDFF0 File Offset: 0x002DC1F0
		public void Push(Vector3 value)
		{
			this.x.Push(value.x);
			this.y.Push(value.y);
			this.z.Push(value.z);
		}

		// Token: 0x06008201 RID: 33281 RVA: 0x002DE028 File Offset: 0x002DC228
		public void Push(float v)
		{
			this.x.Push(v);
			this.y.Push(v);
			this.z.Push(v);
		}

		// Token: 0x06008202 RID: 33282 RVA: 0x002DE050 File Offset: 0x002DC250
		public void Push(Vector3 value, float multiply)
		{
			this.x.Push(value.x * multiply);
			this.y.Push(value.y * multiply);
			this.z.Push(value.z * multiply);
		}

		// Token: 0x06008203 RID: 33283 RVA: 0x002DE08C File Offset: 0x002DC28C
		public void Update(float delta, Vector3 desired, float acceleration, float accelerationLimit, float damping, float brakePower)
		{
			this.x.Update(delta, this.ProceduralEulerAngles.x, desired.x, acceleration, accelerationLimit, damping, brakePower);
			this.y.Update(delta, this.ProceduralEulerAngles.y, desired.y, acceleration, accelerationLimit, damping, brakePower);
			this.z.Update(delta, this.ProceduralEulerAngles.z, desired.z, acceleration, accelerationLimit, damping, brakePower);
			this.ProceduralEulerAngles = new Vector3(this.x.OutValue, this.y.OutValue, this.z.OutValue);
		}

		// Token: 0x06008204 RID: 33284 RVA: 0x002DE134 File Offset: 0x002DC334
		public Vector3 Update(float delta, Vector3 desired)
		{
			this.x.Update(delta, this.ProceduralEulerAngles.x, desired.x, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.y.Update(delta, this.ProceduralEulerAngles.y, desired.y, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.z.Update(delta, this.ProceduralEulerAngles.z, desired.z, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.ProceduralEulerAngles = new Vector3(this.x.OutValue, this.y.OutValue, this.z.OutValue);
			return this.ProceduralEulerAngles;
		}

		// Token: 0x06008205 RID: 33285 RVA: 0x002DE214 File Offset: 0x002DC414
		public void Update(float delta, Quaternion desired)
		{
			this.Update(delta, desired.eulerAngles);
		}

		// Token: 0x06008206 RID: 33286 RVA: 0x002DE228 File Offset: 0x002DC428
		public IEnumerator PushImpulseCoroutine(Vector3 power, float duration, bool fadeOutPower = false, float delay = 0f)
		{
			if (delay > 0f)
			{
				yield return new WaitForSeconds(delay);
			}
			float elapsed = 0f;
			this.Push(0.001f);
			while (elapsed / duration < 1f)
			{
				if (!fadeOutPower)
				{
					this.Push(power, Time.deltaTime * 60f);
				}
				else
				{
					this.Push(power, (1f - elapsed / duration) * Time.deltaTime * 60f);
				}
				elapsed += Time.deltaTime;
				yield return null;
			}
			yield break;
		}

		// Token: 0x06008207 RID: 33287 RVA: 0x002DE254 File Offset: 0x002DC454
		public static void Lerp(ref FMuscle_Eulers source, FMuscle_Eulers a, FMuscle_Eulers b, float t)
		{
			if (a == null || b == null || source == null)
			{
				return;
			}
			source.Acceleration = Mathf.LerpUnclamped(a.Acceleration, b.Acceleration, t);
			source.AccelerationLimit = Mathf.LerpUnclamped(a.AccelerationLimit, b.AccelerationLimit, t);
			source.BrakePower = Mathf.LerpUnclamped(a.BrakePower, b.BrakePower, t);
			source.Damping = Mathf.LerpUnclamped(a.Damping, b.Damping, t);
		}

		// Token: 0x04007BAE RID: 31662
		[HideInInspector]
		public Vector3 DesiredEulerAngles;

		// Token: 0x04007BB0 RID: 31664
		private FMuscle_Angle x;

		// Token: 0x04007BB1 RID: 31665
		private FMuscle_Angle y;

		// Token: 0x04007BB2 RID: 31666
		private FMuscle_Angle z;

		// Token: 0x04007BB3 RID: 31667
		[global::FPD_Suffix(0f, 10000f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float Acceleration = 5000f;

		// Token: 0x04007BB4 RID: 31668
		[global::FPD_Suffix(0f, 10000f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float AccelerationLimit = 1000f;

		// Token: 0x04007BB5 RID: 31669
		[global::FPD_Suffix(0f, 50f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float Damping = 10f;

		// Token: 0x04007BB6 RID: 31670
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float BrakePower = 0.2f;
	}
}
