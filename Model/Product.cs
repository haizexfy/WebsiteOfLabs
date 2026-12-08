namespace WebsiteOfLabs.Model;

public class Product
{
  public int Id { get; set; }
  [System.ComponentModel.DataAnnotations.Required]
  [System.ComponentModel.DataAnnotations.StringLength(100)]
  public string Name { get; set; } = "";

  [System.ComponentModel.DataAnnotations.Range(0, int.MaxValue)]
  public int Quantity { get; set; }

  [System.ComponentModel.DataAnnotations.Range(0, double.MaxValue)]
  public double Price { get; set; }
}
