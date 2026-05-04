modelBuilder.Entity<BillingStrategy>()
    .HasDiscriminator<string>("StrategyType")
    .HasValue<FlatRateBilling>("Flat")
    .HasValue<UsageBasedBilling>("Usage")
    .HasValue<TieredBilling>("Tiered");