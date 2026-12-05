import {loadCards} from "./card-api.js";

const defaultsFilters = {
    set: "standard",
    sort: "mana-asc",
    group_by_class: "true"};

const hiddenTags = new Set(["sort", "group_by_class"]);

const state = {...defaultsFilters};
const costs = new Set();

const findOne = (selector, root = document) =>
    root.querySelector(selector)

const findAll = (selector, root = document) =>
    Array.from(root.querySelectorAll(selector))


const labelOf = button =>
    findOne(".filter-list__button__text", button)?.textContent.trim()
    || button.dataset.value

const byValue = (filter , value) =>
    findAll(`button[data-filter="${filter}"]`)
        .find(b => b.dataset.value === value)


export function initCardsFilters()
{
    const searchInput   = findOne("#search__hero");
    const groupCheckbox = findOne(".sort-group__checkbox");
    const tagsContainer = findOne("#selected-filters");

    const filtersLists = findAll(".filter-list__container");

    for (const list of filtersLists) {

        const trigger = list.previousElementSibling;
        const text = trigger && findOne(
            ".filter-button__text",
            trigger);   

        if(text)
            trigger.dataset.heading = text.textContent.trim()
    }

    function syncButtons()
    {
        const filterValueButtons = findAll("button[data-filter][data-value]");

        for (const button of filterValueButtons) {

            const {filter , value} = button.dataset;
            
            const active = filter === "cost"
                                                ? costs.has(value)
                                                : (state[filter] ?? "any") === value
            
            button.classList.toggle("is-active", active);
        }
    }

    function syncTriggers() {
        
        const filterLists = findAll(".filter-list__container");

        for (const list of filterLists) {
            const trigger = list.previousElementSibling;

            if (!trigger) continue;

            const active = findOne(".filter-list__button.is-active", list);
            const text = findOne(".filter-button__text", trigger);

            if (text) {
                text.textContent = active && active.dataset.value !== "any"
                    ? labelOf(active)
                    : (trigger.dataset.heading ?? text.textContent);
            }

            const triggerIcon = findOne(".filter-button__icon , .filter-class-button__icon", trigger);
            const optionIcon = active && findOne(".filter-list__button__icon", active);
            
            if (triggerIcon && optionIcon)
                triggerIcon.innerHTML = optionIcon.innerHTML;
        }
    }

    function chip(className, label, onClick) {
        const element = document.createElement("button");
        element.type = "button";
        element.className = className;
        element.innerHTML = `<span class="selected-filter__label"></span><span class="selected-filter__remove">×</span>`;
        element.firstChild.textContent = label;
        element.addEventListener("click", onClick);
        return element;
    }

    function renderTags() {
        const items = [];

        for (const [filter, value] of Object.entries(state))
        {
            if (hiddenTags.has(filter)
                || value === defaultsFilters[filter])
                continue;

            const button = byValue(filter, value);

            items.push(chip("selected-filter", button
                ? labelOf(button)
                : value, () => {
                resetFilter(filter);
                update();
            }));
        }

        if (costs.size) {
            items.push(chip("selected-filter", `Мана: ${sortedCosts().join(", ")}`, () => {
                costs.clear();
                update();
            }));
        }

        if (items.length) {
            const clear = chip("selected-filters__clear", "⟳ Удалить все", () => {
                clearAll();
                update();
            });
            clear.querySelector(".selected-filter__remove")?.remove();
            items.push(clear);
        }

        tagsContainer?.replaceChildren(...items);
    }

    const sortedCosts =
        () => [...costs].sort((a, b) => parseInt(a) - parseInt(b));


    function resetFilter(filter) {
        if (filter in defaultsFilters)
            state[filter] = defaultsFilters[filter];
        else delete state[filter];
    }

    function clearAll() {
        Object.keys(state).forEach(filter => {
            
            if (filter !== "group_by_class")
                resetFilter(filter);
        });
        state.set = defaultsFilters.set;
        state.sort = defaultsFilters.sort;
        costs.clear();
        if (searchInput)
            searchInput.value = "";
    }

    function buildFullRequest() {

        const request = {...state};
        
        if (costs.size)
            request.cost = sortedCosts().join(",");

        const q = searchInput?.value.trim();
        if (q)
            request.q = q;

        return request;
    }

    function update() {
        syncButtons();
        syncTriggers();
        renderTags();
        loadCards(buildFullRequest());
    }

    document.addEventListener(
        "click",
        event => {
            
        const button = event.target.closest("button[data-filter][data-value]");
        
        if (!button) return;

        const {filter, value} = button.dataset;

        if (filter === "cost") {
            if (!costs.delete(value))
                costs.add(value);

        } else if (value === "any") {
            delete state[filter];

        } else {
            state[filter] = value;
        }

        const trigger = button.closest(
            ".filter-list__container")
            ?.previousElementSibling;

        trigger?.classList.remove("is-open");
        trigger?.blur();

        update();
    });

    groupCheckbox?.addEventListener("change", () => {
        state.group_by_class = String(groupCheckbox.checked);

        update();
    });

    const searchForm = findOne(".search-hero__form");
    searchForm?.addEventListener("submit", event => {
        event.preventDefault();
        update();
    });

    if (groupCheckbox)
        state.group_by_class = String(groupCheckbox.checked);

    update();
}
