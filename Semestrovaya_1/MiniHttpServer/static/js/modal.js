
const modal = document.createElement("div");

modal.id = "card-modal";
modal.className = "modal";
modal.hidden = true;

document.body.appendChild(modal);


let debounceTimer = null;

function setVisible(visible) {
    modal.hidden = !visible;

    modal.style.display = visible
        ? ""
        : "none";

    document.body.classList.toggle("modal-open", visible);
}

function showModal(html) {
    modal.innerHTML = html;
    setVisible(true);
}

function closeModal() {
    if (debounceTimer) {
        clearTimeout(debounceTimer);
        debounceTimer = null;
    }

    history.pushState({}, "", "/hearthstone");
    
    setVisible(false);
    modal.innerHTML = "";
}

function neighbours(slug) {
    const slugs = [...new Set([...document.querySelectorAll(".card-link[data-card-slug]")]
        .map(el => el.dataset.cardSlug))];
    const index = slugs.indexOf(slug);

    return {
        prev: index > 0 
            ? slugs[index - 1] 
            : "",
        
        next: index >= 0 && index < slugs.length - 1 
            ? slugs[index + 1] 
            : ""
    };
}

async function loadCard(slug, updateUrl = true) {
    if (debounceTimer) {
        clearTimeout(debounceTimer);
    }

    return new Promise((resolve) => {
        debounceTimer = setTimeout(async () => {
            const {prev, next} = neighbours(slug);
            let html;

            try {
                const params = new URLSearchParams({slug});

                if (prev) params.set("prev", prev);
                if (next) params.set("next", next);

                const url = `/hearthstone/card?${params}`;

                const response = await fetch(url);

                if (!response.ok) 
                    throw new Error(`HTTP ${response.status}`);

                html = await response.text();
            } catch (error) {
                html = '<div class="modal__dialog"><button class="modal__close" type="button" data-modal-close>&times;</button><p>Не удалось загрузить карту.</p></div>';
            }

            showModal(html);

            if (updateUrl) {
                history.pushState(
                    { slug },
                    "",
                    `/hearthstone?card=${encodeURIComponent(slug)}`
                );
            }
            
            resolve();
        }, 200);
    });
}

document.addEventListener("click", event => {
    const target = event.target.closest(".card-link[data-card-slug], .modal__arrow[data-card-slug]");

    if (target) {
        event.preventDefault();
        loadCard(target.dataset.cardSlug);
    } else if (!modal.hidden && 
        (event.target === modal || event.target.closest("[data-modal-close]"))) {
        closeModal();
    }
});

document.addEventListener("keydown", event => {
    if (modal.hidden) return;

    if (event.key === "Escape") closeModal();
    else if (event.key === "ArrowLeft") 
        modal.querySelector(".modal__arrow--prev")?.click();
    else if (event.key === "ArrowRight") 
        modal.querySelector(".modal__arrow--next")?.click();
});

setVisible(false);

const params = new URLSearchParams(location.search);
const slug = params.get("card");

if (slug) {
    loadCard(slug);
}
