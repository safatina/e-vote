namespace EVote.Models;

public class Product
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int BallotQty { get; set; } // jumlah vote yang didapat per 1 produk

    public VotingEvent? Event { get; set; }
}
