using Microsoft.EntityFrameworkCore;
using LogisticsTransportEF.src.modules.schema.Infrastructure.entity;

namespace LogisticsTransportEF.src.shared.context;

public class AppDbContext : DbContext
{
    public DbSet<DocumentCategoryEntity> DocumentCategories => Set<DocumentCategoryEntity>();
    public DbSet<DocumentsStatusEntity> DocumentsStatus => Set<DocumentsStatusEntity>();
    public DbSet<VehiclesStatusEntity> VehiclesStatus => Set<VehiclesStatusEntity>();
    public DbSet<PersonStatusEntity> PersonStatus => Set<PersonStatusEntity>();
    public DbSet<CompaniesStatusEntity> CompaniesStatus => Set<CompaniesStatusEntity>();
    public DbSet<RolesEntity> Roles => Set<RolesEntity>();
    public DbSet<TypeLoadEntity> TypeLoads => Set<TypeLoadEntity>();
    public DbSet<NotificationTypeEntity> NotificationTypes => Set<NotificationTypeEntity>();
    public DbSet<SubscriptionTypeEntity> SubscriptionTypes => Set<SubscriptionTypeEntity>();
    public DbSet<SubscriptionStatusEntity> SubscriptionStatus => Set<SubscriptionStatusEntity>();
    public DbSet<TransactionTypesEntity> TransactionTypes => Set<TransactionTypesEntity>();
    public DbSet<PaymentProvidersEntity> PaymentProviders => Set<PaymentProvidersEntity>();
    public DbSet<PaymentStatusesEntity> PaymentStatuses => Set<PaymentStatusesEntity>();
    public DbSet<MessageTypeEntity> MessageTypes => Set<MessageTypeEntity>();
    public DbSet<StatusChatEntity> StatusChats => Set<StatusChatEntity>();
    public DbSet<AssignmentRoleEntity> AssignmentRoles => Set<AssignmentRoleEntity>();
    public DbSet<ReasonDisputesEntity> ReasonDisputes => Set<ReasonDisputesEntity>();
    public DbSet<DisputesStatusEntity> DisputesStatus => Set<DisputesStatusEntity>();
    public DbSet<CountriesEntity> Countries => Set<CountriesEntity>();
    public DbSet<TypeVehiclesEntity> TypeVehicles => Set<TypeVehiclesEntity>();
    public DbSet<TypeDocumentsEntity> TypeDocuments => Set<TypeDocumentsEntity>();
    public DbSet<StateOrRegionEntity> StateOrRegions => Set<StateOrRegionEntity>();
    public DbSet<CitiesOrMunicipalitiesEntity> CitiesOrMunicipalities => Set<CitiesOrMunicipalitiesEntity>();
    public DbSet<CityPricingRulesEntity> CityPricingRules => Set<CityPricingRulesEntity>();
    public DbSet<PersonsEntity> Persons => Set<PersonsEntity>();
    public DbSet<PersonRolesEntity> PersonRoles => Set<PersonRolesEntity>();
    public DbSet<CustomersEntity> Customers => Set<CustomersEntity>();
    public DbSet<DriversEntity> Drivers => Set<DriversEntity>();
    public DbSet<RatingsEntity> Ratings => Set<RatingsEntity>();
    public DbSet<VehiclesEntity> Vehicles => Set<VehiclesEntity>();
    public DbSet<DriversVehiclesEntity> DriversVehicles => Set<DriversVehiclesEntity>();
    public DbSet<DocumentsDriversEntity> DocumentsDrivers => Set<DocumentsDriversEntity>();
    public DbSet<DocumentsCustomersEntity> DocumentsCustomers => Set<DocumentsCustomersEntity>();
    public DbSet<DocumentsVehiclesEntity> DocumentsVehicles => Set<DocumentsVehiclesEntity>();
    public DbSet<TransportCompaniesEntity> TransportCompanies => Set<TransportCompaniesEntity>();
    public DbSet<CompanyVehiclesEntity> CompanyVehicles => Set<CompanyVehiclesEntity>();
    public DbSet<PersonTransportEntity> PersonTransports => Set<PersonTransportEntity>();
    public DbSet<AuditLogEntity> AuditLogs => Set<AuditLogEntity>();
    public DbSet<AuthCredentialsEntity> AuthCredentials => Set<AuthCredentialsEntity>();
    public DbSet<AuthSessionsEntity> AuthSessions => Set<AuthSessionsEntity>();
    public DbSet<NotificationsEntity> Notifications => Set<NotificationsEntity>();
    public DbSet<LoadsEntity> Loads => Set<LoadsEntity>();
    public DbSet<LoadStatusHistoryEntity> LoadStatusHistories => Set<LoadStatusHistoryEntity>();
    public DbSet<LoadActualEntity> LoadActuals => Set<LoadActualEntity>();
    public DbSet<LoadReturnEntity> LoadReturns => Set<LoadReturnEntity>();
    public DbSet<LoadSuggestionsEntity> LoadSuggestions => Set<LoadSuggestionsEntity>();
    public DbSet<LoadImagesEntity> LoadImages => Set<LoadImagesEntity>();
    public DbSet<LoadDriversEntity> LoadDrivers => Set<LoadDriversEntity>();
    public DbSet<TripsEntity> Trips => Set<TripsEntity>();
    public DbSet<TripStatusHistoryEntity> TripStatusHistories => Set<TripStatusHistoryEntity>();
    public DbSet<TravelScaleEntity> TravelScales => Set<TravelScaleEntity>();
    public DbSet<TripAssignmentsEntity> TripAssignments => Set<TripAssignmentsEntity>();
    public DbSet<PriceHistoryEntity> PriceHistories => Set<PriceHistoryEntity>();
    public DbSet<PlansEntity> Plans => Set<PlansEntity>();
    public DbSet<PaymentsEntity> Payments => Set<PaymentsEntity>();
    public DbSet<PersonPlansEntity> PersonPlans => Set<PersonPlansEntity>();
    public DbSet<SubscriptionsEntity> Subscriptions => Set<SubscriptionsEntity>();
    public DbSet<CreditWalletEntity> CreditWallets => Set<CreditWalletEntity>();
    public DbSet<CreditTransactionsEntity> CreditTransactions => Set<CreditTransactionsEntity>();
    public DbSet<DisputesEntity> Disputes => Set<DisputesEntity>();
    public DbSet<BidsEntity> Bids => Set<BidsEntity>();
    public DbSet<DriverBidsEntity> DriverBids => Set<DriverBidsEntity>();
    public DbSet<ChatRoomsEntity> ChatRooms => Set<ChatRoomsEntity>();
    public DbSet<ChatParticipantsEntity> ChatParticipants => Set<ChatParticipantsEntity>();
    public DbSet<ChatMessagesEntity> ChatMessages => Set<ChatMessagesEntity>();
    public DbSet<ConductorDocumentsEntity> ConductorDocuments => Set<ConductorDocumentsEntity>();
    public DbSet<DocumentRequiredVehicleEntity> DocumentRequiredVehicles => Set<DocumentRequiredVehicleEntity>();
    public DbSet<VehiclesStatusLogEntity> VehiclesStatusLogs => Set<VehiclesStatusLogEntity>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
