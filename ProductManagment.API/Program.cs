using ProductManagment.API.Features.ProductManagment.DiscountProduct;
using ProductManagment.API.Features.ProductManagment.GetProduct;
using ProductManagment.API.Features.ProductManagment.GetProducts;
using ProductManagment.API.Features.ProductManagment.Repo;
using ProductManagment.API.Features.ProductManagment.UpdateProductPrice;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Design Decision - Added as singleton to reflect a db access layer 
builder.Services.AddSingleton<ProductRepository>();

/*Design Decision - Added without an interface because there is no alternate behaviour to use polymorphism on. 
 Downside is that can't mock for tests but with the domain using business objects for core behaviour, which mitigates this impact.  
*/
builder.Services.AddScoped<GetProductsService>();
builder.Services.AddScoped<GetProductService>();
builder.Services.AddScoped<DiscountProductService>();
builder.Services.AddScoped<UpdateProductPriceService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();        
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();