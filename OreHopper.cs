using System;
using UnityEngine;

// Token: 0x0200005F RID: 95
public class OreHopper : global::PercentFullStorageContainer
{
	// Token: 0x060001CD RID: 461 RVA: 0x0000B1DC File Offset: 0x000093DC
	protected override void OnPercentFullChanged(float newPercentFull)
	{
		this.VisualLerpToOreLevel();
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000B1E4 File Offset: 0x000093E4
	private void SetVisualOreLevel(float percentFull)
	{
		this._oreScale.y = Mathf.Clamp01(percentFull);
		this.oreOutputMesh.localScale = this._oreScale;
		this.oreOutputMesh.gameObject.SetActive(percentFull > 0f);
		this.visualPercentFull = percentFull;
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000B234 File Offset: 0x00009434
	public void VisualLerpToOreLevel()
	{
		if (base.GetPercentFull() == this.visualPercentFull)
		{
			return;
		}
		base.InvokeRepeating(new Action(this.OreVisualLerpUpdate), 0f, 0f);
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0000B264 File Offset: 0x00009464
	private void OreVisualLerpUpdate()
	{
		float percentFull = base.GetPercentFull();
		if (Mathf.Abs(this.visualPercentFull - percentFull) < 0.005f)
		{
			this.SetVisualOreLevel(percentFull);
			base.CancelInvoke(new Action(this.OreVisualLerpUpdate));
			return;
		}
		float visualOreLevel = Mathf.Lerp(this.visualPercentFull, percentFull, Time.deltaTime * 1.5f);
		this.SetVisualOreLevel(visualOreLevel);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000B2C8 File Offset: 0x000094C8
	public override void ServerInit()
	{
		base.ServerInit();
		this.SetVisualOreLevel(base.GetPercentFull());
	}

	// Token: 0x040001E3 RID: 483
	[SerializeField]
	private Transform oreOutputMesh;

	// Token: 0x040001E4 RID: 484
	private float visualPercentFull;

	// Token: 0x040001E5 RID: 485
	private Vector3 _oreScale = new Vector3(1f, 0f, 1f);
}
