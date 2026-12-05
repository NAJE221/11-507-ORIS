let latest = 0;

export async function loadCards(filters = {})
{
    const cardsContainer = document.getElementById("card-grids");
    const cardsCountInfo = document.getElementById("search-results__info");

    const body = new URLSearchParams();

    const filtersKeyValue = Object.entries(filters);

    for (const [key , values] of filtersKeyValue)
    {
        const items = Array.isArray(values) ? values : [values];

        for(const value of items)
        {
            if(value !== undefined && value !== null && value !== "")
                body.append(key , value)
        }
    }

    const id = ++latest;

    try{
        const response = await fetch("/hearthstone/cards",
            {
                method: "POST",
                headers: {"Content-Type": "application/x-www-form-urlencoded; charset=UTF-8"},
                body : body.toString()
            })

        if(!response.ok)
            throw new Error(`HTTP ${response.status}`);

        const html = await response.text();

        if(id !== latest)
            return;

        const page = new DOMParser().parseFromString(html, "text/html");

        const countCards = page.getElementById("search-results__info");

        if (countCards)
            countCards.remove();

        cardsContainer.innerHTML = page.body.innerHTML.trim()
            ? page.body.innerHTML
            : '<p class="card-grid__empty">Ничего не найдено</p>';

        if(countCards && cardsCountInfo)
            cardsCountInfo.textContent = countCards.textContent.trim()
    }
    catch(error)
    {
        if (id === latest)
            cardsContainer.innerHTML = '<p class="card-grid__error">Не удалось загрузить карты.</p>';
    }
}