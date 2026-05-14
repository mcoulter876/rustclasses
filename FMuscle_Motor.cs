using System;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x02001679 RID: 5753
	public abstract class FMuscle_Motor
	{
		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x060081C0 RID: 33216 RVA: 0x002DD010 File Offset: 0x002DB210
		// (set) Token: 0x060081C1 RID: 33217 RVA: 0x002DD018 File Offset: 0x002DB218
		public float OutValue { get; protected set; }

		// Token: 0x060081C2 RID: 33218 RVA: 0x002DD024 File Offset: 0x002DB224
		public bool IsWorking()
		{
			return this.dynamicAcceleration != 0f;
		}

		// Token: 0x060081C3 RID: 33219 RVA: 0x002DD038 File Offset: 0x002DB238
		public void Push(float value)
		{
			this.dynamicAcceleration += value;
		}

		// Token: 0x060081C4 RID: 33220 RVA: 0x002DD048 File Offset: 0x002DB248
		public void Initialize(float initValue)
		{
			this.OutValue = initValue;
			this.proceduralValue = initValue;
			this.dampingAcceleration = 0f;
			this.dynamicAcceleration = 0f;
			this.accelerationSign = 0f;
		}

		// Token: 0x060081C5 RID: 33221
		protected abstract float GetDiff(float current, float desired);

		// Token: 0x060081C6 RID: 33222 RVA: 0x002DD07C File Offset: 0x002DB27C
		public void Update(float delta, float current, float desired, float acceleration, float accelerationLimit, float damping, float brakePower)
		{
			float diff = this.GetDiff(current, desired);
			this.accelerationSign = Mathf.Sign(diff);
			this.dampingAcceleration = diff;
			this.dampingAcceleration = Mathf.Clamp(this.dampingAcceleration, -damping, damping) * damping;
			float num = this.dampingAcceleration * delta;
			if (diff > 0f)
			{
				if (num > diff)
				{
					num = diff;
				}
			}
			else if (num < diff)
			{
				num = diff;
			}
			this.proceduralValue += num;
			float num2 = 1f;
			if (Mathf.Sign(this.dynamicAcceleration) != this.accelerationSign)
			{
				num2 = 1f + Mathf.Abs(diff) / ((1f - brakePower) * 10f + 8f);
			}
			float num3 = diff;
			if (num3 < 0f)
			{
				num3 = -num3;
			}
			float num4 = 5f + (1f - brakePower) * 85f;
			if (num3 < num4)
			{
				num2 *= Mathf.Min(1f, num3 / num4);
			}
			if (num2 < 0f)
			{
				num2 = -num2;
			}
			if (delta > 0.04f)
			{
				delta = 0.04f;
			}
			this.dynamicAcceleration += acceleration * this.accelerationSign * delta * num2;
			this.dynamicAcceleration = Mathf.Clamp(this.dynamicAcceleration, -accelerationLimit, accelerationLimit);
			if (this.dynamicAcceleration < 5E-06f && this.dynamicAcceleration > -5E-06f)
			{
				this.dynamicAcceleration = 0f;
			}
			this.proceduralValue += this.dynamicAcceleration * delta;
			this.OutValue = this.proceduralValue;
		}

		// Token: 0x060081C7 RID: 33223 RVA: 0x002DD1F0 File Offset: 0x002DB3F0
		public void OverrideValue(float newValue)
		{
			this.proceduralValue = newValue;
		}

		// Token: 0x060081C8 RID: 33224 RVA: 0x002DD1FC File Offset: 0x002DB3FC
		public void OffsetValue(float off)
		{
			this.proceduralValue += off;
		}

		// Token: 0x04007B86 RID: 31622
		protected float proceduralValue;

		// Token: 0x04007B87 RID: 31623
		protected float dampingAcceleration;

		// Token: 0x04007B88 RID: 31624
		protected float dynamicAcceleration;

		// Token: 0x04007B89 RID: 31625
		protected float accelerationSign;
	}
}
