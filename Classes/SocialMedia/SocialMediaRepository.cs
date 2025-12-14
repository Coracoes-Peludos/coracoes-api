using CoracoesPeludos.Classes.Ong.Commands;
using CoracoesPeludos.Configs;
using CoracoesPeludos.Enums;

using Microsoft.EntityFrameworkCore;

namespace CoracoesPeludos.Classes.SocialMedia;

public class SocialMediaRepository(CoracoesPeludosDbContext context)
    : ISocialMediaRepository
{
    public async Task<SocialMediaClass?> GetByIdAsync(Guid id)
    {
        return await context.SocialMedias
            .FirstOrDefaultAsync(x => x.Id == id && x.Excluded == false);
    }

    public async Task CreateOrUpdateByCommand(
        List<SocialCommand> cmdSocials,
        Guid entityId,
        EntityTypeEnum entityType)
    {
        var existingSocials = await context.SocialMedias
            .Where(s => (entityType == EntityTypeEnum.ONG && s.OngId == entityId) ||
                        (entityType == EntityTypeEnum.FILIAL_ONG && s.OngBranchesId == entityId))
            .ToListAsync();

        foreach (var cmd in cmdSocials)
        {
            var existing = existingSocials
                .FirstOrDefault(s => s.Name.Equals(cmd.Name, StringComparison.CurrentCultureIgnoreCase));

            if (existing != null)
            {
                existing.Link = cmd.Link;
                existing.Updated = DateTime.UtcNow;
            }
            else
            {
                var newSocial = new SocialMediaClass
                {
                    Name = cmd.Name,
                    Link = cmd.Link,
                    OngId = entityType == EntityTypeEnum.ONG ? entityId : null,
                    OngBranchesId = entityType == EntityTypeEnum.FILIAL_ONG ? entityId : null,
                };

                await context.SocialMedias.AddAsync(newSocial);
            }
        }

        var namesFromCmd = cmdSocials.Select(s => s.Name.ToLower()).ToHashSet();
        foreach (var social in existingSocials.Where(social => !namesFromCmd.Contains(social.Name.ToLower())))
        {
            social.Excluded = true;
            social.Updated = DateTime.UtcNow;
        }

        await context.SaveChangesAsync();
    }


    public async Task<SocialMediaClass> CreateAsync(SocialMediaClass socialMediaClass)
    {
        context.SocialMedias.Add(socialMediaClass);
        await context.SaveChangesAsync();
        return socialMediaClass;
    }

    public async Task<SocialMediaClass?> CreateWithEntityAsync(Guid? entityId, SocialMediaClass obj)
    {
        var entity = await context.Organizations.FirstOrDefaultAsync(e => e.Id == entityId);
        if (entity == null)
        {
            return null;
        }

        await context.SocialMedias.AddAsync(obj);
        await context.SaveChangesAsync();
        return obj;
    }

    public async Task<SocialMediaClass?> UpdateAsync(Guid? id, SocialMediaClass obj)
    {
        var existingSocialMedia = await context.SocialMedias.FindAsync(id);
        if (existingSocialMedia == null)
        {
            return null;
        }

        context.Entry(existingSocialMedia).CurrentValues.SetValues(obj);
        await context.SaveChangesAsync();

        return existingSocialMedia;
    }

    public async Task<SocialMediaClass?> DeleteLogicalAsync(Guid id, string updatedBy = "")
    {
        var existingSocialMedia = await context.SocialMedias.FindAsync(id);
        if (existingSocialMedia == null)
        {
            return null;
        }

        existingSocialMedia.Excluded = true;
        existingSocialMedia.Updated = DateTime.Now;
        existingSocialMedia.UpdateBy = updatedBy;

        await context.SaveChangesAsync();
        return existingSocialMedia;
    }

    public Task CreateByCommand(List<SocialCommand> cmdSocials, Guid ondId, EntityTypeEnum entityType)
    {
        throw new NotImplementedException();
    }
}
