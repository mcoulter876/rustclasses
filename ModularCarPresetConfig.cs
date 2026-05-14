using System;
using Rust.Modular;
using UnityEngine;

// Token: 0x020009BA RID: 2490
[CreateAssetMenu(fileName = "Modular Car Preset", menuName = "Scriptable Object/Vehicles/Modular Car Preset")]
public class ModularCarPresetConfig : ScriptableObject
{
	// Token: 0x04003E82 RID: 16002
	public Rust.Modular.ItemModVehicleModule[] socketItemDefs;
}
