namespace Monta.FinancialServices.Contracts.Constants;

public static class KafkaTopics
{
    public const string ChargingSessionsCompleted = "charging.sessions.completed";
    public const string FinanceBillingEvents = "finance.billing.events";
    public const string DeadLetter = "finance.dlq";
}
