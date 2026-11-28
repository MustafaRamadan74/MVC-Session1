# MVC Session 1 Demo

ASP.NET Core MVC demo based on the session screenshots. Open `C48MVCSession01.sln` in Visual Studio with the .NET 9 SDK, or run:

```bash
dotnet run --project C48MVCSession01
```

Use the URL printed in the terminal, followed by one of these paths:

| Path | Example |
| --- | --- |
| `/Test` | Products view |
| `/Test/GetProducts` | List of products as JSON |
| `/Test/GetProductById/-1` | Bad Request (400) |
| `/Test/GetProductById/0` | Redirect to Index |
| `/Test/GetProductById/5` | Not Found (404) |
| `/Test/GetProductById/10` | Product as JSON |
| `/Test/RedirectAction` | Redirect |
| `/Test/FileAction` | Download a sample PDF |
| `/Test/json` | JSON action |
| `/Test/ProductCode/10` | Route constraint and model binding |
| `/Test/Search?Term=laptop&MinPrice=100&Page=1` | Complex model binding (inspect `filter` in the debugger) |
| `/Test/GetById?id=1&id2=2` | Query-string binding |

`RequestTimmingMiddleware` writes the request path and elapsed time to the console.

The screenshots show different moments while the demo was being written. Distinct routes were added to the actions so they work together after the controller-level `[Route("Test")]` was introduced. The screenshots do not show the entire list of products, the complete redirect URL, or the content of `Linq.Pdf`; the second product, redirect destination and sample PDF are placeholders. The simple Index and Search views were added so the shown `View()` calls have a page to render.
