namespace Sample;


// iOS only: also called while the app is closed
public class SampleHealthDelegate(ILogger<SampleHealthDelegate> logger) : IHealthDelegate
{
    public Task OnChanged(DataType dataType)
    {
        logger.LogInformation("Health data changed: {DataType}", dataType);
        return Task.CompletedTask;
    }
}
