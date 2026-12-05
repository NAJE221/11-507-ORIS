using System.Reflection;
using MiniHttpServer.Abstraction;
using MiniHttpServer.Domain.Attributes;
using MiniHttpServer.Domain.Entities;
using MiniHttpServer.Domain.Entities.Relations;
using MiniHttpServer.HtmlTemplating.Abstractions;
using MiniHttpServer.ORM.Enums;

namespace MiniHttpServer.Services;

public class FilterCardsService : ICardFilterService
{
    private static readonly (PropertyInfo Property, SortDirection Direction)? DefaultSort = (
        typeof(CardEntity).GetProperty(nameof(CardEntity.ManaCost)), 
        SortDirection.Desc)!;
    
    
    private static readonly Dictionary<Type, PropertyInfo> CardIdPropertyByRelation = new()
    {
        [typeof(CardClassEntity)] = GetCardIdOf<CardClassEntity>(),
        
        [typeof(CardTribeEntity)] = GetCardIdOf<CardTribeEntity>(),
        
        [typeof(CardSpellSchoolEntity)] = GetCardIdOf<CardSpellSchoolEntity>(),
        
        [typeof(CardKeywordEntity)] = GetCardIdOf<CardKeywordEntity>(),
    };

    private static PropertyInfo GetCardIdOf<T>() 
        where T : IRelationEntity
        => typeof(T).GetProperty(nameof(IRelationEntity.CardId))!;
    
    private readonly ICardRepository _cardRepository;
    private readonly List<ClassEntity> _classes;
    private readonly CardFilter[] _filters;
    private readonly IHtmlTemplateRenderer _renderer;


    // TODO добавить остальные связи многие ко многим
    private FilterCardsService(
        ICardRepository cardRepository,
        IHtmlTemplateRenderer renderer,
        List<ClassEntity> classes)
    {
        _cardRepository = cardRepository;
        _renderer = renderer;
        _classes = classes;

        _filters = CreateFilters(typeof(CardEntity))
            .Concat(CreateFilters(typeof(CardClassEntity)))
            .Concat(CreateFilters(typeof(CardTribeEntity)))
            .Concat(CreateFilters(typeof(CardSpellSchoolEntity)))
            .Concat(CreateFilters(typeof(CardKeywordEntity)))
            .ToArray();
    }
    
    public static async Task<ICardFilterService> Create(
        ICardRepository cardRepository,
        IHtmlTemplateRenderer renderer)
    {
        var classes = await cardRepository.GetAllClassesAsync();
        
        return new FilterCardsService(cardRepository, renderer, classes);
    }

    public async IAsyncEnumerable<CardEntity> GetFilteredCardsAsync(
        IReadOnlyDictionary<string, string> form)
    {
        var columns = new List<(PropertyInfo Property, object Value)>();
        var relations = new List<(PropertyInfo Property, object Value)>();

        foreach (var (key, text) in form)
        {
            if (key == "set" && text is "standard" or "wild")
            {
                if (!await TryAddStandardSetAsync(text == "standard", columns))
                    yield break;
                
                continue;
            }

            if (key == "q")
            {
                if (string.IsNullOrEmpty(text))
                    yield break;

                if (!await TryAddCardByName(text, columns))
                    yield break;

                continue;
            }

            var filter = _filters.FirstOrDefault(f => f.Key == key);
            
            if (filter.Key == null || string.IsNullOrWhiteSpace(text))
                continue;

            object value = text.Split(',');

            if (filter.FindId != null)
            {
                var id = await filter.FindId(text);

                if (id == null) 
                    yield break;
                
                value = id.Value;
            }

            var targetFilters = filter.Type == CardFilterType.Relation
                ? relations
                : columns;

            targetFilters.Add((filter.Property, value));
        }

        if (columns.Count == 0 && relations.Count == 0)
            throw new ArgumentException("Ошибка! Список фильтров пуст.");

        (PropertyInfo Property, SortDirection Direction)? parsSort = null;

        if (form.TryGetValue("sort", out var sort))
            parsSort = ParseSort(sort) ?? DefaultSort;
        
        IAsyncEnumerable<CardEntity>? result = null;

        if (columns.Count > 0)
            result = GetCardsByColumnFilters(columns, parsSort);
        
        result = await ApplyRelationFiltersAsync(result, relations);

        await foreach (var card in result!)
            yield return card;
    }

    private async Task<IAsyncEnumerable<CardEntity>?> ApplyRelationFiltersAsync(
        IAsyncEnumerable<CardEntity>? cards, 
        List<(PropertyInfo Property, object Value)> relations)
    {
        foreach (var (property, value) in relations)
        {
            var intermediateEntityType = property.DeclaringType!;
            
            var found = _cardRepository.GetAllCardsByRelationAsync(
                intermediateEntityType,
                CardIdPropertyByRelation[intermediateEntityType],
                property,
                value);
            
            if (cards == null)
            {
                cards = found;
            }
            else
            {
                var ids = await found.Select(c => c.Id)
                    .ToHashSetAsync();
                
                cards = cards.Where(c => ids.Contains(c.Id));
            }
        }
        return cards;
    }
    

