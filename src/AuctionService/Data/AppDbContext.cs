
using AuctionService.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
	public DbSet<Auction> Auctions { get; set; }
}
