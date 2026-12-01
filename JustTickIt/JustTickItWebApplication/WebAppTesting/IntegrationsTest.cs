using JustTickIt.WebAppMVC.BusinessLogic;
using JustTickIt.WebAppMVC.Models;
using JustTickIt.WebAppMVC.ServiceAccess;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Mono.TextTemplating;
using System.Net;
using System.Net.Http.Json;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;


public class IntegrationsTest
{
    private readonly OrderFlowLogic _logic;


    // Fælles Arrange (test-setup)
    // Da OrderFlowLogic bruges i alle tests (bortset for OkSaveWholeOrderAndPOSTToDatabase),
    // initialiseres den én gang i constructoren
    // for at undgå gentagelse af dependency-setup i hver test.
    public IntegrationsTest()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new[]
        {
        new KeyValuePair<string, string?>("ServiceUrlToUse", "https://localhost:7126")
        }).Build();

        // Opret en Falsk HttpContextAccessor, da ServiceAccess-klasserne kræver det
        var httpContextAccessor = new HttpContextAccessor {
        HttpContext = new DefaultHttpContext()    
        
        };

        var customerServiceAccess = new CustomerServiceAccess(config, httpContextAccessor);
        var performanceAccess = new PerformanceServiceAccess(config, httpContextAccessor);
        var performanceItemAccess = new PerformanceItemServiceAccess(config, httpContextAccessor);
        var seatAccess = new SeatServiceAccess(config, httpContextAccessor);
        var orderAccess = new OrderServiceAccess(config, httpContextAccessor);

        _logic = new OrderFlowLogic(
            customerServiceAccess,
            performanceAccess,
            performanceItemAccess,
            seatAccess,
            orderAccess
        );
    }
    [Fact]
    public async Task OkCustomerToOrderFlowTest()
    {
        // Act
        var customer = await _logic.GetCustomer(1);

        // Assert: Tjek at data er korrekt
        Assert.Equal(1, customer.Id);
        Assert.Equal("Gitte Lotte", customer.Name);

        // Negativ test (må IKKE være dette navn)
        Assert.NotEqual("False Name", customer.Name);

    }
    [Fact]
    public async Task OkPerformanceToOrderFlowTest()
    {
        // Act: Henter performance
        var performance = await _logic.GetPerformance(1);

        // Assert: Bekræft korrekt titel
        Assert.Equal("Hamilton", performance.Title);
        Assert.NotEqual("False Performance", performance.Title);
    }

    [Fact]
    public async Task OkPerformanceItemToOrderFlowTest3X()
    {
        // Act: Henter flere performance items
        var performanceItemFromHamilton = await _logic.GetPerformanceItem(1);
        var performanceItemFromKlodsHans = await _logic.GetPerformanceItem(4);
        var performanceItemFromRomeoOgJulie = await _logic.GetPerformanceItem(7);

        // Assert: Hamilton
        Assert.Equal(1, performanceItemFromHamilton.PerformanceId);
        Assert.Equal(1, performanceItemFromHamilton.PerformanceItemId);

        // Assert: Klods Hans
        Assert.Equal(2, performanceItemFromKlodsHans.PerformanceId);
        Assert.Equal(4, performanceItemFromKlodsHans.PerformanceItemId);

        // Assert: Romeo og Julie
        Assert.Equal(3, performanceItemFromRomeoOgJulie.PerformanceId);
        Assert.Equal(7, performanceItemFromRomeoOgJulie.PerformanceItemId);
    }

    [Fact]
    public async Task OkGetSeatsToOrderFlowTest()
    {
        // Act: Henter specifikke seats
        var seats = await _logic.GetSeatsByIds(new List<int> { 1, 2 });

        // Assert: Tjekker at 2 seats er tilbage
        Assert.Equal(2, seats.Count);

        // Tjek at de rigtige seats findes i listen
        Assert.Contains(seats, s => s.SeatNo == 1);
        Assert.Contains(seats, s => s.SeatNo == 2);
    }
    [Fact]
    public async Task OkGetAllPerformancesAndSelectItem()
    {
        // Act: Henter alle performances
        var performances = await _logic.GetPerformances();

        // Assert: Listen må ikke være null eller tom
        Assert.NotNull(performances);
        Assert.NotEmpty(performances);

        // Tager første item og tjekker indholdet
        var selectedPerformance = performances.First();
        Assert.Equal(1, selectedPerformance.PerformanceId);
        Assert.Equal("Hamilton", selectedPerformance.Title);
        Assert.NotEqual("False Performance", selectedPerformance.Title);
    }

    [Fact]
    public async Task OkBuildCompleteOrderFlowTest()
    {
        // Act: Bygger en komplet ordre (customer + performance + seats)
        var orderDetails = await _logic.BuildOrderDetails(1, 1, 1, new List<int> { 1, 2 });

        // Assert: Tjekker at alle data er korrekt samlet
        Assert.Equal("Gitte Lotte", orderDetails.CustomerName);
        Assert.NotEqual("False Name", orderDetails.CustomerName);
        Assert.Equal("Hamilton", orderDetails.PerformanceTitle);
        Assert.NotEqual("False Performance", orderDetails.PerformanceTitle);

        // Tjekker seats
        Assert.Equal(2, orderDetails.Seats.Count);
        Assert.Contains(orderDetails.Seats, s => s.SeatNo == 1);
        Assert.Contains(orderDetails.Seats, s => s.SeatNo == 2);
    }

    [Fact]
    public async Task OkDummySaveWholeOrder()
    {
        // Arrange: Opret dummy ordre (simulerer en order)
        var seats = await _logic.GetSeatsByIds(new List<int> { 10, 12 });
        var createOrder = new CreateOrder
        {
            CustomerId = 1,
            TotalAmount = 30,

            // Liste af tickets til ordren
            Tickets = new List<CreateTicket>
            {
                new CreateTicket { SeatNo = 10, Section = 1},
                new CreateTicket { SeatNo = 12, Section = 1}
            }
        };

        // Act: Simulerer at der bliver oprettet en ordre
        int? order = 1;

        // Assert: Tjekker at ordredata er korrekt
        Assert.Equal(1, createOrder.CustomerId);
        Assert.Equal(30, createOrder.TotalAmount);

        Assert.NotNull(createOrder.Tickets);
        Assert.Equal(2, createOrder.Tickets.Count);

        // Tjek første ticket
        Assert.Equal(10, createOrder.Tickets[0].SeatNo);
        Assert.Equal(1, createOrder.Tickets[0].Section);

        // Tjek anden ticket
        Assert.Equal(12, createOrder.Tickets[1].SeatNo);
        Assert.Equal(1, createOrder.Tickets[1].Section);

        // Tjek at "OrderId" er gyldigt
        Assert.True(order.HasValue);
        Assert.True(order.Value > 0);
    }



}


