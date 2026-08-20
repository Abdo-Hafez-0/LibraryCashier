using System;
using System.Collections.Generic;

namespace LibraryCashier.Presentation.Prototype.DemoData
{
    // ---- Prototype-only POCOs (fake data; NOT domain entities) ----

    public class DemoProduct
    {
        public string Name;
        public string Code;
        public string Barcode;
        public string Category;
        public decimal SellingPrice;
        public int Stock;
        public int MinimumStock;
        public bool IsActive = true;
        public bool IsFrequent;
    }

    public class DemoSaleItem
    {
        public string Product;
        public int Quantity;
        public decimal UnitPrice;
        public decimal Total { get { return Quantity * UnitPrice; } }
    }

    public class DemoSale
    {
        public string Number;
        public DateTime When;
        public List<DemoSaleItem> Items = new List<DemoSaleItem>();
        public string Payment = "Cash";
        public string Status = "Completed";
        public decimal Total
        {
            get { decimal t = 0; foreach (var i in Items) t += i.Total; return t; }
        }
    }

    public class DemoBackup
    {
        public DateTime When;
        public string Size;
        public string Status = "Valid";
    }

    /// <summary>Hard-coded fictional dataset used by the prototype.</summary>
    public static class DemoStore
    {
        public static readonly string[] Categories =
        {
            "Pens", "Pencils", "Notebooks", "Folders", "Books",
            "School Supplies", "Office Supplies"
        };

        public static readonly List<DemoProduct> Products = new List<DemoProduct>
        {
            new DemoProduct { Name="Blue Ballpoint Pen",  Code="PEN-001", Barcode="6221234567890", Category="Pens", SellingPrice=15.00m, Stock=84,  MinimumStock=20, IsFrequent=true },
            new DemoProduct { Name="Red Ballpoint Pen",    Code="PEN-002", Barcode="6221234567891", Category="Pens", SellingPrice=15.00m, Stock=60,  MinimumStock=20 },
            new DemoProduct { Name="2B Pencil",            Code="PCL-001", Barcode="6221234567892", Category="Pencils", SellingPrice=8.50m, Stock=120, MinimumStock=30, IsFrequent=true },
            new DemoProduct { Name="Mechanical Pencil 0.7",Code="PCL-002", Barcode="6221234567893", Category="Pencils", SellingPrice=22.00m, Stock=41, MinimumStock=15 },
            new DemoProduct { Name="A4 Notebook 80pg",     Code="NOTE-001", Barcode="6229876543210", Category="Notebooks", SellingPrice=65.00m, Stock=27, MinimumStock=10, IsFrequent=true },
            new DemoProduct { Name="A5 Notebook 60pg",     Code="NOTE-002", Barcode="6229876543211", Category="Notebooks", SellingPrice=45.00m, Stock=33, MinimumStock=10 },
            new DemoProduct { Name="Plastic Folder A4",    Code="FLD-001", Barcode="6229876543212", Category="Folders", SellingPrice=12.00m, Stock=75, MinimumStock=15 },
            new DemoProduct { Name="Document Folder",      Code="FLD-002", Barcode="6229876543213", Category="Folders", SellingPrice=18.50m, Stock=0,  MinimumStock=10 },
            new DemoProduct { Name="Colored Markers Set",  Code="MRK-001", Barcode="6229876543214", Category="School Supplies", SellingPrice=48.00m, Stock=6, MinimumStock=15, IsFrequent=true },
            new DemoProduct { Name="Glue Stick",           Code="GLU-001", Barcode="6229876543215", Category="School Supplies", SellingPrice=9.00m, Stock=58, MinimumStock=12 },
            new DemoProduct { Name="Eraser",               Code="ERS-001", Barcode="6229876543216", Category="School Supplies", SellingPrice=5.50m, Stock=140, MinimumStock=20, IsFrequent=true },
            new DemoProduct { Name="Ruler 30cm",           Code="RUL-001", Barcode="6229876543217", Category="School Supplies", SellingPrice=14.00m, Stock=39, MinimumStock=10 },
            new DemoProduct { Name="Sticky Notes 76x76",   Code="STK-001", Barcode="6229876543218", Category="Office Supplies", SellingPrice=25.00m, Stock=4, MinimumStock=8 },
            new DemoProduct { Name="Stapler",              Code="STP-001", Barcode="6229876543219", Category="Office Supplies", SellingPrice=89.00m, Stock=12, MinimumStock=5 },
            new DemoProduct { Name="Correction Tape",      Code="CRR-001", Barcode="6229876543220", Category="Office Supplies", SellingPrice=19.00m, Stock=22, MinimumStock=8 },
            new DemoProduct { Name="Oxford Dictionary",    Code="BK-001", Barcode="6229876543221", Category="Books", SellingPrice=350.00m, Stock=18, MinimumStock=4 },
            new DemoProduct { Name="Math Workbook G1",     Code="BK-002", Barcode="6229876543222", Category="Books", SellingPrice=120.00m, Stock=26, MinimumStock=6 },
            new DemoProduct { Name="Storybook Collection", Code="BK-003", Barcode="6229876543223", Category="Books", SellingPrice=260.00m, Stock=9, MinimumStock=4 }
        };

        public static readonly List<DemoProduct> Frequent = new List<DemoProduct>();
        public static readonly List<DemoSale> Sales = new List<DemoSale>();
        public static readonly List<DemoBackup> Backups = new List<DemoBackup>();
        public static int SaleCounter = 1042;

