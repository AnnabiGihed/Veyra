namespace Veyra.Shared.Components;

using Veyra.ViewModels.Guides;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The outlines of the body map. They describe the right half of a simplified body of 224 units high.
/// </summary>
internal static class BodyMapShapes
{
	#region Constants
	/// <summary>
	/// The outline of the trunk, the arm and the leg.
	/// </summary>
	public const string Outline =
		"M0 33L5 34C12 38 22 38 27 43C34 46 36 56 36 66L38 82C41 92 44 104 46 116L47 126C47 132 42 134 40 128L37 110C33 100 30 92 28 84L26 64"
		+ "C24 78 19 88 18 100C19 110 21 118 22 126C25 145 23 160 20 172C21 184 20 196 16 210L18 218L7 218L8 208C6 196 5 184 6 172C3 158 1 142 0 130Z";
	#endregion

	#region Static Instances
	/// <summary>
	/// The muscles. The heart is not one of them, because it lies behind the chest.
	/// </summary>
	public static readonly IReadOnlyList<BodyShape> All =
	[
		new(BodySide.Front, Muscle.Chest, "M1 47C8 44 18 45 23 50C24 58 20 64 13 65C7 66 2 64 1 62Z"),
		new(BodySide.Front, Muscle.FrontShoulders, "M19 43C25 42 29 45 30 53L25 57C24 51 22 47 19 45Z"),
		new(BodySide.Front, Muscle.SideShoulders, "M28 44C33 46 35 53 35 60L31 56C31 51 30 47 28 44Z"),
		new(BodySide.Front, Muscle.Biceps, "M26 59L33 60C36 68 36 76 34 82L29 82C27 74 26 66 26 59Z"),
		new(BodySide.Front, Muscle.Forearms, "M30 85L37 84C41 94 43 104 44 114L39 115C35 104 32 95 30 85Z"),
		new(BodySide.Front, Muscle.Abs, "M1 67L10 68C11 85 11 100 8 118L1 122Z"),
		new(BodySide.Front, Muscle.Obliques, "M12 68L21 64C20 80 16 92 17 104L18 112L10 116C13 100 13 84 12 68Z"),
		new(BodySide.Front, Muscle.HipFlexors, "M8 120L17 115L17 127L10 131Z"),
		new(BodySide.Front, Muscle.HipAbductors, "M18.5 114L21 116C22.5 128 23.5 136 22.5 146L19 130Z"),
		new(BodySide.Front, Muscle.Adductors, "M1 132L9 134C10 145 9 155 7 164C4 155 2 143 1 132Z"),
		new(BodySide.Front, Muscle.Quads, "M10 133L18 130C22 142 21 156 18 168L9 168C10 156 11 145 10 133Z"),
		new(BodySide.Back, Muscle.UpperBack, "M0 34L5 36C11 40 16 42 20 43L17 58L6 76L0 84Z"),
		new(BodySide.Back, Muscle.RearShoulders, "M21 43C26 43 29 46 30 54L27 60L19 54Z"),
		new(BodySide.Back, Muscle.SideShoulders, "M29 45C33 47 35 53 35 60L32 57C32 52 31 48 29 45Z"),
		new(BodySide.Back, Muscle.Triceps, "M27 62L34 60C36 68 37 76 35 82L29 83C28 75 27 68 27 62Z"),
		new(BodySide.Back, Muscle.Forearms, "M30 85L37 84C41 94 43 104 44 114L39 115C35 104 32 95 30 85Z"),
		new(BodySide.Back, Muscle.Lats, "M18 59L25 62C23 76 19 86 17 96L7 88L7 78Z"),
		new(BodySide.Back, Muscle.LowerBack, "M0 86L6 90L16 98L17 108L0 112Z"),
		new(BodySide.Back, Muscle.HipAbductors, "M19 111L21 116C22.5 124 23.5 130 23 136L20 128Z"),
		new(BodySide.Back, Muscle.Glutes, "M1 114L17 110C20 118 21 126 20 134C14 140 5 139 1 134Z"),
		new(BodySide.Back, Muscle.Hamstrings, "M3 142C9 144 16 143 21 139C22 150 21 160 18 170L8 170C5 160 4 150 3 142Z"),
		new(BodySide.Back, Muscle.Calves, "M7 175L19 175C20 186 18 196 15 203L9 203C6 194 6 184 7 175Z"),
	];
	#endregion
}
