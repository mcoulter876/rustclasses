using System;
using UnityEngine;

namespace FIMSpace.FTools
{
	// Token: 0x02001682 RID: 5762
	public class UniRotateBone
	{
		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x0600820F RID: 33295 RVA: 0x002DE43C File Offset: 0x002DC63C
		// (set) Token: 0x06008210 RID: 33296 RVA: 0x002DE444 File Offset: 0x002DC644
		public Transform transform { get; protected set; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06008211 RID: 33297 RVA: 0x002DE450 File Offset: 0x002DC650
		// (set) Token: 0x06008212 RID: 33298 RVA: 0x002DE458 File Offset: 0x002DC658
		public Vector3 initialLocalPosition { get; protected set; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06008213 RID: 33299 RVA: 0x002DE464 File Offset: 0x002DC664
		// (set) Token: 0x06008214 RID: 33300 RVA: 0x002DE46C File Offset: 0x002DC66C
		public Quaternion initialLocalRotation { get; protected set; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06008215 RID: 33301 RVA: 0x002DE478 File Offset: 0x002DC678
		// (set) Token: 0x06008216 RID: 33302 RVA: 0x002DE480 File Offset: 0x002DC680
		public Vector3 initialLocalPositionInRootSpace { get; protected set; }

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06008217 RID: 33303 RVA: 0x002DE48C File Offset: 0x002DC68C
		// (set) Token: 0x06008218 RID: 33304 RVA: 0x002DE494 File Offset: 0x002DC694
		public Quaternion initialLocalRotationInRootSpace { get; protected set; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06008219 RID: 33305 RVA: 0x002DE4A0 File Offset: 0x002DC6A0
		// (set) Token: 0x0600821A RID: 33306 RVA: 0x002DE4A8 File Offset: 0x002DC6A8
		public Vector3 right { get; protected set; }

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x0600821B RID: 33307 RVA: 0x002DE4B4 File Offset: 0x002DC6B4
		// (set) Token: 0x0600821C RID: 33308 RVA: 0x002DE4BC File Offset: 0x002DC6BC
		public Vector3 up { get; protected set; }

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x0600821D RID: 33309 RVA: 0x002DE4C8 File Offset: 0x002DC6C8
		// (set) Token: 0x0600821E RID: 33310 RVA: 0x002DE4D0 File Offset: 0x002DC6D0
		public Vector3 forward { get; protected set; }

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x0600821F RID: 33311 RVA: 0x002DE4DC File Offset: 0x002DC6DC
		// (set) Token: 0x06008220 RID: 33312 RVA: 0x002DE4E4 File Offset: 0x002DC6E4
		public Vector3 dright { get; protected set; }

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06008221 RID: 33313 RVA: 0x002DE4F0 File Offset: 0x002DC6F0
		// (set) Token: 0x06008222 RID: 33314 RVA: 0x002DE4F8 File Offset: 0x002DC6F8
		public Vector3 dup { get; protected set; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06008223 RID: 33315 RVA: 0x002DE504 File Offset: 0x002DC704
		// (set) Token: 0x06008224 RID: 33316 RVA: 0x002DE50C File Offset: 0x002DC70C
		public Vector3 dforward { get; protected set; }

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06008225 RID: 33317 RVA: 0x002DE518 File Offset: 0x002DC718
		// (set) Token: 0x06008226 RID: 33318 RVA: 0x002DE520 File Offset: 0x002DC720
		public Vector3 fromParentForward { get; protected set; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06008227 RID: 33319 RVA: 0x002DE52C File Offset: 0x002DC72C
		// (set) Token: 0x06008228 RID: 33320 RVA: 0x002DE534 File Offset: 0x002DC734
		public Vector3 fromParentCross { get; protected set; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06008229 RID: 33321 RVA: 0x002DE540 File Offset: 0x002DC740
		// (set) Token: 0x0600822A RID: 33322 RVA: 0x002DE548 File Offset: 0x002DC748
		public Vector3 keyframedPosition { get; protected set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x0600822B RID: 33323 RVA: 0x002DE554 File Offset: 0x002DC754
		// (set) Token: 0x0600822C RID: 33324 RVA: 0x002DE55C File Offset: 0x002DC75C
		public Quaternion keyframedRotation { get; protected set; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x0600822D RID: 33325 RVA: 0x002DE568 File Offset: 0x002DC768
		// (set) Token: 0x0600822E RID: 33326 RVA: 0x002DE570 File Offset: 0x002DC770
		public Quaternion mapping { get; protected set; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x0600822F RID: 33327 RVA: 0x002DE57C File Offset: 0x002DC77C
		// (set) Token: 0x06008230 RID: 33328 RVA: 0x002DE584 File Offset: 0x002DC784
		public Quaternion dmapping { get; protected set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06008231 RID: 33329 RVA: 0x002DE590 File Offset: 0x002DC790
		// (set) Token: 0x06008232 RID: 33330 RVA: 0x002DE598 File Offset: 0x002DC798
		public Transform root { get; protected set; }

		// Token: 0x06008233 RID: 33331 RVA: 0x002DE5A4 File Offset: 0x002DC7A4
		public UniRotateBone(Transform t, Transform root)
		{
			this.transform = t;
			this.initialLocalPosition = this.transform.localPosition;
			this.initialLocalRotation = this.transform.localRotation;
			if (root)
			{
				this.initialLocalPositionInRootSpace = root.InverseTransformPoint(t.position);
				this.initialLocalRotationInRootSpace = root.rotation.QToLocal(t.rotation);
			}
			this.forward = this.transform.InverseTransformDirection(root.forward);
			this.up = this.transform.InverseTransformDirection(root.up);
			this.right = this.transform.InverseTransformDirection(root.right);
			this.dforward = Quaternion.FromToRotation(this.forward, Vector3.forward) * Vector3.forward;
			this.dup = Quaternion.FromToRotation(this.up, Vector3.up) * Vector3.up;
			this.dright = Quaternion.FromToRotation(this.right, Vector3.right) * Vector3.right;
			if (t.parent)
			{
				this.fromParentForward = this.GetFromParentForward().normalized;
			}
			else
			{
				this.fromParentForward = this.forward;
			}
			this.fromParentCross = -Vector3.Cross(this.fromParentForward, this.forward);
			this.mapping = Quaternion.FromToRotation(this.right, Vector3.right);
			this.mapping *= Quaternion.FromToRotation(this.up, Vector3.up);
			this.dmapping = Quaternion.FromToRotation(this.fromParentForward, Vector3.right);
			this.dmapping *= Quaternion.FromToRotation(this.up, Vector3.up);
			this.root = root;
		}

		// Token: 0x06008234 RID: 33332 RVA: 0x002DE784 File Offset: 0x002DC984
		public Vector3 GetFromParentForward()
		{
			return this.transform.InverseTransformDirection(this.transform.position - this.transform.parent.position);
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06008235 RID: 33333 RVA: 0x002DE7B4 File Offset: 0x002DC9B4
		// (set) Token: 0x06008236 RID: 33334 RVA: 0x002DE7BC File Offset: 0x002DC9BC
		public Vector3 forwardReference { get; private set; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06008237 RID: 33335 RVA: 0x002DE7C8 File Offset: 0x002DC9C8
		// (set) Token: 0x06008238 RID: 33336 RVA: 0x002DE7D0 File Offset: 0x002DC9D0
		public Vector3 upReference { get; private set; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06008239 RID: 33337 RVA: 0x002DE7DC File Offset: 0x002DC9DC
		// (set) Token: 0x0600823A RID: 33338 RVA: 0x002DE7E4 File Offset: 0x002DC9E4
		public Vector3 rightCrossReference { get; private set; }

		// Token: 0x0600823B RID: 33339 RVA: 0x002DE7F0 File Offset: 0x002DC9F0
		public Quaternion GetRootCompensateRotation(Quaternion initPelvisInWorld, Quaternion currInWorld, float armsRootCompensate)
		{
			Quaternion quaternion;
			if (armsRootCompensate > 0f)
			{
				quaternion = currInWorld.QToLocal(this.transform.parent.rotation);
				quaternion = initPelvisInWorld.QToWorld(quaternion);
				if (armsRootCompensate < 1f)
				{
					quaternion = Quaternion.Lerp(this.transform.parent.rotation, quaternion, armsRootCompensate);
				}
			}
			else
			{
				quaternion = this.transform.parent.rotation;
			}
			return quaternion;
		}

		// Token: 0x0600823C RID: 33340 RVA: 0x002DE858 File Offset: 0x002DCA58
		public void RefreshCustomAxis(Vector3 up, Vector3 forward)
		{
			if (this.transform == null)
			{
				return;
			}
			this.forwardReference = Quaternion.Inverse(this.transform.parent.rotation) * this.root.rotation * forward;
			this.upReference = Quaternion.Inverse(this.transform.parent.rotation) * this.root.rotation * up;
			this.rightCrossReference = Vector3.Cross(this.upReference, this.forwardReference);
		}

		// Token: 0x0600823D RID: 33341 RVA: 0x002DE8F0 File Offset: 0x002DCAF0
		public void RefreshCustomAxis(Vector3 up, Vector3 forward, Quaternion customParentRot)
		{
			this.forwardReference = Quaternion.Inverse(customParentRot) * this.root.rotation * forward;
			this.upReference = Quaternion.Inverse(customParentRot) * this.root.rotation * up;
			this.rightCrossReference = Vector3.Cross(this.upReference, this.forwardReference);
		}

		// Token: 0x0600823E RID: 33342 RVA: 0x002DE958 File Offset: 0x002DCB58
		public Quaternion RotateCustomAxis(float x, float y, UniRotateBone oRef)
		{
			Vector3 vector = Quaternion.AngleAxis(y, oRef.upReference) * Quaternion.AngleAxis(x, this.rightCrossReference) * oRef.forwardReference;
			Vector3 upReference = oRef.upReference;
			Vector3.OrthoNormalize(ref vector, ref upReference);
			Vector3 forward = vector;
			this.dynamicUpReference = upReference;
			Vector3.OrthoNormalize(ref forward, ref this.dynamicUpReference);
			return this.transform.parent.rotation * Quaternion.LookRotation(forward, this.dynamicUpReference) * Quaternion.Inverse(this.transform.parent.rotation * Quaternion.LookRotation(oRef.forwardReference, oRef.upReference));
		}

		// Token: 0x0600823F RID: 33343 RVA: 0x002DEA08 File Offset: 0x002DCC08
		internal Quaternion GetSourcePoseRotation()
		{
			return this.root.rotation.QToWorld(this.initialLocalRotationInRootSpace);
		}

		// Token: 0x06008240 RID: 33344 RVA: 0x002DEA20 File Offset: 0x002DCC20
		public Vector2 GetCustomLookAngles(Vector3 direction, UniRotateBone orientationsReference)
		{
			Vector3 vector = Quaternion.Inverse(this.transform.parent.rotation) * direction.normalized;
			Vector2 zero = Vector2.zero;
			zero.y = UniRotateBone.AngleAroundAxis(orientationsReference.forwardReference, vector, orientationsReference.upReference);
			Vector3 axis = Vector3.Cross(orientationsReference.upReference, vector);
			Vector3 firstDirection = vector - Vector3.Project(vector, orientationsReference.upReference);
			zero.x = UniRotateBone.AngleAroundAxis(firstDirection, vector, axis);
			return zero;
		}

		// Token: 0x06008241 RID: 33345 RVA: 0x002DEAA0 File Offset: 0x002DCCA0
		public static float AngleAroundAxis(Vector3 firstDirection, Vector3 secondDirection, Vector3 axis)
		{
			firstDirection -= Vector3.Project(firstDirection, axis);
			secondDirection -= Vector3.Project(secondDirection, axis);
			return Vector3.Angle(firstDirection, secondDirection) * (float)((Vector3.Dot(axis, Vector3.Cross(firstDirection, secondDirection)) < 0f) ? -1 : 1);
		}

		// Token: 0x06008242 RID: 33346 RVA: 0x002DEAEC File Offset: 0x002DCCEC
		public Quaternion DynamicMapping()
		{
			return Quaternion.FromToRotation(this.right, this.transform.InverseTransformDirection(this.root.right)) * Quaternion.FromToRotation(this.up, this.transform.InverseTransformDirection(this.root.up));
		}

		// Token: 0x06008243 RID: 33347 RVA: 0x002DEB40 File Offset: 0x002DCD40
		public void CaptureKeyframeAnimation()
		{
			this.keyframedPosition = this.transform.position;
			this.keyframedRotation = this.transform.rotation;
		}

		// Token: 0x06008244 RID: 33348 RVA: 0x002DEB64 File Offset: 0x002DCD64
		public void RotateBy(float x, float y, float z)
		{
			Quaternion quaternion = this.transform.rotation;
			if (x != 0f)
			{
				quaternion *= Quaternion.AngleAxis(x, this.right);
			}
			if (y != 0f)
			{
				quaternion *= Quaternion.AngleAxis(y, this.up);
			}
			if (z != 0f)
			{
				quaternion *= Quaternion.AngleAxis(z, this.forward);
			}
			this.transform.rotation = quaternion;
		}

		// Token: 0x06008245 RID: 33349 RVA: 0x002DEBDC File Offset: 0x002DCDDC
		public void RotateBy(Vector3 angles)
		{
			this.RotateBy(angles.x, angles.y, angles.z);
		}

		// Token: 0x06008246 RID: 33350 RVA: 0x002DEBF8 File Offset: 0x002DCDF8
		public void RotateBy(Vector3 angles, float blend)
		{
			this.RotateBy(UniRotateBone.BlendAngle(angles.x, blend), UniRotateBone.BlendAngle(angles.y, blend), UniRotateBone.BlendAngle(angles.z, blend));
		}

		// Token: 0x06008247 RID: 33351 RVA: 0x002DEC24 File Offset: 0x002DCE24
		public void RotateByDynamic(Vector3 angles)
		{
			this.RotateByDynamic(angles.x, angles.y, angles.z);
		}

		// Token: 0x06008248 RID: 33352 RVA: 0x002DEC40 File Offset: 0x002DCE40
		public void RotateByDynamic(float x, float y, float z)
		{
			Quaternion quaternion = this.transform.rotation;
			if (x != 0f)
			{
				quaternion *= Quaternion.AngleAxis(x, this.transform.InverseTransformDirection(this.root.right));
			}
			if (y != 0f)
			{
				quaternion *= Quaternion.AngleAxis(y, this.transform.InverseTransformDirection(this.root.up));
			}
			if (z != 0f)
			{
				quaternion *= Quaternion.AngleAxis(z, this.transform.InverseTransformDirection(this.root.forward));
			}
			this.transform.rotation = quaternion;
		}

		// Token: 0x06008249 RID: 33353 RVA: 0x002DECE8 File Offset: 0x002DCEE8
		public Quaternion GetAngleRotation(float x, float y, float z)
		{
			Quaternion quaternion = Quaternion.identity;
			if (x != 0f)
			{
				quaternion *= Quaternion.AngleAxis(x, this.right);
			}
			if (y != 0f)
			{
				quaternion *= Quaternion.AngleAxis(y, this.up);
			}
			if (z != 0f)
			{
				quaternion *= Quaternion.AngleAxis(z, this.forward);
			}
			return quaternion;
		}

		// Token: 0x0600824A RID: 33354 RVA: 0x002DED50 File Offset: 0x002DCF50
		public Quaternion GetAngleRotationDynamic(float x, float y, float z)
		{
			Quaternion quaternion = Quaternion.identity;
			if (x != 0f)
			{
				quaternion *= Quaternion.AngleAxis(x, this.transform.InverseTransformDirection(this.root.right));
			}
			if (y != 0f)
			{
				quaternion *= Quaternion.AngleAxis(y, this.transform.InverseTransformDirection(this.root.up));
			}
			if (z != 0f)
			{
				quaternion *= Quaternion.AngleAxis(z, this.transform.InverseTransformDirection(this.root.forward));
			}
			return quaternion;
		}

		// Token: 0x0600824B RID: 33355 RVA: 0x002DEDE8 File Offset: 0x002DCFE8
		public Quaternion GetAngleRotationDynamic(Vector3 angles)
		{
			return this.GetAngleRotationDynamic(angles.x, angles.y, angles.z);
		}

		// Token: 0x0600824C RID: 33356 RVA: 0x002DEE04 File Offset: 0x002DD004
		public void RotateByDynamic(Vector3 angles, float blend)
		{
			this.RotateByDynamic(UniRotateBone.BlendAngle(angles.x, blend), UniRotateBone.BlendAngle(angles.y, blend), UniRotateBone.BlendAngle(angles.z, blend));
		}

		// Token: 0x0600824D RID: 33357 RVA: 0x002DEE30 File Offset: 0x002DD030
		public void RotateByDynamic(float x, float y, float z, float blend)
		{
			this.RotateByDynamic(UniRotateBone.BlendAngle(x, blend), UniRotateBone.BlendAngle(y, blend), UniRotateBone.BlendAngle(z, blend));
		}

		// Token: 0x0600824E RID: 33358 RVA: 0x002DEE50 File Offset: 0x002DD050
		public void RotateByDynamic(float x, float y, float z, Quaternion orientation)
		{
			Quaternion quaternion = this.transform.rotation;
			if (x != 0f)
			{
				quaternion *= Quaternion.AngleAxis(x, this.transform.InverseTransformDirection(orientation * Vector3.right));
			}
			if (y != 0f)
			{
				quaternion *= Quaternion.AngleAxis(y, this.transform.InverseTransformDirection(orientation * Vector3.up));
			}
			if (z != 0f)
			{
				quaternion *= Quaternion.AngleAxis(z, this.transform.InverseTransformDirection(orientation * Vector3.forward));
			}
			this.transform.rotation = quaternion;
		}

		// Token: 0x0600824F RID: 33359 RVA: 0x002DEEFC File Offset: 0x002DD0FC
		public void RotateXBy(float angle)
		{
			this.transform.rotation *= Quaternion.AngleAxis(angle, this.right);
		}

		// Token: 0x06008250 RID: 33360 RVA: 0x002DEF20 File Offset: 0x002DD120
		public void RotateYBy(float angle)
		{
			this.transform.rotation *= Quaternion.AngleAxis(angle, this.up);
		}

		// Token: 0x06008251 RID: 33361 RVA: 0x002DEF44 File Offset: 0x002DD144
		public void RotateZBy(float angle)
		{
			this.transform.rotation *= Quaternion.AngleAxis(angle, this.forward);
		}

		// Token: 0x06008252 RID: 33362 RVA: 0x002DEF68 File Offset: 0x002DD168
		public void PreCalibrate()
		{
			this.transform.localPosition = this.initialLocalPosition;
			this.transform.localRotation = this.initialLocalRotation;
		}

		// Token: 0x06008253 RID: 33363 RVA: 0x002DEF8C File Offset: 0x002DD18C
		public Quaternion RotationTowards(Vector3 toDir)
		{
			return Quaternion.FromToRotation(this.transform.TransformDirection(this.fromParentForward).normalized, toDir.normalized) * this.transform.rotation;
		}

		// Token: 0x06008254 RID: 33364 RVA: 0x002DEFD0 File Offset: 0x002DD1D0
		public Quaternion RotationTowardsDynamic(Vector3 toDir)
		{
			return Quaternion.FromToRotation((this.transform.position - this.transform.parent.position).normalized, toDir.normalized) * this.transform.rotation;
		}

		// Token: 0x06008255 RID: 33365 RVA: 0x002DF024 File Offset: 0x002DD224
		public static float BlendAngle(float angle, float blend)
		{
			return Mathf.LerpAngle(0f, angle, blend);
		}

		// Token: 0x06008256 RID: 33366 RVA: 0x002DF034 File Offset: 0x002DD234
		public Vector3 Dir(Vector3 forward)
		{
			return this.transform.TransformDirection(forward);
		}

		// Token: 0x06008257 RID: 33367 RVA: 0x002DF044 File Offset: 0x002DD244
		public Vector3 IDir(Vector3 forward)
		{
			return this.transform.InverseTransformDirection(forward);
		}

		// Token: 0x04007BD4 RID: 31700
		private Vector3 dynamicUpReference = Vector3.up;
	}
}
