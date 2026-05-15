# MSFD IMemoryCache Lab

## Overview

This is a .NET 10.0 Console Application built for the Microsoft Performance Optimization and Scalability course as part of the Microsoft Full-Stack Certification track. This C# console application demonstrates the use of the in-memory cache (IMemoryCache) for storing, retrieving, and removing data at runtime. The project is designed as a lab exercise to show how caching can improve application performance and resource management.

## Features

✅ Demonstrates IMemoryCache usage in C#
✅ Setting, retrieving, and removing cache entries
✅ Simple, clear code structure for educational purposes

## Getting Started

1. Clone the repository or download the source code.
2. Open the folder in Visual Studio or your preferred C# IDE.
3. Restore required packages (if prompted).
4. Build and run the application:

   ```sh
   dotnet run
   ```

5. Observe the console output:
   - Shows cache hit/miss
   - Displays cached data
   - Confirms cache removal

## Project Structure

```
MSFD_IMemoryCache/
│
├─ Program.cs            # Main entry point, cache demo logic
├─ MSFD_IMemoryCache.csproj
└─ bin/, obj/            # Build outputs
```

## Key Concepts Demonstrated

• In-memory caching: Store and retrieve data efficiently during application runtime.
• Cache expiration: Entries expire after a set time (AbsoluteExpirationRelativeToNow).
• Cache removal: Demonstrates removing entries and handling cache misses.

## Usage

• The application adds a product list to the cache.
• It checks for the cached data, simulates a cache miss, and repopulates the cache if needed.
• It removes the cache entry and verifies removal.

## About

.NET 10.0 console application built for the Microsoft Back-End Development course as part of the Microsoft Full-Stack Developer Certification track. This project demonstrates in-memory caching—an essential skill for full-stack software developers building performant applications.

## Author

Daisy Viruet-Allen (boricua007)
GitHub: [https://github.com/boricua007](https://github.com/boricua007)
