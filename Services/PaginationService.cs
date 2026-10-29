using e_commerce_system.Context;
using e_commerce_system.ExtensionMethods;
using e_commerce_system.IServices;
using e_commerce_system.Models.DTO;
using e_commerce_system.Models.Response;
using e_commerce_system.QueryFilter;
using Microsoft.EntityFrameworkCore;

namespace e_commerce_system.Services
{
	public class PaginationService
	{
		private readonly MainAppDbContet _mainAppDbContet;
		private readonly ICategorieService _categorieService;

		public PaginationService(MainAppDbContet mainAppDbContet, ICategorieService categorieService)
		{
			_mainAppDbContet = mainAppDbContet;
			_categorieService = categorieService;
		}

		public async Task <PageResponse<ProductOutputDTO>>GetAllProduct(ProductQueryFilter filter ,CancellationToken token = default)
		{

			var pageNumber = Math.Max(1, filter.PageNumber);
			var pageSize = Math.Clamp(filter.PageSize, 1, 50);

			var query=_mainAppDbContet.Products.AsNoTracking().AsQueryable();

			query = query.ApplaySearch(filter.Search);

			

			query = query.ApplaySort(string.IsNullOrEmpty( filter.SortBy)?"Name":filter.SortBy) ;

			var Categorie =await _categorieService.GetCategorieByNameAsync(filter.FilterByCatogrie);

			if (Categorie is not null) {

				query = query.ApplayFilterByCategorie(Categorie.ID);
					}

			var totalRecord = await query.CountAsync(token);

			var products = await query
				.ApplayPagination(pageNumber, pageSize)
				.Include(p=>p.Images)
				.Include(P=>P.Categorie)
				.Select(p=>ProductOutputDTO.FromProduct(p))
				.ToListAsync(token);

			return new PageResponse<ProductOutputDTO>
			{
				Data = products,
				PageNumber = pageNumber,
				PageSize = pageSize,
				TotalRecords = totalRecord,
				TotalPages = (int)Math.Ceiling(totalRecord / (double)pageSize)


			};

		}
	
	//KeySet Pagination for Orders
	public async Task<PageOrderResposnse<OrderOutputDTO>> GetMyOrders(int pageSize,Guid UserId,OrderCursor cursor, CancellationToken token = default)
		{

			int pageSizeClamped = Math.Clamp(pageSize, 1, 50);
			var query =_mainAppDbContet.Orders.AsNoTracking()
				.Where(o => o.UserId == UserId);

				if(cursor is not null)
			{
				query =query.Where(o=>o.CreatedAt< cursor.LastOrderDate || (o.CreatedAt == cursor.LastOrderDate && o.ID< cursor.LastOrderId));
			}

			var row= await query.ApplayKeysetPagination(pageSizeClamped).Select(o=>new{
				output=OrderOutputDTO.FromOrder(o),
				o.CreatedAt,
				o.ID
			}
			).ToListAsync(token);
			
			if(row.Count==0)
			{
				return new PageOrderResposnse<OrderOutputDTO>
				{
					Data=new List<OrderOutputDTO>(),
					HasMore=false,
					Cursor=null
				};
			}

			var hasMore=row.Count > pageSizeClamped;
			if(hasMore)
			{
				row.RemoveAt(row.Count-1);
			}
			OrderCursor? nextCursor = null;
				var lastorder=row.LastOrDefault();

				if(hasMore && row.Count>0)
				{
					 nextCursor = new OrderCursor
					{
						LastOrderId=lastorder.ID,
						LastOrderDate=lastorder.CreatedAt
					};
				}
				var Items = row.Select(r => r.output).ToList();
				return new PageOrderResposnse<OrderOutputDTO>
				{Data=Items,
				HasMore=hasMore,
					Cursor= nextCursor
					
				};
				}

public async Task<PageResponse<OrderOutputDTO>> GetAllOrders(OrderQueryFilter filter, CancellationToken token = default)
		{
			var pageNumber=Math.Max(1,filter.PageNumber);
			var pageSize = Math.Clamp(filter.PageSize, 1, 50);

			var query = _mainAppDbContet.Orders.AsNoTracking().AsQueryable();

			query = query.ApplaySearch(filter.Search);

			query = query.ApplaySort(string.IsNullOrEmpty(filter.SortBy) ? "CreatedAt" : filter.SortBy);

			var totalRecord = await query.CountAsync(token);

			var orders = await query
				.ApplayPagination(pageNumber, pageSize)
				.Select(o => OrderOutputDTO.FromOrder(o))
				.ToListAsync(token);

			return new PageResponse<OrderOutputDTO>
			{
				Data = orders,
				PageNumber = pageNumber,
				PageSize = pageSize,
				TotalRecords = totalRecord,
				TotalPages = (int)Math.Ceiling(totalRecord / (double)pageSize)
			};
		}

   

}
}