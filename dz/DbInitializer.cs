using Microsoft.EntityFrameworkCore;

namespace dz;

public static class DbInitializer
{
    public static void Initialize(GymDbContext context)
    {
        context.Database.EnsureCreated();

        var gym1 = context.Gyms.Include(g => g.Members).FirstOrDefault(g => g.Id == 1);
        var gym2 = context.Gyms.Include(g => g.Members).FirstOrDefault(g => g.Id == 2);
        var gym3 = context.Gyms.Include(g => g.Members).FirstOrDefault(g => g.Id == 3);

        var member1 = context.Members.FirstOrDefault(m => m.Id == 1);
        var member2 = context.Members.FirstOrDefault(m => m.Id == 2);
        var member3 = context.Members.FirstOrDefault(m => m.Id == 3);

        if (gym1 != null && member1 != null && !gym1.Members.Contains(member1))
        {
            gym1.Members.Add(member1);
        }

        if (gym1 != null && member2 != null && !gym1.Members.Contains(member2))
        {
            gym1.Members.Add(member2);
        }

        if (gym2 != null && member2 != null && !gym2.Members.Contains(member2))
        {
            gym2.Members.Add(member2);
        }

        if (gym2 != null && member3 != null && !gym2.Members.Contains(member3))
        {
            gym2.Members.Add(member3);
        }

        if (gym3 != null && member1 != null && !gym3.Members.Contains(member1))
        {
            gym3.Members.Add(member1);
        }

        context.SaveChanges();
    }
}
