using System.Collections.Specialized;
using MiniHttpServer.Abstraction;
using MiniHttpServer.Domain.Entities;
using MiniHttpServer.Domain.Entities.Relations;
using MiniHttpServer.HtmlTemplating.Abstractions;

namespace MiniHttpServer.Services;

public class CardModalService(
    ICardRepository repository, 
    IHtmlTemplateRenderer render) : ICardModalService
{
    

    public async Task<string> GetModal(NameValueCollection query)
    {
        var slug = query["slug"];
        
        if (string.IsNullOrWhiteSpace(slug)) 
            return "";

        var card = await repository.GetEntityBySlugAsync<CardEntity>(slug);
        if (card is null) return "";

        var type = card.CardTypeId.HasValue
            ? await repository.GetByIdAsync<CardTypeEntity>(card.CardTypeId.Value)
            : null;

        var rarity = card.RarityId.HasValue
            ? await repository.GetByIdAsync<RarityEntity>(card.RarityId.Value)
            : null;

        var set = card.CardSetId.HasValue
            ? await repository.GetByIdAsync<CardSetEntity>(card.CardSetId.Value)
            : null;

        var classNames = new List<string>();

        foreach (var rel in await repository.GetAllByPropertyAsync<CardClassEntity>(
                     nameof(CardClassEntity.CardId), card.Id))
        {
            var classEntity = await repository.GetByIdAsync<ClassEntity>(rel.ClassId);

            if (classEntity != null)
                classNames.Add(classEntity.Name);
        }
        
        var hasCraft = rarity?.CraftCost is not null;
        var hasDust = rarity?.DisenchantDust is not null;

        var schoolShell = await repository.GetAllByPropertyAsync<CardSpellSchoolEntity>(
            nameof(CardSpellSchoolEntity.CardId), card.Id);

        var schoolName =  new List<string>();
        
        foreach (var school in schoolShell)
        {
            var spellSchool = await repository.GetByIdAsync<SpellSchoolEntity>(school.SpellSchoolId);
            
            if(spellSchool != null)
                schoolName.Add(spellSchool.Name);
        }
        
        var model = new
        {
            Card = card,
            SchoolShell = schoolShell.Count > 0 
                ? string.Join(", ", schoolName) 
                : "—", 
            PrevSlug = query["prev"] ?? "",
            NextSlug = query["next"] ?? "",
            HasPrev = !string.IsNullOrEmpty(query["prev"]),
            HasNext = !string.IsNullOrEmpty(query["next"]),

            TypeName = type?.Name ?? "—",
            RarityName = rarity?.Name ?? "—",
            SetName = set?.Name ?? "—",
            ClassName = classNames.Count > 0 
                ? string.Join(", ", classNames) 
                : "—",

            HasCraft = hasCraft,
            Craft = $"{rarity?.CraftCost} / {rarity?.CraftCostGolden} (Золотые)",
            HasDust = hasDust,
            Dust = $"{rarity?.DisenchantDust} / {rarity?.DisenchantDustGolden} (Золотые)",

            HasArtist = !string.IsNullOrWhiteSpace(card.ArtistName),
        };

        return render.RenderFromFile(Constants.CardModalTemplate, model);
    }
}