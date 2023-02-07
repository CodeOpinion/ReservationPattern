using NServiceBus;

namespace ReservationSaga;

public class SubscriptionPaid : IEvent
{
    public Guid CustomerId { get; set; }
}

public class ReconcileUnpaidOrders : ICommand
{
    public Guid CustomerId { get; set; }
}

public class AmountAuthorized : IEvent
{
    public List<Guid> Orders { get; set; } = new ();
}

public class SetOrdersAsPaid : ICommand
{
    public List<Guid> Orders { get; set; } = new ();
}

public class SubscriptionSagaState: ContainSagaData
{
    public Guid CustomerId { get; set; }
}

public class AuthorizeAmountTimeout : IEvent
{
    public List<Guid> Orders { get; set; } = new ();
}

public class OrderSetAsPaid : IEvent
{
    public List<Guid> Orders { get; set; } = new ();
}

public class CompleteAuthorization : ICommand
{
    public List<Guid> Orders { get; set; } = new ();
}

public class CancelAuthorization : ICommand
{
    public List<Guid> Orders { get; set; } = new ();
}

public class SubscriptionSaga : 
    Saga<SubscriptionSagaState>,
    IAmStartedByMessages<SubscriptionPaid>,
    IHandleMessages<AmountAuthorized>,
    IHandleTimeouts<AuthorizeAmountTimeout>,
    IHandleMessages<OrderSetAsPaid>
{
    protected override void ConfigureHowToFindSaga(SagaPropertyMapper<SubscriptionSagaState> mapper)
    {
        
    }

    public Task Handle(SubscriptionPaid message, IMessageHandlerContext context)
    {
        Data.CustomerId = message.CustomerId;
        
        return context.Send(new ReconcileUnpaidOrders { CustomerId = message.CustomerId });
    }

    public async Task Handle(AmountAuthorized message, IMessageHandlerContext context)
    {
        await context.Send(new SetOrdersAsPaid { Orders = message.Orders });
        await RequestTimeout<AuthorizeAmountTimeout>(context, TimeSpan.FromSeconds(10));
    }

    public Task Timeout(AuthorizeAmountTimeout state, IMessageHandlerContext context)
    {
        return context.Send(new CancelAuthorization { Orders = state.Orders });
    }

    public Task Handle(OrderSetAsPaid message, IMessageHandlerContext context)
    {
        return context.Send(new CompleteAuthorization { Orders = message.Orders });
    }
}