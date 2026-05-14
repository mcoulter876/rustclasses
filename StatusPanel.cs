using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011E9 RID: 4585
public class StatusPanel : MonoBehaviour
{
	// Token: 0x06006D5F RID: 27999 RVA: 0x00271C18 File Offset: 0x0026FE18
	public void SetStatus(bool status)
	{
		this.onStatusText.gameObject.SetActive(status);
		this.offStatusText.gameObject.SetActive(!status);
		this.onStatusImage.gameObject.SetActive(status);
		this.offStatusImage.gameObject.SetActive(!status);
	}

	// Token: 0x04006648 RID: 26184
	[Header("On Status")]
	[SerializeField]
	private RustText onStatusText;

	// Token: 0x04006649 RID: 26185
	[SerializeField]
	private Image onStatusImage;

	// Token: 0x0400664A RID: 26186
	[SerializeField]
	[Header("Off Status")]
	private RustText offStatusText;

	// Token: 0x0400664B RID: 26187
	[SerializeField]
	private Image offStatusImage;
}
