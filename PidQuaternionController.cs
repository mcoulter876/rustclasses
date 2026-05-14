using System;
using UnityEngine;

namespace VacuumBreather
{
	// Token: 0x020013AD RID: 5037
	public class PidQuaternionController
	{
		// Token: 0x060073B4 RID: 29620 RVA: 0x0028D5A0 File Offset: 0x0028B7A0
		public PidQuaternionController(float kp, float ki, float kd)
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
			this._internalController = new PidController[]
			{
				new PidController(kp, ki, kd),
				new PidController(kp, ki, kd),
				new PidController(kp, ki, kd),
				new PidController(kp, ki, kd)
			};
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060073B5 RID: 29621 RVA: 0x0028D634 File Offset: 0x0028B834
		// (set) Token: 0x060073B6 RID: 29622 RVA: 0x0028D644 File Offset: 0x0028B844
		public float Kp
		{
			get
			{
				return this._internalController[0].Kp;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException("value", "Kp must be a non-negative number.");
				}
				this._internalController[0].Kp = value;
				this._internalController[1].Kp = value;
				this._internalController[2].Kp = value;
				this._internalController[3].Kp = value;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060073B7 RID: 29623 RVA: 0x0028D6A4 File Offset: 0x0028B8A4
		// (set) Token: 0x060073B8 RID: 29624 RVA: 0x0028D6B4 File Offset: 0x0028B8B4
		public float Ki
		{
			get
			{
				return this._internalController[0].Ki;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException("value", "Ki must be a non-negative number.");
				}
				this._internalController[0].Ki = value;
				this._internalController[1].Ki = value;
				this._internalController[2].Ki = value;
				this._internalController[3].Ki = value;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060073B9 RID: 29625 RVA: 0x0028D714 File Offset: 0x0028B914
		// (set) Token: 0x060073BA RID: 29626 RVA: 0x0028D724 File Offset: 0x0028B924
		public float Kd
		{
			get
			{
				return this._internalController[0].Kd;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException("value", "Kd must be a non-negative number.");
				}
				this._internalController[0].Kd = value;
				this._internalController[1].Kd = value;
				this._internalController[2].Kd = value;
				this._internalController[3].Kd = value;
			}
		}

		// Token: 0x060073BB RID: 29627 RVA: 0x0028D784 File Offset: 0x0028B984
		public static Quaternion MultiplyAsVector(Matrix4x4 matrix, Quaternion quaternion)
		{
			Vector4 vector = new Vector4(quaternion.w, quaternion.x, quaternion.y, quaternion.z);
			Vector4 vector2 = matrix * vector;
			return new Quaternion(vector2.y, vector2.z, vector2.w, vector2.x);
		}

		// Token: 0x060073BC RID: 29628 RVA: 0x0028D7D8 File Offset: 0x0028B9D8
		public static Quaternion ToEulerAngleQuaternion(Vector3 eulerAngles)
		{
			return new Quaternion(eulerAngles.x, eulerAngles.y, eulerAngles.z, 0f);
		}

		// Token: 0x060073BD RID: 29629 RVA: 0x0028D7F8 File Offset: 0x0028B9F8
		public Vector3 ComputeRequiredAngularAcceleration(Quaternion currentOrientation, Quaternion desiredOrientation, Vector3 currentAngularVelocity, float deltaTime)
		{
			Quaternion quaternion = QuaternionExtensions.RequiredRotation(currentOrientation, desiredOrientation);
			Quaternion error = Quaternion.identity.Subtract(quaternion);
			Quaternion delta = PidQuaternionController.ToEulerAngleQuaternion(currentAngularVelocity) * quaternion;
			Matrix4x4 matrix = new Matrix4x4
			{
				m00 = -quaternion.x * -quaternion.x + -quaternion.y * -quaternion.y + -quaternion.z * -quaternion.z,
				m01 = -quaternion.x * quaternion.w + -quaternion.y * -quaternion.z + -quaternion.z * quaternion.y,
				m02 = -quaternion.x * quaternion.z + -quaternion.y * quaternion.w + -quaternion.z * -quaternion.x,
				m03 = -quaternion.x * -quaternion.y + -quaternion.y * quaternion.x + -quaternion.z * quaternion.w,
				m10 = quaternion.w * -quaternion.x + -quaternion.z * -quaternion.y + quaternion.y * -quaternion.z,
				m11 = quaternion.w * quaternion.w + -quaternion.z * -quaternion.z + quaternion.y * quaternion.y,
				m12 = quaternion.w * quaternion.z + -quaternion.z * quaternion.w + quaternion.y * -quaternion.x,
				m13 = quaternion.w * -quaternion.y + -quaternion.z * quaternion.x + quaternion.y * quaternion.w,
				m20 = quaternion.z * -quaternion.x + quaternion.w * -quaternion.y + -quaternion.x * -quaternion.z,
				m21 = quaternion.z * quaternion.w + quaternion.w * -quaternion.z + -quaternion.x * quaternion.y,
				m22 = quaternion.z * quaternion.z + quaternion.w * quaternion.w + -quaternion.x * -quaternion.x,
				m23 = quaternion.z * -quaternion.y + quaternion.w * quaternion.x + -quaternion.x * quaternion.w,
				m30 = -quaternion.y * -quaternion.x + quaternion.x * -quaternion.y + quaternion.w * -quaternion.z,
				m31 = -quaternion.y * quaternion.w + quaternion.x * -quaternion.z + quaternion.w * quaternion.y,
				m32 = -quaternion.y * quaternion.z + quaternion.x * quaternion.w + quaternion.w * -quaternion.x,
				m33 = -quaternion.y * -quaternion.y + quaternion.x * quaternion.x + quaternion.w * quaternion.w
			};
			Quaternion quaternion2 = this.ComputeOutput(error, delta, deltaTime);
			quaternion2 = PidQuaternionController.MultiplyAsVector(matrix, quaternion2);
			Quaternion quaternion3 = quaternion2.Multiply(-2f) * Quaternion.Inverse(quaternion);
			return new Vector3(quaternion3.x, quaternion3.y, quaternion3.z);
		}

		// Token: 0x060073BE RID: 29630 RVA: 0x0028DBA4 File Offset: 0x0028BDA4
		private Quaternion ComputeOutput(Quaternion error, Quaternion delta, float deltaTime)
		{
			return new Quaternion
			{
				x = this._internalController[0].ComputeOutput(error.x, delta.x, deltaTime),
				y = this._internalController[1].ComputeOutput(error.y, delta.y, deltaTime),
				z = this._internalController[2].ComputeOutput(error.z, delta.z, deltaTime),
				w = this._internalController[3].ComputeOutput(error.w, delta.w, deltaTime)
			};
		}

		// Token: 0x04006D97 RID: 28055
		private readonly PidController[] _internalController;
	}
}
