using Microsoft.Extensions.Caching.Memory;

// Create an instance of MemoryCache
IMemoryCache cache = new MemoryCache(new MemoryCacheOptions { SizeLimit = 1024 });


// Adding an item to the cache with absolute expiration and size
cache.Set("ProductList", new List<string>() { "{Product1}", "{Product2}" }, new MemoryCacheEntryOptions 
    { 
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
        Size = 1 
    });

// Retrieving an item from the cache
    if (!cache.TryGetValue("ProductList", out List<string> productList))
        {
            Console.WriteLine("Cache miss. Fetching data...");

            productList = new List<string> { "Product1", "Product2", "Product3" };

                cache.Set("ProductList", productList, new MemoryCacheEntryOptions 
                    { 
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
                        Size = 1 
                    });
                    Console.WriteLine("Data cached successfully.");

        }
        else
        {
            Console.WriteLine("Cache hit... data retrieved from cache.");
        }
        
    Console.WriteLine($"Cache Data:  {string.Join(", ", productList)}");

    
    // Simulating some delay before checking cache again
    await Task.Delay(2000);
    Console.WriteLine("Checking cache again...");

    // 
    if (cache.TryGetValue("ProductList", out productList))
        {
            Console.WriteLine("Cache hit on second check.");
        }
    else
        {
            Console.WriteLine("Cache miss on second check.");
        }

    // Removing cache entry
    Console.WriteLine("Removing 'ProductList' from cache...");
    cache.Remove("ProductList");

    // Checking cache after removal
    if (!cache.TryGetValue("ProductList", out productList))
        {
                Console.WriteLine("ProductList removed from cache.");
        }
        else
        {
            Console.WriteLine("ProductList still exists in cache.");
        }



    