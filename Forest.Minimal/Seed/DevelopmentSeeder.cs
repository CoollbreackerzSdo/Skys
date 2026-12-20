using System.Security.Claims;
using Forest.Minimal.Account.Models;
using Forest.Minimal.Common.Handlers;
using Forest.Minimal.Movies.Models;
using Forest.Minimal.Payment.Handlers;
using Forest.Minimal.Payment.Models;
using Forest.Minimal.Storage.Helpers;
using Microsoft.AspNetCore.Identity;
using RustfsClient.Abstractions;

namespace Forest.Minimal.Seed;

public sealed class DevelopmentSeeder(
    ForestContext context,
    IRustfsObjectStorageClient storage,
    IHandler<CreateProductRequest, ProductResult> createProduct,
    IPasswordHasher<UserModel> hasher,
    ILogger<DevelopmentSeeder> logger)
{
    private const string PlaceholderPhotoKey = "seed-placeholder.png";
    private const string AdminUserName = "admin";
    private const string AdminEmail = "admin@skys.local";
    private const string AdminPassword = "SkysAdmin2026";

    private static readonly byte[] PlaceholderPhoto = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=");

    private static readonly SampleMovie[] Samples =
    [
        new("Spirited Away", "Chihiro se adentra en un mundo de espíritus y debe encontrar su valentía para salvar a sus padres.", 12.99m),
        new("My Neighbor Totoro", "Dos hermanas descubren a los espíritus del bosque que habitan junto a su nueva casa.", 9.99m),
        new("Princess Mononoke", "Un príncipe maldito viaja hacia el oeste para encontrar la cura y mediar entre humanos y dioses del bosque.", 14.99m),
        new("Howl's Moving Castle", "Una joven curiosa rompe el hechizo de una bruja y encuentra refugio en el castillo ambulante de un mago.", 11.99m),
        new("Castle in the Sky", "Dos niños buscan la ciudad flotante de Laputa mientras escapan de piratas y de un hombre ambicioso.", 8.99m),
        new("Kiki's Delivery Service", "Una joven bruja entra en su año de independencia y monta un servicio de entregas voladoras.", 10.99m),
        new("Ponyo", "Un pez mágico desea convertirse en humana y vive una aventura junto a un niño frente al mar.", 12.99m),
        new("Porco Rosso", "Un piloto convertido en cerdo defiende el Adriático de piratas aéreos con su avión rojo.", 9.99m),
        new("Órbita de papel", "Una joven cartógrafa construye una nave de papel para seguir una señal que aparece cada noche entre las estrellas.", 12.99m),
        new("La última estación", "En un pueblo costero, dos desconocidos coinciden al final de cada invierno y deciden cambiar el rumbo de sus vidas antes de que parta el último tren.", 9.99m),
        new("Medianoche en el museo vacío", "Durante el cierre nocturno, una restauradora descubre que cada sala guarda una pista sobre una obra desaparecida.", 11.99m),
        new("Ritmo de medianoche", "Un técnico de sonido tímido forma una banda improvisada con los músicos que ensayan en el viejo teatro de su barrio.", 8.99m),
        new("El mapa de los sueños", "Dos hermanos encuentran un atlas que dibuja los lugares que imaginan y deben recorrerlo antes de que sus recuerdos se borren.", 12.99m),
        new("La ciudad bajo la lluvia", "Una periodista sigue una serie de mensajes cifrados que conectan pequeños robos con un caso que la ciudad creyó resuelto.", 10.99m),
        new("Viento de sal", "Una capitana hereda un barco de investigación y reúne a su tripulación para encontrar una isla que solo aparece en mapas antiguos.", 11.99m),
        new("Código Aurora", "Cuando una red eléctrica empieza a predecir apagones con exactitud imposible, una ingeniera descubre un mensaje oculto en sus señales.", 13.99m)
    ];

    public async Task SeedAsync(CancellationToken token = default)
    {
        await SeedAdminAsync(token);
        await SeedMoviesAsync(token);
    }

    private async Task SeedAdminAsync(CancellationToken token)
    {
        if (await context.Users.AnyAsync(x => x.UserName == AdminUserName || x.Security.Email == AdminEmail, token))
            return;

        var draft = new UserModel
        {
            UserName = AdminUserName,
            Security = new Security(AdminEmail, string.Empty, Roles.Administrador),
            Details = new Details
            {
                FirstName = "Skys",
                LastName = "Admin"
            }
        };

        var admin = new UserModel
        {
            UserName = AdminUserName,
            Security = draft.Security with { Password = hasher.HashPassword(draft, AdminPassword) },
            Details = draft.Details
        };

        context.Users.Add(admin);
        await context.SaveChangesAsync(token);
        logger.LogInformation("Usuario administrador de desarrollo creado: {UserName}.", AdminUserName);
    }

    private async Task SeedMoviesAsync(CancellationToken token)
    {
        var uploadedPlaceholder = false;

        foreach (var sample in Samples)
        {
            var movie = await context.Movies.FirstOrDefaultAsync(x => x.Name == sample.Name, token);

            if (movie is null)
            {
                if (!uploadedPlaceholder)
                {
                    await using var content = new MemoryStream(PlaceholderPhoto);
                    await storage.UploadAsync(StorageHelper.BucketName, PlaceholderPhotoKey, content, "image/png", PlaceholderPhoto.Length, token);
                    uploadedPlaceholder = true;
                }

                movie = new MovieModel
                {
                    Name = sample.Name,
                    State = MovieState.Broadcast,
                    Detail = new MovieDetail
                    {
                        Photo = PlaceholderPhotoKey,
                        Description = sample.Description
                    }
                };

                context.Movies.Add(movie);
                await context.SaveChangesAsync(token);
            }

            if (await context.Products.AnyAsync(x => x.ElementId == movie.Key, token)) continue;

            var result = await createProduct.HandlerAsync(new CreateProductRequest(movie.Key.Value, sample.Price), token);
            if (!result.IsSuccess)
            {
                logger.LogWarning("No se pudo crear el producto de ejemplo {Movie}.", sample.Name);
                continue;
            }

            logger.LogInformation("Producto de ejemplo creado: {Movie} ({Price} USD).", sample.Name, sample.Price);
        }
    }

    private sealed record SampleMovie(string Name, string Description, decimal Price);
}
