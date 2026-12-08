using System;
using System.Collections.Generic;
using PepperDash.Core;
using PepperDash.Essentials.Core;
using PepperDash.Essentials.Core.Config;
using Serilog.Events;

namespace PepperDash.Essentials.Plugins
{
	/// <summary>
	/// Plugin device factory
	/// </summary>
	/// <remarks>
	/// Rename the class to match the device plugin being developed
	/// </remarks>
	/// <example>
	/// "EssentialsPluginFactoryTemplate" renamed to "SamsungMdcFactory"
	/// </example>
	public class PureLinkFactory : EssentialsPluginDeviceFactory<PureLinkDevice>
	{
		/// <summary>
		/// Plugin device factory constructor
		/// </summary>
		/// <remarks>
		/// Update the MinimumEssentialsFrameworkVersion and TypeNames as needed when creating a plugin
		/// </remarks>
		/// <example>
		/// Set the minimum Essentials Framework Version
		/// <code>
		///  MinimumEssentialsFrameworkVersion = "1.5.5";
		/// </code>
		/// In the constructor we initialize the list with the typenames that will build an instance of this device
		/// <code>
		/// TypeNames = new List<string>() { "SamsungMdc", "SamsungMdcDisplay" };
		/// </code>
		/// </example>
		public PureLinkFactory()
		{
			// Set the minimum Essentials Framework Version (numeric core of the PepperDashEssentials package pin)
			MinimumEssentialsFrameworkVersion = "2.43.2";

			// In the constructor we initialize the list with the typenames that will build an instance of this device
			// TODO [X] Update the TypeNames for the plugin being developed. Note TypeName is not case sensitive.           
			TypeNames = new List<string>() { "PureLink", "MediaAxis" };
		}

		/// <summary>
		/// Builds and returns an instance of EssentialsPluginDeviceTemplate
		/// </summary>
		/// <param name="dc">device configuration</param>
		/// <returns>plugin device or null</returns>
		/// <remarks>		
		/// The example provided below takes the device key, name, properties config and the comms device created.
		/// Modify the EssetnialsPlugingDeviceTemplate constructor as needed to meet the requirements of the plugin device.
		/// </remarks>
		/// <seealso cref="PepperDash.Core.eControlMethod"/>
		public override EssentialsDevice BuildDevice(DeviceConfig dc)
		{
			try
			{
				Debug.LogMessage(LogEventLevel.Debug, "[{Key}] Factory attempting to create new device from type: {Type}", dc.Key, dc.Type);

				// get the plugin device properties configuration object & check for null 
				var propertiesConfig = dc.Properties.ToObject<PureLinkPropertiesConfig>();
				if (propertiesConfig == null)
				{
					Debug.LogMessage(LogEventLevel.Error, "[{Key}] Factory: failed to read properties config for {Name}", dc.Key, dc.Name);
					return null;
				}

				// build the plugin device comms & check for null
				var comms = CommFactory.CreateCommForDevice(dc);
				if (comms != null) return new PureLinkDevice(dc.Key, dc.Name, propertiesConfig, comms);
				Debug.LogMessage(LogEventLevel.Error, "[{Key}] Factory: failed to create comm for {Name}", dc.Key, dc.Name);
				return null;
			}
			catch (Exception ex)
			{
				Debug.LogError(ex, "[{Key}] Factory BuildDevice exception: {Message}", dc.Key, ex.Message);
				return null;
			}
		}
	}
}