using Domain.Config;
using Domain.Dto;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Repository.Interface;
using Service.Interface;

namespace Service.Implementation;

public class PaymentService : IPaymentService
{
    private readonly IRepository<Payment> _paymentRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Listing> _listingRepository;
    private readonly IPaymentGateway _gateway;
    private readonly INotificationService _notificationService;
    private readonly PaymentSettings _settings;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IRepository<Payment> paymentRepository,
        IRepository<User> userRepository,
        IRepository<Listing> listingRepository,
        IPaymentGateway gateway,
        INotificationService notificationService,
        IOptions<PaymentSettings> settings,
        ILogger<PaymentService> logger)
    {
        _paymentRepository = paymentRepository;
        _userRepository = userRepository;
        _listingRepository = listingRepository;
        _gateway = gateway;
        _notificationService = notificationService;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<Payment> CreateAsync(Guid userId, CreatePaymentDto dto)
    {
        if (dto.Amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than 0");
        }

        if (dto.Amount > 1_000_000)
        {
            throw new ArgumentException("Amount is too large");
        }

        if (string.IsNullOrWhiteSpace(dto.Currency) || dto.Currency.Trim().Length != 3)
        {
            throw new ArgumentException("Currency must be a 3-letter code, for example EUR");
        }

        if (!Enum.IsDefined(dto.Type))
        {
            throw new ArgumentException("Invalid payment type");
        }

        if (dto.ReceiverId == userId)
        {
            throw new ArgumentException("You cannot pay yourself");
        }

        var receiverId = await _userRepository.Get(
            selector: x => (Guid?)x.Id,
            predicate: x => x.Id == dto.ReceiverId);

        if (receiverId == null)
        {
            throw new ArgumentException("Receiver does not exist");
        }

        if (dto.ListingId != null)
        {
            var listingId = await _listingRepository.Get(
                selector: x => (Guid?)x.Id,
                predicate: x => x.Id == dto.ListingId);

            if (listingId == null)
            {
                throw new ArgumentException("Listing does not exist");
            }
        }

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ReceiverId = dto.ReceiverId,
            ListingId = dto.ListingId,
            Amount = dto.Amount,
            Currency = dto.Currency.Trim().ToUpperInvariant(),
            Type = dto.Type,
            Status = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            // Brojot na karticka ne se cuva, samo dali e test kartickata sto pagja
            SimulateFailure = dto.CardNumber != null && dto.CardNumber == _settings.FailingTestCard
        };

        return await _paymentRepository.InsertAsync(payment);
    }

    public async Task<Payment> GetByIdNotNullAsync(Guid paymentId, Guid userId)
    {
        // Samo platec ili primac. Ist odgovor za "ne postoi" i "ne e tvoe"
        var payment = await _paymentRepository.Get(
            selector: x => x,
            predicate: x => x.Id == paymentId && (x.UserId == userId || x.ReceiverId == userId));

        if (payment == null)
        {
            throw new InvalidOperationException($"Payment with id {paymentId} not found");
        }

        return payment;
    }

    public async Task<PaginatedResult<Payment>> GetPagedForUserAsync(Guid userId, int pageNumber, int pageSize)
    {
        return await _paymentRepository.GetAllPagedAsync(
            selector: x => x,
            pageNumber: pageNumber,
            pageSize: pageSize,
            predicate: x => x.UserId == userId || x.ReceiverId == userId,
            orderBy: q => q.OrderByDescending(x => x.CreatedAt),
            asNoTracking: true);
    }

    public async Task ProcessPendingAsync()
    {
        // Obrabotuva samo plakjanja koi cekale najmalku ProcessingDelaySeconds
        var threshold = DateTime.UtcNow.AddSeconds(-_settings.ProcessingDelaySeconds);

        var pending = await _paymentRepository.GetAllAsync(
            selector: x => x,
            predicate: x => x.Status == PaymentStatus.Pending && x.CreatedAt <= threshold,
            orderBy: q => q.OrderBy(x => x.CreatedAt),
            take: 20);

        foreach (var payment in pending)
        {
            try
            {
                await ProcessOneAsync(payment);
            }
            catch (Exception ex)
            {
                // Eden pokvaren zapis ne smee da gi blokira ostanatite.
                _logger.LogError(ex, "Processing payment {PaymentId} failed", payment.Id);
            }
        }
    }

    private async Task ProcessOneAsync(Payment payment)
    {
        var result = await _gateway.ChargeAsync(new PaymentGatewayRequest(
            payment.Id,
            payment.Amount,
            payment.Currency,
            payment.SimulateFailure ? _settings.FailingTestCard : null));

        payment.ProviderTransactionId = result.TransactionId;
        payment.CompletedAt = DateTime.UtcNow;

        if (result.Success)
        {
            payment.Status = PaymentStatus.Completed;
            payment.FailureReason = null;
        }
        else
        {
            payment.Status = PaymentStatus.Failed;
            payment.FailureReason = result.FailureReason;
        }

        await _paymentRepository.UpdateAsync(payment);

        // Izvestuvanjata se sporedni: plakjanjeto e vekje zacuvano
        try
        {
            if (result.Success)
            {
                var text = $"{payment.Amount:0.##} {payment.Currency}";
                await _notificationService.CreateAsync(payment.UserId, NotificationType.PaymentConfirmation,
                    "Плаќањето е успешно", $"Вашето плаќање од {text} е завршено.", payment.Id, "Payment");
                await _notificationService.CreateAsync(payment.ReceiverId, NotificationType.PaymentConfirmation,
                    "Примивте плаќање", $"Примивте плаќање од {text}.", payment.Id, "Payment");
            }
            else
            {
                await _notificationService.CreateAsync(payment.UserId, NotificationType.PaymentConfirmation,
                    "Плаќањето не успеа", payment.FailureReason ?? "Плаќањето не успеа.", payment.Id, "Payment");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Notifying about payment {PaymentId} failed", payment.Id);
        }
    }
}