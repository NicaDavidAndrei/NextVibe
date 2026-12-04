// NextVibe UI interactions

(function () {
    function showNvToast(message) {
        let toast = document.querySelector('.nv-toast');
        if (!toast) {
            toast = document.createElement('div');
            toast.className = 'nv-toast';
            toast.setAttribute('role', 'status');
            toast.setAttribute('aria-live', 'polite');
            document.body.appendChild(toast);
        }

        toast.textContent = message;
        toast.classList.add('show');

        clearTimeout(showNvToast._timer);
        showNvToast._timer = setTimeout(function () {
            toast.classList.remove('show');
        }, 2300);
    }

    window.showNvToast = showNvToast;

    // Delegated handler for favorite heart forms (works across AJAX-reloaded Explore cards and Details page)
    document.addEventListener('submit', async function (e) {
        const form = e.target.closest('.nv-heart-form');
        if (!form) return;

        e.preventDefault();
        e.stopPropagation();

        const btn = form.querySelector('.nv-heart-btn, .nv-detail-fav-btn');
        if (!btn || btn.disabled) return;

        const isFavorite = form.dataset.isFavorite === 'true';
        const artistId = form.dataset.artistId;
        const favoriteId = form.dataset.favoriteId;
        const tokenInput = form.querySelector('input[name="__RequestVerificationToken"]');
        const token = tokenInput ? tokenInput.value : '';

        const url = isFavorite
            ? '/UserFavoriteArtists/Remove'
            : '/UserFavoriteArtists/Add';

        const body = new URLSearchParams();
        if (isFavorite) {
            body.append('id', favoriteId);
        } else {
            body.append('artistId', artistId);
        }
        if (token) {
            body.append('__RequestVerificationToken', token);
        }

        btn.disabled = true;

        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8',
                    'X-Requested-With': 'XMLHttpRequest'
                },
                body: body.toString()
            });

            if (response.redirected && response.url.toLowerCase().includes('/account/login')) {
                window.location.href = response.url;
                return;
            }

            if (response.status === 401 || response.status === 403) {
                window.location.href = '/Account/Login';
                return;
            }

            if (!response.ok) {
                showNvToast('Could not update My Vibes.');
                return;
            }

            const contentType = response.headers.get('content-type') || '';
            if (!contentType.includes('application/json')) {
                window.location.reload();
                return;
            }

            const data = await response.json();
            if (!data || !data.success) {
                showNvToast('Could not update My Vibes.');
                return;
            }

            const nowFav = Boolean(data.isFavorite);
            form.dataset.isFavorite = nowFav ? 'true' : 'false';
            form.dataset.favoriteId = nowFav ? String(data.favoriteId || 0) : '0';
            form.setAttribute('action', nowFav ? '/UserFavoriteArtists/Remove' : '/UserFavoriteArtists/Add');

            const idInput = form.querySelector('.nv-fav-payload');
            if (idInput) {
                idInput.name = nowFav ? 'id' : 'artistId';
                idInput.value = nowFav ? String(data.favoriteId || 0) : String(artistId);
            }

            btn.classList.toggle('is-saved', nowFav);
            btn.setAttribute('aria-pressed', nowFav ? 'true' : 'false');

            if (btn.classList.contains('nv-detail-fav-btn')) {
                btn.classList.toggle('nv-btn-secondary', nowFav);
                btn.classList.toggle('nv-btn-primary', !nowFav);
                const label = btn.querySelector('.nv-fav-label');
                if (label) {
                    label.textContent = nowFav ? 'Saved to My Vibes' : 'Add to My Vibes';
                }
                btn.setAttribute('aria-label', nowFav ? 'Remove from My Vibes' : 'Add to My Vibes');
            } else {
                btn.setAttribute('aria-label', nowFav ? 'Remove from My Vibes' : 'Add to My Vibes');
                btn.setAttribute('title', nowFav ? 'Remove from My Vibes' : 'Add to My Vibes');
            }

            btn.classList.remove('is-popping');
            void btn.offsetWidth;
            btn.classList.add('is-popping');

            showNvToast(nowFav ? 'Artist added to My Vibes.' : 'Artist removed from My Vibes.');
        } catch (err) {
            showNvToast('Could not update My Vibes.');
        } finally {
            btn.disabled = false;
        }
    });
})();
