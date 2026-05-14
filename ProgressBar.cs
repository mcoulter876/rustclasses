using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x020011D8 RID: 4568
public class ProgressBar : UIBehaviour
{
	// Token: 0x17000875 RID: 2165
	// (get) Token: 0x06006D44 RID: 27972 RVA: 0x00271920 File Offset: 0x0026FB20
	public bool InstanceIsOpen
	{
		get
		{
			if (global::ProgressBar.Instance == this)
			{
				return this.isOpen;
			}
			return global::ProgressBar.Instance.InstanceIsOpen;
		}
	}

	// Token: 0x04006606 RID: 26118
	public static global::ProgressBar Instance;

	// Token: 0x04006607 RID: 26119
	private Action<global::BasePlayer> action;

	// Token: 0x04006608 RID: 26120
	public float timeFinished;

	// Token: 0x04006609 RID: 26121
	private float timeCounter;

	// Token: 0x0400660A RID: 26122
	public GameObject scaleTarget;

	// Token: 0x0400660B RID: 26123
	public Image progressField;

	// Token: 0x0400660C RID: 26124
	public Image iconField;

	// Token: 0x0400660D RID: 26125
	public Text leftField;

	// Token: 0x0400660E RID: 26126
	public Text rightField;

	// Token: 0x0400660F RID: 26127
	public global::SoundDefinition clipOpen;

	// Token: 0x04006610 RID: 26128
	public global::SoundDefinition clipCancel;

	// Token: 0x04006611 RID: 26129
	private bool isOpen;
}
