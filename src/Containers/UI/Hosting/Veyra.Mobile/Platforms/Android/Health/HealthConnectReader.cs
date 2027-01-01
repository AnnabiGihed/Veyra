namespace Veyra.Mobile.Health;

using System.Runtime.Versioning;
using Android.Content;
using Android.Content.PM;
using Android.Health.Connect;
using Android.Health.Connect.DataTypes;
using Veyra.Mobile.Device;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Device;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads Health Connect through the service built into Android 14 and later; older phones report it as not
///               available.
/// </summary>
public sealed class HealthConnectReader : IHealthConnectReader
{
	#region Constants
	/// <summary>
	/// The records of one page.
	/// </summary>
	private const int PageSize = 500;

	/// <summary>
	/// The most pages read per record type, which bounds a very large source.
	/// </summary>
	private const int MaximumPages = 4;
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public Task<HealthConnectAvailability> GetAvailabilityAsync(CancellationToken cancellationToken) =>
		Task.FromResult(Availability());

	/// <inheritdoc />
	public async Task<bool> RequestAccessAsync(CancellationToken cancellationToken)
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(34) || Availability() == HealthConnectAvailability.NotAvailable)
		{
			return false;
		}

		var missing = Permissions().Where(permission => !IsGranted(permission)).ToArray();
		if (missing.Length > 0)
		{
			await ActivityRequests.RequestPermissionsAsync(missing, cancellationToken).ConfigureAwait(false);
		}

		return Permissions().Any(IsGranted);
	}

	/// <inheritdoc />
	public async Task<HealthBatch> ReadAsync(DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken cancellationToken)
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(34) || Manager() is not { } manager)
		{
			throw new HealthReadException("Health Connect is not available.");
		}

		var weights = new List<ImportedWeight>();
		var sleep = new List<ImportedSleep>();
		var activities = new List<ImportedActivity>();
		if (IsGranted(HealthPermissions.ReadWeight))
		{
			weights.AddRange(await ReadRecordsAsync<WeightRecord, ImportedWeight>(manager, fromUtc, toUtc, Weight, cancellationToken)
				.ConfigureAwait(false));
		}

		if (IsGranted(HealthPermissions.ReadSleep))
		{
			sleep.AddRange(await ReadRecordsAsync<SleepSessionRecord, ImportedSleep>(manager, fromUtc, toUtc, Night, cancellationToken)
				.ConfigureAwait(false));
		}

		if (IsGranted(HealthPermissions.ReadExercise))
		{
			activities.AddRange(await ReadRecordsAsync<ExerciseSessionRecord, ImportedActivity>(manager, fromUtc, toUtc, Activity, cancellationToken)
				.ConfigureAwait(false));
		}

		var steps = IsGranted(HealthPermissions.ReadSteps)
			? await ReadStepsAsync(manager, fromUtc, toUtc, cancellationToken).ConfigureAwait(false)
			: [];
		return HealthImportWindow.Batch(weights, sleep, activities, steps);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// The read permissions of the four record types.
	/// </summary>
	/// <returns>The permission names.</returns>
	[SupportedOSPlatform("android34.0")]
	private static string[] Permissions() =>
	[
		HealthPermissions.ReadWeight,
		HealthPermissions.ReadSleep,
		HealthPermissions.ReadExercise,
		HealthPermissions.ReadSteps,
	];

	/// <summary>
	/// Checks a permission.
	/// </summary>
	/// <param name="permission">The name.</param>
	/// <returns>Whether it was granted.</returns>
	private static bool IsGranted(string permission) =>
		Android.App.Application.Context.CheckSelfPermission(permission) == Permission.Granted;

	/// <summary>
	/// Gets the system service.
	/// </summary>
	/// <returns>The service, or null on a phone without it.</returns>
	[SupportedOSPlatform("android34.0")]
	private static HealthConnectManager? Manager() =>
		Android.App.Application.Context.GetSystemService(Context.HealthconnectService) as HealthConnectManager;

	/// <summary>
	/// Says whether Health Connect can be read, without prompting.
	/// </summary>
	/// <returns>Not available before Android 14 or without the service, ready when at least one of the four read permissions
	/// is granted, and otherwise that permission is needed.</returns>
	private static HealthConnectAvailability Availability()
	{
		if (!OperatingSystem.IsAndroidVersionAtLeast(34) || Manager() is null)
		{
			return HealthConnectAvailability.NotAvailable;
		}

		return Permissions().Any(IsGranted) ? HealthConnectAvailability.Ready : HealthConnectAvailability.PermissionNeeded;
	}

	/// <summary>
	/// Converts an instant of Android to UTC, to the millisecond.
	/// </summary>
	/// <param name="instant">The Java instant.</param>
	/// <returns>The instant in UTC; the start of 1970 when <paramref name="instant"/> is null.</returns>
	[SupportedOSPlatform("android34.0")]
	private static DateTimeOffset Utc(Java.Time.Instant? instant) =>
		DateTimeOffset.FromUnixTimeMilliseconds(instant?.ToEpochMilli() ?? 0);

	/// <summary>
	/// Converts an instant for Android, to the millisecond.
	/// </summary>
	/// <param name="instant">The .NET instant.</param>
	/// <returns>The same point in time as a Java instant.</returns>
	[SupportedOSPlatform("android34.0")]
	private static Java.Time.Instant Instant(DateTimeOffset instant) =>
		Java.Time.Instant.OfEpochMilli(instant.ToUnixTimeMilliseconds())!; // OfEpochMilli never returns null.

	/// <summary>
	/// Reads the period filter.
	/// </summary>
	/// <param name="fromUtc">The start.</param>
	/// <param name="toUtc">The end.</param>
	/// <returns>A filter for records from <paramref name="fromUtc"/> up to <paramref name="toUtc"/>.</returns>
	[SupportedOSPlatform("android34.0")]
	private static TimeInstantRangeFilter Period(DateTimeOffset fromUtc, DateTimeOffset toUtc)
	{
		using var builder = new TimeInstantRangeFilter.Builder();
		builder.SetStartTime(Instant(fromUtc));
		builder.SetEndTime(Instant(toUtc));
		return builder.Build();
	}

	/// <summary>
	/// Converts a weight, dated by the zone in which it was measured.
	/// </summary>
	/// <param name="record">The record.</param>
	/// <returns>The import.</returns>
	[SupportedOSPlatform("android34.0")]
	private static ImportedWeight Weight(WeightRecord record)
	{
		var local = Utc(record.Time).ToOffset(TimeSpan.FromSeconds(record.ZoneOffset.TotalSeconds));
		return new ImportedWeight(
			DateOnly.FromDateTime(local.DateTime),
			HealthImportWindow.Kilograms(record.Weight.InGrams),
			record.Metadata.Id);
	}

	/// <summary>
	/// Converts a night.
	/// </summary>
	/// <param name="record">The record.</param>
	/// <returns>The import.</returns>
	[SupportedOSPlatform("android34.0")]
	private static ImportedSleep Night(SleepSessionRecord record) =>
		new(Utc(record.StartTime), Utc(record.EndTime), record.Metadata.Id, null);

	/// <summary>
	/// Converts an exercise session.
	/// </summary>
	/// <param name="record">The record.</param>
	/// <returns>The import.</returns>
	[SupportedOSPlatform("android34.0")]
	private static ImportedActivity Activity(ExerciseSessionRecord record)
	{
		var start = Utc(record.StartTime);
		var minutes = (int)Math.Round((Utc(record.EndTime) - start).TotalMinutes);
		return new ImportedActivity(Kind(record.ExerciseType), minutes, start, record.Metadata.Id);
	}

	/// <summary>
	/// Groups Android's exercise types into the app's kinds.
	/// </summary>
	/// <param name="type">The Android type.</param>
	/// <returns>The kind.</returns>
	[SupportedOSPlatform("android34.0")]
	private static ActivityKind Kind(ExerciseSessionTypeEnum type)
	{
		if (type == ExerciseSessionTypeEnum.Walking || type == ExerciseSessionTypeEnum.Hiking)
		{
			return ActivityKind.Walk;
		}

		if (type == ExerciseSessionTypeEnum.Running || type == ExerciseSessionTypeEnum.RunningTreadmill)
		{
			return ActivityKind.Run;
		}

		if (type == ExerciseSessionTypeEnum.Biking || type == ExerciseSessionTypeEnum.BikingStationary)
		{
			return ActivityKind.Cycle;
		}

		if (type == ExerciseSessionTypeEnum.StrengthTraining || type == ExerciseSessionTypeEnum.Weightlifting
			|| type == ExerciseSessionTypeEnum.Calisthenics)
		{
			return ActivityKind.Strength;
		}

		if (type == ExerciseSessionTypeEnum.SwimmingPool || type == ExerciseSessionTypeEnum.SwimmingOpenWater)
		{
			return ActivityKind.Swim;
		}

		if (type == ExerciseSessionTypeEnum.Yoga)
		{
			return ActivityKind.Yoga;
		}

		return IsTeamSport(type) ? ActivityKind.TeamSport : ActivityKind.Other;
	}

	/// <summary>
	/// Recognizes the team sports.
	/// </summary>
	/// <param name="type">The Android type.</param>
	/// <returns>Whether it is played in a team.</returns>
	[SupportedOSPlatform("android34.0")]
	private static bool IsTeamSport(ExerciseSessionTypeEnum type) => new[]
	{
		ExerciseSessionTypeEnum.Baseball,
		ExerciseSessionTypeEnum.Basketball,
		ExerciseSessionTypeEnum.Cricket,
		ExerciseSessionTypeEnum.FootballAmerican,
		ExerciseSessionTypeEnum.FootballAustralian,
		ExerciseSessionTypeEnum.Handball,
		ExerciseSessionTypeEnum.IceHockey,
		ExerciseSessionTypeEnum.RollerHockey,
		ExerciseSessionTypeEnum.Rugby,
		ExerciseSessionTypeEnum.Soccer,
		ExerciseSessionTypeEnum.Softball,
		ExerciseSessionTypeEnum.Volleyball,
		ExerciseSessionTypeEnum.WaterPolo,
	}.Contains(type);

	/// <summary>
	/// Reads the records of one type page by page.
	/// </summary>
	/// <typeparam name="TRecord">The record type.</typeparam>
	/// <typeparam name="TImport">What a record becomes.</typeparam>
	/// <param name="manager">The service.</param>
	/// <param name="fromUtc">The start.</param>
	/// <param name="toUtc">The end.</param>
	/// <param name="convert">Converts a record.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The converted records of at most <see cref="MaximumPages"/> pages; later pages are left out.</returns>
	/// <exception cref="HealthReadException">A page was refused or gave no records, which ends the whole read.</exception>
	[SupportedOSPlatform("android34.0")]
	private static async Task<List<TImport>> ReadRecordsAsync<TRecord, TImport>(
		HealthConnectManager manager,
		DateTimeOffset fromUtc,
		DateTimeOffset toUtc,
		Func<TRecord, TImport> convert,
		CancellationToken cancellationToken)
		where TRecord : Record
	{
		const long NoMorePages = -1;
		var token = NoMorePages;
		var imports = new List<TImport>();
		for (var page = 0; page < MaximumPages; page++)
		{
			using var builder = new ReadRecordsRequestUsingFilters.Builder(Java.Lang.Class.FromType(typeof(TRecord)));
			builder.SetTimeRangeFilter(Period(fromUtc, toUtc));
			builder.SetPageSize(PageSize);
			if (token != NoMorePages)
			{
				builder.SetPageToken(token);
			}

			// Never disposed: Health Connect still answers after a cancelled wait, and an answer to a disposed object ends the app.
			var receiver = new OutcomeReceiver();
			manager.ReadRecords(builder.Build(), Executor(), receiver);
			if (await receiver.Answer.WaitAsync(cancellationToken).ConfigureAwait(false) is not ReadRecordsResponse response)
			{
				throw new HealthReadException("Health Connect gave no records answer.");
			}

			imports.AddRange(response.Records.OfType<TRecord>().Select(convert));

			token = response.NextPageToken;
			if (token == NoMorePages)
			{
				break;
			}
		}

		return imports;
	}

	/// <summary>
	/// Adds up each complete day with Android's aggregation, which does not count two sources twice.
	/// </summary>
	/// <param name="manager">The service.</param>
	/// <param name="fromUtc">The start.</param>
	/// <param name="toUtc">The end.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The days that have steps.</returns>
	[SupportedOSPlatform("android34.0")]
	private static async Task<IReadOnlyList<ImportedSteps>> ReadStepsAsync(
		HealthConnectManager manager,
		DateTimeOffset fromUtc,
		DateTimeOffset toUtc,
		CancellationToken cancellationToken)
	{
		var steps = new List<ImportedSteps>();
		foreach (var (date, start, end) in HealthImportWindow.CompleteDays(fromUtc, toUtc, TimeZoneInfo.Local))
		{
			using var builder = new AggregateRecordsRequest.Builder(Period(start, end));
			builder.AddAggregationType(StepsRecord.StepsCountTotal);

			// Not disposed, as in the read of records.
			var receiver = new OutcomeReceiver();
			manager.Aggregate(builder.Build(), Executor(), receiver);
			if (await receiver.Answer.WaitAsync(cancellationToken).ConfigureAwait(false) is not AggregateRecordsResponse response)
			{
				throw new HealthReadException("Health Connect gave no step total answer.");
			}

			if (response.Get(StepsRecord.StepsCountTotal) is Java.Lang.Long total
				&& total.LongValue() > 0)
			{
				steps.Add(new ImportedSteps(date, (int)Math.Min(total.LongValue(), int.MaxValue), string.Create(System.Globalization.CultureInfo.InvariantCulture, $"steps:{date:yyyy-MM-dd}")));
			}
		}

		return steps;
	}

	/// <summary>
	/// The thread Health Connect answers on.
	/// </summary>
	/// <returns>The main executor.</returns>
	[SupportedOSPlatform("android28.0")]
	private static Java.Util.Concurrent.IExecutor Executor() => Android.App.Application.Context.MainExecutor!; // Present from Android 9.
	#endregion
}
