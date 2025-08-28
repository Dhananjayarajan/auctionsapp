
using AuctionService.Data;
using AuctionService.DTOs;
using AuctionService.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Controllers;

[ApiController]
[Route("api/auctions")]
public class AuctionsController(AppDbContext context, IMapper mapper) : ControllerBase
{
	[HttpGet]
	public async Task<ActionResult<List<AuctionDto>>> GetAllAuctions()
	{
		var auctions = await context.Auctions
			.Include(x => x.Item)
			.OrderBy(x => x.Item.Make)
			.ToListAsync();

		return mapper.Map<List<AuctionDto>>(auctions);
	}

	[HttpGet("{id}")]
	public async Task<ActionResult<AuctionDto>> GetAuctionById(Guid id)
	{
		var auction = await context.Auctions
			.Include(x => x.Item)
			.FirstOrDefaultAsync(x => x.Id == id);

		if (auction == null) return NotFound();

		return mapper.Map<AuctionDto>(auction);
	}

	[HttpPost]

	public async Task<ActionResult<AuctionDto>> CreateAuction(CreateAuctionDto auctionDto)
	{
		var auction = mapper.Map<Auction>(auctionDto);

		auction.Seller = "test";

		context.Auctions.Add(auction);

		var result = await context.SaveChangesAsync() > 0;

		if (!result) return BadRequest("Could not save changed to db");

		return CreatedAtAction(nameof(GetAuctionById), new { auction.Id }, mapper.Map<AuctionDto>(auction));

	}

	[HttpPut("{id}")]
	public async Task<ActionResult> UpdateAuction(Guid Id, UpdateAuctionDto updateAuctionDto)
	{
		var auction = await context.Auctions.Include(x => x.Item)
			.FirstOrDefaultAsync(x => x.Id == Id);

		if (auction == null) return NotFound();

		auction.Item.Make = updateAuctionDto.Make ?? auction.Item.Make;
		auction.Item.Model = updateAuctionDto.Model ?? auction.Item.Model;
		auction.Item.Color = updateAuctionDto.Color ?? auction.Item.Color;
		auction.Item.Milage = updateAuctionDto.Milage ?? auction.Item.Milage;
		auction.Item.Year = updateAuctionDto.Year ?? auction.Item.Year;

		var result = await context.SaveChangesAsync() > 0;
		if (result) return Ok();

		return BadRequest();
	}

	[HttpDelete("{id}")]

	public async Task<ActionResult> DeleteAuction(Guid id)
	{
		var auction = await context.Auctions.FindAsync(id);

		if (auction == null) return NotFound("There is no such auction with the requested id");

		context.Auctions.Remove(auction);

		var result = await context.SaveChangesAsync() > 0;
		if (!result) return BadRequest("Could not save changed to db");

		return Ok();

	}

}



