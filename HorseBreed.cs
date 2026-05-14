using System;
using UnityEngine;

// Token: 0x0200098F RID: 2447
[CreateAssetMenu(menuName = "Scriptable Object/Horse Breed", fileName = "newbreed.asset")]
public class HorseBreed : ScriptableObject
{
	// Token: 0x04003D8F RID: 15759
	public Translate.Phrase breedName;

	// Token: 0x04003D90 RID: 15760
	public Translate.Phrase breedDesc;

	// Token: 0x04003D91 RID: 15761
	public Sprite trophyHeadSprite;

	// Token: 0x04003D92 RID: 15762
	public Material[] materialOverrides;

	// Token: 0x04003D93 RID: 15763
	public float maxHealth = 1f;

	// Token: 0x04003D94 RID: 15764
	public float maxSpeed = 1f;

	// Token: 0x04003D95 RID: 15765
	public float staminaDrain = 1f;

	// Token: 0x04003D96 RID: 15766
	public float maxStamina = 1f;
}
