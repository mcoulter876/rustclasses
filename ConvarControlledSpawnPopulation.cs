using System;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000B3F RID: 2879
[CreateAssetMenu(menuName = "Rust/Convar Controlled Spawn Population")]
public class ConvarControlledSpawnPopulation : global::DensitySpawnPopulation
{
	// Token: 0x170006C9 RID: 1737
	// (get) Token: 0x060056D0 RID: 22224 RVA: 0x001ED000 File Offset: 0x001EB200
	protected ConsoleSystem.Command Command
	{
		get
		{
			if (this._command == null)
			{
				this._command = ConsoleSystem.Index.Server.Find(this.PopulationConvar);
				Assert.IsNotNull<ConsoleSystem.Command>(this._command, string.Format("{0} has missing convar {1}", this, this.PopulationConvar));
			}
			return this._command;
		}
	}

	// Token: 0x170006CA RID: 1738
	// (get) Token: 0x060056D1 RID: 22225 RVA: 0x001ED040 File Offset: 0x001EB240
	public override float TargetDensity
	{
		get
		{
			return this.Command.AsFloat;
		}
	}

	// Token: 0x040044FC RID: 17660
	[Header("Convars")]
	public string PopulationConvar;

	// Token: 0x040044FD RID: 17661
	private ConsoleSystem.Command _command;
}
