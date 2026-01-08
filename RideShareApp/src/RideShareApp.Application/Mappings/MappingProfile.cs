using AutoMapper;
using RideShareApp.Core.DTOs;
using RideShareApp.Core.Entities;

namespace RideShareApp.Application.Mappings;

/// <summary>
/// AutoMapper profile for entity-DTO mappings
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User Mappings
        CreateMap<ApplicationUser, UserProfileDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.Rating, opt => opt.Ignore()) // Calculated separately
            .ForMember(dest => dest.ReviewsCount, opt => opt.Ignore()); // Calculated separately

        CreateMap<ApplicationUser, UserPublicDto>()
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.MemberSince, opt => opt.MapFrom(src => src.CreatedAt))
            .ForMember(dest => dest.Rating, opt => opt.Ignore())
            .ForMember(dest => dest.ReviewsCount, opt => opt.Ignore());

        CreateMap<ApplicationUser, UserStatsDto>()
            .ForMember(dest => dest.Rating, opt => opt.Ignore())
            .ForMember(dest => dest.ReviewsCount, opt => opt.Ignore())
            .ForMember(dest => dest.TotalEarnings, opt => opt.Ignore());

        CreateMap<UpdateProfileDto, ApplicationUser>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Email, opt => opt.Ignore())
            .ForMember(dest => dest.UserName, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

        // Ride Mappings
        CreateMap<Ride, RideDto>()
            .ForMember(dest => dest.Driver, opt => opt.MapFrom(src => src.Driver))
            .ForMember(dest => dest.SeatsBooked, opt => opt.MapFrom(src => src.SeatsBooked))
            .ForMember(dest => dest.IsFull, opt => opt.MapFrom(src => src.IsFull));

        CreateMap<Ride, RideDetailsDto>()
            .IncludeBase<Ride, RideDto>()
            .ForMember(dest => dest.Bookings, opt => opt.MapFrom(src => src.Bookings))
            .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews));

        CreateMap<CreateRideDto, Ride>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.DriverId, opt => opt.Ignore())
            .ForMember(dest => dest.Driver, opt => opt.Ignore())
            .ForMember(dest => dest.SeatsAvailable, opt => opt.MapFrom(src => src.TotalSeats))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Core.Enums.RideStatus.Upcoming))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Bookings, opt => opt.Ignore())
            .ForMember(dest => dest.Reviews, opt => opt.Ignore());

        CreateMap<UpdateRideDto, Ride>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Booking Mappings
        CreateMap<Booking, BookingDto>()
            .ForMember(dest => dest.Ride, opt => opt.MapFrom(src => src.Ride))
            .ForMember(dest => dest.Passenger, opt => opt.MapFrom(src => src.Passenger));

        CreateMap<CreateBookingDto, Booking>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PassengerId, opt => opt.Ignore())
            .ForMember(dest => dest.Passenger, opt => opt.Ignore())
            .ForMember(dest => dest.Ride, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Core.Enums.BookingStatus.Pending))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        // Review Mappings
        CreateMap<Review, ReviewDto>()
            .ForMember(dest => dest.Reviewer, opt => opt.MapFrom(src => src.Reviewer))
            .ForMember(dest => dest.Reviewee, opt => opt.MapFrom(src => src.Reviewee));

        CreateMap<CreateReviewDto, Review>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.ReviewerId, opt => opt.Ignore())
            .ForMember(dest => dest.Reviewer, opt => opt.Ignore())
            .ForMember(dest => dest.Reviewee, opt => opt.Ignore())
            .ForMember(dest => dest.Ride, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        // Notification Mappings
        CreateMap<Notification, NotificationDto>()
            .ForMember(dest => dest.Sender, opt => opt.MapFrom(src => src.Sender));

        // Car Mappings
        CreateMap<Car, CarDto>();

        CreateMap<CreateCarDto, Car>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
    }
}
