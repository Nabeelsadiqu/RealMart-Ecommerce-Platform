using Realmart.Api.Models;

namespace Realmart.Api.Services
{
    public interface IProductService
    {
        ProductSearchResponse SearchProducts(ProductSearchRequest request);
        Product? GetProductById(int id);
        List<Product> GetRelatedProducts(int productId, int count = 4);
        List<string> GetCategories();
    }

    public class ProductService : IProductService
    {
        private readonly List<Product> _products;

        public ProductService()
        {
            _products = GenerateMockProducts();
        }

        public ProductSearchResponse SearchProducts(ProductSearchRequest request)
        {
            var query = _products.AsQueryable();

            // Apply search term filter
            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                query = query.Where(p => p.Name.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                        p.Description.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase));
            }

            // Apply category filter
            if (!string.IsNullOrEmpty(request.Category))
            {
                query = query.Where(p => p.Category.Equals(request.Category, StringComparison.OrdinalIgnoreCase));
            }

            // Apply price range filter
            if (request.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= request.MinPrice.Value);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= request.MaxPrice.Value);
            }

            var totalCount = query.Count();
            var products = query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new ProductSearchResponse
            {
                Products = products,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        public List<Product> GetRelatedProducts(int productId, int count = 4)
        {
            var product = GetProductById(productId);
            if (product == null) return new List<Product>();

            return _products
                .Where(p => p.Id != productId && p.Category == product.Category)
                .Take(count)
                .ToList();
        }

        public List<string> GetCategories()
        {
            return _products.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        }

        private List<Product> GenerateMockProducts()
        {
            return new List<Product>
            {
                new Product { 
                    Id = 1, 
                    Name = "Sony WH-1000XM4 Wireless Headphones", 
                    Price = 349.99m, 
                    Category = "Electronics", 
                    ImageUrl = "https://m.media-amazon.com/images/I/61oqO1AMbdL._SY450_.jpg", 
                    IsInStock = true, 
                    Description = "Industry-leading noise cancellation with 30-hour battery life. Features touch controls, voice assistant support, and exceptional sound quality for immersive audio experience."
                },
                new Product { 
                    Id = 2, 
                    Name = "Apple iPhone 17 Pro ", 
                    Price = 134900m, 
                    Category = "Accessories", 
                    ImageUrl = "https://m.media-amazon.com/images/I/71JGCn1z1TL._SX679_.jpg", 
                    IsInStock = true, 
                    Description = "Premium protective case with MagSafe compatibility. Military-grade drop protection, scratch-resistant coating, and precise cutouts for all ports and buttons."
                },
                new Product { 
                    Id = 3, 
                    Name = "Breville Precision Brewer", 
                    Price = 299.99m, 
                    Category = "Appliances", 
                    ImageUrl = "https://m.media-amazon.com/images/I/41IXO8wLb+L._SY300_SX300_QL70_FMwebp_.jpg", 
                    IsInStock = true, 
                    Description = "Professional-grade coffee maker with customizable brew settings. Gold tone temperature control, 12-cup capacity, and automatic start feature for perfect coffee every time."
                },
                new Product { 
                    Id = 4, 
                    Name = "Nike Air Zoom Pegasus 39", 
                    Price = 129.99m, 
                    Category = "Sports", 
                    ImageUrl = "https://m.media-amazon.com/images/I/81BnRRI1A4L._AC_UL480_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Responsive running shoes with Zoom Air cushioning. Breathable mesh upper, durable rubber outsole, and enhanced support for long-distance running on various surfaces."
                },
                new Product { 
                    Id = 5, 
                    Name = "Rain Design mStand Laptop Stand", 
                    Price = 99.99m, 
                    Category = "Accessories", 
                    ImageUrl = "https://m.media-amazon.com/images/I/51n4xkp3tWL._SX450_.jpg", 
                    IsInStock = true, 
                    Description = "Aluminum laptop stand with optimal viewing height. Improves posture, enhances cooling, and features cable management for a clean workspace setup."
                },
                new Product { 
                    Id = 6, 
                    Name = "Logitech G502 Hero Gaming Mouse", 
                    Price = 79.99m, 
                    Category = "Electronics", 
                    ImageUrl = "https://m.media-amazon.com/images/I/4189N8RLVYL._SY300_SX300_QL70_FMwebp_.jpg", 
                    IsInStock = true, 
                    Description = "High-performance gaming mouse with 25K DPI sensor. 11 programmable buttons, adjustable weights, and RGB lighting with customizable profiles for competitive gaming."
                },
                new Product { 
                    Id = 7, 
                    Name = "Lululemon The Reversible Mat", 
                    Price = 88.00m, 
                    Category = "Sports", 
                    ImageUrl = "https://m.media-amazon.com/images/I/61+J--H8kHL._AC_UL480_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "5mm premium yoga mat with dual-sided texture. Excellent grip when wet, antimicrobial treatment, and aligned markings for proper pose positioning during practice."
                },
                new Product { 
                    Id = 8, 
                    Name = "Vitamix 5200 Blender", 
                    Price = 449.99m, 
                    Category = "Appliances", 
                    ImageUrl = "https://m.media-amazon.com/images/I/71SwPHuwR-L._SX425_.jpg", 
                    IsInStock = false, 
                    Description = "Professional-grade blender with 2.2 HP motor. Variable speed control, thermal protection system, and self-cleaning capability for smoothies, soups, and frozen desserts."
                },
                new Product { 
                    Id = 9, 
                    Name = "Zebronics 2-in-1 Wireless Charger Pad", 
                    Price = 39.99m, 
                    Category = "Electronics", 
                    ImageUrl = "https://m.media-amazon.com/images/I/71VBkV4+9KL._SX425_.jpg", 
                    IsInStock = true, 
                    Description = "Fast wireless charging pad with LED indicator. Compatible with Qi-enabled devices, non-slip surface, and compact design for home or office use."
                },
                new Product { 
                    Id = 10, 
                    Name = "Herschel Settlement Backpack", 
                    Price = 89.99m, 
                    Category = "Accessories", 
                    ImageUrl = "https://m.media-amazon.com/images/I/71iz9A9r5-L._SX679_.jpg", 
                    IsInStock = true, 
                    Description = "Classic backpack with modern functionality. Laptop sleeve, front pocket with hidden zipper, and ergonomic shoulder straps for comfortable daily carry."
                },
                new Product { 
                    Id = 11, 
                    Name = "Wilson Pro Staff Tennis Racket", 
                    Price = 249.99m, 
                    Category = "Sports", 
                    ImageUrl = "https://m.media-amazon.com/images/I/61uQ4CXGMhL._SX425_.jpg", 
                    IsInStock = true, 
                    Description = "Professional tennis racket with carbon fiber construction. Precision string pattern, vibration dampening technology, and optimal balance for control and power."
                },
                new Product { 
                    Id = 12, 
                    Name = "PHILIPS Air Fryer", 
                    Price = 129.99m, 
                    Category = "Appliances", 
                    ImageUrl = "https://m.media-amazon.com/images/I/31yUzU5r4oL._SY300_SX300_QL70_FMwebp_.jpg", 
                    IsInStock = true, 
                    Description = "5.5-quart air fryer with 5-in-1 functionality. Max Crisp technology, dehydrate function, and easy-clean basket for healthier fried food alternatives."
                },
                new Product { 
                    Id = 13, 
                    Name = "Apple Watch Ultra 2", 
                    Price = 399.99m, 
                    Category = "Electronics", 
                    ImageUrl = "https://m.media-amazon.com/images/I/51fYrivpoOL._SX342_SY445_QL70_FMwebp_.jpg", 
                    IsInStock = true, 
                    Description = "Advanced smartwatch with blood oxygen monitoring. Always-On Retina display, GPS + Cellular, and comprehensive fitness tracking with emergency SOS features."
                },
                new Product { 
                    Id = 14, 
                    Name = "Hydro Flask Water Bottle 32oz", 
                    Price = 44.95m, 
                    Category = "Sports", 
                    ImageUrl = "https://m.media-amazon.com/images/I/61JEB+cGneL._SY879_.jpg", 
                    IsInStock = true, 
                    Description = "Insulated stainless steel water bottle with TempShield. Keeps drinks cold for 24 hours or hot for 12 hours, wide mouth for easy filling, and durable powder coat."
                },
                new Product { 
                    Id = 15, 
                    Name = "IKEA Tertial Work Lamp", 
                    Price = 29.99m, 
                    Category = "Accessories", 
                    ImageUrl = "https://m.media-amazon.com/images/I/71SinW6JDQL._AC_UL480_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Adjustable desk lamp with clamp base. Flexible gooseneck design, energy-efficient LED bulb included, and multiple positioning options for optimal task lighting."
                },
                new Product { 
                    Id = 16, 
                    Name = "Panasonic Microwave Oven", 
                    Price = 149.99m, 
                    Category = "Appliances", 
                    ImageUrl = "https://m.media-amazon.com/images/I/81oMBpLDSLL._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "1.2 cu.ft. countertop microwave with inverter technology. Even cooking results, sensor cooking options, and eco mode for energy efficiency in compact kitchens."
                },
                new Product { 
                    Id = 17, 
                    Name = "Samsung Galaxy Tab S9", 
                    Price = 799.99m, 
                    Category = "Electronics", 
                    ImageUrl = "https://m.media-amazon.com/images/I/71O5U+2PKWL._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "11-inch AMOLED tablet with S Pen included. 120Hz refresh rate, 5G connectivity, and DeX mode for desktop-like productivity experience on the go."
                },
                new Product { 
                    Id = 18, 
                    Name = "Spalding NBA Street Basketball", 
                    Price = 29.99m, 
                    Category = "Sports", 
                    ImageUrl = "https://m.media-amazon.com/images/I/71ISZ0leC1L._AC_UL480_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Official size 7 basketball with deep channel design. Durable composite leather, excellent grip, and consistent bounce for indoor and outdoor court play."
                },
                new Product { 
                    Id = 19, 
                    Name = "iOttie Easy One Touch Phone Mount", 
                    Price = 24.99m, 
                    Category = "Accessories", 
                    ImageUrl = "https://m.media-amazon.com/images/I/61XzOG9rAwL._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Dashboard phone mount with one-touch mechanism. Strong suction cup, adjustable viewing angles, and compatible with all smartphone sizes up to 7 inches."
                },
                new Product { 
                    Id = 20, 
                    Name = "Cuisinart 2-Slice Toaster", 
                    Price = 79.99m, 
                    Category = "Appliances", 
                    ImageUrl = "https://m.media-amazon.com/images/I/41zqGCVxagL._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Stainless steel toaster with 7 shade settings. Extra-wide slots for bagels, defrost and reheat functions, and high-lift lever for safe retrieval."
                },
                new Product { 
                    Id = 21, 
                    Name = "Razer BlackWidow V4 Keyboard", 
                    Price = 189.99m, 
                    Category = "Electronics", 
                    ImageUrl = "https://m.media-amazon.com/images/I/61-w78C50nL._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Mechanical gaming keyboard with Razer Green switches. Per-key RGB lighting, dedicated macro keys, and plush wrist rest for extended gaming sessions."
                },
                new Product { 
                    Id = 22, 
                    Name = "Bowflex SelectTech Dumbbells", 
                    Price = 399.99m, 
                    Category = "Sports", 
                    ImageUrl = "https://m.media-amazon.com/images/I/51RCPRgChnL._AC_UL480_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Adjustable dumbbell set from 5 to 52.5 pounds. Space-saving design, dial system for quick weight changes, and durable construction for home gym workouts."
                },
                new Product { 
                    Id = 23, 
                    Name = "Groovemade Walnut Monitor Stand", 
                    Price = 149.99m, 
                    Category = "Accessories", 
                    ImageUrl = "https://m.media-amazon.com/images/I/71HvBUzAydL._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = false, 
                    Description = "Solid walnut monitor stand with built-in storage. Cable management system, premium felt lining, and elevated design for improved workspace ergonomics."
                },
                new Product { 
                    Id = 24, 
                    Name = "Dyson Hair Styler Complete Set", 
                    Price = 599.99m, 
                    Category = "Appliances", 
                    ImageUrl = "https://m.media-amazon.com/images/I/51esWrsgC6L._AC_UL480_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Powerful cordless vacuum with intelligent suction. LCD screen showing performance metrics, 60-minute runtime, and whole-machine filtration system."
                },
                new Product { 
                    Id = 25, 
                    Name = "Bose QuietComfort Earbuds", 
                    Price = 279.99m, 
                    Category = "Electronics", 
                    ImageUrl = "https://m.media-amazon.com/images/I/61qIEvCy6+L._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "True wireless earbuds with noise cancellation technology. 6-hour battery life, wireless charging case, and secure StayHear Max tips for all-day comfort."
                },
                new Product { 
                    Id = 26, 
                    Name = "GoPro HERO12 Camera", 
                    Price = 399.99m, 
                    Category = "Electronics", 
                    ImageUrl = "https://m.media-amazon.com/images/I/61wsvCGXqnL._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Action camera with 5.3K video stabilization. HyperSmooth 6.0, waterproof to 33ft, and enhanced low-light performance for adventure photography."
                },
                new Product { 
                    Id = 27, 
                    Name = "KitchenAid Stand Mixer", 
                    Price = 429.99m, 
                    Category = "Appliances", 
                    ImageUrl = "https://m.media-amazon.com/images/I/51ZjhSjQQPL._AC_UY327_FMwebp_QL65_.jpg", 
                    IsInStock = false, 
                    Description = "5-quart stand mixer with 10-speed control. Tilt-head design, planetary mixing action, and multiple attachment options for baking and cooking tasks."
                },
                new Product { 
                    Id = 28, 
                    Name = "Adidas Ultraboost 22 Shoes", 
                    Price = 189.99m, 
                    Category = "Sports", 
                    ImageUrl = "https://m.media-amazon.com/images/I/81ae3Guyz2L._AC_UL480_FMwebp_QL65_.jpg", 
                    IsInStock = true, 
                    Description = "Energy-return running shoes with Boost midsole. Primeknit upper, Torsion Spring system, and Continental Rubber outsole for superior grip and comfort."
                }
            };
        }
    }
}