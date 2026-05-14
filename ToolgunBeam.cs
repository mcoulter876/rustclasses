using System;
using UnityEngine;

// Token: 0x020004A6 RID: 1190
public class ToolgunBeam : MonoBehaviour
{
	// Token: 0x060039B8 RID: 14776 RVA: 0x00166990 File Offset: 0x00164B90
	public void Update()
	{
		if (this.fadeColor.a <= 0f)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.electricalBeam.sharedMaterial.SetTextureOffset("_MainTex", new Vector2(Time.time * this.scrollSpeed, 0f));
		this.fadeColor.a = this.fadeColor.a - Time.deltaTime * this.fadeSpeed;
		this.electricalBeam.startColor = this.fadeColor;
		this.electricalBeam.endColor = this.fadeColor;
	}

	// Token: 0x040025E3 RID: 9699
	public LineRenderer electricalBeam;

	// Token: 0x040025E4 RID: 9700
	public float scrollSpeed = -8f;

	// Token: 0x040025E5 RID: 9701
	private Color fadeColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x040025E6 RID: 9702
	public float fadeSpeed = 4f;
}
