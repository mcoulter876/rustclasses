using System;
using UnityEngine;

// Token: 0x02000368 RID: 872
public class PlayerDetectionTrigger : global::TriggerBase
{
	// Token: 0x170003BD RID: 957
	// (get) Token: 0x060034CB RID: 13515 RVA: 0x00151130 File Offset: 0x0014F330
	private global::IDetector myDetector
	{
		get
		{
			if (this._detector == null && this.detector != null)
			{
				this._detector = this.detector.GetComponent<global::IDetector>();
			}
			return this._detector;
		}
	}

	// Token: 0x060034CC RID: 13516 RVA: 0x00151160 File Offset: 0x0014F360
	public override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		if (baseEntity.isClient)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x060034CD RID: 13517 RVA: 0x001511A4 File Offset: 0x0014F3A4
	public override void OnObjects()
	{
		base.OnObjects();
		if (this.myDetector != null)
		{
			this.myDetector.OnObjects();
		}
	}

	// Token: 0x060034CE RID: 13518 RVA: 0x001511C0 File Offset: 0x0014F3C0
	internal override void OnObjectAdded(GameObject obj, Collider col)
	{
		base.OnObjectAdded(obj, col);
		if (this.myDetector != null)
		{
			this.myDetector.OnObjectAdded(obj, col);
		}
	}

	// Token: 0x060034CF RID: 13519 RVA: 0x001511E0 File Offset: 0x0014F3E0
	public override void OnEmpty()
	{
		base.OnEmpty();
		if (this.myDetector != null)
		{
			this.myDetector.OnEmpty();
		}
	}

	// Token: 0x04001F78 RID: 8056
	public GameObject detector;

	// Token: 0x04001F79 RID: 8057
	public global::IDetector _detector;
}
