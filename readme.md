# SKF Product Assistant

## Overview
Azure Function to answer product queries using Azure OpenAI and JSON datasheets. Caches with Redis.

## Setup
1. Install .NET 8, Azure Functions Core Tools.
2. Add appsettings.json with credentials.
3. Place 6205.json and 6205 N.json in bin/Debug/net8.0.
4. Run: `func start` or press F5
5. Test: POST to http://localhost:7075/api/ProductQuery with body "What is the width of 6205?"
   Or GET with http://localhost:7075/api/ProductQuery?query=What is the Outside diameter of 6205 N

## Architecture
- OpenAIService: Parses query.
- DatasheetService: Loads/looks up JSON.
- CacheService: Redis caching.
- Function: HTTP handler.
