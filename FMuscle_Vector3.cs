using System;
using System.Collections;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x0200167C RID: 5756
	[Serializable]
	public class FMuscle_Vector3
	{
		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x060081CE RID: 33230 RVA: 0x002DD238 File Offset: 0x002DB438
		// (set) Token: 0x060081CF RID: 33231 RVA: 0x002DD240 File Offset: 0x002DB440
		public Vector3 ProceduralPosition { get; private set; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x060081D0 RID: 33232 RVA: 0x002DD24C File Offset: 0x002DB44C
		// (set) Token: 0x060081D1 RID: 33233 RVA: 0x002DD254 File Offset: 0x002DB454
		public bool Initialized { get; private set; }

		// Token: 0x060081D2 RID: 33234 RVA: 0x002DD260 File Offset: 0x002DB460
		public void Initialize(Vector3 initPosition)
		{
			this.x = new FMuscle_Float();
			this.y = new FMuscle_Float();
			this.z = new FMuscle_Float();
			this.x.Initialize(initPosition.x);
			this.y.Initialize(initPosition.y);
			this.z.Initialize(initPosition.z);
			this.ProceduralPosition = initPosition;
			this.Initialized = true;
		}

		// Token: 0x060081D3 RID: 33235 RVA: 0x002DD2D0 File Offset: 0x002DB4D0
		public bool IsWorking()
		{
			return this.x.IsWorking() || this.y.IsWorking() || this.z.IsWorking();
		}

		// Token: 0x060081D4 RID: 33236 RVA: 0x002DD2FC File Offset: 0x002DB4FC
		public void Push(Vector3 value)
		{
			this.x.Push(value.x);
			this.y.Push(value.y);
			this.z.Push(value.z);
		}

		// Token: 0x060081D5 RID: 33237 RVA: 0x002DD334 File Offset: 0x002DB534
		public void Reset(Vector3 value)
		{
			this.x.Initialize(value.x);
			this.y.Initialize(value.y);
			this.z.Initialize(value.z);
		}

		// Token: 0x060081D6 RID: 33238 RVA: 0x002DD36C File Offset: 0x002DB56C
		public void Push(float v)
		{
			this.x.Push(v);
			this.y.Push(v);
			this.z.Push(v);
		}

		// Token: 0x060081D7 RID: 33239 RVA: 0x002DD394 File Offset: 0x002DB594
		public void MotionInfluence(Vector3 offset)
		{
			this.x.OffsetValue(offset.x);
			this.y.OffsetValue(offset.y);
			this.z.OffsetValue(offset.z);
			this.ProceduralPosition += offset;
		}

		// Token: 0x060081D8 RID: 33240 RVA: 0x002DD3E8 File Offset: 0x002DB5E8
		public void Update(float delta, Vector3 desired, float acceleration, float accelerationLimit, float damping, float brakePower)
		{
			this.x.Update(delta, this.ProceduralPosition.x, desired.x, acceleration, accelerationLimit, damping, brakePower);
			this.y.Update(delta, this.ProceduralPosition.y, desired.y, acceleration, accelerationLimit, damping, brakePower);
			this.z.Update(delta, this.ProceduralPosition.z, desired.z, acceleration, accelerationLimit, damping, brakePower);
			this.ProceduralPosition = new Vector3(this.x.OutValue, this.y.OutValue, this.z.OutValue);
		}

		// Token: 0x060081D9 RID: 33241 RVA: 0x002DD490 File Offset: 0x002DB690
		public Vector3 Update(float delta, Vector3 desired)
		{
			this.x.Update(delta, this.ProceduralPosition.x, desired.x, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.y.Update(delta, this.ProceduralPosition.y, desired.y, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.z.Update(delta, this.ProceduralPosition.z, desired.z, this.Acceleration, this.AccelerationLimit, this.Damping, this.BrakePower);
			this.ProceduralPosition = new Vector3(this.x.OutValue, this.y.OutValue, this.z.OutValue);
			return this.ProceduralPosition;
		}

		// Token: 0x060081DA RID: 33242 RVA: 0x002DD570 File Offset: 0x002DB770
		public IEnumerator PushImpulseCoroutine(Vector3 power, float duration, bool fadeOutPower = false, float delay = 0f)
		{
			if (delay > 0f)
			{
				yield return new WaitForSeconds(delay);
			}
			float elapsed = 0f;
			this.Push(0.0001f);
			while (elapsed / duration < 1f)
			{
				if (!fadeOutPower)
				{
					this.Push(power * Time.deltaTime * 60f);
				}
				else
				{
					this.Push(power * (1f - elapsed / duration) * Time.deltaTime * 60f);
				}
				elapsed += Time.deltaTime;
				yield return null;
			}
			yield break;
		}

		// Token: 0x060081DB RID: 33243 RVA: 0x002DD59C File Offset: 0x002DB79C
		public static void Lerp(ref FMuscle_Vector3 source, FMuscle_Vector3 a, FMuscle_Vector3 b, float t)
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

		// Token: 0x060081DC RID: 33244 RVA: 0x002DD618 File Offset: 0x002DB818
		public void OverrideProceduralPosition(Vector3 newPos)
		{
			this.ProceduralPosition = newPos;
			this.DesiredPosition = newPos;
			this.x.OverrideValue(newPos.x);
			this.y.OverrideValue(newPos.y);
			this.z.OverrideValue(newPos.z);
		}

		// Token: 0x04007B8A RID: 31626
		[HideInInspector]
		public Vector3 DesiredPosition;

		// Token: 0x04007B8D RID: 31629
		private FMuscle_Float x;

		// Token: 0x04007B8E RID: 31630
		private FMuscle_Float y;

		// Token: 0x04007B8F RID: 31631
		private FMuscle_Float z;

		// Token: 0x04007B90 RID: 31632
		[global::FPD_Suffix(0f, 10000f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float Acceleration = 10000f;

		// Token: 0x04007B91 RID: 31633
		[global::FPD_Suffix(0f, 10000f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float AccelerationLimit = 5000f;

		// Token: 0x04007B92 RID: 31634
		[global::FPD_Suffix(0f, 50f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float Damping = 10f;

		// Token: 0x04007B93 RID: 31635
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float BrakePower = 0.2f;
	}
}
