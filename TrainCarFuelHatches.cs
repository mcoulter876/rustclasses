using System;
using UnityEngine;

// Token: 0x020009E6 RID: 2534
public class TrainCarFuelHatches : MonoBehaviour
{
	// Token: 0x06005161 RID: 20833 RVA: 0x001D46F0 File Offset: 0x001D28F0
	public void LinedUpStateChanged(bool linedUp)
	{
		this.openingQueued = linedUp;
		if (!this.isMoving)
		{
			this.opening = linedUp;
			bool flag = this.opening;
			this.isMoving = true;
			InvokeHandler.InvokeRepeating(this, new Action(this.MoveTick), 0f, 0f);
		}
	}

	// Token: 0x06005162 RID: 20834 RVA: 0x001D4740 File Offset: 0x001D2940
	private void MoveTick()
	{
		if (this.opening)
		{
			this._hatchLerp += Time.deltaTime * this.animSpeed;
			if (this._hatchLerp >= 1f)
			{
				this.EndMove();
				return;
			}
			this.SetAngleOnAll(this._hatchLerp, false);
			return;
		}
		else
		{
			this._hatchLerp += Time.deltaTime * this.animSpeed;
			if (this._hatchLerp >= 1f)
			{
				this.EndMove();
				return;
			}
			this.SetAngleOnAll(this._hatchLerp, true);
			return;
		}
	}

	// Token: 0x06005163 RID: 20835 RVA: 0x001D47CC File Offset: 0x001D29CC
	private void EndMove()
	{
		this._hatchLerp = 0f;
		if (this.openingQueued == this.opening)
		{
			InvokeHandler.CancelInvoke(this, new Action(this.MoveTick));
			this.isMoving = false;
			return;
		}
		this.opening = this.openingQueued;
	}

	// Token: 0x06005164 RID: 20836 RVA: 0x001D4818 File Offset: 0x001D2A18
	private void SetAngleOnAll(float lerpT, bool closing)
	{
		float angle;
		float angle2;
		float angle3;
		if (closing)
		{
			angle = LeanTween.easeOutBounce(-145f, 0f, Mathf.Clamp01(this._hatchLerp * 1.15f));
			angle2 = LeanTween.easeOutBounce(-145f, 0f, this._hatchLerp);
			angle3 = LeanTween.easeOutBounce(-145f, 0f, Mathf.Clamp01(this._hatchLerp * 1.25f));
		}
		else
		{
			angle = LeanTween.easeOutBounce(0f, -145f, Mathf.Clamp01(this._hatchLerp * 1.15f));
			angle2 = LeanTween.easeOutBounce(0f, -145f, this._hatchLerp);
			angle3 = LeanTween.easeOutBounce(0f, -145f, Mathf.Clamp01(this._hatchLerp * 1.25f));
		}
		this.SetAngle(this.hatch1Col, angle);
		this.SetAngle(this.hatch2Col, angle2);
		this.SetAngle(this.hatch3Col, angle3);
	}

	// Token: 0x06005165 RID: 20837 RVA: 0x001D4904 File Offset: 0x001D2B04
	private void SetAngle(Transform transform, float angle)
	{
		this._angles.x = angle;
		transform.localEulerAngles = this._angles;
	}

	// Token: 0x04003F81 RID: 16257
	[SerializeField]
	private global::TrainCar owner;

	// Token: 0x04003F82 RID: 16258
	[SerializeField]
	private float animSpeed = 1f;

	// Token: 0x04003F83 RID: 16259
	[SerializeField]
	private Transform hatch1Col;

	// Token: 0x04003F84 RID: 16260
	[SerializeField]
	private Transform hatch1Vis;

	// Token: 0x04003F85 RID: 16261
	[SerializeField]
	private Transform hatch2Col;

	// Token: 0x04003F86 RID: 16262
	[SerializeField]
	private Transform hatch2Vis;

	// Token: 0x04003F87 RID: 16263
	[SerializeField]
	private Transform hatch3Col;

	// Token: 0x04003F88 RID: 16264
	[SerializeField]
	private Transform hatch3Vis;

	// Token: 0x04003F89 RID: 16265
	private const float closedXAngle = 0f;

	// Token: 0x04003F8A RID: 16266
	private const float openXAngle = -145f;

	// Token: 0x04003F8B RID: 16267
	[SerializeField]
	private global::SoundDefinition hatchOpenSoundDef;

	// Token: 0x04003F8C RID: 16268
	[SerializeField]
	private global::SoundDefinition hatchCloseSoundDef;

	// Token: 0x04003F8D RID: 16269
	private Vector3 _angles = Vector3.zero;

	// Token: 0x04003F8E RID: 16270
	private float _hatchLerp;

	// Token: 0x04003F8F RID: 16271
	private bool opening;

	// Token: 0x04003F90 RID: 16272
	private bool openingQueued;

	// Token: 0x04003F91 RID: 16273
	private bool isMoving;
}
