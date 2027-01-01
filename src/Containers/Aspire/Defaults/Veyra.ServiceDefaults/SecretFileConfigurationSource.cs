namespace Veyra.ServiceDefaults;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.KeyPerFile;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a folder of secret files whose values are cleaned before the host reads them.
/// </summary>
public sealed class SecretFileConfigurationSource : KeyPerFileConfigurationSource, IConfigurationSource
{
	#region IConfigurationSource Implementation
	/// <inheritdoc />
	IConfigurationProvider IConfigurationSource.Build(IConfigurationBuilder builder) => new SecretFileConfigurationProvider(this);
	#endregion
}
