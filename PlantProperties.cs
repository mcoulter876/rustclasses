using System;
using UnityEngine;

// Token: 0x020008E0 RID: 2272
[CreateAssetMenu(menuName = "Rust/Plant Properties")]
public class PlantProperties : ScriptableObject
{
	// Token: 0x04003912 RID: 14610
	public Translate.Phrase Description;

	// Token: 0x04003913 RID: 14611
	public global::GrowableGeneProperties Genes;

	// Token: 0x04003914 RID: 14612
	[ArrayIndexIsEnum(enumType = typeof(global::PlantProperties.State))]
	public global::PlantProperties.Stage[] stages = new global::PlantProperties.Stage[8];

	// Token: 0x04003915 RID: 14613
	[Header("Metabolism")]
	public AnimationCurve timeOfDayHappiness = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(12f, 1f),
		new Keyframe(24f, 0f)
	});

	// Token: 0x04003916 RID: 14614
	public AnimationCurve temperatureHappiness = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(-10f, -1f),
		new Keyframe(1f, 0f),
		new Keyframe(30f, 1f),
		new Keyframe(50f, 0f),
		new Keyframe(80f, -1f)
	});

	// Token: 0x04003917 RID: 14615
	public AnimationCurve temperatureWaterRequirementMultiplier = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(-10f, 1f),
		new Keyframe(0f, 1f),
		new Keyframe(30f, 1f),
		new Keyframe(50f, 1f),
		new Keyframe(80f, 1f)
	});

	// Token: 0x04003918 RID: 14616
	public AnimationCurve fruitVisualScaleCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(0.75f, 1f),
		new Keyframe(1f, 0f)
	});

	// Token: 0x04003919 RID: 14617
	public int MaxSeasons = 1;

	// Token: 0x0400391A RID: 14618
	public float WaterIntake = 20f;

	// Token: 0x0400391B RID: 14619
	public float OptimalLightQuality = 1f;

	// Token: 0x0400391C RID: 14620
	public float OptimalWaterQuality = 1f;

	// Token: 0x0400391D RID: 14621
	public float OptimalGroundQuality = 1f;

	// Token: 0x0400391E RID: 14622
	public float OptimalTemperatureQuality = 1f;

	// Token: 0x0400391F RID: 14623
	[Header("Harvesting")]
	public global::BaseEntity.Menu.Option pickOption;

	// Token: 0x04003920 RID: 14624
	public global::BaseEntity.Menu.Option pickAllOption;

	// Token: 0x04003921 RID: 14625
	public global::BaseEntity.Menu.Option eatOption;

	// Token: 0x04003922 RID: 14626
	public global::ItemDefinition pickupItem;

	// Token: 0x04003923 RID: 14627
	public global::BaseEntity.Menu.Option cloneOption;

	// Token: 0x04003924 RID: 14628
	public global::BaseEntity.Menu.Option cloneAllOption;

	// Token: 0x04003925 RID: 14629
	public global::BaseEntity.Menu.Option removeDyingOption;

	// Token: 0x04003926 RID: 14630
	public global::BaseEntity.Menu.Option removeDyingAllOption;

	// Token: 0x04003927 RID: 14631
	public global::ItemDefinition removeDyingItem;

	// Token: 0x04003928 RID: 14632
	public global::GameObjectRef removeDyingEffect;

	// Token: 0x04003929 RID: 14633
	public int pickupMultiplier = 1;

	// Token: 0x0400392A RID: 14634
	public global::GameObjectRef pickEffect;

	// Token: 0x0400392B RID: 14635
	public int maxHarvests = 1;

	// Token: 0x0400392C RID: 14636
	public bool disappearAfterHarvest;

	// Token: 0x0400392D RID: 14637
	[Header("Seeds")]
	public global::GameObjectRef CrossBreedEffect;

	// Token: 0x0400392E RID: 14638
	public global::ItemDefinition SeedItem;

	// Token: 0x0400392F RID: 14639
	public global::ItemDefinition CloneItem;

	// Token: 0x04003930 RID: 14640
	public int BaseCloneCount = 1;

	// Token: 0x04003931 RID: 14641
	[Header("Market")]
	public int BaseMarketValue = 10;

	// Token: 0x020008E1 RID: 2273
	public enum State
	{
		// Token: 0x04003933 RID: 14643
		Seed,
		// Token: 0x04003934 RID: 14644
		Seedling,
		// Token: 0x04003935 RID: 14645
		Sapling,
		// Token: 0x04003936 RID: 14646
		Crossbreed,
		// Token: 0x04003937 RID: 14647
		Mature,
		// Token: 0x04003938 RID: 14648
		Fruiting,
		// Token: 0x04003939 RID: 14649
		Ripe,
		// Token: 0x0400393A RID: 14650
		Dying
	}

	// Token: 0x020008E2 RID: 2274
	[Serializable]
	public struct Stage
	{
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06004C5D RID: 19549 RVA: 0x001BCC60 File Offset: 0x001BAE60
		public float lifeLengthSeconds
		{
			get
			{
				return this.lifeLength * 60f;
			}
		}

		// Token: 0x0400393B RID: 14651
		public global::PlantProperties.State nextState;

		// Token: 0x0400393C RID: 14652
		public float lifeLength;

		// Token: 0x0400393D RID: 14653
		public float health;

		// Token: 0x0400393E RID: 14654
		public float resources;

		// Token: 0x0400393F RID: 14655
		public float yield;

		// Token: 0x04003940 RID: 14656
		public global::GameObjectRef skinObject;

		// Token: 0x04003941 RID: 14657
		public bool IgnoreConditions;
	}
}
