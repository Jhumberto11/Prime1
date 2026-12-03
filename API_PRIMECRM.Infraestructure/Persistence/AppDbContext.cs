using Microsoft.EntityFrameworkCore;
using API_PRIMECRM.Domain.Models.Inventario;
using API_PRIMECRM.Domain.Models.Liquidaciones;
using API_PRIMECRM.Domain.Models.Masters;
using API_PRIMECRM.Domain.Models.Reabastecimimento;
using API_PRIMECRM.Domain.Models.Ventas;
using System;
using System.Collections.Generic;
using System.Text;
using API_PRIMECRM.Domain.Models.Finances;
using System.Security.Cryptography;
using API_PRIMECRM.Domain.Models.Finances.History;


namespace PrimeCRM_Api.Infraestructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }

        // =========================
        // MASTER DATA
        // =========================
        public DbSet<Brand> Brands { get; set; }

        public DbSet<Product> Products { get; set; }


        public DbSet<CourierCompany> CourierCompanies { get; set; }

        public DbSet<FreightCompany> FreightCompanies { get; set; }

        public DbSet<PaymentMethod> PaymentMethods { get; set; }

        public DbSet<SalesChannel> SalesChannels { get; set; }

        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }

        public DbSet<IncomeCategory> IncomeCategories { get; set; }

        // =========================
        // INVENTORY
        // =========================

        public DbSet<InventoryMovement> InventoryMovements { get; set; }


        // =========================
        // RESTOCKING
        // =========================

        public DbSet<RestockOrder> RestockOrders { get; set; }


        // =========================
        // SALES
        // =========================

        public DbSet<Sale> Sales { get; set; }


        // =========================
        // LIQUIDATIONS
        // =========================

        public DbSet<Liquidation> Liquidations { get; set; }

        public DbSet<LiquidationItem> LiquidationItems { get; set; }


        // ==========================
        // FINANCE
        // =====================

        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<FinancialTransactionsHistory> FinancialTransactionsHistory { get; set; }
        public DbSet<AdsTransactions> AdsTransactions { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            ConfigureProduct(modelBuilder);
            ConfigureInventoryMovement(modelBuilder);
            RestockConfigure(modelBuilder);
            ConfigureSale(modelBuilder);
            ConfigureLiquidation(modelBuilder);
            ConfigureFinance(modelBuilder);

            

        }
        

        private void ConfigureFinance(ModelBuilder modelBuilder)
        {

            //History
            modelBuilder.Entity<FinancialTransactionsHistory>(e =>
            {
                e.HasKey(fth => fth.Id);

            }

            );


            // Transactions
            modelBuilder.Entity<Transaction>(e =>
            {

                e.HasKey(t => t.Id);

                e.HasOne(t => t.FinancialTransactionsHistory)
                    .WithOne(fht => fht.Transaction)
                    .HasForeignKey<Transaction>(t => t.FinancialTransactionsHistoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });



            // Publicidad
            modelBuilder.Entity<AdsTransactions>(e =>
            {
                e.HasKey(ads => ads.Id);

                e.HasOne(ads => ads.FinancialTransactionsHistory)
                .WithOne(fth => fth.AdsTransaction)
                .HasForeignKey<AdsTransactions>(ads => ads.FinancialTransactionsHistoryId)
                .OnDelete(DeleteBehavior.Restrict);
            });

        }
        private void ConfigureProduct(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(e =>
            {
                e.HasKey(p=> p.Id);

                e.HasOne(p => p.Brand)
                    .WithMany(b => b.Products)
                    .HasForeignKey(p => p.BrandId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            
        }

        private void ConfigureInventoryMovement(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InventoryMovement>(e =>
            {
                e.HasKey(i => i.Id);

                e.HasOne(i => i.Product)
                    .WithMany(p => p.InventoryMovements)
                    .HasForeignKey(im => im.ProductID)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(i => i.ProductID);

                e.HasIndex(i => new
                {
                    i.ProductID,
                    i.Date
                });

                
              

            });


        }

        private void RestockConfigure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RestockOrder>(e =>
            {
                e.HasKey(ro => ro.Id);

                e.HasOne(ro => ro.Product)
                    .WithMany(p => p.RestockOrders)
                    .HasForeignKey(ro => ro.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);


                e.HasOne(ro => ro.FreightCompany)
                    .WithMany(fc => fc.RestockOrders)
                    .HasForeignKey(ro => ro.FreightCompanyId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                e.HasOne(ro=> ro.PaymentMethod)
                    .WithMany(pm => pm.RestockOrders)
                    .HasForeignKey(ro => ro.PaymentMethodId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(ro => ro.InventoryMovement)
                .WithOne(im => im.RestockOrder)
                .HasForeignKey<RestockOrder>(ro => ro.InventoryMovementId)
                .OnDelete(DeleteBehavior.Restrict);

            });
        }

        private void ConfigureSale(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sale>(e =>
            {
                e.HasKey(s => s.Id);

                e.HasOne(s => s.Product)
                    .WithMany(p => p.Sales)
                    .HasForeignKey(s => s.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(s=> s.CourierCompany)
                    .WithMany(cc => cc.Sales)
                    .HasForeignKey(s => s.CourierCompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(s => s.SalesChannel)
                    .WithMany(sc => sc.Sales)
                    .HasForeignKey(s => s.SalesChannelId)
                    .OnDelete(DeleteBehavior.Restrict);


                e.HasOne(s => s.InventoryMovement)
                .WithOne(im => im.Sale)
                .HasForeignKey<Sale>(s => s.InventoryMovementId)
                .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(s => s.FinancialTransactionsHistory)
                .WithOne(fth => fth.Sale)
                .HasForeignKey<Sale>(s => s.FinancialTransactionsHistoryId)
                .OnDelete(DeleteBehavior.Restrict);




                e.HasIndex(s => new
                {
                    s.ProductId,
                    s.SaleDate
                });

                e.HasIndex(s => new
                {
                    s.CourierCompanyId,
                    s.SaleStatus,
                    s.SettlementStatus
                });

            });
        }

        private void ConfigureLiquidation(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LiquidationItem>(e =>
            {
                e.HasKey(l => l.Id);

                e.HasOne(l => l.Sale)
                    .WithOne(s => s.LiquidationItem)
                    .HasForeignKey<LiquidationItem>(li => li.SaleId)
                    .OnDelete(DeleteBehavior.Restrict);


                e.HasOne(li => li.Liquidation)
                    .WithMany(l => l.Trackings)
                    .HasForeignKey(li => li.LiquidationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            
        }
    }
}
