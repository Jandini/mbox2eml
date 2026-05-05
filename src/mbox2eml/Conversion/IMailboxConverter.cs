internal interface IMailboxConverter
{
    Task<int> ConvertAsync(ConvertMailboxRequest request, CancellationToken cancellationToken = default);
}