    private IAsyncEnumerable<CardEntity> GetCardsByColumnFilters(
        List<(PropertyInfo Property, object Value)> columns,
        (PropertyInfo Property, SortDirection Direction)? parsSort)
    {
        var properties = columns.Select(c => c.Property)
            .ToArray();
            
        var values = columns.Select(c => c.Value)
            .ToArray();
        
        return _cardRepository.GetCardsByColumnsAsync(
            properties,
            values,
            parsSort!.Value.Property,
            parsSort.Value.Direction);
    }
    
    
    public async IAsyncEnumerable<object> GetCardsAsync(
        IAsyncEnumerable<CardEntity> cards,
        bool groupByClass,
        string? selectedClassSlug = null)
    {
        long? classId = null;
        
        if (selectedClassSlug != null)
            classId = await _cardRepository.GetEntityIdBySlugAsync<ClassEntity>(selectedClassSlug);
        
        if (groupByClass)
        {
            await foreach (var group in GetCardsByClassAsync(cards , classId))
                yield return group;

            yield break;
        }

        var generalClass = await _cardRepository
            .GetEntityBySlugAsync<ClassEntity>("all_classes");
        
        var cardsList = await cards.ToListAsync();
        
        yield return new
        {
            Class = generalClass,
            Cards = cardsList,
        };
    }

    public async IAsyncEnumerable<string> RenderCardsAsync(
        IAsyncEnumerable<object> enumerable)
    {

        await foreach (var model in enumerable) 
            yield return _renderer.RenderFromFile(
                Constants.GridCardsTemplate, 
                model);
    }
    
    public async Task<string> RenderCountCards(
        IAsyncEnumerable<object> enumerable)
    {
        var count = await enumerable.CountAsync();

        return _renderer.RenderFromFile(
            Constants.CountResultTemplate, 
            count);
    }

    private static (PropertyInfo Property, SortDirection Direction)? ParseSort(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var parts = value.Split('-');

        if (parts.Length != 2)
            return null;

        var property = GetSortProperty(parts[0]);

        if (property == null)
            return null;

        var direction = GetDirection(parts[1]);
        
        if(direction == null)
            return null;

        return (property, direction.Value);
    }

    private static PropertyInfo? GetSortProperty(string propertyName)
    {
        return propertyName switch
        {
            "mana" => typeof(CardEntity)
                .GetProperty(nameof(CardEntity.ManaCost)),
            
            "attack" => typeof(CardEntity)
                .GetProperty(nameof(CardEntity.Attack)),
            
            "health" => typeof(CardEntity)
                .GetProperty(nameof(CardEntity.Health)),
            
            "name" => typeof(CardEntity)
                .GetProperty(nameof(CardEntity.Name)),
            
            _ => null
        };
    }

    private static SortDirection? GetDirection(string propertyName)
    {
        return propertyName switch
        {
            "asc" => SortDirection.Asc,
            "desc" => SortDirection.Desc,
            _ => null
        };
    }

    private async IAsyncEnumerable<object> GetCardsByClassAsync(
        IAsyncEnumerable<CardEntity> cards,
        long? selectedClassId = null)
    {
        var cardsByClass = new Dictionary<long, LinkedList<CardEntity>>();

        await foreach (var card in cards)
        {
            var cardClasses = _cardRepository.GetAllCardClassByCardIdAsync(
                [CardIdPropertyByRelation[typeof(CardClassEntity)]],
                [card.Id]);

            await foreach (var cardClass in cardClasses)
            {
                if (selectedClassId.HasValue &&
                    cardClass.ClassId != selectedClassId.Value)
                    continue;

                if (!cardsByClass.TryGetValue(cardClass.ClassId, 
                        out var suitableCards))
                {
                    suitableCards = [];
                    cardsByClass.Add(cardClass.ClassId, suitableCards);
                }

                suitableCards.AddLast(card);
            }
        }

        foreach (var (groupClassId, suitableCards) in cardsByClass)
        {
            yield return new
            {
                Class = _classes.FirstOrDefault(c => c.Id == groupClassId),
                Cards = suitableCards,
            };
        }
    }
    
    private async Task<bool> TryAddStandardSetAsync(
        bool isStandard,
        List<(PropertyInfo Property, object Value)> columns)
    {
        var setIds = await _cardRepository
            .GetSetsByStandardAsync(isStandard)
            .Select(c => (object)c.Id)
            .ToArrayAsync();

        if (setIds.Length == 0) return false;

        columns.Add((typeof(CardEntity).GetProperty(nameof(CardEntity.CardSetId))!,
            setIds.ToArray()));

        return true;
    }

    private async Task<bool> TryAddCardByName(string name,
        List<(PropertyInfo Property, object Value)> columns)
    {
        var cardNames = await _cardRepository.GetSetsByNameAsync(name)
            .Select(c => c.Name)
            .ToArrayAsync();
        
        if (cardNames.Length == 0) return false;

        columns.Add((typeof(CardEntity).GetProperty(nameof(CardEntity.Name))!,
            cardNames));

        return true;
    }

    private CardFilter[] CreateFilters(Type entityType)
    {
        return entityType
            .GetProperties()
            .Where(p => p.GetCustomAttribute<CardFilterAttribute>() != null)
            .Select(p =>
            {
                var attribute = p.GetCustomAttribute<CardFilterAttribute>()!;

                var findId = attribute.EntityType == null
                    ? null
                    : typeof(ICardRepository)
                        .GetMethod(nameof(ICardRepository.GetEntityIdBySlugAsync))!
                        .MakeGenericMethod(attribute.EntityType)
                        .CreateDelegate<Func<string, Task<long?>>>(_cardRepository);

                return new CardFilter(attribute.Key, attribute.Type, p, findId);
            })
            .ToArray();
    }

    private readonly record struct CardFilter(
        string Key,
        CardFilterType Type,
        PropertyInfo Property,
        Func<string, Task<long?>> FindId
    );
}

