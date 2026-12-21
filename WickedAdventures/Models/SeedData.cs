using Microsoft.EntityFrameworkCore;
using WickedAdventures.Data;

namespace WickedAdventures.Models
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new WickedAdventuresContext(
                serviceProvider.GetRequiredService<DbContextOptions<WickedAdventuresContext>>());

            SeedAdventureTypes(context);

        }

        private static void SeedAdventureTypes(WickedAdventuresContext context)
        {
            var defaultTypes = new[]
            {
        new AdventureType
        {
            Name = "Risky Rollercoaster",
            Description = "Our Most popular attraction, this has a special Halloween theme. Guaranteed to scare you !!",
            Price = 5.00m
        },
        new AdventureType
        {
            Name = "Zipline",
            Description = "Fly high above the haunted forest on a breathtaking zipline adventure.",
            Price = 10.00m
        },
        new AdventureType
        {
            Name = "Kayaking",
            Description = "Navigate spooky water routes and avoid the Ghost ship.",
            Price = 25.00m
        },
        new AdventureType
        {
            Name = "Orienteering",
            Description = "Test your navigation skills as you explore trails and checkpoints throughout the park.",
            Price = 5.00m
        },
        new AdventureType
        {
            Name = "Haunted Hill Walking",
            Description = "Haunted Hillwalking in a spooky forest to Dracula's castle.",
            Price = 8.00m
        },
        new AdventureType
        {
            Name = "Rock Climbing",
            Description = "Challenge yourself on climbing walls suitable for beginners and experienced climbers.",
            Price = 15.00m
        },
        new AdventureType
        {
            Name = "Sea Swimming",
            Description = "Enjoy supervised open-water swimming in a safe and exciting environment.",
            Price = 8.00m
        },
        new AdventureType
        {
            Name = "Archery",
            Description = "You get to shoot at Ghosts!!.",
            Price = 10.00m
        },
        new AdventureType
        {
            Name = "Mountain Biking",
            Description = "Ride challenging trails and experience the excitement of off-road cycling.",
            Price = 20.00m
        }
    };

            var existingNames = context.AdventureType
                .Select(a => a.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var missing = defaultTypes
                .Where(a => !existingNames.Contains(a.Name))
                .ToList();

            if (!missing.Any())
            {
                return;
            }

            context.AdventureType.AddRange(missing);
            context.SaveChanges();
        }

    }
}
