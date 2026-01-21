namespace Backend.DTOs
{
    public class BeerUpdateDto
    {
        public int BeerId { get; set; }
        public string Name { get; set; }
        public decimal Alcohol { get; set; }
        public int BrandId { get; set; }
    }
}
