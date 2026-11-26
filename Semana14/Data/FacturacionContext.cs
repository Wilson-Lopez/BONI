using Microsoft.EntityFrameworkCore;
using Semana14.Models;

namespace Semana14.Data;

public class FacturacionContext : DbContext
{
    public FacturacionContext(DbContextOptions<FacturacionContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Detail> Details { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Invoice.CustomerId -> Customer.CustomerId (un cliente tiene muchas facturas)
        modelBuilder.Entity<Invoice>()
            .HasOne(i => i.Customer)
            .WithMany(c => c.Invoices)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Detail.InvoiceId -> Invoice.InvoiceId (una factura tiene muchos detalles)
        modelBuilder.Entity<Detail>()
            .HasOne(d => d.Invoice)
            .WithMany(i => i.Details)
            .HasForeignKey(d => d.InvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Detail.ProductId -> Product.ProductId (un producto aparece en muchos detalles)
        modelBuilder.Entity<Detail>()
            .HasOne(d => d.Product)
            .WithMany(p => p.Details)
            .HasForeignKey(d => d.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        SeedData(modelBuilder);
    }

    // Datos de prueba para usar desde Swagger
    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, FirstName = "Ana", LastName = "Torres", DocumentNumber = "45678912", Email = "ana.torres@correo.com" },
            new Customer { CustomerId = 2, FirstName = "Luis", LastName = "Ramirez", DocumentNumber = "47851236", Email = "luis.ramirez@correo.com" },
            new Customer { CustomerId = 3, FirstName = "Maria", LastName = "Quispe", DocumentNumber = "41236598" });

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Name = "Teclado", Price = 45.50 },
            new Product { ProductId = 2, Name = "Mouse", Price = 25.00 },
            new Product { ProductId = 3, Name = "Monitor 24", Price = 520.00 },
            new Product { ProductId = 4, Name = "USB 32GB", Price = 18.90 });

        modelBuilder.Entity<Invoice>().HasData(
            new Invoice { InvoiceId = 1, CustomerId = 1, Date = new DateTime(2026, 11, 20, 10, 0, 0), InvoiceNumber = "F001-0001", Total = 116.00 },
            new Invoice { InvoiceId = 2, CustomerId = 2, Date = new DateTime(2026, 11, 21, 15, 30, 0), InvoiceNumber = "F001-0002", Total = 520.00 });

        modelBuilder.Entity<Detail>().HasData(
            new Detail { DetailId = 1, InvoiceId = 1, ProductId = 1, Amount = 2, Price = 45.50, SubTotal = 91.00 },
            new Detail { DetailId = 2, InvoiceId = 1, ProductId = 2, Amount = 1, Price = 25.00, SubTotal = 25.00 },
            new Detail { DetailId = 3, InvoiceId = 2, ProductId = 3, Amount = 1, Price = 520.00, SubTotal = 520.00 });
    }
}
