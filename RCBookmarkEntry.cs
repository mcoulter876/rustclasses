using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000346 RID: 838
public class RCBookmarkEntry : MonoBehaviour
{
	// Token: 0x170003B0 RID: 944
	// (get) Token: 0x060033F9 RID: 13305 RVA: 0x0014E1EC File Offset: 0x0014C3EC
	// (set) Token: 0x060033FA RID: 13306 RVA: 0x0014E1F4 File Offset: 0x0014C3F4
	public string identifier { get; private set; }

	// Token: 0x170003B1 RID: 945
	// (get) Token: 0x060033FB RID: 13307 RVA: 0x0014E200 File Offset: 0x0014C400
	// (set) Token: 0x060033FC RID: 13308 RVA: 0x0014E208 File Offset: 0x0014C408
	public bool isSelected { get; private set; }

	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x060033FD RID: 13309 RVA: 0x0014E214 File Offset: 0x0014C414
	// (set) Token: 0x060033FE RID: 13310 RVA: 0x0014E21C File Offset: 0x0014C41C
	public bool isControlling { get; private set; }

	// Token: 0x04001EE1 RID: 7905
	private global::ComputerMenu owner;

	// Token: 0x04001EE2 RID: 7906
	public RectTransform connectButton;

	// Token: 0x04001EE3 RID: 7907
	public RectTransform disconnectButton;

	// Token: 0x04001EE4 RID: 7908
	public RawImage onlineIndicator;

	// Token: 0x04001EE5 RID: 7909
	public RawImage offlineIndicator;

	// Token: 0x04001EE6 RID: 7910
	public GameObject selectedindicator;

	// Token: 0x04001EE7 RID: 7911
	public Image backgroundImage;

	// Token: 0x04001EE8 RID: 7912
	public Color selectedColor;

	// Token: 0x04001EE9 RID: 7913
	public Color activeColor;

	// Token: 0x04001EEA RID: 7914
	public Color inactiveColor;

	// Token: 0x04001EEB RID: 7915
	public Text nameLabel;

	// Token: 0x04001EEE RID: 7918
	public EventTrigger eventTrigger;
}
