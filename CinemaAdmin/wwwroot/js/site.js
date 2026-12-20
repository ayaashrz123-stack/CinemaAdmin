(() => {
    'use strict';
    const menu = document.getElementById('menu-toggle');
    const sidebar = document.getElementById('sidebar');
    menu?.addEventListener('click', () => {
        const open = sidebar.classList.toggle('open');
        menu.setAttribute('aria-expanded', String(open));
    });
    document.addEventListener('click', e => {
        if (sidebar?.classList.contains('open') && !sidebar.contains(e.target) && !menu?.contains(e.target)) {
            sidebar.classList.remove('open');
            menu?.setAttribute('aria-expanded', 'false');
        }
    });
    let pendingForm = null;
    const modalElement = document.getElementById('delete-modal');
    const modal = modalElement && window.bootstrap ? new bootstrap.Modal(modalElement) : null;
    document.querySelectorAll('form[data-delete-name]').forEach(form => {
        form.addEventListener('submit', event => {
            if (form.dataset.confirmed === 'yes') return;
            event.preventDefault();
            pendingForm = form;
            if (modal) {
                document.getElementById('delete-name').textContent = form.dataset.deleteName;
                modal.show();
            } else if (window.confirm('Delete ' + form.dataset.deleteName + '?')) {
                form.dataset.confirmed = 'yes';
                form.requestSubmit();
            }
        });
    });
    document.getElementById('confirm-delete')?.addEventListener('click', () => {
        if (!pendingForm) return;
        const form = pendingForm;
        pendingForm = null;
        form.dataset.confirmed = 'yes';
        modal?.hide();
        form.requestSubmit();
    });
    modalElement?.addEventListener('hidden.bs.modal', () => pendingForm = null);
    const allowed = /\.(jpg|jpeg|png|webp)$/i;
    const imageInputs = [...document.querySelectorAll('.file-image')];
    const validateImages = input => {
        const galleryLimit = Number(input.dataset.maxFiles || 1);
        const existing = Number(input.dataset.existingCount || 0);
        const removals = input.multiple ? document.querySelectorAll('input[name="RemoveSubImageIds"]:checked').length : 0;
        const files = [...input.files];
        let error = '';
        if (files.length + existing - removals > galleryLimit) error = 'Too many gallery images. Maximum: ' + galleryLimit + '.';
        else if (files.some(file => !allowed.test(file.name) || file.size === 0 || file.size > 5 * 1024 * 1024))
            error = 'Choose JPG, PNG or WebP images up to 5 MB.';
        input.setCustomValidity(error);
        return !error;
    };
    imageInputs.forEach(input => {
        let urls = [];
        input.addEventListener('change', () => {
            const preview = document.getElementById(input.dataset.imagePreview);
            if (!preview) return;
            urls.forEach(URL.revokeObjectURL);
            urls = [];
            preview.replaceChildren();
            if (!validateImages(input)) { input.reportValidity(); return; }
            for (const file of input.files) {
                const image = document.createElement('img');
                const url = URL.createObjectURL(file);
                urls.push(url);
                image.src = url;
                image.alt = file.name;
                preview.append(image);
            }
        });
    });
    document.querySelectorAll('input[name="RemoveSubImageIds"]').forEach(box => box.addEventListener('change', () => imageInputs.forEach(validateImages)));
    document.querySelectorAll('.validated-form').forEach(form => {
        form.querySelectorAll('input[type="text"],textarea').forEach(input => {
            const validate = () => {
                const min = Number(input.getAttribute('minlength') || 0);
                const value = input.value.trim();
                input.setCustomValidity(input.required && (!value || value.length < min) ? 'Please enter a valid ' + (input.labels?.[0]?.textContent.replace('*', '').trim() || 'value').toLowerCase() + '.' : '');
            };
            input.addEventListener('input', validate);
            input.addEventListener('blur', validate);
        });
        form.addEventListener('submit', event => {
            imageInputs.forEach(validateImages);
            if (!form.checkValidity()) {
                event.preventDefault();
                form.reportValidity();
            }
        });
    });
})();
