using System;
using UnityEngine;

namespace FIMSpace.FProceduralAnimation
{
	// Token: 0x020016DD RID: 5853
	[Serializable]
	public class MotionInfluenceProcessor
	{
		// Token: 0x0600862A RID: 34346 RVA: 0x002F5968 File Offset: 0x002F3B68
		public void TransitionBlend(float target, float duration, float delta)
		{
			this.MultiplyBlend = Mathf.SmoothDamp(this.MultiplyBlend, target, ref this._sd_mb, duration, 10000000f, delta);
		}

		// Token: 0x0600862B RID: 34347 RVA: 0x002F598C File Offset: 0x002F3B8C
		public void Reset()
		{
			this.previousPosition = this.root.position;
			this.localOffset = Vector3.zero;
			this.rootOffset = Vector3.zero;
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x0600862C RID: 34348 RVA: 0x002F59B8 File Offset: 0x002F3BB8
		// (set) Token: 0x0600862D RID: 34349 RVA: 0x002F59C0 File Offset: 0x002F3BC0
		public Vector3 OutputInfluenceOffset { get; private set; }

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x0600862E RID: 34350 RVA: 0x002F59CC File Offset: 0x002F3BCC
		// (set) Token: 0x0600862F RID: 34351 RVA: 0x002F59D4 File Offset: 0x002F3BD4
		public Vector3 previousPosition { get; private set; }

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06008630 RID: 34352 RVA: 0x002F59E0 File Offset: 0x002F3BE0
		// (set) Token: 0x06008631 RID: 34353 RVA: 0x002F59E8 File Offset: 0x002F3BE8
		public Vector3 rootOffset { get; private set; }

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06008632 RID: 34354 RVA: 0x002F59F4 File Offset: 0x002F3BF4
		// (set) Token: 0x06008633 RID: 34355 RVA: 0x002F59FC File Offset: 0x002F3BFC
		public Vector3 localOffset { get; private set; }

		// Token: 0x06008634 RID: 34356 RVA: 0x002F5A08 File Offset: 0x002F3C08
		public void Init(Transform root)
		{
			this.root = root;
			this.previousPosition = root.position;
			this.localOffset = Vector3.zero;
		}

		// Token: 0x06008635 RID: 34357 RVA: 0x002F5A28 File Offset: 0x002F3C28
		public void Update()
		{
			this.rootOffset = this.root.position - this.previousPosition;
			this.previousPosition = this.root.position;
			this.localOffset = this.root.InverseTransformVector(this.rootOffset);
			float num = this.MultiplyBlend * this.ExtraBoost;
			if (num != 1f)
			{
				this.localOffset *= num;
			}
			this.Motion_MotionInfluence();
		}

		// Token: 0x06008636 RID: 34358 RVA: 0x002F5AA8 File Offset: 0x002F3CA8
		public void OverrideOffset(Vector3 offset)
		{
			this.rootOffset = offset;
			this.localOffset = this.root.InverseTransformVector(this.rootOffset);
			this.Motion_MotionInfluence();
		}

		// Token: 0x06008637 RID: 34359 RVA: 0x002F5AD0 File Offset: 0x002F3CD0
		private void Motion_MotionInfluence()
		{
			if (!this.AdvancedInfluence)
			{
				if (this.AxisMotionInfluence != Vector3.one)
				{
					this.OutputInfluenceOffset = this.root.TransformVector(this.ScaleMotionInfluence(this.localOffset, this.AxisMotionInfluence));
					return;
				}
			}
			else
			{
				this.OutputInfluenceOffset = this.root.TransformVector(this.ScaleMotionInfluence(this.localOffset, this.AxisMotionInfluence, this.AxisMotionInfluenceBackwards));
			}
		}

		// Token: 0x06008638 RID: 34360 RVA: 0x002F5B44 File Offset: 0x002F3D44
		private Vector3 ScaleMotionInfluence(Vector3 toScale, Vector3 influenceMul)
		{
			return new Vector3(toScale.x * (1f - influenceMul.x), toScale.y * (1f - influenceMul.y), toScale.z * (1f - influenceMul.z));
		}

		// Token: 0x06008639 RID: 34361 RVA: 0x002F5B84 File Offset: 0x002F3D84
		private Vector3 ScaleMotionInfluence(Vector3 toScale, Vector3 influenceMulForw, Vector3 influenceMulBack)
		{
			if (toScale.x > 0f)
			{
				toScale.x *= 1f - influenceMulForw.x;
			}
			else
			{
				toScale.x *= 1f - influenceMulBack.x;
			}
			if (toScale.y > 0f)
			{
				toScale.y *= 1f - influenceMulForw.y;
			}
			else
			{
				toScale.y *= 1f - influenceMulBack.y;
			}
			if (toScale.z > 0f)
			{
				toScale.z *= 1f - influenceMulForw.z;
			}
			else
			{
				toScale.z *= 1f - influenceMulBack.z;
			}
			return toScale;
		}

		// Token: 0x0600863A RID: 34362 RVA: 0x002F5C4C File Offset: 0x002F3E4C
		public Vector3 CalculateInversedInfluence()
		{
			if (this.AdvancedInfluence)
			{
				return this.root.TransformVector(this.ScaleMotionInfluenceInverse(this.localOffset, this.AxisMotionInfluence, this.AxisMotionInfluenceBackwards));
			}
			if (this.AxisMotionInfluence != Vector3.one)
			{
				return this.root.TransformVector(this.ScaleMotionInfluenceInverse(this.localOffset, this.AxisMotionInfluence));
			}
			return this.rootOffset;
		}

		// Token: 0x0600863B RID: 34363 RVA: 0x002F5CBC File Offset: 0x002F3EBC
		private Vector3 ScaleMotionInfluenceInverse(Vector3 toScale, Vector3 influenceMul)
		{
			return new Vector3(toScale.x * influenceMul.x, toScale.y * influenceMul.y, toScale.z * influenceMul.z);
		}

		// Token: 0x0600863C RID: 34364 RVA: 0x002F5CEC File Offset: 0x002F3EEC
		private Vector3 ScaleMotionInfluenceInverse(Vector3 toScale, Vector3 influenceMulForw, Vector3 influenceMulBack)
		{
			if (toScale.x > 0f)
			{
				toScale.x *= influenceMulForw.x;
			}
			else
			{
				toScale.x *= influenceMulBack.x;
			}
			if (toScale.y > 0f)
			{
				toScale.y *= influenceMulForw.y;
			}
			else
			{
				toScale.y *= influenceMulBack.y;
			}
			if (toScale.z > 0f)
			{
				toScale.z *= influenceMulForw.z;
			}
			else
			{
				toScale.z *= influenceMulBack.z;
			}
			return toScale;
		}

		// Token: 0x04007F7E RID: 32638
		public bool AdvancedInfluence;

		// Token: 0x04007F7F RID: 32639
		public Vector3 AxisMotionInfluence = Vector3.one;

		// Token: 0x04007F80 RID: 32640
		public Vector3 AxisMotionInfluenceBackwards = Vector3.one;

		// Token: 0x04007F81 RID: 32641
		private float MultiplyBlend = 1f;

		// Token: 0x04007F82 RID: 32642
		[NonSerialized]
		public float ExtraBoost = 1f;

		// Token: 0x04007F83 RID: 32643
		private float _sd_mb;

		// Token: 0x04007F84 RID: 32644
		private Transform root;
	}
}
