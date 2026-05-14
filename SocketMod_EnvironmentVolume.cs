using System;

// Token: 0x020005EA RID: 1514
public class SocketMod_EnvironmentVolume : global::SocketMod
{
	// Token: 0x06003FB7 RID: 16311 RVA: 0x001815F0 File Offset: 0x0017F7F0
	public override bool DoCheck(global::Construction.Placement place)
	{
		global::EnvironmentType environmentType = global::EnvironmentManager.Get(place.position + place.rotation * this.worldPosition, 0.01f);
		if (this.environmentNone != (global::EnvironmentType)0 && (environmentType & this.environmentNone) != (global::EnvironmentType)0)
		{
			global::EnvironmentType blockedTypes = environmentType & this.environmentNone;
			global::Construction.lastPlacementError = this.GetErrorMessage(blockedTypes);
			return false;
		}
		return true;
	}

	// Token: 0x06003FB8 RID: 16312 RVA: 0x00181654 File Offset: 0x0017F854
	private string GetErrorMessage(global::EnvironmentType blockedTypes)
	{
		string str = "Can't be placed ";
		if (blockedTypes.HasFlag(global::EnvironmentType.TrainTunnels))
		{
			return str + "In Train Tunnels";
		}
		if (blockedTypes.HasFlag(global::EnvironmentType.Underground))
		{
			return str + "Underground";
		}
		if (blockedTypes.HasFlag(global::EnvironmentType.NoSunlight))
		{
			return str + "In The Dark";
		}
		if (blockedTypes.HasFlag(global::EnvironmentType.Submarine))
		{
			return str + "In A Submarine";
		}
		if (blockedTypes.HasFlag(global::EnvironmentType.Outdoor))
		{
			return str + "Outdoors";
		}
		if (blockedTypes.HasFlag(global::EnvironmentType.PlayerConstruction))
		{
			return str + "Near Player Construction";
		}
		if (blockedTypes.HasFlag(global::EnvironmentType.UnderwaterLab))
		{
			return str + "In Underwater Labs";
		}
		if (blockedTypes.HasFlag(global::EnvironmentType.Elevator))
		{
			return str + "Near Elevators";
		}
		if (blockedTypes.HasFlag(global::EnvironmentType.Building) || blockedTypes.HasFlag(global::EnvironmentType.BuildingDark) || blockedTypes.HasFlag(global::EnvironmentType.BuildingVeryDark))
		{
			return str + "In A Building";
		}
		return str + "(Unknown Environment)";
	}

	// Token: 0x04002C26 RID: 11302
	[InspectorFlags]
	public global::EnvironmentType environmentNone;
}
