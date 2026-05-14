using System;
using UnityEngine;

namespace VacuumBreather
{
	// Token: 0x020013AC RID: 5036
	public class PidController
	{
		// Token: 0x060073AC RID: 29612 RVA: 0x0028D3F0 File Offset: 0x0028B5F0
		public PidController(float kp, float ki, float kd)
		{
			if (kp < 0f)
			{
				throw new ArgumentOutOfRangeException("kp", "kp must be a non-negative number.");
			}
			if (ki < 0f)
			{
				throw new ArgumentOutOfRangeException("ki", "ki must be a non-negative number.");
			}
			if (kd < 0f)
			{
				throw new ArgumentOutOfRangeException("kd", "kd must be a non-negative number.");
			}
			this.Kp = kp;
			this.Ki = ki;
			this.Kd = kd;
			this._integralMax = 1000f / this.Ki;
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060073AD RID: 29613 RVA: 0x0028D474 File Offset: 0x0028B674
		// (set) Token: 0x060073AE RID: 29614 RVA: 0x0028D47C File Offset: 0x0028B67C
		public float Kp
		{
			get
			{
				return this._kp;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException("value", "Kp must be a non-negative number.");
				}
				this._kp = value;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060073AF RID: 29615 RVA: 0x0028D4A0 File Offset: 0x0028B6A0
		// (set) Token: 0x060073B0 RID: 29616 RVA: 0x0028D4A8 File Offset: 0x0028B6A8
		public float Ki
		{
			get
			{
				return this._ki;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException("value", "Ki must be a non-negative number.");
				}
				this._ki = value;
				this._integralMax = 1000f / this.Ki;
				this._integral = Mathf.Clamp(this._integral, -this._integralMax, this._integralMax);
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060073B1 RID: 29617 RVA: 0x0028D504 File Offset: 0x0028B704
		// (set) Token: 0x060073B2 RID: 29618 RVA: 0x0028D50C File Offset: 0x0028B70C
		public float Kd
		{
			get
			{
				return this._kd;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException("value", "Kd must be a non-negative number.");
				}
				this._kd = value;
			}
		}

		// Token: 0x060073B3 RID: 29619 RVA: 0x0028D530 File Offset: 0x0028B730
		public float ComputeOutput(float error, float delta, float deltaTime)
		{
			this._integral += error * deltaTime;
			this._integral = Mathf.Clamp(this._integral, -this._integralMax, this._integralMax);
			float num = delta / deltaTime;
			return Mathf.Clamp(this.Kp * error + this.Ki * this._integral + this.Kd * num, -1000f, 1000f);
		}

		// Token: 0x04006D91 RID: 28049
		private const float MaxOutput = 1000f;

		// Token: 0x04006D92 RID: 28050
		private float _integralMax;

		// Token: 0x04006D93 RID: 28051
		private float _integral;

		// Token: 0x04006D94 RID: 28052
		private float _kp;

		// Token: 0x04006D95 RID: 28053
		private float _ki;

		// Token: 0x04006D96 RID: 28054
		private float _kd;
	}
}
