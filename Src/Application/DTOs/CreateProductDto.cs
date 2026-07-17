namespace Product_Management.Application.DTOs;

public class CreateProductDto
{
    public string ProductName { get; set; } = string.Empty;

    public string CreatedBy { get; set; } = string.Empty;
    public string ModifiedBy { get; set; } = string.Empty;
    public DateTime ModifiedOn { get; set; } 
     
    
}