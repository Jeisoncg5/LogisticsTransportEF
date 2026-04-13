# LogisticsTransportEF

Proyecto base en C# + Entity Framework Core + Pomelo para MySQL, generado a partir del archivo `schema_mysql.sql`.

## Qué incluye

- 68 entidades EF Core
- 68 configuraciones `IEntityTypeConfiguration`
- `AppDbContext`
- `AppDbContextDesignTimeFactory`
- `MySqlVersionResolver`
- archivos `appsettings.json` y `appsetting.json`

## Estructura

- `src/modules/schema/Infrastructure/entity`
- `src/shared/context`
- `src/shared/helpers`

## Comandos sugeridos

```bash
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialSchema
dotnet ef database update
```

## Notas importantes

Las siguientes columnas quedaron como propiedades escalares porque el SQL no define una llave foránea explícita:

- person_transport.relation_type_id no trae FK en el SQL
- loads.status_id no trae FK en el SQL
- trips.status_id no trae FK en el SQL
- payments.payment_type_id no trae FK en el SQL
- chat_rooms.last_uid no trae FK en el SQL
- credit_transactions.reference_id parece ser una referencia genérica

## Recomendación

Antes de correr la migración, revisa si quieres convertir algunas de esas columnas en relaciones reales.
