using System.Threading.Tasks;

namespace Shiny.Health;


/// <summary>
/// Receives new health data written by any app, also while this app is closed.
/// Register it with AddHealthIntegration&lt;TDelegate&gt;(). iOS only, it is never called on Android.
/// </summary>
public interface IHealthDelegate
{
    /// <summary>
    /// Called when samples of the data type were added, and once at every app launch.
    /// A deletion in the background may only be reported with the next added sample or launch.
    /// One change can cause several calls, a blood pressure reading for example is two samples.
    /// Query <see cref="IHealthService"/> for the data itself. iOS gives a background launch only a few seconds,
    /// and the data may not be readable while the device is locked.
    /// </summary>
    /// <param name="dataType">The health data type that changed.</param>
    Task OnChanged(DataType dataType);
}


// The data types passed to AddHealthIntegration<TDelegate>
record HealthDelegateTypes(DataType[] DataTypes);
