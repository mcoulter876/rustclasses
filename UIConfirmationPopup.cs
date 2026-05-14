using System;
using Rust.UI;
using UnityEngine;

// Token: 0x020011B0 RID: 4528
public class UIConfirmationPopup : MonoBehaviour
{
	// Token: 0x0400650D RID: 25869
	[SerializeField]
	private Transform buttonsParent;

	// Token: 0x0400650E RID: 25870
	[SerializeField]
	private RustText messageText;

	// Token: 0x0400650F RID: 25871
	[SerializeField]
	private RustButton buttonTemplate;

	// Token: 0x04006510 RID: 25872
	public RustButton[] buttons;
}
