document.addEventListener("DOMContentLoaded", () => {
    initConfirmForms();
    initReservationForm();
    initAdminReservationSearch();
});

// Potwierdzenie usuwania, anulowania i odrzucania
function initConfirmForms() {
    document.querySelectorAll("form[data-confirm]").forEach((form) => {
        form.addEventListener("submit", (event) => {
            const message = form.getAttribute("data-confirm");
            if (message && !window.confirm(message)) {
                event.preventDefault();
            }
        });
    });
}

// Dynamiczne UI i walidacja formularza rezerwacji
function initReservationForm() {
    const form = document.getElementById("reservationForm");
    if (!form) return;

    const serviceSelect = document.getElementById("serviceSelect");
    const timeSlotSelect = document.getElementById("timeSlotSelect");
    const dateFilter = document.getElementById("dateFilter");
    const clearDateBtn = document.getElementById("clearDateFilter");
    const slotHint = document.getElementById("slotHint");
    const notesInput = document.getElementById("notesInput");
    const notesCounter = document.getElementById("notesCounter");
    const errorBox = document.getElementById("formJsError");

    const previewBox = document.getElementById("servicePreview");
    const previewName = document.getElementById("previewName");
    const previewMeta = document.getElementById("previewMeta");
    const previewDescription = document.getElementById("previewDescription");

    // Zachowanie oryginalnej listy terminów w pamięci, aby niezawodnie filtrować je w każdej przeglądarce
    const placeholderOption = timeSlotSelect ? timeSlotSelect.options[0] : null;
    const allSlotOptions = timeSlotSelect
        ? Array.form(timeSlotSelect.options).slice(1).map((opt) => ({
            value: opt.value,
            text: opt.text,
            date: opt.dataset.date || ""
        }))
        : [];
    
    // Ustawienie minimalnej daty w pickierze na dzisiaj
    if (dateFilter) {
        const today = new Date();
        const yyyy = today.getFullYear();
        const mm = String(today.getMonth() + 1).padStart(2, "0");
        const dd = String(today.getDate()).padStart(2, "0");
        dateFilter.min = `${yyyy}-${mm}-${dd}`;
    }

    function updateServicePreview() {
        if (!serviceSelect || !previewBox) return;

        const selected = serviceSelect.options[serviceSelect.selectedIndex];
        if (!selected || !selected.value) {
            previewBox.classList.add("d-none");
            return;
        }

        const price = selected.dataset.price || "";
        const duration = selected.dataset.duration || "";
        const description = selected.dataset.description || "";
        const shortName = selected.text.split("(")[0].trim();

        previewName.textContent = shortName;
        previewMeta.textContent = `${price} zł • ${duration} min`;
        previewDescription.textContent = description;
        previewBox.classList.remove("d-none");
    }

    function filterTimeSlots() {
        if (!timeSlotSelect || !dateFilter) return;

        const chosenDate = dateFilter.value;
        const previousValue = timeSlotSelect.value;

        const matching = chosenDate
            ? allSlotOptions.filter((opt) => opt.date === chosenDate)
            : allSlotOptions;

        timeSlotSelect.innerHTML = "";
        if (placeholderOption) {
            timeSlotSelect.appendChild(placeholderOption.cloneNode(true));
        }

        matching.forEach((item) => {
            const option = document.createElement("option");
            option.value = item.value;
            option.textContent = item.text;
            option.dataset.date = item.date;
            if (item.value === previousValue) {
                option.selected = true;
            }
            timeSlotSelect.appendChild(option);
        });

        if (slotHint) {
            if (!chosenDate) {
                slotHint.textContent = `Dostępne terminy w grafiku: ${matching.length}.`;
            } else if (matching.length === 0) {
                slotHint.textContent = "Brak wolnych terminów w wybranym dniu. Wybierz inną datę lub kliknij 'Wszystie'.";
            } else {
                slotHint.textContent = `Znaleziono wolnych terminów w tym dniu: ${matching.length}.`;
            }
        }
    }

    function updateNotesCounter() {
        if (!notesInput || !notesCounter) return;

        const length = notesInput.value.length;
        notesCounter.textContent = `${length} / 300`;
        notesCounter.style.color = length > 300 ? "#f28b94" : "";
    }

    serviceSelect?.addEventListener("change", updateServicePreview);
    dateFilter?.addEventListener("change", filterTimeSlots);
    clearDateBtn?.addEventListener("click", () => {
        if (dateFilter) {
            dateFilter.value = "";
            filterTimeSlots();
        }
    });
    notesInput?.addEventListener("input", updateNotesCounter);

    // Własna walidacja przed wysłaniem formularza
    form.addEventListener("submit", (event) => {
        const errors = [];

        if (serviceSelect && !serviceSelect.value) {
            errors.push("Wybierz usługę z listy.");
        }

        if (timeSlotSelect && !timeSlotSelect.value) {
            errors.push("Wybierz dostępny termin wizyty.");
        }

        if (notesInput && notesInput.value.length > 300) {
            errors.push("Dodatkowe uwagi nie mogą przekraczać 300 znaków.");
        }

        if (errors.length > 0) {
            event.preventDefault();
            if (errorBox) {
                errorBox.textContent = errors.join(" ");
                errorBox.classList.remove("d-none");
            }
        } else if (errorBox) {
            errorBox.classList.add("d-none");
        }
    });

    // Inicjalizacja podglądu i liczników od razu po załadowaniu strony (ważne dla Edit i linków z oferty)
    updateServicePreview();
    filterTimeSlots();
    updateNotesCounter();
}

// Wyszukiwanie na żywo w tabeli rezerwacji administratora
function initAdminReservationSearch() {
    const searchInput = document.getElementById("reservationSearch");
    const table = document.getElementById("adminReservationsTable");
    if (!searchInput || !table) return;

    const rows = Array.from(table.querySelectorAll("tbody tr"));
    const countElement = document.getElementById("visibleReservationsCount");
    const emptyMessage = document.getElementById("noSearchResults");

    searchInput.addEventListener("input", () => {
        const query = searchInput.value.trim().toLowerCase();
        let visibleCount = 0;

        rows.forEach((row) => {
            const haystack = row.dataset.search || "";
            const match = !query || haystack.includes(query);
            row.classList.toggle("d-none", !match);
            if (match) visibleCount++;
        });

        if (countElement) {
            countElement.textContent = String(visibleCount);
        }

        if (emptyMessage) {
            emptyMessage.classList.toggle("d-none", visibleCount > 0);
        }
    });
}