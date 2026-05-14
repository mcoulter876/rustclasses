using System;
using Rust.UI;
using TMPro;
using UnityEngine;

namespace Facepunch.UI
{
	// Token: 0x020015DE RID: 5598
	public class ESPPlayerInfo : MonoBehaviour
	{
		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06007C72 RID: 31858 RVA: 0x002BEDF4 File Offset: 0x002BCFF4
		// (set) Token: 0x06007C73 RID: 31859 RVA: 0x002BEDFC File Offset: 0x002BCFFC
		public global::BasePlayer Entity { get; set; }

		// Token: 0x04007765 RID: 30565
		public Vector3 WorldOffset;

		// Token: 0x04007766 RID: 30566
		public RustText Text;

		// Token: 0x04007767 RID: 30567
		public TextMeshProUGUI[] TextElements;

		// Token: 0x04007768 RID: 30568
		public RustIcon Loading;

		// Token: 0x04007769 RID: 30569
		public GameObject ClanElement;

		// Token: 0x0400776A RID: 30570
		public RustText ClanText;

		// Token: 0x0400776B RID: 30571
		public CanvasGroup group;

		// Token: 0x0400776C RID: 30572
		public global::QueryVis visCheck;
	}
}
