using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebsiteOfLabs.Data;
using WebsiteOfLabs.Model;

namespace WebsiteOfLabs.Pages;

public class IndexModel : PageModel
{
   private readonly ProductRepository _repository;
   private readonly IWebHostEnvironment _environment;

   public List<Product> Products { get; set; } = new();

   [BindProperty]
   public Product NewProduct { get; set; } = new();

   public string IndexPageSource { get; private set; } = "";
   public string IndexPageModelSource { get; private set; } = "";
   public string ProductRepositorySource { get; private set; } = "";

   public IndexModel(ProductRepository repository, IWebHostEnvironment environment)
   {
      _repository = repository;
      _environment = environment;
   }

   public void OnGet()
   {
      LoadPageData();
   }

   public IActionResult OnPostAddProduct()
   {
      if (!ModelState.IsValid)
      {
         LoadPageData();
         return Page();
      }

      _repository.Add(NewProduct);
      return RedirectToPage();
   }

   private void LoadPageData()
   {
      Products = _repository.GetAllProducts();
      IndexPageSource = ReadSourceFile("Pages", "Index.cshtml");
      IndexPageModelSource = ReadSourceFile("Pages", "Index.cshtml.cs");
      ProductRepositorySource = ReadSourceFile("Data", "ProductRepository.cs");
   }

   private string ReadSourceFile(params string[] pathParts)
   {
      string relativePath = Path.Combine(pathParts);
      string fullPath = Path.Combine(_environment.ContentRootPath, relativePath);

      return System.IO.File.Exists(fullPath)
         ? System.IO.File.ReadAllText(fullPath)
         : $"Source file not found: {relativePath}";
   }

   public IActionResult OnPostExportExcel()
   {
      // Retrieve fresh data from SQLite
      var products = _repository.GetAllProducts();

      // Create a workbook
      using var workbook = new XLWorkbook();

      // Create a worksheet
      var worksheet = workbook.Worksheets.Add("Products");

      // Write column headers
      worksheet.Cell(1, 1).Value = "ID";
      worksheet.Cell(1, 2).Value = "Name";
      worksheet.Cell(1, 3).Value = "Quantity";
      worksheet.Cell(1, 4).Value = "Price";

      // Write product records
      int row = 2;

      foreach (var product in products)
      {
         worksheet.Cell(row, 1).Value = product.Id;
         worksheet.Cell(row, 2).Value = product.Name;
         worksheet.Cell(row, 3).Value = product.Quantity;
         worksheet.Cell(row, 4).Value = product.Price;

         row++;
      }

      // Format the worksheet
      worksheet.Range("A1:E1").Style.Font.Bold = true;

      worksheet.Columns().AdjustToContents();

      worksheet.SheetView.FreezeRows(1);

      // Generate the file in memory
      using var stream = new MemoryStream();

      workbook.SaveAs(stream);

      // Return the file to the browser
      return File(
          stream.ToArray(),
          "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
          "Products.xlsx"
      );
   }

   public IActionResult OnPostExportWord()
   {
      var products = _repository.GetAllProducts();

      using var stream = new MemoryStream();

      using (var document = WordprocessingDocument.Create(
          stream,
          WordprocessingDocumentType.Document))
      {
         // Create the main document part
         var mainPart = document.AddMainDocumentPart();

         mainPart.Document = new Document(new Body());

         var body = mainPart.Document.Body!;

         // Add document heading
         body.Append(
             new Paragraph(
                 new Run(
                     new Text("Products")
                 )
             )
         );

         // Create a table
         var table = new Table();

         // Add table borders
         table.AppendChild(new TableProperties(
             new TableBorders(
                 new TopBorder { Val = BorderValues.Single, Size = 6 },
                 new BottomBorder { Val = BorderValues.Single, Size = 6 },
                 new LeftBorder { Val = BorderValues.Single, Size = 6 },
                 new RightBorder { Val = BorderValues.Single, Size = 6 },
                 new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                 new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
             )
         ));

         // Add header row
         var header = new TableRow();

         header.Append(
             CreateWordCell("ID"),
             CreateWordCell("Name"),
             CreateWordCell("Quantity"),
             CreateWordCell("Price")
         );

         table.Append(header);

         // Add product records
         foreach (var product in products)
         {
            var row = new TableRow();

            row.Append(
                CreateWordCell(product.Id.ToString()),
                CreateWordCell(product.Name),
                CreateWordCell(product.Quantity.ToString()),
                CreateWordCell(product.Price.ToString("F2"))
            );

            table.Append(row);
         }

         body.Append(table);

         mainPart.Document.Save();
      }

      return File(
          stream.ToArray(),
          "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
          "Products.docx"
      );
   }

   private static TableCell CreateWordCell(string value)
   {
      return new TableCell(
          new Paragraph(
              new Run(
                  new Text(value)
              )
          )
      );
   }
}