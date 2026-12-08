
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.DTOs.Common.Pagination;
using MyApi.Models;
using MyApi.Services.Common.Pagination;

namespace MyApi.Controllers;

// All endpoints for the Item entity
//---------------------------------------------------------------------------------------------------------------------------------------------------------------------
// 1. GET - ALLE ITEMS OPHALEN
// 2. GET - ITEM OPHALEN OP ID
// 3. POST - NIEUW ITEM AANMAKEN
// 4. PUT - BESTAAND ITEM AANPASSEN
// 5. DELETE - ITEM VERWIJDEREN
//---------------------------------------------------------------------------------------------------------------------------------------------------------------------




[ApiController]
public class ItemController : ControllerBase
{
    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    // DATABASECONTEXT

    private readonly AppDbContext _context;
    private readonly IPaginationService _paginationService;

    public ItemController(AppDbContext context, IPaginationService paginationService)
    {
        _context = context;
        _paginationService = paginationService;
    }

    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    // 1. GET - ALLE ITEMS OPHALEN
    // GET /api/v2/item

    [HttpGet]
    [Route("api/v2/item")]
    [ProducesResponseType(typeof(PaginatedResponse<Item>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetItems(
        [FromQuery] PaginationParams paginationParams,
        CancellationToken cancellationToken)
    {
        var items = await _paginationService.PaginateAsync(
            _context.item.AsNoTracking().OrderBy(item => item.Id),
            paginationParams,
            cancellationToken);

        return Ok(items);
    }

    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    // 2. GET - ITEM OPHALEN OP ID
    // GET /api/v2/item/{id}

    [HttpGet]
    [Route("api/v2/item/{id}")]
    public async Task<IActionResult> GetItemById(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var item = await _context.item.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        return Ok(item);
    }

    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    // 3. POST - NIEUW ITEM AANMAKEN
    // POST /api/v2/item

    [HttpPost]
    [Route("api/v2/item")]
    public async Task<IActionResult> Create([FromBody] Item newItem)
    {
        if (newItem == null)
        {
            return BadRequest();
        }

        _context.item.Add(newItem);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetItemById),
            new { id = newItem.Id },
            newItem
        );
    }

    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    // 4. PUT - BESTAAND ITEM AANPASSEN
    // PUT /api/v2/item/{id}

    [HttpPut]
    [Route("api/v2/item/{id}")]
    public async Task<IActionResult> UpdateItem(int id, [FromBody] Item updatedItem)
    {
        if (id <= 0 || updatedItem == null || id != updatedItem.Id)
        {
            return BadRequest();
        }

        var existingItem = await _context.item.FindAsync(id);

        if (existingItem == null)
        {
            return NotFound();
        }

        // Update de eigenschappen van het bestaande item
        existingItem.Code = updatedItem.Code;
        existingItem.Description = updatedItem.Description;
        existingItem.Barcode = updatedItem.Barcode;
        existingItem.Model_Number = updatedItem.Model_Number;
        existingItem.Commodity_Code = updatedItem.Commodity_Code;
        existingItem.Unit_Weight = updatedItem.Unit_Weight;
        existingItem.Item_Line_Id = updatedItem.Item_Line_Id;
        existingItem.Item_Group_Id = updatedItem.Item_Group_Id;
        existingItem.Item_Type_Id = updatedItem.Item_Type_Id;
        existingItem.Min_Purchase_Qty = updatedItem.Min_Purchase_Qty;
        existingItem.Case_Size = updatedItem.Case_Size;
        existingItem.Packaging_Type = updatedItem.Packaging_Type;
        existingItem.Order_Multiple = updatedItem.Order_Multiple;
        existingItem.Supplier_Id = updatedItem.Supplier_Id;
        existingItem.Supplier_Sku = updatedItem.Supplier_Sku;
        existingItem.Updated_At = DateTime.UtcNow;

        _context.item.Update(existingItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    // 5. DELETE - ITEM VERWIJDEREN
    // DELETE /api/v2/item/{id}

    [HttpDelete]
    [Route("api/v2/item/{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var item = await _context.item.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        _context.item.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    // 6. GERELATEERDE GEGEVENS

    // TODO: GET /api/v2/item/{id}/inventory
    // Voorraadgegevens van een item ophalen.

    // TODO: GET /api/v2/item/{id}/inventory/totals
    // Totale voorraadgegevens van een item ophalen.
}
