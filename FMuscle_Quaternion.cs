using System;
using System.Collections;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x0200167E RID: 5758
	[Serializable]
	public class FMuscle_Quaternion
	{
		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x060081E4 RID: 33252 RVA: 0x002DD7EC File Offset: 0x002DB9EC
		// (set) Token: 0x060081E5 RID: 33253 RVA: 0x002DD7F4 File Offset: 0x002DB9F4
		public Quaternion ProceduralRotation { get; private set; }

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x060081E6 RID: 33254 RVA: 0x002DD800 File Offset: 0x002DBA00
		public bool IsCorrect
		{
			get
			{
				return this.x != null;
			}
		}

		// Token: 0x060081E7 RID: 33255 RVA: 0x002DD80C File Offset: 0x002DBA0C
		public void Initialize(Quaternion initRotation)
		{
			this.x = new FMuscle_Float();
			this.y = new FMuscle_Float();
			this.z = new FMuscle_Float();
			this.w = new FMuscle_Float();
			this.x.Initialize(initRotation.x);
			this.y.Initialize(initRotation.y);
			this.z.Initialize(initRotation.z);
			this.w.Initialize(initRotation.w);
			this.ProceduralRotation = initRotation;
		}

		// Token: 0x060081E8 RID: 33256 RVA: 0x002DD890 File Offset: 0x002DBA90
		public bool IsWorking()
		{
			return this.x.IsWorking() || this.y.IsWorking() || this.z.IsWorking() || this.w.IsWorking();
		}

		// Token: 0x060081E9 RID: 33257 RVA: 0x002DD8C8 File Offset: 0x002DBAC8
		public void Push(Quaternion value)
		{
			this.x.Push(value.x);
			this.y.Push(value.y);
			this.z.Push(value.z);
			this.w.Push(value.w);
		}

		// Token: 0x060081EA RID: 33258 RVA: 0x002DD91C File Offset: 0x002DBB1C
		public void Push(float v)
		{
			this.x.Push(v);
			this.y.Push(v);
			this.z.Push(v);
			this.w.Push(v);
		}

		// Token: 0x060081EB RID: 33259 RVA: 0x002DD950 File Offset: 0x002DBB50
		public void Push(Quaternion value, float multiply)
		{
			this.x.Push(value.x * multiply);
			this.y.Push(value.y * multiply);
			this.z.Push(value.z * multiply);
			this.w.Push(value.w * multiply);
		}

		// Token: 0x060081EC RID: 33260 RVA: 0x002DD9AC File Offset: 0x002DBBAC
		public void Update(float delta, Quaternion desired, float acceleration, float accelerationLimit, float damping, float brakePower)
		{
			this.x.Update(delta, this.ProceduralRotation.x, desired.x, acceleration, accelerationLimit, damping, brakePower);
			this.y.Update(delta, this.ProceduralRotation.y, desired.y, acceleration, accelerationLimit, damping, brakePower);
			this.z.Update(delta, this.ProceduralRotation.z, desired.z, acceleration, accelerationLimit, damping, brakePower);
			this.w.Update(delta, this.ProceduralRotation.w, desired.w, acceleration, accelerationLimit, damping, brakePower);
			this.ProceduralRotation = new Quaternion(this.x.OutValue, this.y.OutValue, this.z.OutValue, this.w.OutValue);
		}

		// Token: 0x060081ED RID: 33261 RVA: 0x002DDA80 File Offset: 0x002DBC80
		public void Update(float delta, Quaternion desired)
		{
			this.x.Update(delta, this.ProceduralRotation.x, desired.x, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.y.Update(delta, this.ProceduralRotation.y, desired.y, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.z.Update(delta, this.ProceduralRotation.z, desired.z, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.w.Update(delta, this.ProceduralRotation.w, desired.w, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.ProceduralRotation = new Quaternion(this.x.OutValue, this.y.OutValue, this.z.OutValue, this.w.OutValue);
		}

		// Token: 0x060081EE RID: 33262 RVA: 0x002DDB98 File Offset: 0x002DBD98
		public void UpdateEnsured(float delta, Quaternion desired)
		{
			this.Update(delta, FMuscle_Quaternion.EnsureQuaternionContinuity(this.ProceduralRotation, desired));
		}

		// Token: 0x060081EF RID: 33263 RVA: 0x002DDBB0 File Offset: 0x002DBDB0
		public static Quaternion EnsureQuaternionContinuity(Quaternion latestRot, Quaternion targetRot)
		{
			Quaternion quaternion = new Quaternion(-targetRot.x, -targetRot.y, -targetRot.z, -targetRot.w);
			Quaternion b = new Quaternion(Mathf.LerpUnclamped(latestRot.x, targetRot.x, 0.5f), Mathf.LerpUnclamped(latestRot.y, targetRot.y, 0.5f), Mathf.LerpUnclamped(latestRot.z, targetRot.z, 0.5f), Mathf.LerpUnclamped(latestRot.w, targetRot.w, 0.5f));
			Quaternion b2 = new Quaternion(Mathf.LerpUnclamped(latestRot.x, quaternion.x, 0.5f), Mathf.LerpUnclamped(latestRot.y, quaternion.y, 0.5f), Mathf.LerpUnclamped(latestRot.z, quaternion.z, 0.5f), Mathf.LerpUnclamped(latestRot.w, quaternion.w, 0.5f));
			float num = Quaternion.Angle(latestRot, b);
			if (Quaternion.Angle(latestRot, b2) >= num)
			{
				return targetRot;
			}
			return quaternion;
		}

		// Token: 0x060081F0 RID: 33264 RVA: 0x002DDCB4 File Offset: 0x002DBEB4
		public IEnumerator PushImpulseCoroutine(Quaternion power, float duration, bool fadeOutPower = false, float delay = 0f)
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

		// Token: 0x060081F1 RID: 33265 RVA: 0x002DDCE0 File Offset: 0x002DBEE0
		public static void Lerp(ref FMuscle_Quaternion source, FMuscle_Quaternion a, FMuscle_Quaternion b, float t)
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

		// Token: 0x060081F2 RID: 33266 RVA: 0x002DDD5C File Offset: 0x002DBF5C
		public void OverrideProceduralRotation(Quaternion rotation)
		{
			this.ProceduralRotation = rotation;
			this.DesiredRotation = rotation;
			this.x.OverrideValue(rotation.x);
			this.y.OverrideValue(rotation.y);
			this.z.OverrideValue(rotation.z);
			this.w.OverrideValue(rotation.w);
		}

		// Token: 0x04007B9C RID: 31644
		[HideInInspector]
		public Quaternion DesiredRotation;

		// Token: 0x04007B9E RID: 31646
		private FMuscle_Float x;

		// Token: 0x04007B9F RID: 31647
		private FMuscle_Float y;

		// Token: 0x04007BA0 RID: 31648
		private FMuscle_Float z;

		// Token: 0x04007BA1 RID: 31649
		private FMuscle_Float w;

		// Token: 0x04007BA2 RID: 31650
		[global::FPD_Suffix(0f, 10000f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float Acceleration = 5000f;

		// Token: 0x04007BA3 RID: 31651
		[global::FPD_Suffix(0f, 10000f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float AccelerationLimit = 1000f;

		// Token: 0x04007BA4 RID: 31652
		[global::FPD_Suffix(0f, 50f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float Damping = 10f;

		// Token: 0x04007BA5 RID: 31653
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float BrakePower = 0.2f;
	}
}
