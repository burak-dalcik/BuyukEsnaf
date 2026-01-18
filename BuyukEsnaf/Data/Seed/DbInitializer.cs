using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BuyukEsnaf.Data;
using BuyukEsnaf.Entities;
using BuyukEsnaf.Services;

namespace BuyukEsnaf.Data.Seed
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Create default user
            if (!context.Users.Any())
            {
                var user = new AppUser
                {
                    UserName = "admin@buyukesnaf.com",
                    Email = "admin@buyukesnaf.com",
                    FullName = "Admin User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }

            // Seed Company
            if (!context.Companies.Any())
            {
                context.Companies.Add(new Company
                {
                    Name = "Büyük Esnaf Ltd.",
                    TaxNumber = "1234567890",
                    CreatedAt = DateTime.UtcNow
                });
                await context.SaveChangesAsync();
            }

            // Seed Categories
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Maaş", Type = CategoryType.Payroll, IsActive = true },
                    new Category { Name = "Kira", Type = CategoryType.Expense, IsActive = true },
                    new Category { Name = "Vergi", Type = CategoryType.Tax, IsActive = true },
                    new Category { Name = "SGK", Type = CategoryType.Tax, IsActive = true },
                    new Category { Name = "Genel Gider", Type = CategoryType.Expense, IsActive = true }
                );
                await context.SaveChangesAsync();
            }

            // Seed Contacts
            Contact? supplier = null;
            Contact? customer = null;
            Contact? employee = null;

            if (!context.Contacts.Any())
            {
                supplier = new Contact
                {
                    Type = ContactType.Supplier,
                    Name = "ABC Toptancı A.Ş.",
                    TaxId = "9876543210",
                    TaxOffice = "Kadıköy VD",
                    Phone = "0212 123 45 67",
                    Email = "info@abctoptanci.com",
                    Address = "İstanbul",
                    DefaultDueDays = 30,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                customer = new Contact
                {
                    Type = ContactType.Customer,
                    Name = "XYZ Mağaza Ltd.",
                    TaxId = "1111111111",
                    TaxOffice = "Şişli VD",
                    Phone = "0212 987 65 43",
                    Email = "info@xyzmagaza.com",
                    Address = "İstanbul",
                    DefaultDueDays = 15,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                employee = new Contact
                {
                    Type = ContactType.Employee,
                    Name = "Ahmet Yılmaz",
                    Phone = "0532 123 45 67",
                    Email = "ahmet@example.com",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                context.Contacts.AddRange(supplier, customer, employee);
                await context.SaveChangesAsync();
            }
            else
            {
                supplier = await context.Contacts.FirstOrDefaultAsync(c => c.Type == ContactType.Supplier);
                customer = await context.Contacts.FirstOrDefaultAsync(c => c.Type == ContactType.Customer);
                employee = await context.Contacts.FirstOrDefaultAsync(c => c.Type == ContactType.Employee);
            }

            // Seed Accounts
            Account? cashAccount = null;
            Account? bankAccount = null;

            if (!context.Accounts.Any())
            {
                cashAccount = new Account
                {
                    Type = AccountType.Cash,
                    Name = "Kasa",
                    Currency = "TRY",
                    OpeningBalance = 10000,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                bankAccount = new Account
                {
                    Type = AccountType.Bank,
                    Name = "Ziraat Bankası",
                    Currency = "TRY",
                    OpeningBalance = 50000,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                context.Accounts.AddRange(cashAccount, bankAccount);
                await context.SaveChangesAsync();
            }
            else
            {
                cashAccount = await context.Accounts.FirstOrDefaultAsync(a => a.Type == AccountType.Cash);
                bankAccount = await context.Accounts.FirstOrDefaultAsync(a => a.Type == AccountType.Bank);
            }

            // Seed Invoices
            if (supplier != null && !context.Invoices.Any(i => i.ContactId == supplier.Id))
            {
                var purchaseInvoice = new Invoice
                {
                    Type = InvoiceType.Purchase,
                    Number = "ALI-2026-001",
                    IssueDate = DateTime.UtcNow.AddDays(-10),
                    DueDate = DateTime.UtcNow.AddDays(20),
                    ContactId = supplier.Id,
                    Status = InvoiceStatus.Issued,
                    Notes = "Toptancıdan alış faturası",
                    CreatedAt = DateTime.UtcNow
                };

                context.Invoices.Add(purchaseInvoice);
                await context.SaveChangesAsync();

                // Add lines
                var line1 = new InvoiceLine
                {
                    InvoiceId = purchaseInvoice.Id,
                    Description = "Ürün A - 100 adet",
                    Quantity = 100,
                    UnitPrice = 50,
                    VatRate = 20,
                    LineSubtotal = 5000,
                    LineVat = 1000,
                    LineTotal = 6000
                };

                var line2 = new InvoiceLine
                {
                    InvoiceId = purchaseInvoice.Id,
                    Description = "Ürün B - 50 adet",
                    Quantity = 50,
                    UnitPrice = 80,
                    VatRate = 20,
                    LineSubtotal = 4000,
                    LineVat = 800,
                    LineTotal = 4800
                };

                context.InvoiceLines.AddRange(line1, line2);
                purchaseInvoice.Subtotal = 9000;
                purchaseInvoice.VatTotal = 1800;
                purchaseInvoice.Total = 10800;
                purchaseInvoice.RemainingTotal = 10800;

                // Create ledger entries
                context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = purchaseInvoice.IssueDate,
                    ContactId = supplier.Id,
                    SourceType = SourceType.Invoice,
                    SourceId = purchaseInvoice.Id,
                    Direction = LedgerDirection.Credit,
                    Amount = purchaseInvoice.Total,
                    CreatedAt = DateTime.UtcNow
                });

                await context.SaveChangesAsync();
            }

            if (customer != null && !context.Invoices.Any(i => i.ContactId == customer.Id))
            {
                var saleInvoice = new Invoice
                {
                    Type = InvoiceType.Sale,
                    Number = "SAT-2026-001",
                    IssueDate = DateTime.UtcNow.AddDays(-5),
                    DueDate = DateTime.UtcNow.AddDays(10),
                    ContactId = customer.Id,
                    Status = InvoiceStatus.Issued,
                    Notes = "Müşteriye satış faturası",
                    CreatedAt = DateTime.UtcNow
                };

                context.Invoices.Add(saleInvoice);
                await context.SaveChangesAsync();

                var line = new InvoiceLine
                {
                    InvoiceId = saleInvoice.Id,
                    Description = "Ürün A - 50 adet",
                    Quantity = 50,
                    UnitPrice = 100,
                    VatRate = 20,
                    LineSubtotal = 5000,
                    LineVat = 1000,
                    LineTotal = 6000
                };

                context.InvoiceLines.Add(line);
                saleInvoice.Subtotal = 5000;
                saleInvoice.VatTotal = 1000;
                saleInvoice.Total = 6000;
                saleInvoice.RemainingTotal = 6000;

                // Create ledger entry
                context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = saleInvoice.IssueDate,
                    ContactId = customer.Id,
                    SourceType = SourceType.Invoice,
                    SourceId = saleInvoice.Id,
                    Direction = LedgerDirection.Debit,
                    Amount = saleInvoice.Total,
                    CreatedAt = DateTime.UtcNow
                });

                await context.SaveChangesAsync();
            }

            // Seed Document (Payroll)
            if (employee != null && !context.Documents.Any(d => d.ContactId == employee.Id))
            {
                var payrollCategory = await context.Categories.FirstOrDefaultAsync(c => c.Type == CategoryType.Payroll);
                
                var payrollDoc = new Document
                {
                    DocumentType = DocumentType.Payroll,
                    Number = "MAAŞ-2026-001",
                    Date = DateTime.UtcNow.AddDays(-7),
                    DueDate = DateTime.UtcNow.AddDays(-2),
                    ContactId = employee.Id,
                    CategoryId = payrollCategory?.Id,
                    Description = "Ocak 2026 Maaş",
                    Subtotal = 15000,
                    VatTotal = 0,
                    Total = 15000,
                    Status = DocumentStatus.Issued,
                    PaidTotal = 0,
                    RemainingTotal = 15000,
                    CreatedAt = DateTime.UtcNow
                };

                context.Documents.Add(payrollDoc);
                await context.SaveChangesAsync();

                // Create ledger entries
                context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = payrollDoc.Date,
                    ContactId = employee.Id,
                    SourceType = SourceType.Document,
                    SourceId = payrollDoc.Id,
                    Direction = LedgerDirection.Debit,
                    Amount = payrollDoc.Total,
                    CreatedAt = DateTime.UtcNow
                });

                context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = payrollDoc.Date,
                    ContactId = employee.Id,
                    SourceType = SourceType.Document,
                    SourceId = payrollDoc.Id,
                    Direction = LedgerDirection.Credit,
                    Amount = payrollDoc.Total,
                    CreatedAt = DateTime.UtcNow
                });

                await context.SaveChangesAsync();
            }

            // Seed Payment
            if (supplier != null && cashAccount != null && !context.Payments.Any())
            {
                var payment = new Payment
                {
                    Direction = PaymentDirection.Out,
                    Date = DateTime.UtcNow.AddDays(-3),
                    ContactId = supplier.Id,
                    AccountId = cashAccount.Id,
                    Amount = 5000,
                    Method = PaymentMethod.Cash,
                    Note = "Toptancıya kısmi ödeme",
                    CreatedAt = DateTime.UtcNow
                };

                context.Payments.Add(payment);
                await context.SaveChangesAsync();

                // Create ledger entries
                context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = payment.Date,
                    ContactId = supplier.Id,
                    AccountId = cashAccount.Id,
                    SourceType = SourceType.Payment,
                    SourceId = payment.Id,
                    Direction = LedgerDirection.Debit,
                    Amount = payment.Amount,
                    CreatedAt = DateTime.UtcNow
                });

                context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = payment.Date,
                    AccountId = cashAccount.Id,
                    SourceType = SourceType.Payment,
                    SourceId = payment.Id,
                    Direction = LedgerDirection.Credit,
                    Amount = payment.Amount,
                    CreatedAt = DateTime.UtcNow
                });

                await context.SaveChangesAsync();

                // Add allocation
                var purchaseInvoice = await context.Invoices
                    .FirstOrDefaultAsync(i => i.ContactId == supplier.Id && i.Type == InvoiceType.Purchase);

                if (purchaseInvoice != null)
                {
                    var allocation = new PaymentAllocation
                    {
                        PaymentId = payment.Id,
                        TargetType = TargetType.Invoice,
                        TargetId = purchaseInvoice.Id,
                        Amount = 5000
                    };

                    context.PaymentAllocations.Add(allocation);
                    purchaseInvoice.PaidTotal = 5000;
                    purchaseInvoice.RemainingTotal = purchaseInvoice.Total - 5000;
                    await context.SaveChangesAsync();
                }
            }

            // Seed Payment (Collection)
            if (customer != null && bankAccount != null)
            {
                var existingPayment = await context.Payments
                    .FirstOrDefaultAsync(p => p.ContactId == customer.Id && p.Direction == PaymentDirection.In);

                if (existingPayment == null)
                {
                    var collection = new Payment
                    {
                        Direction = PaymentDirection.In,
                        Date = DateTime.UtcNow.AddDays(-2),
                        ContactId = customer.Id,
                        AccountId = bankAccount.Id,
                        Amount = 3000,
                        Method = PaymentMethod.Transfer,
                        Note = "Müşteriden kısmi tahsilat",
                        CreatedAt = DateTime.UtcNow
                    };

                    context.Payments.Add(collection);
                    await context.SaveChangesAsync();

                    // Create ledger entries
                    context.LedgerEntries.Add(new LedgerEntry
                    {
                        Date = collection.Date,
                        AccountId = bankAccount.Id,
                        SourceType = SourceType.Payment,
                        SourceId = collection.Id,
                        Direction = LedgerDirection.Debit,
                        Amount = collection.Amount,
                        CreatedAt = DateTime.UtcNow
                    });

                    context.LedgerEntries.Add(new LedgerEntry
                    {
                        Date = collection.Date,
                        ContactId = customer.Id,
                        AccountId = bankAccount.Id,
                        SourceType = SourceType.Payment,
                        SourceId = collection.Id,
                        Direction = LedgerDirection.Credit,
                        Amount = collection.Amount,
                        CreatedAt = DateTime.UtcNow
                    });

                    await context.SaveChangesAsync();

                    // Add allocation
                    var saleInvoice = await context.Invoices
                        .FirstOrDefaultAsync(i => i.ContactId == customer.Id && i.Type == InvoiceType.Sale);

                    if (saleInvoice != null)
                    {
                        var allocation = new PaymentAllocation
                        {
                            PaymentId = collection.Id,
                            TargetType = TargetType.Invoice,
                            TargetId = saleInvoice.Id,
                            Amount = 3000
                        };

                        context.PaymentAllocations.Add(allocation);
                        saleInvoice.PaidTotal = 3000;
                        saleInvoice.RemainingTotal = saleInvoice.Total - 3000;
                        await context.SaveChangesAsync();
                    }
                }
            }
        }
    }
}