        static DemoStore()
        {
            foreach (var p in Products) if (p.IsFrequent) Frequent.Add(p);

            AddSale("DEMO-1042", new DateTime(2026, 8, 19, 14, 32, 0),
                new[] { "Blue Ballpoint Pen", "2B Pencil", "A4 Notebook 80pg" },
                new[] { 2, 3, 1 });
            AddSale("DEMO-1041", new DateTime(2026, 8, 19, 13, 5, 0),
                new[] { "Eraser", "Glue Stick", "Colored Markers Set" },
                new[] { 4, 2, 1 });
            AddSale("DEMO-1040", new DateTime(2026, 8, 19, 11, 47, 0),
                new[] { "Red Ballpoint Pen", "A5 Notebook 60pg" },
                new[] { 2, 1 });
            AddSale("DEMO-1039", new DateTime(2026, 8, 18, 17, 20, 0),
                new[] { "Stapler", "Correction Tape", "Plastic Folder A4" },
                new[] { 1, 1, 3 });
            AddSale("DEMO-1038", new DateTime(2026, 8, 18, 15, 12, 0),
                new[] { "Blue Ballpoint Pen", "A4 Notebook 80pg", "Document Folder" },
                new[] { 5, 2, 1 });
            AddSale("DEMO-1037", new DateTime(2026, 8, 17, 12, 0, 0),
                new[] { "Mechanical Pencil 0.7", "Eraser" },
                new[] { 2, 3 });
            AddSale("DEMO-1036", new DateTime(2026, 8, 16, 14, 55, 0),
                new[] { "Oxford Dictionary", "Ruler 30cm" },
                new[] { 1, 2 });
            AddSale("DEMO-1035", new DateTime(2026, 8, 15, 10, 30, 0),
                new[] { "2B Pencil", "Sticky Notes 76x76", "A4 Notebook 80pg" },
                new[] { 6, 1, 2 });
            AddSale("DEMO-1034", new DateTime(2026, 8, 14, 16, 8, 0),
                new[] { "Math Workbook G1", "Plastic Folder A4" },
                new[] { 2, 4 });
            AddSale("DEMO-1033", new DateTime(2026, 8, 13, 11, 40, 0),
                new[] { "Storybook Collection", "Glue Stick" },
                new[] { 1, 3 });

            AddSale("DEMO-1032", new DateTime(2026, 8, 12, 18, 22, 0),
                new[] { "2B Pencil", "Glue Stick", "Eraser" },
                new[] { 5, 1, 4 });
            AddSale("DEMO-1031", new DateTime(2026, 8, 12, 12, 15, 0),
                new[] { "A5 Notebook 60pg", "Ruler 30cm" },
                new[] { 2, 2 });
            AddSale("DEMO-1030", new DateTime(2026, 8, 11, 16, 40, 0),
                new[] { "Stapler", "Sticky Notes 76x76" },
                new[] { 2, 3 });
            AddSale("DEMO-1029", new DateTime(2026, 8, 11, 11, 5, 0),
                new[] { "Oxford Dictionary", "Plastic Folder A4" },
                new[] { 1, 2 });
            AddSale("DEMO-1028", new DateTime(2026, 8, 10, 14, 5, 0),
                new[] { "Colored Markers Set", "Glue Stick", "Eraser" },
                new[] { 2, 3, 5 });
            AddSale("DEMO-1027", new DateTime(2026, 8, 10, 10, 30, 0),
                new[] { "Blue Ballpoint Pen", "A4 Notebook 80pg" },
                new[] { 6, 1 });
            AddSale("DEMO-1026", new DateTime(2026, 8, 9, 13, 20, 0),
                new[] { "Mechanical Pencil 0.7", "Plastic Folder A4" },
                new[] { 4, 3 });
            AddSale("DEMO-1025", new DateTime(2026, 8, 9, 9, 45, 0),
                new[] { "Math Workbook G1", "Red Ballpoint Pen" },
                new[] { 1, 4 });
            AddSale("DEMO-1024", new DateTime(2026, 8, 8, 17, 10, 0),
                new[] { "A5 Notebook 60pg", "Eraser", "Ruler 30cm" },
                new[] { 1, 6, 2 });
            AddSale("DEMO-1023", new DateTime(2026, 8, 7, 12, 50, 0),
                new[] { "Storybook Collection", "Glue Stick" },
                new[] { 1, 2 });
            AddSale("DEMO-1022", new DateTime(2026, 8, 5, 15, 30, 0),
                new[] { "Correction Tape", "Blue Ballpoint Pen" },
                new[] { 2, 3 });
            AddSale("DEMO-1021", new DateTime(2026, 8, 4, 11, 20, 0),
                new[] { "2B Pencil", "A4 Notebook 80pg", "Plastic Folder A4" },
                new[] { 8, 2, 4 });
            Backups.Add(new DemoBackup { When = new DateTime(2026, 8, 19, 14, 0, 0), Size = "2.4 MB" });
            Backups.Add(new DemoBackup { When = new DateTime(2026, 8, 19, 13, 0, 0), Size = "2.3 MB" });
            Backups.Add(new DemoBackup { When = new DateTime(2026, 8, 19, 12, 0, 0), Size = "2.3 MB" });
        }

        private static void AddSale(string number, DateTime when, string[] names, int[] qty)
        {
            var s = new DemoSale { Number = number, When = when };
            for (int i = 0; i < names.Length; i++)
            {
                var p = Products.Find(x => x.Name == names[i]);
                if (p == null) p = Products[0];
                s.Items.Add(new DemoSaleItem { Product = p.Name, Quantity = qty[i], UnitPrice = p.SellingPrice });
            }
            Sales.Add(s);
        }

        public static DemoProduct FindByCode(string code)
        {
            code = (code ?? string.Empty).Trim();
            foreach (var p in Products)
                if (p.Code.Equals(code, StringComparison.OrdinalIgnoreCase) ||
                    p.Barcode.Equals(code, StringComparison.OrdinalIgnoreCase))
                    return p;
            return null;
        }
    }
}
