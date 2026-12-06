namespace MalumMenu.Cheats
{
	internal static class PlatformRide
	{
		internal static bool OnMap => false;
		internal static bool IsLeft => false;
		internal static bool Locked => false;
		internal static void Refresh() { }
		internal static void Tick() { }
		internal static string Unlock() => "Disabled.";
		internal static string Move(bool left) => "Disabled.";
		internal static string Toggle() => "Disabled.";
	}
}

