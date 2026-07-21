// Bascule l'affichage d'un mot de passe (icône "œil"). Délégation globale sur document
// car la navigation "enhanced" de Blazor ne réexécute pas les <script> injectés par
// composant lors des navigations internes — seule une délégation posée une fois ici survit.
document.addEventListener('click', function (e) {
    const btn = e.target.closest('.login-pw-toggle');
    if (!btn) return;
    const input = document.getElementById(btn.getAttribute('data-target'));
    if (!input) return;
    const open = btn.querySelector('.icon-eye-open');
    const closed = btn.querySelector('.icon-eye-closed');
    const showing = input.type === 'text';
    input.type = showing ? 'password' : 'text';
    if (open) open.style.display = showing ? '' : 'none';
    if (closed) closed.style.display = showing ? 'none' : '';
});

// Ferme le menu utilisateur de l'en-tête (liste des fournisseurs) au clic en dehors.
document.addEventListener('click', function (e) {
    document.querySelectorAll('details.user-menu[open]').forEach(function (el) {
        if (!el.contains(e.target)) {
            el.removeAttribute('open');
        }
    });
});

// Initialise le comportement drag-and-drop des zones de dépôt de fichiers.
// Appelé par DynamicFormWithPresentation après le premier rendu.
function initializeFileDropZone() {
    document.querySelectorAll('.file-drop-zone').forEach(zone => {
        if (zone._dropInitialized) return; // éviter les doublons
        zone._dropInitialized = true;

        zone.addEventListener('drop', function (e) {
            e.preventDefault();
            this.classList.remove('drag-active');

            // Transférer les fichiers droppés vers l'input[type=file] caché
            const input = this.querySelector('input[type=file]');
            if (!input || !e.dataTransfer?.files?.length) return;

            // Créer un nouveau DataTransfer pour affecter les fichiers à l'input
            const dt = new DataTransfer();
            Array.from(e.dataTransfer.files).forEach(f => dt.items.add(f));
            input.files = dt.files;

            // Déclencher l'événement 'change' pour que Blazor InputFile le détecte
            input.dispatchEvent(new Event('change', { bubbles: true }));
        });
    });
}

// Initialise le drag-and-drop sur une zone identifiée par son id,
// connectée à un <input type="file"> identifié par inputId.
// Appelé depuis EditFacture.razor après le premier rendu.
function initializeDropZone(dropZoneId, inputId) {
    const zone = document.getElementById(dropZoneId);
    const input = document.getElementById(inputId);
    if (!zone || !input || zone._dropInitialized) return;
    zone._dropInitialized = true;

    zone.addEventListener('dragover', e => {
        e.preventDefault();
        zone.classList.add('drag-over');
    });

    zone.addEventListener('dragenter', e => {
        e.preventDefault();
        zone.classList.add('drag-over');
    });

    zone.addEventListener('dragleave', e => {
        // Ignorer les sorties vers un enfant de la zone
        if (!zone.contains(e.relatedTarget)) {
            zone.classList.remove('drag-over');
        }
    });

    zone.addEventListener('drop', e => {
        e.preventDefault();
        zone.classList.remove('drag-over');

        if (!e.dataTransfer?.files?.length) return;

        const dt = new DataTransfer();
        Array.from(e.dataTransfer.files).forEach(f => dt.items.add(f));
        input.files = dt.files;

        // Déclencher le change pour que Blazor InputFile le capte
        input.dispatchEvent(new Event('change', { bubbles: true }));
    });
}
