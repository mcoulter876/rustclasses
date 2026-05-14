using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200116F RID: 4463
public class LookatHealth : MonoBehaviour
{
	// Token: 0x040063A8 RID: 25512
	public static bool Enabled = true;

	// Token: 0x040063A9 RID: 25513
	public GameObject container;

	// Token: 0x040063AA RID: 25514
	public RustText textHealth;

	// Token: 0x040063AB RID: 25515
	public RustText textStability;

	// Token: 0x040063AC RID: 25516
	public Image healthBar;

	// Token: 0x040063AD RID: 25517
	public Image healthBarBG;

	// Token: 0x040063AE RID: 25518
	public Color barBGColorNormal;

	// Token: 0x040063AF RID: 25519
	public Color barBGColorUnstable;

	// Token: 0x02001170 RID: 4464
	public interface IHealthBarName
	{
	}
}
