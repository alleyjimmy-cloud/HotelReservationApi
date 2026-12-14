using HotelReservationApi.Models;
using HotelReservationApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Intentionally simplistic registration for this code-review exercise.
builder.Services.AddSingleton<ReservationStore>();

var app = builder.Build();

app.MapGet("/", () => "Hotel Reservation API - training sample");

app.MapGet("/api/reservations", (ReservationStore store) =>
{
    // ISSUE: returns every reservation with no paging, filtering, or authorization.
    return Results.Ok(store.GetAll());
});

app.MapGet("/api/reservations/{id:int}", (int id, ReservationStore store) =>
{
    var reservation = store.GetAll().FirstOrDefault(x => x.Id == id);

    // ISSUE: returns 200 OK even when the reservation does not exist.
    return Results.Ok(reservation);
});

app.MapPost("/api/reservations", (CreateReservationRequest request, ReservationStore store) =>
{
    // ISSUE: no validation of guest name, room number, dates, or email.
    // ISSUE: availability check and insert are not atomic; concurrent requests can double-book.
    var overlapping = store.GetAll().Any(x =>
        x.RoomNumber == request.RoomNumber &&
        x.Status != "Cancelled" &&
        request.CheckIn < x.CheckOut &&
        request.CheckOut > x.CheckIn);

    if (overlapping)
    {
        // ISSUE: conflict is reported with 400 instead of 409.
        return Results.BadRequest("Room is not available.");
    }

    var reservation = new Reservation
    {
        Id = store.GetNextId(),
        GuestName = request.GuestName,
        GuestEmail = request.GuestEmail,
        RoomNumber = request.RoomNumber,
        CheckIn = request.CheckIn,
        CheckOut = request.CheckOut,
        Status = "Confirmed",
        CreatedAt = DateTime.Now // ISSUE: server-local time instead of UTC.
    };

    store.Add(reservation);

    // ISSUE: a created resource should normally return 201 Created with a Location.
    return Results.Ok(reservation);
});

app.MapPut("/api/reservations/{id:int}", (int id, UpdateReservationRequest request, ReservationStore store) =>
{
    var reservation = store.GetAll().FirstOrDefault(x => x.Id == id);

    if (reservation is null)
    {
        return Results.Ok("Reservation not found"); // ISSUE: wrong status code.
    }

    // ISSUE: no validation and no room-availability re-check when changing dates/room.
    reservation.GuestName = request.GuestName;
    reservation.GuestEmail = request.GuestEmail;
    reservation.RoomNumber = request.RoomNumber;
    reservation.CheckIn = request.CheckIn;
    reservation.CheckOut = request.CheckOut;

    return Results.Ok(reservation);
});

app.MapPost("/api/reservations/{id:int}/cancel", (int id, ReservationStore store) =>
{
    var reservation = store.GetAll().FirstOrDefault(x => x.Id == id);

    if (reservation is null)
    {
        return Results.NotFound();
    }

    // ISSUE: cancellation is allowed repeatedly and has no audit/reason handling.
    reservation.Status = "Cancelled";
    return Results.Ok(reservation);
});

app.Run();
