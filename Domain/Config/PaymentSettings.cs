namespace Domain.Config;

public class PaymentSettings
{
    public double SuccessRate { get; set; } = 0.9;             
    public int ProcessingDelaySeconds { get; set; } = 3;        // kolku trae plakjanje
    public string FailingTestCard { get; set; } = "4000000000000002";  // sekogash pagja
}