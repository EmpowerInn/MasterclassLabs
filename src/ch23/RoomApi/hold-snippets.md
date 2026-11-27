# Chapter 23 — Going further

```csharp
app.MapPost("/api/rooms/{id:int}/hold", (int id) =>
    id is >= 100 and < 1000
        ? Results.Ok(new { id, held = true })
        : Results.BadRequest(new { error = "Unknown room" }));
```

```javascript
async function hold(id) {
  const response = await fetch(`/api/rooms/${id}/hold`, { method: "POST" });
  const body = await response.json();
  if (!response.ok) throw new Error(body.error);
  return body;
}
```
