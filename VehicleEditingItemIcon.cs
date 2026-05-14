using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001155 RID: 4437
[RequireComponent(typeof(global::ItemIcon))]
public class VehicleEditingItemIcon : MonoBehaviour, global::IInventoryChanged
{
	// Token: 0x04006303 RID: 25347
	[SerializeField]
	private Image foregroundImage;

	// Token: 0x04006304 RID: 25348
	[SerializeField]
	private Image linkImage;
}
